using ComptoirBoreal.WebAPI;
using Xunit;

namespace ComptoirBoreal.Tests
{
    /// <summary>Correction 6 : les erreurs de liaison de modèle sont traduites en français.</summary>
    public class ReponsesErreurTests
    {
        [Theory]
        [InlineData("mode")]
        [InlineData("$.modeLivraison")]
        public void ModeInvalide_MessageFrancais(string cle) =>
            Assert.Equal("Mode de livraison invalide.", ReponsesErreur.MessageFrancais(cle, "The value 'Gratuit' is not valid."));

        [Fact]
        public void MessageAnglaisGenerique_EstRemplace() =>
            Assert.Equal("La valeur du champ « adresseId » est invalide.",
                ReponsesErreur.MessageFrancais("adresseId", "The value 'abc' is not valid."));

        [Fact]
        public void MessageFrancaisDesAnnotations_EstConserve() =>
            Assert.Equal("La rue est obligatoire.", ReponsesErreur.MessageFrancais("Rue", "La rue est obligatoire."));
    }
}
