using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ComptoirBoreal.Core.Entities;
using ComptoirBoreal.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ComptoirBoreal.Infrastructure.Donnees
{
    public class ClientRepository : EfRepository<Client>, IClientRepository
    {
        public ClientRepository(ComptoirBorealContext contexte) : base(contexte) { }

        protected override IQueryable<Client> Agregats => _contexte.Clients.Include(c => c.Adresses);

        public Task<Client> GetParCourrielAsync(string courriel) =>
            Agregats.SingleOrDefaultAsync(c => c.Courriel == courriel);
    }

    public class CategorieRepository : EfRepository<Categorie>, ICategorieRepository
    {
        public CategorieRepository(ComptoirBorealContext contexte) : base(contexte) { }
    }

    public class ProduitRepository : EfRepository<Produit>, IProduitRepository
    {
        public ProduitRepository(ComptoirBorealContext contexte) : base(contexte) { }

        public async Task<IReadOnlyList<Produit>> ListParIdsAsync(IEnumerable<int> ids)
        {
            var liste = ids.Distinct().ToList();
            return await _contexte.Produits.Where(p => liste.Contains(p.Id)).ToListAsync();
        }
    }

    public class PanierRepository : EfRepository<Panier>, IPanierRepository
    {
        public PanierRepository(ComptoirBorealContext contexte) : base(contexte) { }

        protected override IQueryable<Panier> Agregats => _contexte.Paniers.Include(p => p.Lignes);

        public Task<Panier> GetParClientAsync(int clientId) =>
            Agregats.SingleOrDefaultAsync(p => p.ClientId == clientId);
    }

    public class CommandeRepository : EfRepository<Commande>, ICommandeRepository
    {
        public CommandeRepository(ComptoirBorealContext contexte) : base(contexte) { }

        protected override IQueryable<Commande> Agregats => _contexte.Commandes.Include(c => c.Lignes);

        public Task<Commande> GetParNumeroAsync(string numero) =>
            Agregats.SingleOrDefaultAsync(c => c.Numero == numero);
    }
}
