using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.Core.Modeles;
using Microsoft.Extensions.Options;

namespace ComptoirBoreal.Infrastructure.Integration
{
    /// <summary>
    /// Format XML des messages renvoyés par le processus (section 4.2 du TP1). Exemple :
    /// <code>
    /// &lt;RetourProcessus xmlns="http://ComptoirBoreal.Retour"&gt;
    ///   &lt;NumeroCommande&gt;CB-261217-A1B2C3&lt;/NumeroCommande&gt;
    ///   &lt;Type&gt;CommandeExpediee&lt;/Type&gt;
    ///   &lt;NumeroSuivi&gt;PUR7745 1209 3381&lt;/NumeroSuivi&gt;
    ///   &lt;DateLivraisonPrevue&gt;2026-12-22&lt;/DateLivraisonPrevue&gt;
    /// &lt;/RetourProcessus&gt;
    /// </code>
    /// Types : PreparationDebutee, ProduitsIndisponibles (avec &lt;ProduitsIndisponibles&gt;&lt;ProduitId&gt;2&lt;/ProduitId&gt;…),
    /// CommandeExpediee, CommandeLivree, CommandeAnnulee (avec &lt;Motif&gt;), RemboursementEffectue.
    /// </summary>
    public static class MessagesRetour
    {
        public static readonly XNamespace Ns = "http://ComptoirBoreal.Retour";

        public static RetourProcessus Lire(XDocument document)
        {
            var racine = document.Root ?? throw new FormatException("Document vide.");
            if (racine.Name.LocalName != "RetourProcessus")
                throw new FormatException("Élément racine RetourProcessus attendu.");
            string Valeur(string nom) => racine.Elements().FirstOrDefault(e => e.Name.LocalName == nom)?.Value?.Trim();
            DateTime? Date(string nom) =>
                string.IsNullOrEmpty(Valeur(nom))
                    ? null
                    : DateTime.Parse(Valeur(nom), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);

            var numero = Valeur("NumeroCommande");
            if (string.IsNullOrEmpty(numero))
                throw new FormatException("NumeroCommande manquant.");
            if (!Enum.TryParse<TypeRetourProcessus>(Valeur("Type"), out var type))
                throw new FormatException($"Type de retour inconnu : {Valeur("Type")}.");
            var produits = racine.Elements().FirstOrDefault(e => e.Name.LocalName == "ProduitsIndisponibles")?
                .Elements().Where(e => e.Name.LocalName == "ProduitId")
                .Select(e => int.Parse(e.Value, CultureInfo.InvariantCulture)).ToList();

            return new RetourProcessus(numero, type, produits, Valeur("NumeroSuivi"),
                Date("DateLivraisonPrevue"), Date("DateLimiteReponse"), Valeur("Motif"));
        }

        public static XDocument Ecrire(RetourProcessus r) =>
            new XDocument(new XDeclaration("1.0", "utf-8", null),
                new XElement(Ns + "RetourProcessus",
                    new XElement(Ns + "NumeroCommande", r.NumeroCommande),
                    new XElement(Ns + "Type", r.Type),
                    r.ProduitsIndisponibles?.Count > 0
                        ? new XElement(Ns + "ProduitsIndisponibles", r.ProduitsIndisponibles.Select(id => new XElement(Ns + "ProduitId", id)))
                        : null,
                    r.NumeroSuivi != null ? new XElement(Ns + "NumeroSuivi", r.NumeroSuivi) : null,
                    r.DateLivraisonPrevue.HasValue
                        ? new XElement(Ns + "DateLivraisonPrevue", r.DateLivraisonPrevue.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
                        : null,
                    r.DateLimiteReponse.HasValue
                        ? new XElement(Ns + "DateLimiteReponse", r.DateLimiteReponse.Value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture))
                        : null,
                    r.Motif != null ? new XElement(Ns + "Motif", r.Motif) : null));
    }

    /// <summary>
    /// Simulateur du processus de préparation et de livraison : dépose un message de retour
    /// dans le dossier surveillé, exactement comme le ferait le système de l'entrepôt.
    /// </summary>
    public class SimulateurProcessus
    {
        private readonly OptionsIntegration _options;

        public SimulateurProcessus(IOptions<OptionsIntegration> options) => _options = options.Value;

        public async Task<string> DeposerRetourAsync(RetourProcessus retour)
        {
            var dossier = OptionsIntegration.Preparer(_options.DossierRetours);
            var nom = $"{DateTime.Now:yyyyMMdd-HHmmss-fff}_{retour.NumeroCommande}_{retour.Type}.xml";
            var cible = Path.Combine(dossier, nom);
            var temporaire = cible + ".tmp";
            // Écrit d'abord un .tmp : la surveillance ne lit que les .xml complets.
            await using (var flux = File.Create(temporaire))
                await MessagesRetour.Ecrire(retour).SaveAsync(flux, SaveOptions.None, CancellationToken.None);
            File.Move(temporaire, cible);
            return cible;
        }
    }
}
