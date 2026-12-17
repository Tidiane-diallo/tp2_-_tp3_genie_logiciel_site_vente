using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using ComptoirBoreal.Core.Entities;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.Core.Exceptions;
using ComptoirBoreal.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ComptoirBoreal.Infrastructure.Integration
{
    /// <summary>
    /// Transmission au processus de préparation (entrepôt) : dépôt d'un fichier XML dans un dossier configurable.
    /// Comme dans l'EAISolution, l'écriture est atomique (fichier temporaire puis renommage)
    /// et idempotente : republier la même commande produit le même fichier.
    /// </summary>
    public class ServicePublicationXml : IServicePublicationXml
    {
        public static readonly XNamespace Ns = "http://ComptoirBoreal.Preparation";

        private readonly OptionsIntegration _options;
        private readonly ILogger<ServicePublicationXml> _journal;

        public ServicePublicationXml(IOptions<OptionsIntegration> options, ILogger<ServicePublicationXml> journal)
        {
            _options = options.Value;
            _journal = journal;
        }

        public Task PublierPreparationAsync(Commande commande)
        {
            if (commande == null)
                throw new ArgumentNullException(nameof(commande));
            var a = commande.AdresseLivraison;
            var xml = new XElement(Ns + "CommandePreparation",
                new XElement(Ns + "NumeroCommande", commande.Numero),
                new XElement(Ns + "DateCommande", commande.DateCommande.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)),
                new XElement(Ns + "ModeLivraison", commande.ModeLivraison),
                new XElement(Ns + "AdresseLivraison",
                    new XElement(Ns + "Rue", Texte(a.Rue)),
                    new XElement(Ns + "Ville", Texte(a.Ville)),
                    new XElement(Ns + "Province", Texte(a.Province)),
                    new XElement(Ns + "CodePostal", Texte(a.CodePostal)),
                    new XElement(Ns + "Pays", Texte(a.Pays))),
                new XElement(Ns + "Produits",
                    commande.Lignes.OrderBy(l => l.ProduitId).Select(l =>
                        new XElement(Ns + "Produit",
                            new XElement(Ns + "ProduitId", l.ProduitId),
                            new XElement(Ns + "Nom", Texte(l.NomProduit)),
                            new XElement(Ns + "Quantite", l.Quantite)))));
            var nom = $"Preparation_{commande.Numero}_{commande.CleSoumission:N}.xml";
            return EcrireAsync(nom, xml, commande.Numero);
        }

        public Task PublierChoixIndisponiblesAsync(Commande commande, ChoixIndisponibles choix)
        {
            if (commande == null)
                throw new ArgumentNullException(nameof(commande));
            var xml = new XElement(Ns + "ChoixIndisponibles",
                new XElement(Ns + "NumeroCommande", commande.Numero),
                new XElement(Ns + "Choix", choix),
                new XElement(Ns + "ProduitsIndisponibles",
                    commande.LignesIndisponibles.Select(l => new XElement(Ns + "ProduitId", l.ProduitId))));
            var nom = $"Choix_{commande.Numero}_{choix}.xml";
            return EcrireAsync(nom, xml, commande.Numero);
        }

        private async Task EcrireAsync(string nomFichier, XElement contenu, string numero)
        {
            var dossier = OptionsIntegration.Preparer(_options.DossierPreparation);
            var octets = Serialiser(contenu);
            var cible = Path.Combine(dossier, nomFichier);
            if (File.Exists(cible))
            {
                await VerifierExistant(cible, octets);
                return;
            }
            var temporaire = Path.Combine(dossier, "." + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                await using (var flux = new FileStream(temporaire, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, true))
                {
                    await flux.WriteAsync(octets);
                    await flux.FlushAsync();
                    flux.Flush(true);
                }
                try
                {
                    File.Move(temporaire, cible);
                }
                catch (IOException) when (File.Exists(cible))
                {
                    await VerifierExistant(cible, octets);
                }
                _journal.LogInformation("Commande {Numero} transmise : {Fichier}", numero, cible);
            }
            finally
            {
                try
                {
                    if (File.Exists(temporaire))
                        File.Delete(temporaire);
                }
                catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
                {
                    _journal.LogWarning(e, "Nettoyage du fichier temporaire impossible pour {Numero}.", numero);
                }
            }
        }

        private static byte[] Serialiser(XElement contenu)
        {
            var parametres = new XmlWriterSettings { Indent = true, NewLineChars = "\n", Encoding = new UTF8Encoding(false) };
            using var memoire = new MemoryStream();
            using (var ecrivain = XmlWriter.Create(memoire, parametres))
                new XDocument(new XDeclaration("1.0", "utf-8", null), contenu).Save(ecrivain);
            return memoire.ToArray();
        }

        private static async Task VerifierExistant(string cible, byte[] octets)
        {
            if (!(await File.ReadAllBytesAsync(cible)).SequenceEqual(octets))
                throw new ConflitOperationException("Une publication différente existe déjà pour cette commande. Réconciliation requise.");
        }

        private static string Texte(string valeur)
        {
            try
            {
                return XmlConvert.VerifyXmlChars(valeur ?? string.Empty);
            }
            catch (XmlException)
            {
                throw new ArgumentException("Le texte contient des caractères incompatibles avec le contrat XML.");
            }
        }
    }
}
