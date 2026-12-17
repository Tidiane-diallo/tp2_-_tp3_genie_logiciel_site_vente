using System;
using ComptoirBoreal.SharedKernel;
using ComptoirBoreal.SharedKernel.Interfaces;

namespace ComptoirBoreal.Core.Entities
{
    public sealed class Categorie : BaseEntity, IAggregateRoot
    {
        public string Nom { get; private set; } = string.Empty;

        private Categorie() { } // EF Core

        public Categorie(string nom)
        {
            if (string.IsNullOrWhiteSpace(nom))
                throw new ArgumentException("Le nom de la catégorie est obligatoire.");
            Nom = nom.Trim();
        }
    }
}
