using ComptoirBoreal.Core.Modeles;
using ComptoirBoreal.Core.ValueObjects;
using ComptoirBoreal.SharedKernel;

namespace ComptoirBoreal.Core.Entities
{
    /// <summary>Adresse du carnet d'un client. Modifiée seulement par l'agrégat Client.</summary>
    public sealed class Adresse : BaseEntity
    {
        public string Libelle { get; private set; } = string.Empty;
        public string Rue { get; private set; } = string.Empty;
        public string Ville { get; private set; } = string.Empty;
        public string Province { get; private set; } = string.Empty;
        public string CodePostal { get; private set; } = string.Empty;
        public string Pays { get; private set; } = string.Empty;
        public bool EstPrincipale { get; internal set; }
        public int ClientId { get; private set; }

        private Adresse() { } // EF Core

        internal Adresse(DonneesAdresse donnees) => Modifier(donnees);

        internal void Modifier(DonneesAdresse donnees)
        {
            // La validation est partagée avec l'adresse de livraison.
            var v = new AdresseLivraison(donnees);
            Libelle = v.Libelle;
            Rue = v.Rue;
            Ville = v.Ville;
            Province = v.Province;
            CodePostal = v.CodePostal;
            Pays = v.Pays;
        }

        public AdresseLivraison VersAdresseLivraison() =>
            new(new DonneesAdresse(Libelle, Rue, Ville, Province, CodePostal, Pays));
    }
}
