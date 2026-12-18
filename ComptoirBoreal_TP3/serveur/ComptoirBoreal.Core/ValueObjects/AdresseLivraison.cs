using System;
using System.Text.RegularExpressions;
using ComptoirBoreal.Core.Modeles;
using ComptoirBoreal.SharedKernel;

namespace ComptoirBoreal.Core.ValueObjects
{
    /// <summary>
    /// Copie figée de l'adresse au moment de la commande : modifier le carnet d'adresses
    /// ne change pas l'adresse d'une commande déjà confirmée.
    /// </summary>
    public sealed class AdresseLivraison : ValueObject
    {
        public string Libelle { get; private set; }
        public string Rue { get; private set; }
        public string Ville { get; private set; }
        public string Province { get; private set; }
        public string CodePostal { get; private set; }
        public string Pays { get; private set; }

        private AdresseLivraison() { } // EF Core

        public AdresseLivraison(DonneesAdresse d)
        {
            if (d == null)
                throw new ArgumentNullException(nameof(d));
            Libelle = string.IsNullOrWhiteSpace(d.Libelle) ? "Adresse" : d.Libelle.Trim();
            Rue = Requis(d.Rue, "La rue");
            Ville = Requis(d.Ville, "La ville");
            Province = Requis(d.Province, "La province");
            CodePostal = NormaliserCodePostal(Requis(d.CodePostal, "Le code postal"));
            Pays = string.IsNullOrWhiteSpace(d.Pays) ? "Canada" : d.Pays.Trim();
        }

        private static readonly Regex FormatCodePostal =
            new Regex(@"^([A-Z]\d[A-Z]) ?(\d[A-Z]\d)$", RegexOptions.CultureInvariant | RegexOptions.Compiled);

        /// <summary>Vrai pour un code postal canadien A1A 1A1 (espace facultatif, casse indifférente).</summary>
        public static bool EstCodePostalValide(string valeur) =>
            valeur != null && FormatCodePostal.IsMatch(valeur.Trim().ToUpperInvariant());

        /// <summary>« g6v0a6 » → « G6V 0A6 ». Lève ArgumentException (400 SaisieInvalide) si le format est invalide.</summary>
        public static string NormaliserCodePostal(string valeur)
        {
            var m = FormatCodePostal.Match((valeur ?? "").Trim().ToUpperInvariant());
            if (!m.Success)
                throw new ArgumentException("Code postal invalide. Format attendu : A1A 1A1.");
            return $"{m.Groups[1].Value} {m.Groups[2].Value}";
        }

        public DonneesAdresse VersDonnees() => new(Libelle, Rue, Ville, Province, CodePostal, Pays);

        internal static string Requis(string valeur, string nom)
        {
            if (string.IsNullOrWhiteSpace(valeur))
                throw new ArgumentException($"{nom} est obligatoire.");
            return valeur.Trim();
        }
    }
}
