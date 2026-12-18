using System;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.Core.Regles;
using Xunit;

namespace ComptoirBoreal.Tests
{
    /// <summary>Bogue 4 : le numéro et les dates calendaires suivent l'heure de l'Est, pas l'UTC.</summary>
    public class FuseauBoutiqueTests
    {
        // 17 décembre 2026, 22 h 15 heure de l'Est (UTC−5) = 18 décembre 2026, 3 h 15 UTC.
        private static readonly DateTime SoireeDu17 = new(2026, 12, 18, 3, 15, 0, DateTimeKind.Utc);

        [Fact]
        public void VersLocal_SoireeEnHiver_ResteLe17()
        {
            var local = FuseauBoutique.VersLocal(SoireeDu17);
            Assert.Equal(new DateTime(2026, 12, 17, 22, 15, 0), local);
        }

        [Fact]
        public void PartieDateNumero_UtiliseLeJourLocal() =>
            Assert.Equal("261217", FuseauBoutique.PartieDateNumero(SoireeDu17));

        [Fact]
        public void VersLocal_EteUtiliseLHeureAvancee()
        {
            // 1er juillet 2026, 3 h 30 UTC = 30 juin, 23 h 30 (UTC−4).
            var local = FuseauBoutique.VersLocal(new DateTime(2026, 7, 1, 3, 30, 0, DateTimeKind.Utc));
            Assert.Equal(new DateTime(2026, 6, 30, 23, 30, 0), local);
        }

        [Fact]
        public void DateLivraisonPrevue_PartDuJourLocal()
        {
            // Jeudi 17 déc. (local) + 2 jours ouvrables (express) = lundi 21 déc.; à partir du 18 UTC ce serait le 22.
            var express = InfoModeLivraison.De(ModeLivraison.Express);
            Assert.Equal(new DateTime(2026, 12, 21), express.DateLivraisonPrevue(FuseauBoutique.VersLocal(SoireeDu17)));
        }
    }
}
