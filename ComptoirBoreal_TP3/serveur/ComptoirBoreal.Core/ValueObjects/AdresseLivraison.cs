using System;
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
            Province = string.IsNullOrWhiteSpace(d.Province) ? "" : d.Province.Trim();
            CodePostal = Requis(d.CodePostal, "Le code postal").ToUpperInvariant();
            Pays = string.IsNullOrWhiteSpace(d.Pays) ? "Canada" : d.Pays.Trim();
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
