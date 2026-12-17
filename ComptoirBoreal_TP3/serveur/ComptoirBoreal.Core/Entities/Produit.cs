using System;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.Core.Exceptions;
using ComptoirBoreal.Core.Modeles;
using ComptoirBoreal.SharedKernel;
using ComptoirBoreal.SharedKernel.Interfaces;

namespace ComptoirBoreal.Core.Entities
{
    public sealed class Produit : BaseEntity, IAggregateRoot
    {
        /// <summary>À partir de ce seuil (inclus), la fiche affiche « Stock limité ».</summary>
        public const int SeuilStockLimite = 5;

        public string Nom { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public decimal Prix { get; private set; }
        public string ImageUrl { get; private set; } = string.Empty;
        public int CategorieId { get; private set; }
        public Categorie Categorie { get; private set; }
        public int QuantiteEnStock { get; private set; }
        public Guid Version { get; private set; } = Guid.NewGuid();

        private Produit() { } // EF Core

        public Produit(string nom, string description, decimal prix, string imageUrl, int categorieId, int quantiteEnStock)
        {
            if (string.IsNullOrWhiteSpace(nom))
                throw new ArgumentException("Le nom du produit est obligatoire.");
            if (prix <= 0 || decimal.Round(prix, 2) != prix)
                throw new ArgumentOutOfRangeException(nameof(prix), "Prix positif à deux décimales requis.");
            if (quantiteEnStock < 0)
                throw new ArgumentOutOfRangeException(nameof(quantiteEnStock));
            Nom = nom.Trim();
            Description = description?.Trim() ?? string.Empty;
            Prix = prix;
            ImageUrl = imageUrl ?? string.Empty;
            CategorieId = categorieId;
            QuantiteEnStock = quantiteEnStock;
        }

        public Disponibilite Disponibilite =>
            QuantiteEnStock <= 0 ? Disponibilite.Rupture
            : QuantiteEnStock <= SeuilStockLimite ? Disponibilite.StockLimite
            : Disponibilite.EnStock;

        public bool PeutFournir(int quantite) => quantite > 0 && quantite <= QuantiteEnStock;

        /// <summary>Réserve le stock d'une commande confirmée.</summary>
        public void RetirerDuStock(int quantite)
        {
            if (quantite <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantite));
            if (quantite > QuantiteEnStock)
                throw new StockInsuffisantException(new[]
                {
                    new ProduitInsuffisant(Id, Nom, quantite, QuantiteEnStock),
                });
            QuantiteEnStock -= quantite;
            Version = Guid.NewGuid();
        }

        public void RemettreEnStock(int quantite)
        {
            if (quantite <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantite));
            QuantiteEnStock = checked(QuantiteEnStock + quantite);
            Version = Guid.NewGuid();
        }
    }
}
