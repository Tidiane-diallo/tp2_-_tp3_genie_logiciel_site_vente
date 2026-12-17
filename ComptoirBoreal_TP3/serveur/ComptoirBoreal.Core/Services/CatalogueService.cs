using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ComptoirBoreal.Core.Entities;
using ComptoirBoreal.Core.Exceptions;
using ComptoirBoreal.Core.Interfaces;
using ComptoirBoreal.Core.Specifications;

namespace ComptoirBoreal.Core.Services
{
    public class CatalogueService : ICatalogueService
    {
        private readonly IProduitRepository _produits;
        private readonly ICategorieRepository _categories;

        public CatalogueService(IProduitRepository produits, ICategorieRepository categories)
        {
            _produits = produits ?? throw new ArgumentNullException(nameof(produits));
            _categories = categories ?? throw new ArgumentNullException(nameof(categories));
        }

        public Task<IReadOnlyList<Categorie>> GetCategoriesAsync() => _categories.ListAllAsync();

        public Task<IReadOnlyList<Produit>> RechercherAsync(string motCle, int? categorieId) =>
            _produits.ListAsync(new ProduitsRechercheSpecification(motCle?.Trim(), categorieId));

        public async Task<Produit> GetProduitAsync(int produitId) =>
            await _produits.GetByIdAsync(produitId)
            ?? throw new IntrouvableException("ProduitIntrouvable", "Ce produit n'existe pas.");
    }
}
