using System;
using System.Globalization;
using System.Threading.Tasks;
using ComptoirBoreal.Core.Entities;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.Core.Exceptions;
using ComptoirBoreal.Core.Interfaces;
using ComptoirBoreal.Core.Modeles;

namespace ComptoirBoreal.Core.Services
{
    /// <summary>
    /// Applique à la bonne commande les messages renvoyés par le processus de préparation et de livraison
    /// (simulateur ou messages XML rejouables déposés dans le dossier des retours).
    /// </summary>
    public class SuiviCommandeService : ISuiviCommandeService
    {
        /// <summary>
        /// Délai laissé au client pour choisir entre livraison partielle et annulation (24 h, TP1).
        /// À l'échéance, c'est le processus (minuterie de l'Event-Based Gateway) qui renvoie CommandeAnnulee.
        /// </summary>
        public static readonly TimeSpan DelaiReponseIndisponibles = TimeSpan.FromHours(24);

        private readonly ICommandeRepository _commandes;
        private readonly IClientRepository _clients;
        private readonly IServiceCourriel _courriel;

        public SuiviCommandeService(ICommandeRepository commandes, IClientRepository clients, IServiceCourriel courriel)
        {
            _commandes = commandes ?? throw new ArgumentNullException(nameof(commandes));
            _clients = clients ?? throw new ArgumentNullException(nameof(clients));
            _courriel = courriel ?? throw new ArgumentNullException(nameof(courriel));
        }

        public async Task<Commande> AppliquerRetourAsync(RetourProcessus retour)
        {
            if (retour == null)
                throw new ArgumentNullException(nameof(retour));
            var commande = await _commandes.GetParNumeroAsync(retour.NumeroCommande ?? string.Empty)
                ?? throw new IntrouvableException("CommandeIntrouvable", $"Commande {retour.NumeroCommande} introuvable.");

            string avis = null;
            switch (retour.Type)
            {
                case TypeRetourProcessus.PreparationDebutee:
                    commande.DebuterPreparation();
                    break;
                case TypeRetourProcessus.ProduitsIndisponibles:
                    commande.SignalerProduitsIndisponibles(
                        retour.ProduitsIndisponibles,
                        retour.DateLimiteReponse ?? DateTime.UtcNow.Add(DelaiReponseIndisponibles));
                    avis = $"Certains produits de votre commande {commande.Numero} sont indisponibles. "
                        + "Connectez-vous pour choisir entre une livraison partielle et l'annulation complète "
                        + $"avant le {commande.DateLimiteReponse?.ToLocalTime().ToString("d MMMM yyyy HH:mm", CultureInfo.GetCultureInfo("fr-CA"))}.";
                    break;
                case TypeRetourProcessus.CommandeExpediee:
                    commande.Expedier(retour.NumeroSuivi, retour.DateLivraisonPrevue);
                    avis = $"Votre commande {commande.Numero} a été expédiée. Numéro de suivi : {commande.NumeroSuivi}.";
                    break;
                case TypeRetourProcessus.CommandeLivree:
                    commande.Livrer();
                    break;
                case TypeRetourProcessus.CommandeAnnulee:
                    commande.Annuler(retour.Motif ?? "Commande annulée par le processus de préparation");
                    avis = $"Votre commande {commande.Numero} a été annulée. Un remboursement de {commande.MontantPaye:0.00} $ est en cours.";
                    break;
                case TypeRetourProcessus.RemboursementEffectue:
                    commande.ConfirmerRemboursement();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(retour), "Type de retour inconnu.");
            }
            await _commandes.UpdateAsync(commande);

            if (avis != null)
            {
                var client = await _clients.GetByIdAsync(commande.ClientId);
                if (client != null)
                    await _courriel.EnvoyerAsync(client.Courriel, $"Commande {commande.Numero} : mise à jour", avis);
            }
            return commande;
        }
    }
}
