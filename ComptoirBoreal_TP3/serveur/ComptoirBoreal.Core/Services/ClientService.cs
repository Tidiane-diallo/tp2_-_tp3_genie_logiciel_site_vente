using System;
using System.Threading.Tasks;
using ComptoirBoreal.Core.Entities;
using ComptoirBoreal.Core.Exceptions;
using ComptoirBoreal.Core.Interfaces;
using ComptoirBoreal.Core.Modeles;

namespace ComptoirBoreal.Core.Services
{
    public class ClientService : IClientService
    {
        public const int LongueurMinimaleMotDePasse = 8;
        public const int LongueurMaximaleMotDePasse = 128;

        private readonly IClientRepository _clients;
        private readonly IServiceMotDePasse _motsDePasse;

        public ClientService(IClientRepository clients, IServiceMotDePasse motsDePasse)
        {
            _clients = clients ?? throw new ArgumentNullException(nameof(clients));
            _motsDePasse = motsDePasse ?? throw new ArgumentNullException(nameof(motsDePasse));
        }

        public async Task<Client> InscrireAsync(InscriptionClient inscription)
        {
            if (inscription == null)
                throw new ArgumentNullException(nameof(inscription));
            var mdp = inscription.MotDePasse;
            if (mdp == null || mdp.Length < LongueurMinimaleMotDePasse || mdp.Length > LongueurMaximaleMotDePasse)
                throw new ArgumentException(
                    $"Le mot de passe doit contenir entre {LongueurMinimaleMotDePasse} et {LongueurMaximaleMotDePasse} caractères."
                );
            var client = new Client(
                inscription.Nom,
                inscription.Courriel,
                inscription.Telephone,
                inscription.AdressePrincipale
            );
            // Courriel unique : vérifié ici et garanti par l'index unique de la base.
            if (await _clients.GetParCourrielAsync(client.Courriel) != null)
                throw new CourrielDejaUtiliseException();
            client.DefinirMotDePasseHache(_motsDePasse.Hacher(client, mdp));
            return await _clients.AddAsync(client);
        }

        public async Task<Client> AuthentifierAsync(string courriel, string motDePasse)
        {
            if (string.IsNullOrWhiteSpace(courriel) || string.IsNullOrEmpty(motDePasse)
                || motDePasse.Length > LongueurMaximaleMotDePasse)
                return null;
            string normalise;
            try
            {
                normalise = Client.NormaliserCourriel(courriel);
            }
            catch (ArgumentException)
            {
                return null;
            }
            var client = await _clients.GetParCourrielAsync(normalise);
            return client != null && _motsDePasse.Verifier(client, motDePasse) ? client : null;
        }

        public async Task<Client> GetClientAsync(int clientId) =>
            await _clients.GetByIdAsync(clientId)
            ?? throw new IntrouvableException("ClientIntrouvable", "Ce compte est introuvable.");

        public async Task<Client> ModifierProfilAsync(int clientId, string nom, string telephone)
        {
            var client = await GetClientAsync(clientId);
            client.ModifierProfil(nom, telephone);
            await _clients.UpdateAsync(client);
            return client;
        }

        public async Task<Adresse> AjouterAdresseAsync(int clientId, DonneesAdresse donnees)
        {
            var client = await GetClientAsync(clientId);
            var adresse = client.AjouterAdresse(donnees);
            await _clients.UpdateAsync(client);
            return adresse;
        }

        public async Task<Adresse> ModifierAdresseAsync(int clientId, int adresseId, DonneesAdresse donnees)
        {
            var client = await GetClientAsync(clientId);
            var adresse = client.ModifierAdresse(adresseId, donnees);
            await _clients.UpdateAsync(client);
            return adresse;
        }

        public async Task SupprimerAdresseAsync(int clientId, int adresseId)
        {
            var client = await GetClientAsync(clientId);
            client.SupprimerAdresse(adresseId);
            await _clients.UpdateAsync(client);
        }

        public async Task<Adresse> DefinirAdressePrincipaleAsync(int clientId, int adresseId)
        {
            var client = await GetClientAsync(clientId);
            client.DefinirAdressePrincipale(adresseId);
            await _clients.UpdateAsync(client);
            return client.AdresseRequise(adresseId);
        }
    }
}
