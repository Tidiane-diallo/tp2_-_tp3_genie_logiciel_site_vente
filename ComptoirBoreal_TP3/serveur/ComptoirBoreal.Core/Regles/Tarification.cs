using System;
using System.Collections.Generic;
using System.Linq;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.SharedKernel;

namespace ComptoirBoreal.Core.Regles
{
    /// <summary>Règles de calcul des montants : TPS, TVQ, frais et total. Seul endroit où ces calculs sont faits.</summary>
    public static class Tarification
    {
        public const decimal TauxTps = 0.05m;
        public const decimal TauxTvq = 0.09975m;

        public static decimal Arrondir(decimal montant) =>
            Math.Round(montant, 2, MidpointRounding.AwayFromZero);

        /// <summary>Les taxes s'appliquent aux produits; les frais de livraison s'ajoutent ensuite (même règle qu'au TP2).</summary>
        public static Montants Calculer(decimal sousTotal, decimal fraisLivraison = 0m)
        {
            if (sousTotal < 0 || fraisLivraison < 0)
                throw new ArgumentOutOfRangeException(nameof(sousTotal));
            sousTotal = Arrondir(sousTotal);
            var tps = Arrondir(sousTotal * TauxTps);
            var tvq = Arrondir(sousTotal * TauxTvq);
            var totalAvantLivraison = sousTotal + tps + tvq;
            return new Montants(sousTotal, tps, tvq, fraisLivraison, totalAvantLivraison + fraisLivraison);
        }

        /// <summary>Montant remboursé pour des lignes non livrées : prix plus taxes.</summary>
        public static decimal MontantAvecTaxes(decimal sousTotal)
        {
            var m = Calculer(sousTotal);
            return m.TotalAvantLivraison;
        }
    }

    public sealed class Montants : ValueObject
    {
        public Montants(decimal sousTotal, decimal tps, decimal tvq, decimal fraisLivraison, decimal total)
        {
            SousTotal = sousTotal;
            Tps = tps;
            Tvq = tvq;
            FraisLivraison = fraisLivraison;
            Total = total;
        }

        public decimal SousTotal { get; }
        public decimal Tps { get; }
        public decimal Tvq { get; }
        public decimal TotalTaxes => Tps + Tvq;
        public decimal TotalAvantLivraison => SousTotal + Tps + Tvq;
        public decimal FraisLivraison { get; }
        public decimal Total { get; }
    }

    /// <summary>Modes de livraison offerts (4.1 du TP1 : standard 8 $, express 15 $).</summary>
    public sealed class InfoModeLivraison
    {
        private InfoModeLivraison(ModeLivraison code, string libelle, decimal frais, int joursMin, int joursMax)
        {
            Code = code;
            Libelle = libelle;
            Frais = frais;
            JoursMin = joursMin;
            JoursMax = joursMax;
        }

        public ModeLivraison Code { get; }
        public string Libelle { get; }
        public decimal Frais { get; }
        public int JoursMin { get; }
        public int JoursMax { get; }
        public string Delai => $"{JoursMin} à {JoursMax} jours ouvrables";

        public static readonly IReadOnlyList<InfoModeLivraison> Tous = new[]
        {
            new InfoModeLivraison(ModeLivraison.Standard, "Livraison standard", 8m, 3, 5),
            new InfoModeLivraison(ModeLivraison.Express, "Livraison express", 15m, 1, 2),
        };

        public static InfoModeLivraison De(ModeLivraison mode) => Tous.Single(m => m.Code == mode);

        /// <summary>Date prévue : on ajoute le délai maximal en jours ouvrables.</summary>
        public DateTime DateLivraisonPrevue(DateTime depart)
        {
            var date = depart.Date;
            var restants = JoursMax;
            while (restants > 0)
            {
                date = date.AddDays(1);
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                    restants--;
            }
            return date;
        }
    }
}
