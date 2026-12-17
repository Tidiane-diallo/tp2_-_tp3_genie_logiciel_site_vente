using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using ComptoirBoreal.Core.Exceptions;
using ComptoirBoreal.Core.Modeles;
using ComptoirBoreal.SharedKernel;
using ComptoirBoreal.SharedKernel.Interfaces;

namespace ComptoirBoreal.Core.Entities
{
    /// <summary>Agrégat Client : profil + carnet d'adresses (au moins une adresse, dont une seule principale).</summary>
    public sealed class Client : BaseEntity, IAggregateRoot
    {
        private readonly List<Adresse> _adresses = new List<Adresse>();

        public string Nom { get; private set; } = string.Empty;
        public string Courriel { get; private set; } = string.Empty;
        public string Telephone { get; private set; } = string.Empty;

        [System.Text.Json.Serialization.JsonIgnore]
        public string MotDePasseHache { get; private set; } = string.Empty;

        public Guid Version { get; private set; } = Guid.NewGuid();
        public IReadOnlyCollection<Adresse> Adresses => _adresses.AsReadOnly();
        public Adresse AdressePrincipale => _adresses.SingleOrDefault(a => a.EstPrincipale);

        private Client() { } // EF Core

        public Client(string nom, string courriel, string telephone, DonneesAdresse adressePrincipale)
        {
            ModifierProfil(nom, telephone);
            Courriel = NormaliserCourriel(courriel);
            AjouterAdresse(adressePrincipale ?? throw new ArgumentException("L'adresse principale est obligatoire."));
        }

        public void ModifierProfil(string nom, string telephone)
        {
            if (string.IsNullOrWhiteSpace(nom))
                throw new ArgumentException("Le nom est obligatoire.");
            if (string.IsNullOrWhiteSpace(telephone) || telephone.Count(char.IsDigit) < 10)
                throw new ArgumentException("Un numéro de téléphone à 10 chiffres est obligatoire.");
            Nom = nom.Trim();
            Telephone = telephone.Trim();
            Touch();
        }

        public Adresse AjouterAdresse(DonneesAdresse donnees)
        {
            var adresse = new Adresse(donnees);
            if (_adresses.Count == 0)
                adresse.EstPrincipale = true;
            _adresses.Add(adresse);
            Touch();
            return adresse;
        }

        public Adresse ModifierAdresse(int adresseId, DonneesAdresse donnees)
        {
            var adresse = AdresseRequise(adresseId);
            adresse.Modifier(donnees);
            Touch();
            return adresse;
        }

        /// <summary>L'adresse principale fait partie du profil : on ne peut pas supprimer la dernière adresse.</summary>
        public void SupprimerAdresse(int adresseId)
        {
            var adresse = AdresseRequise(adresseId);
            if (_adresses.Count == 1)
                throw new ConflitOperationException(
                    "Le profil doit conserver au moins une adresse principale.",
                    "AdressePrincipaleRequise"
                );
            _adresses.Remove(adresse);
            if (adresse.EstPrincipale)
                _adresses.OrderBy(a => a.Id).First().EstPrincipale = true;
            Touch();
        }

        public void DefinirAdressePrincipale(int adresseId)
        {
            var adresse = AdresseRequise(adresseId);
            foreach (var a in _adresses)
                a.EstPrincipale = false;
            adresse.EstPrincipale = true;
            Touch();
        }

        public Adresse AdresseRequise(int adresseId) =>
            _adresses.SingleOrDefault(a => a.Id == adresseId)
            ?? throw new IntrouvableException("AdresseIntrouvable", "Cette adresse est introuvable.");

        public static string NormaliserCourriel(string courriel)
        {
            if (string.IsNullOrWhiteSpace(courriel) || courriel.Trim().Length > 254)
                throw new ArgumentException("Adresse courriel invalide.");
            var normalise = courriel.Trim().ToLowerInvariant();
            try
            {
                if (new MailAddress(normalise).Address != normalise)
                    throw new ArgumentException("Adresse courriel invalide.");
            }
            catch (FormatException)
            {
                throw new ArgumentException("Adresse courriel invalide.");
            }
            return normalise;
        }

        internal void DefinirMotDePasseHache(string hache)
        {
            if (string.IsNullOrWhiteSpace(hache))
                throw new ArgumentException("Mot de passe haché requis.");
            MotDePasseHache = hache;
            Touch();
        }

        public void VerifierPretPourPersistance()
        {
            if (string.IsNullOrWhiteSpace(MotDePasseHache))
                throw new InvalidOperationException("Créez le compte par ClientService avant de l'enregistrer.");
            if (_adresses.Count(a => a.EstPrincipale) != 1)
                throw new InvalidOperationException("Une seule adresse principale est permise.");
        }

        private void Touch() => Version = Guid.NewGuid();
    }
}
