using System;
using System.Collections.Generic;
using System.Linq;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.Core.Exceptions;
using ComptoirBoreal.Core.Regles;
using ComptoirBoreal.SharedKernel;
using ComptoirBoreal.SharedKernel.Interfaces;

namespace ComptoirBoreal.Core.Entities
{
    /// <summary>
    /// Panier actif d'un client (un seul par compte, index unique sur ClientId).
    /// Il est conservé jusqu'à la confirmation d'une commande ou jusqu'à ce que le client le vide.
    /// </summary>
    public sealed class Panier : BaseEntity, IAggregateRoot
    {
        public const int QuantiteMaximaleParLigne = 99;

        private readonly List<LignePanier> _lignes = new List<LignePanier>();

        public int ClientId { get; private set; }
        public DateTime DateModification { get; private set; } = DateTime.UtcNow;
        public Guid Version { get; private set; } = Guid.NewGuid();
        public IReadOnlyCollection<LignePanier> Lignes => _lignes.AsReadOnly();

        private Panier() { } // EF Core

        public Panier(int clientId)
        {
            if (clientId <= 0)
                throw new ArgumentOutOfRangeException(nameof(clientId));
            ClientId = clientId;
        }

        public bool EstVide => _lignes.Count == 0;
        public int NombreArticles => _lignes.Sum(l => l.Quantite);
        public decimal SousTotal => _lignes.Sum(l => l.SousTotal);
        public Montants Montants => Tarification.Calculer(SousTotal);

        /// <summary>Ajouter un produit déjà présent augmente la quantité de sa ligne.</summary>
        public void AjouterProduit(Produit produit, int quantite)
        {
            if (produit == null)
                throw new ArgumentNullException(nameof(produit));
            if (produit.Disponibilite == Disponibilite.Rupture)
                throw new ConflitOperationException("Ce produit est en rupture de stock.", "ProduitEnRupture");
            var ligne = _lignes.SingleOrDefault(l => l.ProduitId == produit.Id);
            if (ligne == null)
            {
                VerifierQuantite(quantite);
                _lignes.Add(new LignePanier(produit, quantite));
            }
            else
            {
                VerifierQuantite(ligne.Quantite + quantite);
                ligne.ChangerQuantite(ligne.Quantite + quantite);
            }
            Touch();
        }

        public void ModifierQuantite(int produitId, int quantite)
        {
            VerifierQuantite(quantite);
            LigneRequise(produitId).ChangerQuantite(quantite);
            Touch();
        }

        public void RetirerProduit(int produitId)
        {
            _lignes.Remove(LigneRequise(produitId));
            Touch();
        }

        public void Vider()
        {
            _lignes.Clear();
            Touch();
        }

        public LignePanier LigneRequise(int produitId) =>
            _lignes.SingleOrDefault(l => l.ProduitId == produitId)
            ?? throw new IntrouvableException("LigneIntrouvable", "Ce produit n'est pas dans le panier.");

        private static void VerifierQuantite(int quantite)
        {
            if (quantite < 1 || quantite > QuantiteMaximaleParLigne)
                throw new ArgumentOutOfRangeException(
                    nameof(quantite),
                    $"La quantité doit être comprise entre 1 et {QuantiteMaximaleParLigne}."
                );
        }

        private void Touch()
        {
            DateModification = DateTime.UtcNow;
            Version = Guid.NewGuid();
        }
    }

    public sealed class LignePanier : BaseEntity
    {
        public int ProduitId { get; private set; }
        public string NomProduit { get; private set; } = string.Empty;
        public string ImageUrl { get; private set; } = string.Empty;
        public decimal PrixUnitaire { get; private set; }
        public int Quantite { get; private set; }
        public int PanierId { get; private set; }

        private LignePanier() { } // EF Core

        internal LignePanier(Produit produit, int quantite)
        {
            ProduitId = produit.Id;
            NomProduit = produit.Nom;
            ImageUrl = produit.ImageUrl;
            PrixUnitaire = produit.Prix;
            Quantite = quantite;
        }

        public decimal SousTotal => Tarification.Arrondir(PrixUnitaire * Quantite);

        internal void ChangerQuantite(int quantite) => Quantite = quantite;
    }
}
