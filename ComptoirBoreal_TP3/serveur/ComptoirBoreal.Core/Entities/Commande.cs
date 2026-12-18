using System;
using System.Collections.Generic;
using System.Linq;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.Core.Exceptions;
using ComptoirBoreal.Core.Modeles;
using ComptoirBoreal.Core.Regles;
using ComptoirBoreal.Core.ValueObjects;
using ComptoirBoreal.SharedKernel;
using ComptoirBoreal.SharedKernel.Interfaces;

namespace ComptoirBoreal.Core.Entities
{
    /// <summary>
    /// Agrégat Commande. Les montants sont figés à la confirmation.
    /// Les transitions d'état reproduisent le processus de la section 4.2 du TP1 :
    /// Confirmée → En préparation → (produits indisponibles → choix du client) → Expédiée → Livrée,
    /// ou Annulée avec remboursement.
    /// </summary>
    public sealed class Commande : BaseEntity, IAggregateRoot
    {
        private readonly List<LigneCommande> _lignes = new List<LigneCommande>();

        public string Numero { get; private set; } = string.Empty;
        public int ClientId { get; private set; }
        public DateTime DateCommande { get; private set; }
        public EtatCommande Etat { get; private set; }
        public ModeLivraison ModeLivraison { get; private set; }
        public AdresseLivraison AdresseLivraison { get; private set; }
        public IReadOnlyCollection<LigneCommande> Lignes => _lignes.AsReadOnly();

        public decimal SousTotal { get; private set; }
        public decimal Tps { get; private set; }
        public decimal Tvq { get; private set; }
        public decimal FraisLivraison { get; private set; }
        public decimal Total { get; private set; }
        public decimal MontantPaye { get; private set; }
        public string ReferencePaiement { get; private set; } = string.Empty;
        public string CarteMasquee { get; private set; } = string.Empty;

        public string NumeroSuivi { get; private set; }
        public DateTime? DateLivraisonPrevue { get; private set; }
        public bool ActionRequise { get; private set; }
        public DateTime? DateLimiteReponse { get; private set; }
        public ChoixIndisponibles? ChoixClient { get; private set; }
        public Remboursement Remboursement { get; private set; }

        /// <summary>Clé d'idempotence de la publication XML.</summary>
        public Guid CleSoumission { get; private set; } = Guid.NewGuid();
        public Guid Version { get; private set; } = Guid.NewGuid();

        private Commande() { } // EF Core

        /// <summary>Crée une commande confirmée à partir d'un panier payé. Un seul appel par paiement accepté.</summary>
        public static Commande Confirmer(
            int clientId,
            Panier panier,
            AdresseLivraison adresse,
            ModeLivraison mode,
            ResultatPaiement paiement,
            string numero
        )
        {
            if (panier == null || panier.EstVide)
                throw new ConflitOperationException("Le panier est vide.", "PanierVide");
            if (panier.ClientId != clientId)
                throw new ConflitOperationException("Ce panier n'appartient pas au client.");
            if (paiement == null || !paiement.EstAccepte)
                throw new ConflitOperationException("Une commande exige un paiement accepté.");
            if (string.IsNullOrWhiteSpace(numero))
                throw new ArgumentException("Numéro de commande requis.");

            var info = InfoModeLivraison.De(mode);
            var montants = Tarification.Calculer(panier.SousTotal, info.Frais);
            var commande = new Commande
            {
                Numero = numero,
                ClientId = clientId,
                DateCommande = DateTime.UtcNow,
                Etat = EtatCommande.Confirmee,
                ModeLivraison = mode,
                AdresseLivraison = adresse ?? throw new ArgumentNullException(nameof(adresse)),
                SousTotal = montants.SousTotal,
                Tps = montants.Tps,
                Tvq = montants.Tvq,
                FraisLivraison = montants.FraisLivraison,
                Total = montants.Total,
                MontantPaye = montants.Total,
                ReferencePaiement = paiement.Reference ?? string.Empty,
                CarteMasquee = paiement.CarteMasquee ?? string.Empty,
            };
            // Le délai se compte à partir du jour local de la boutique (une commande à 22 h, heure de l'Est, reste du jour même).
            commande.DateLivraisonPrevue = info.DateLivraisonPrevue(FuseauBoutique.VersLocal(commande.DateCommande));
            foreach (var l in panier.Lignes)
                commande._lignes.Add(new LigneCommande(l.ProduitId, l.NomProduit, l.ImageUrl, l.PrixUnitaire, l.Quantite));
            return commande;
        }

        public static bool EstEtatEnCours(EtatCommande e) =>
            e == EtatCommande.Confirmee || e == EtatCommande.EnPreparation || e == EtatCommande.Expediee;

        public bool EstEnCours => EstEtatEnCours(Etat);
        public InfoModeLivraison InfoModeLivraison => InfoModeLivraison.De(ModeLivraison);
        public IEnumerable<LigneCommande> LignesIndisponibles => _lignes.Where(l => l.EstIndisponible);

