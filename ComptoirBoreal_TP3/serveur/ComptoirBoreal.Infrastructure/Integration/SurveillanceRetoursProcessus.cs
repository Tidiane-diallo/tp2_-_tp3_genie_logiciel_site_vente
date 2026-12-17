using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using ComptoirBoreal.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ComptoirBoreal.Infrastructure.Integration
{
    /// <summary>
    /// Lit les messages XML déposés dans le dossier des retours, les applique à la bonne commande
    /// par le cas d'utilisation de Core, puis les déplace dans « traites » ou « erreurs ».
    /// Pour rejouer un message, il suffit de le recopier dans le dossier des retours.
    /// </summary>
    public class SurveillanceRetoursProcessus : BackgroundService
    {
        private readonly IServiceScopeFactory _portees;
        private readonly OptionsIntegration _options;
        private readonly ILogger<SurveillanceRetoursProcessus> _journal;

        public SurveillanceRetoursProcessus(
            IServiceScopeFactory portees,
            IOptions<OptionsIntegration> options,
            ILogger<SurveillanceRetoursProcessus> journal)
        {
            _portees = portees;
            _options = options.Value;
            _journal = journal;
        }

        protected override async Task ExecuteAsync(CancellationToken arret)
        {
            var dossier = OptionsIntegration.Preparer(_options.DossierRetours);
            var traites = OptionsIntegration.Preparer(Path.Combine(dossier, "traites"));
            var erreurs = OptionsIntegration.Preparer(Path.Combine(dossier, "erreurs"));
            _journal.LogInformation("Surveillance des retours du processus : {Dossier}", dossier);

            while (!arret.IsCancellationRequested)
            {
                foreach (var fichier in Directory.GetFiles(dossier, "*.xml").OrderBy(f => f, StringComparer.Ordinal))
                {
                    try
                    {
                        var retour = MessagesRetour.Lire(XDocument.Load(fichier));
                        using var portee = _portees.CreateScope();
                        var suivi = portee.ServiceProvider.GetRequiredService<ISuiviCommandeService>();
                        var commande = await suivi.AppliquerRetourAsync(retour);
                        Deplacer(fichier, traites);
                        _journal.LogInformation("Retour {Type} appliqué à {Numero} : état {Etat}.",
                            retour.Type, commande.Numero, commande.Etat);
                    }
                    catch (Exception e) when (e is not OperationCanceledException)
                    {
                        _journal.LogWarning(e, "Retour refusé : {Fichier}", fichier);
                        var destination = Deplacer(fichier, erreurs);
                        await File.WriteAllTextAsync(destination + ".erreur.txt", e.Message, arret);
                    }
                }
                await Task.Delay(TimeSpan.FromSeconds(Math.Max(1, _options.IntervalleSurveillanceSecondes)), arret);
            }
        }

        private static string Deplacer(string fichier, string dossier)
        {
            var destination = Path.Combine(dossier, Path.GetFileName(fichier));
            if (File.Exists(destination))
                destination = Path.Combine(dossier,
                    Path.GetFileNameWithoutExtension(fichier) + "_" + DateTime.Now.ToString("HHmmssfff") + ".xml");
            File.Move(fichier, destination);
            return destination;
        }
    }
}
