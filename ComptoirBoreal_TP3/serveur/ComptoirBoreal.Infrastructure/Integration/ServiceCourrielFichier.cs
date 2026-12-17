using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ComptoirBoreal.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ComptoirBoreal.Infrastructure.Integration
{
    /// <summary>
    /// Courriels simulés : chaque envoi crée un fichier .eml dans le dossier configuré.
    /// Le fichier s'ouvre dans Outlook ou un éditeur de texte et montre le destinataire, le sujet et le contenu.
    /// </summary>
    public class ServiceCourrielFichier : IServiceCourriel
    {
        public const string Expediteur = "commandes@comptoir-boreal.ca";

        private readonly OptionsIntegration _options;
        private readonly ILogger<ServiceCourrielFichier> _journal;

        public ServiceCourrielFichier(IOptions<OptionsIntegration> options, ILogger<ServiceCourrielFichier> journal)
        {
            _options = options.Value;
            _journal = journal;
        }

        public async Task EnvoyerAsync(string destinataire, string sujet, string corps)
        {
            if (string.IsNullOrWhiteSpace(destinataire))
                throw new ArgumentException("Destinataire requis.");
            var dossier = OptionsIntegration.Preparer(_options.DossierCourriels);
            var nomSur = new string(destinataire.Select(c => char.IsLetterOrDigit(c) || c == '.' || c == '@' ? c : '_').ToArray());
            var fichier = Path.Combine(dossier, $"{DateTime.Now:yyyyMMdd-HHmmss-fff}_{nomSur}.eml");

            var eml = new StringBuilder()
                .Append("From: Comptoir Boréal <").Append(Expediteur).Append(">\r\n")
                .Append("To: ").Append(destinataire).Append("\r\n")
                .Append("Subject: =?utf-8?B?").Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(sujet ?? ""))).Append("?=\r\n")
                .Append("Date: ").Append(DateTimeOffset.Now.ToString("r")).Append("\r\n")
                .Append("MIME-Version: 1.0\r\n")
                .Append("Content-Type: text/plain; charset=utf-8\r\n")
                .Append("Content-Transfer-Encoding: 8bit\r\n")
                .Append("\r\n")
                .Append(corps ?? "");
            await File.WriteAllTextAsync(fichier, eml.ToString(), new UTF8Encoding(false));
            _journal.LogInformation("Courriel simulé envoyé à {Destinataire} : {Fichier}", destinataire, fichier);
        }
    }
}
