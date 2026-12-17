using System.Collections.Generic;
using System.Threading.Tasks;
using ComptoirBoreal.Core.Entities;
using ComptoirBoreal.SharedKernel.Interfaces;

namespace ComptoirBoreal.Core.Interfaces
{
    // Contrats de dépôt : définis dans Core, implémentés dans Infrastructure (EF Core).

    public interface IClientRepository : IAsyncRepository<Client>
    {
        Task<Client> GetParCourrielAsync(string courriel);
    }

    public interface ICategorieRepository : IAsyncRepository<Categorie> { }

    public interface IProduitRepository : IAsyncRepository<Produit>
    {
        Task<IReadOnlyList<Produit>> ListParIdsAsync(IEnumerable<int> ids);
    }

    public interface IPanierRepository : IAsyncRepository<Panier>
    {
        Task<Panier> GetParClientAsync(int clientId);
    }

    public interface ICommandeRepository : IAsyncRepository<Commande>
    {
        Task<Commande> GetParNumeroAsync(string numero);
    }
}