        /// <summary>Montant (taxes incluses) des produits signalés indisponibles.</summary>
        public decimal MontantIndisponibles =>
            Tarification.MontantAvecTaxes(LignesIndisponibles.Sum(l => l.SousTotal));

        // ---------- Retours du processus de préparation (TP1, 4.2) ----------

        public void DebuterPreparation()
        {
            ExigerEtat(EtatCommande.Confirmee);
            Etat = EtatCommande.EnPreparation;
            Touch();
        }

        public void SignalerProduitsIndisponibles(IEnumerable<int> produitIds, DateTime dateLimiteReponse)
        {
            ExigerEtat(EtatCommande.EnPreparation);
            var ids = (produitIds ?? Enumerable.Empty<int>()).Distinct().ToList();
            if (ids.Count == 0)
                throw new ArgumentException("Au moins un produit indisponible est requis.");
            foreach (var id in ids)
            {
                var ligne = _lignes.SingleOrDefault(l => l.ProduitId == id)
                    ?? throw new ArgumentException($"Le produit {id} ne fait pas partie de la commande {Numero}.");
                ligne.EstIndisponible = true;
            }
            ActionRequise = true;
            DateLimiteReponse = dateLimiteReponse;
            ChoixClient = null;
            Touch();
        }

        /// <summary>Décision du client sur les produits indisponibles.</summary>
        public void AppliquerChoixIndisponibles(ChoixIndisponibles choix)
        {
            if (!ActionRequise)
                throw new ConflitOperationException("Aucune décision n'est attendue pour cette commande.", "AucuneActionRequise");
            ChoixClient = choix;
            ActionRequise = false;
            DateLimiteReponse = null;
            if (choix == ChoixIndisponibles.AnnulationComplete || _lignes.All(l => l.EstIndisponible))
                Annuler("Annulation complète, remboursement total");
            else
            {
                Remboursement = new Remboursement(
                    MontantIndisponibles,
                    EtatRemboursement.EnCours,
                    "Livraison partielle, produits indisponibles remboursés"
                );
                Touch();
            }
        }

        public void Expedier(string numeroSuivi, DateTime? dateLivraisonPrevue)
        {
            ExigerEtat(EtatCommande.EnPreparation);
            if (ActionRequise)
                throw new ConflitOperationException("La commande attend la décision du client.", "ActionRequise");
            if (string.IsNullOrWhiteSpace(numeroSuivi))
                throw new ArgumentException("Le numéro de suivi est obligatoire.");
            NumeroSuivi = numeroSuivi.Trim();
            DateLivraisonPrevue = dateLivraisonPrevue ?? InfoModeLivraison.DateLivraisonPrevue(FuseauBoutique.VersLocal(DateTime.UtcNow));
            Etat = EtatCommande.Expediee;
            Touch();
        }

        public void Livrer()
        {
            ExigerEtat(EtatCommande.Expediee);
            Etat = EtatCommande.Livree;
            Touch();
        }

        /// <summary>Annulation par le processus (ex. délai de réponse dépassé) ou à la demande du client.</summary>
        public void Annuler(string motif)
        {
            if (Etat != EtatCommande.Confirmee && Etat != EtatCommande.EnPreparation)
                throw new ConflitOperationException("Cette commande ne peut plus être annulée.");
            Etat = EtatCommande.Annulee;
            ActionRequise = false;
            DateLimiteReponse = null;
            NumeroSuivi = null;
            DateLivraisonPrevue = null;
            Remboursement = new Remboursement(MontantPaye, EtatRemboursement.EnCours, motif ?? "Commande annulée");
            Touch();
        }

        public void ConfirmerRemboursement()
        {
            if (Remboursement == null)
                throw new ConflitOperationException("Aucun remboursement n'est prévu pour cette commande.");
            Remboursement = Remboursement.Effectuer();
            Touch();
        }

        private void ExigerEtat(EtatCommande attendu)
        {
            if (Etat != attendu)
                throw new ConflitOperationException(
                    $"Transition impossible : la commande {Numero} est à l'état {Etat}, {attendu} attendu.",
                    "TransitionInvalide"
                );
        }

        private void Touch() => Version = Guid.NewGuid();
    }

    public sealed class LigneCommande : BaseEntity
    {
        public int ProduitId { get; private set; }
        public string NomProduit { get; private set; } = string.Empty;
        public string ImageUrl { get; private set; } = string.Empty;
        public decimal PrixUnitaire { get; private set; }
        public int Quantite { get; private set; }
        public bool EstIndisponible { get; internal set; }
        public int CommandeId { get; private set; }

        private LigneCommande() { } // EF Core

        internal LigneCommande(int produitId, string nom, string imageUrl, decimal prixUnitaire, int quantite)
        {
            ProduitId = produitId;
            NomProduit = nom;
            ImageUrl = imageUrl;
            PrixUnitaire = prixUnitaire;
            Quantite = quantite;
        }

        public decimal SousTotal => Tarification.Arrondir(PrixUnitaire * Quantite);
    }
}
