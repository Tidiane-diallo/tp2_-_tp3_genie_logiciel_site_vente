using System;
using System.Threading.Tasks;
using ComptoirBoreal.Core.Entities;
using ComptoirBoreal.Core.Exceptions;
using ComptoirBoreal.Core.Interfaces;

namespace ComptoirBoreal.Core.Services
{
    public class PanierService : IPanierService
    {
        private readonly IPanierRepository _paniers;
        private readonly IProduitRepository _produits;

        public PanierService(IPanierRepository paniers, IProduitRepository produits)
        {
            _paniers = paniers ?? throw new ArgumentNullException(nameof(paniers));
            _produits = produits ?? throw new ArgumentNullException(nameof(produits));
        }

        /// <summary>Retourne le panier actif du client; le crée au premier accès (un seul panier par compte).</summary>
        public async Task<Panier> GetPanierAsync(int clientId)
        {
            if (clientId <= 0)
                throw new ArgumentOutOfRangeException(nameof(clientId));
            return await _paniers.GetParClientAsync(clientId)
                ?? await _paniers.AddAsync(new Panier(clientId));
        }

        public async Task<Panier> AjouterProduitAsync(int clientId, int produitId, int quantite)
        {
            var produit = await _produits.GetByIdAsync(produitId)
                ?? throw new IntrouvableException("ProduitIntrouvable", "Ce produit n'existe pas.");
            var panier = await GetPanierAsync(clientId);
            panier.AjouterProduit(produit, quantite);
            await _paniers.UpdateAsync(panier);
            return panier;
        }

        public async Task<Panier> ModifierQuantiteAsync(int clientId, int produitId, int quantite)
        {
            var panier = await GetPanierAsync(clientId);
            panier.ModifierQuantite(produitId, quantite);
            await _paniers.UpdateAsync(panier);
            return panier;
        }

        public async Task<Panier> RetirerProduitAsync(int clientId, int produitId)
        {
            var panier = await GetPanierAsync(clientId);
            panier.RetirerProduit(produitId);
            await _paniers.UpdateAsync(panier);
            return panier;
        }

        public async Task<Panier> ViderAsync(int clientId)
        {
            var panier = await GetPanierAsync(clientId);
            panier.Vider();
            await _paniers.UpdateAsync(panier);
            return panier;
        }
    }
}
