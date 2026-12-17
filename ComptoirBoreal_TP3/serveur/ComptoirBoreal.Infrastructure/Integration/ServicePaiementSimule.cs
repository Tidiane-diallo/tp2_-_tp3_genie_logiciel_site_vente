using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ComptoirBoreal.Core.Interfaces;
using ComptoirBoreal.Core.Modeles;
using Microsoft.Extensions.Logging;

namespace ComptoirBoreal.Infrastructure.Integration
{
    /// <summary>
    /// Simulateur du participant « Service de paiement » (TP1).
    /// Règles de démonstration :
    ///   - numéro valide (Luhn, 13 à 19 chiffres), date MM/AA non expirée, CVC de 3 ou 4 chiffres;
    ///   - une carte qui se termine par 0002 est refusée (fonds insuffisants);
    ///   - toute autre carte valide est acceptée. Ex. : 4111 1111 1111 1111 accepté, 4000 0000 0000 0002 refusé.
    /// Le numéro complet n'est jamais enregistré : seule la carte masquée est conservée.
    /// </summary>
    public class ServicePaiementSimule : IServicePaiement
    {
        public const string SuffixeRefuse = "0002";

        private readonly ILogger<ServicePaiementSimule> _journal;

        public ServicePaiementSimule(ILogger<ServicePaiementSimule> journal) => _journal = journal;

        public Task<ResultatPaiement> AutoriserAsync(DemandePaiement demande)
        {
            if (demande?.Carte == null)
                return Task.FromResult(ResultatPaiement.Refuse("Aucune carte n'a été fournie."));
            var numero = new string((demande.Carte.Numero ?? "").Where(char.IsDigit).ToArray());

            ResultatPaiement resultat;
            if (numero.Length < 13 || numero.Length > 19 || !Luhn(numero))
                resultat = ResultatPaiement.Refuse("Le numéro de carte est invalide.");
            else if (!ExpirationValide(demande.Carte.Expiration))
                resultat = ResultatPaiement.Refuse("La carte est expirée ou sa date est invalide (MM/AA).");
            else if (string.IsNullOrEmpty(demande.Carte.Cvc) || !demande.Carte.Cvc.All(char.IsDigit)
                || demande.Carte.Cvc.Length < 3 || demande.Carte.Cvc.Length > 4)
                resultat = ResultatPaiement.Refuse("Le code de sécurité (CVC) est invalide.");
            else if (numero.EndsWith(SuffixeRefuse, StringComparison.Ordinal))
                resultat = ResultatPaiement.Refuse("Le paiement a été refusé par votre institution financière (fonds insuffisants).");
            else
                resultat = ResultatPaiement.Accepte(
                    "PAY-" + Guid.NewGuid().ToString("N").Substring(0, 10).ToUpperInvariant(),
                    "**** " + numero.Substring(numero.Length - 4));

            _journal.LogInformation(
                "Paiement {Reference} de {Montant} $ : {Resultat}",
                demande.ReferenceCommande, demande.Montant, resultat.EstAccepte ? "accepté" : "refusé");
            return Task.FromResult(resultat);
        }

        private static bool Luhn(string chiffres)
        {
            var somme = 0;
            var doubler = false;
            for (var i = chiffres.Length - 1; i >= 0; i--)
            {
                var d = chiffres[i] - '0';
                if (doubler && (d *= 2) > 9)
                    d -= 9;
                somme += d;
                doubler = !doubler;
            }
            return somme % 10 == 0;
        }

        private static bool ExpirationValide(string expiration)
        {
            if (!DateTime.TryParseExact((expiration ?? "").Replace(" ", ""), "MM/yy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                return false;
            var finDuMois = new DateTime(date.Year, date.Month, 1).AddMonths(1);
            return finDuMois > DateTime.Today;
        }
    }
}
