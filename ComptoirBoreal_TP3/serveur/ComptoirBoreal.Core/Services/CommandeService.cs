using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ComptoirBoreal.Core.Entities;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.Core.Exceptions;
using ComptoirBoreal.Core.Interfaces;
using ComptoirBoreal.Core.Modeles;
using ComptoirBoreal.Core.Regles;
using ComptoirBoreal.Core.Specifications;
using ComptoirBoreal.Core.ValueObjects;

namespace ComptoirBoreal.Core.Services
{
    public class CommandeService : ICommandeService
    {
        private readonly ICommandeRepository _commandes;
        private readonly IPanierRepository _paniers;
        private readonly IProduitRepository _produits;
        private readonly IClientRepository _clients;
        private readonly IServicePaiement _paiement;
        private readonly IServicePublicationXml _publication;
        private readonly IServiceCourriel _courriel;

        public CommandeService(
            ICommandeRepository commandes,
            IPanierRepository paniers,
            IProduitRepository produits,
            IClientRepository clients,
            IServicePaiement paiement,
            IServicePublicationXml publication,
            IServiceCourriel courriel
        )
        {
            _commandes = commandes ?? throw new ArgumentNullException(nameof(commandes));
            _paniers = paniers ?? throw new ArgumentNullException(nameof(paniers));
            _produits = produits ?? throw new ArgumentNullException(nameof(produits));
            _clients = clients ?? throw new ArgumentNullException(nameof(clients));
            _paiement = paiement ?? throw new ArgumentNullException(nameof(paiement));
            _publication = publication ?? throw new ArgumentNullException(nameof(publication));
            _courriel = courriel ?? throw new ArgumentNullException(nameof(courriel));
        }

        public IReadOnlyList<InfoModeLivraison> GetModesLivraison() => InfoModeLivraison.Tous;

        /// <summary>Vérifie les quantités du panier et identifie les articles à corriger.</summary>
        public async Task<VerificationStock> VerifierStockAsync(int clientId)
        {
            var panier = await PanierNonVide(clientId);
            return await Verifier(panier);
        }

        public async Task<Recapitulatif> GetRecapitulatifAsync(int clientId, ModeLivraison mode, int adresseId)
        {
            var panier = await PanierNonVide(clientId);
            var client = await Client(clientId);
            var info = InfoModeLivraison.De(mode);
            return new Recapitulatif(
                panier.Lignes,
                client.AdresseRequise(adresseId).VersAdresseLivraison(),
                info,
                Tarification.Calculer(panier.SousTotal, info.Frais)
            );
        }

        /// <summary>
        /// Passer et payer une commande. Un refus de paiement conserve le panier et permet une nouvelle tentative.
        /// Une acceptation confirme une seule commande, lui attribue un numéro unique, réserve le stock,
        /// vide le panier, publie le XML de préparation et envoie le courriel de confirmation.
        /// </summary>
        public async Task<Commande> PasserCommandeAsync(int clientId, DemandeCommande demande)
        {
            if (demande == null)
                throw new ArgumentNullException(nameof(demande));
            var client = await Client(clientId);
            var panier = await PanierNonVide(clientId);
            var adresse = demande.AdresseId.HasValue
                ? client.AdresseRequise(demande.AdresseId.Value).VersAdresseLivraison()
                : new AdresseLivraison(demande.NouvelleAdresse
                    ?? throw new ArgumentException("Choisissez une adresse enregistrée ou saisissez-en une nouvelle."));

            // 1. Vérification du stock juste avant le paiement.
            var verification = await Verifier(panier);
            if (!verification.EstValide)
                throw new StockInsuffisantException(verification.ProduitsInsuffisants);

            // 2. Paiement auprès du service externe.
            var numero = NouveauNumero();
            var montant = Tarification.Calculer(panier.SousTotal, InfoModeLivraison.De(demande.Mode).Frais).Total;
            var paiement = await _paiement.AutoriserAsync(new DemandePaiement(numero, montant, demande.Carte));
            if (paiement == null || !paiement.EstAccepte)
                throw new PaiementRefuseException(
                    paiement?.Motif ?? "Le paiement a été refusé par votre institution financière.");

            // 3. Confirmation : commande, réservation du stock et vidage du panier dans une même sauvegarde.
            var commande = Commande.Confirmer(clientId, panier, adresse, demande.Mode, paiement, numero);
            var produits = await _produits.ListParIdsAsync(panier.Lignes.Select(l => l.ProduitId));
            foreach (var ligne in panier.Lignes)
                produits.Single(p => p.Id == ligne.ProduitId).RetirerDuStock(ligne.Quantite);
            panier.Vider();

            // 4. Transmission XML au processus de préparation (idempotente par CleSoumission), puis persistance.
            await _publication.PublierPreparationAsync(commande);
            await _commandes.AddAsync(commande);

            // 5. Confirmation par courriel.
            await _courriel.EnvoyerAsync(client.Courriel, $"Confirmation de votre commande {commande.Numero}",
                CourrielConfirmation(client, commande));
            return commande;
        }

