using System;
using System.IO;

namespace ComptoirBoreal.Infrastructure.Integration
{
    /// <summary>Dossiers configurables du serveur (section « Integration » de appsettings.json).</summary>
    public class OptionsIntegration
    {
        public const string Section = "Integration";

        /// <summary>Fichiers XML de préparation envoyés à l'entrepôt (et choix des clients).</summary>
        public string DossierPreparation { get; set; } = "./integration/preparation";

        /// <summary>Messages XML renvoyés par le processus de préparation et de livraison (rejouables).</summary>
        public string DossierRetours { get; set; } = "./integration/retours";

        /// <summary>Courriels simulés (.eml) : permet de vérifier l'envoi et le destinataire.</summary>
        public string DossierCourriels { get; set; } = "./integration/courriels";

        /// <summary>Fréquence de lecture du dossier des retours.</summary>
        public int IntervalleSurveillanceSecondes { get; set; } = 2;

        public static string Preparer(string dossier)
        {
            if (string.IsNullOrWhiteSpace(dossier))
                throw new InvalidOperationException("Dossier d'intégration non configuré.");
            var complet = Path.GetFullPath(dossier);
            Directory.CreateDirectory(complet);
            return complet;
        }
    }
}
