using System.Collections.Generic;
using System.Threading.Tasks;
using ComptoirBoreal.Core.Entities;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.Core.Modeles;
using ComptoirBoreal.Core.Regles;

namespace ComptoirBoreal.Core.Interfaces
{
    // Services applicatifs : un service par groupe de cas d'utilisation (section 5 de l'énoncé).

    /// <summary>5.1 Compte et profil.</summary>
    public interface IClientService
    {
        Task<Client> InscrireAsync(InscriptionClient inscription);
        Task<Client> AuthentifierAsync(string courriel, string motDePasse);
        Task<Client> GetClientAsync(int clientId);
        Task<Client> ModifierProfilAsync(int clientId, string nom, string telephone);
        Task<Adresse> AjouterAdresseAsync(int clientId, DonneesAdresse donnees);
        Task<Adresse> ModifierAdresseAsync(int clientId, int adresseId, DonneesAdresse donnees);
        Task SupprimerAdresseAsync(int clientId, int adresseId);
        Task<Adresse> DefinirAdressePrincipaleAsync(int clientId, int adresseId);
    }

    /// <summary>5.1 Catalogue.</summary>
    public interface ICatalogueService
    {
        Task<IReadOnlyList<Categorie>> GetCategoriesAsync();
        Task<IReadOnlyList<Produit>> RechercherAsync(string motCle, int? categorieId);
        Task<Produit> GetProduitAsync(int produitId);
    }

    /// <summary>5.2 Panier.</summary>
    public interface IPanierService
    {
        Task<Panier> GetPanierAsync(int clientId);
        Task<Panier> AjouterProduitAsync(int clientId, int produitId, int quantite);
        Task<Panier> ModifierQuantiteAsync(int clientId, int produitId, int quantite);
        Task<Panier> RetirerProduitAsync(int clientId, int produitId);
        Task<Panier> ViderAsync(int clientId);
    }

    /// <summary>5.3 Commande et paiement, 5.4 suivi.</summary>
    public interface ICommandeService
    {
        IReadOnlyList<InfoModeLivraison> GetModesLivraison();
        Task<VerificationStock> VerifierStockAsync(int clientId);
        Task<Recapitulatif> GetRecapitulatifAsync(int clientId, ModeLivraison mode, int adresseId);
        Task<Commande> PasserCommandeAsync(int clientId, DemandeCommande demande);
        Task<IReadOnlyList<Commande>> GetCommandesEnCoursAsync(int clientId);
        Task<IReadOnlyList<Commande>> GetHistoriqueAsync(int clientId);
        Task<Commande> GetCommandeAsync(int clientId, string numero);
        Task<Commande> ChoisirTraitementIndisponiblesAsync(int clientId, string numero, ChoixIndisponibles choix);
    }

    /// <summary>5.4 Retours du processus de préparation et de livraison.</summary>
    public interface ISuiviCommandeService
    {
        Task<Commande> AppliquerRetourAsync(RetourProcessus retour);
    }
}