        public Task<IReadOnlyList<Commande>> GetCommandesEnCoursAsync(int clientId) =>
            _commandes.ListAsync(new CommandesDuClientSpecification(clientId, enCours: true));

        public Task<IReadOnlyList<Commande>> GetHistoriqueAsync(int clientId) =>
            _commandes.ListAsync(new CommandesDuClientSpecification(clientId, enCours: false));

        /// <summary>Une commande d'un autre client est traitée comme introuvable.</summary>
        public async Task<Commande> GetCommandeAsync(int clientId, string numero)
        {
            var commande = string.IsNullOrWhiteSpace(numero) ? null : await _commandes.GetParNumeroAsync(numero.Trim());
            if (commande == null || commande.ClientId != clientId)
                throw new IntrouvableException("CommandeIntrouvable", "Cette commande est introuvable.");
            return commande;
        }

        public async Task<Commande> ChoisirTraitementIndisponiblesAsync(int clientId, string numero, ChoixIndisponibles choix)
        {
            var commande = await GetCommandeAsync(clientId, numero);
            commande.AppliquerChoixIndisponibles(choix);
            // Le choix est transmis au processus BPMN avant d'être enregistré.
            await _publication.PublierChoixIndisponiblesAsync(commande, choix);
            await _commandes.UpdateAsync(commande);
            return commande;
        }

        // ---------------------------------------------------------------------------

        private async Task<Client> Client(int clientId) =>
            await _clients.GetByIdAsync(clientId)
            ?? throw new IntrouvableException("ClientIntrouvable", "Ce compte est introuvable.");

        private async Task<Panier> PanierNonVide(int clientId)
        {
            var panier = await _paniers.GetParClientAsync(clientId);
            if (panier == null || panier.EstVide)
                throw new ConflitOperationException("Votre panier est vide.", "PanierVide");
            return panier;
        }

        private async Task<VerificationStock> Verifier(Panier panier)
        {
            var produits = await _produits.ListParIdsAsync(panier.Lignes.Select(l => l.ProduitId));
            var insuffisants = panier.Lignes
                .Select(l => (Ligne: l, Produit: produits.SingleOrDefault(p => p.Id == l.ProduitId)))
                .Where(x => x.Produit == null || !x.Produit.PeutFournir(x.Ligne.Quantite))
                .Select(x => new ProduitInsuffisant(
                    x.Ligne.ProduitId,
                    x.Ligne.NomProduit,
                    x.Ligne.Quantite,
                    x.Produit?.QuantiteEnStock ?? 0))
                .ToList();
            return new VerificationStock(insuffisants.Count == 0, insuffisants);
        }

        private static string NouveauNumero() =>
            "CB-" + DateTime.UtcNow.ToString("yyMMdd", CultureInfo.InvariantCulture) + "-"
            + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();

        private static string CourrielConfirmation(Client client, Commande c)
        {
            var fr = CultureInfo.GetCultureInfo("fr-CA");
            var sb = new StringBuilder();
            sb.AppendLine($"Bonjour {client.Nom},");
            sb.AppendLine();
            sb.AppendLine($"Merci pour votre achat. Votre commande {c.Numero} est confirmée.");
            sb.AppendLine();
            foreach (var l in c.Lignes)
                sb.AppendLine($"  {l.Quantite} × {l.NomProduit} : {l.SousTotal.ToString("C", fr)}");
            sb.AppendLine();
            sb.AppendLine($"Sous-total : {c.SousTotal.ToString("C", fr)}");
            sb.AppendLine($"TPS : {c.Tps.ToString("C", fr)}   TVQ : {c.Tvq.ToString("C", fr)}");
            sb.AppendLine($"{c.InfoModeLivraison.Libelle} : {c.FraisLivraison.ToString("C", fr)}");
            sb.AppendLine($"Total payé : {c.MontantPaye.ToString("C", fr)} ({c.CarteMasquee})");
            sb.AppendLine();
            var a = c.AdresseLivraison;
            sb.AppendLine($"Livraison à : {a.Rue}, {a.Ville} {a.Province} {a.CodePostal}, {a.Pays}");
            sb.AppendLine($"Livraison prévue au plus tard le {c.DateLivraisonPrevue?.ToString("d MMMM yyyy", fr)}.");
            sb.AppendLine();
            sb.AppendLine("Comptoir Boréal");
            return sb.ToString();
        }
    }
}
