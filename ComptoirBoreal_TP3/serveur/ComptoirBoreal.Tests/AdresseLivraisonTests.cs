using System;
using ComptoirBoreal.Core.Modeles;
using ComptoirBoreal.Core.ValueObjects;
using Xunit;

namespace ComptoirBoreal.Tests
{
    /// <summary>Bogue 3 : code postal canadien validé et normalisé, province obligatoire.</summary>
    public class AdresseLivraisonTests
    {
        private static DonneesAdresse Adresse(string codePostal, string province = "QC") =>
            new("Domicile", "1595, boul. Alphonse-Desjardins", "Lévis", province, codePostal, "Canada");

        [Theory]
        [InlineData("G6V 0A6", "G6V 0A6")]
        [InlineData("g6v0a6", "G6V 0A6")]
        [InlineData("  h2x 1y4 ", "H2X 1Y4")]
        public void CodePostalValide_EstNormalise(string saisie, string attendu) =>
            Assert.Equal(attendu, new AdresseLivraison(Adresse(saisie)).CodePostal);

        [Theory]
        [InlineData("12345")]
        [InlineData("G6V 0A")]
        [InlineData("G6V  0A6")]
        [InlineData("6GV 0A6")]
        [InlineData("G6V-0A6")]
        public void CodePostalInvalide_EstRefuse(string saisie)
        {
            Assert.False(AdresseLivraison.EstCodePostalValide(saisie));
            var erreur = Assert.Throws<ArgumentException>(() => new AdresseLivraison(Adresse(saisie)));
            Assert.Contains("Code postal invalide", erreur.Message);
        }

        [Theory]
        [InlineData("")]
        [InlineData("  ")]
        [InlineData(null)]
        public void ProvinceManquante_EstRefusee(string province) =>
            Assert.Throws<ArgumentException>(() => new AdresseLivraison(Adresse("G6V 0A6", province)));
    }
}
