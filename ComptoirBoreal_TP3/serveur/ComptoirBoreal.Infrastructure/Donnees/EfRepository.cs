using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ComptoirBoreal.SharedKernel;
using ComptoirBoreal.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ComptoirBoreal.Infrastructure.Donnees
{
    /// <summary>Dépôt générique EF Core pour les racines d'agrégat (même principe que l'EAISolution).</summary>
    public class EfRepository<T> : IAsyncRepository<T>
        where T : BaseEntity, IAggregateRoot
    {
        protected readonly ComptoirBorealContext _contexte;

        public EfRepository(ComptoirBorealContext contexte) =>
            _contexte = contexte ?? throw new ArgumentNullException(nameof(contexte));

        /// <summary>Requête de base qui charge l'agrégat complet. Les dépôts spécialisés ajoutent leurs Include.</summary>
        protected virtual IQueryable<T> Agregats => _contexte.Set<T>();

        public async Task<T> AddAsync(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));
            if (entity.Id != 0)
                throw new InvalidOperationException("AddAsync attend un nouvel agrégat.");
            await _contexte.Set<T>().AddAsync(entity);
            // Les autres agrégats suivis dans le même contexte (stock, panier) sont enregistrés dans la même transaction.
            await _contexte.SaveChangesAsync();
            return entity;
        }

        protected void ExigerSuivi(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));
            var etat = _contexte.Entry(entity).State;
            if (etat == EntityState.Detached || etat == EntityState.Added || etat == EntityState.Deleted)
                throw new InvalidOperationException(
                    "Chargez l'agrégat dans ce contexte avant de le modifier ou de le supprimer."
                );
        }

        public virtual async Task UpdateAsync(T entity)
        {
            ExigerSuivi(entity);
            // DetectChanges repère les modifications faites par les méthodes métier.
            await _contexte.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(T entity)
        {
            ExigerSuivi(entity);
            _contexte.Set<T>().Remove(entity);
            await _contexte.SaveChangesAsync();
        }

        public virtual Task<T> GetByIdAsync(int id) => Agregats.SingleOrDefaultAsync(x => x.Id == id);

        public virtual async Task<IReadOnlyList<T>> ListAllAsync() =>
            await Agregats.OrderBy(x => x.Id).ToListAsync();

        public Task<int> CountAsync(ISpecification<T> spec)
        {
            if (spec == null)
                throw new ArgumentNullException(nameof(spec));
            return SpecificationEvaluator<T>.GetQuery(_contexte.Set<T>().AsQueryable(), spec, true).CountAsync();
        }

        public virtual async Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec)
        {
            if (spec == null)
                throw new ArgumentNullException(nameof(spec));
            return await SpecificationEvaluator<T>.GetQuery(_contexte.Set<T>().AsQueryable(), spec).ToListAsync();
        }
    }
}
