using System;
using System.Linq.Expressions;
using ComptoirBoreal.Core.Entities;
using ComptoirBoreal.Core.Enums;

namespace ComptoirBoreal.Core.Specifications
{
    /// <summary>Recherche par mot-clé (nom ou description) et filtrage par catégorie.</summary>
    public class ProduitsRechercheSpecification : BaseSpecification<Produit>
    {
        public ProduitsRechercheSpecification(string motCle, int? categorieId)
            : base(Critere(motCle, categorieId))
        {
            ApplyOrderBy(p => p.Nom);
        }

        private static Expression<Func<Produit, bool>> Critere(string motCle, int? categorieId)
        {
            var critere = PredicateBuilder.True<Produit>();
            if (categorieId.HasValue)
                critere = critere.And(p => p.CategorieId == categorieId.Value);
            if (!string.IsNullOrWhiteSpace(motCle))
                foreach (var mot in motCle.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    var m = mot; // capture locale pour la traduction SQL
                    critere = critere.And(p => p.Nom.Contains(m) || p.Description.Contains(m));
                }
            return critere;
        }
    }

    /// <summary>Commandes d'un client : en cours (confirmée, en préparation, expédiée) ou terminées (historique).</summary>
    public class CommandesDuClientSpecification : BaseSpecification<Commande>
    {
        public CommandesDuClientSpecification(int clientId, bool enCours)
            : base(enCours
                ? c => c.ClientId == clientId
                    && (c.Etat == EtatCommande.Confirmee || c.Etat == EtatCommande.EnPreparation || c.Etat == EtatCommande.Expediee)
                : c => c.ClientId == clientId
                    && (c.Etat == EtatCommande.Livree || c.Etat == EtatCommande.Annulee))
        {
            if (clientId <= 0)
                throw new ArgumentOutOfRangeException(nameof(clientId));
            AddInclude(c => c.Lignes);
            ApplyOrderByDescending(c => c.DateCommande);
        }
    }
}
