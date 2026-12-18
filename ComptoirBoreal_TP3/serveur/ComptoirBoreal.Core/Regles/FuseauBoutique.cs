using System;
using System.Globalization;

namespace ComptoirBoreal.Core.Regles
{
    /// <summary>
    /// Fuseau horaire de la boutique (heure de l'Est). Les instants sont stockés en UTC ;
    /// ce qui dépend du jour calendaire (numéro de commande, date de livraison) utilise l'heure locale.
    /// </summary>
    public static class FuseauBoutique
    {
        public static readonly TimeZoneInfo Fuseau = Trouver();

        private static TimeZoneInfo Trouver()
        {
            // Identifiant IANA (Linux, macOS, Windows avec ICU), puis identifiant Windows en repli.
            foreach (var id in new[] { "America/Toronto", "Eastern Standard Time" })
            {
                try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
                catch (TimeZoneNotFoundException) { }
                catch (InvalidTimeZoneException) { }
            }
            return TimeZoneInfo.Utc;
        }

        /// <summary>Convertit un instant UTC en heure locale de la boutique.</summary>
        public static DateTime VersLocal(DateTime utc)
        {
            if (utc.Kind == DateTimeKind.Local)
                utc = utc.ToUniversalTime();
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Fuseau);
        }

        /// <summary>Partie date du numéro de commande (yyMMdd), dans le fuseau de la boutique.</summary>
        public static string PartieDateNumero(DateTime utc) =>
            VersLocal(utc).ToString("yyMMdd", CultureInfo.InvariantCulture);
    }
}
