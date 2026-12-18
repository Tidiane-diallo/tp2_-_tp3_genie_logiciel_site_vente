using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ComptoirBoreal.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace ComptoirBoreal.Infrastructure.Donnees
{
    public class ComptoirBorealContext : DbContext
    {
        public const string ChaineParDefaut =
                       @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ComptoirBorealDB;Integrated Security=True;TrustServerCertificate=True;";

        public DbSet<Client> Clients { get; set; }
        public DbSet<Adresse> Adresses { get; set; }
        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Produit> Produits { get; set; }
        public DbSet<Panier> Paniers { get; set; }
        public DbSet<LignePanier> LignesPanier { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<LigneCommande> LignesCommande { get; set; }

        public ComptoirBorealContext(DbContextOptions<ComptoirBorealContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ---------- Client et carnet d'adresses ----------
            var client = modelBuilder.Entity<Client>();
            client.Property(x => x.Nom).HasMaxLength(120).IsRequired();
            client.Property(x => x.Courriel).HasMaxLength(254).IsRequired();
            client.HasIndex(x => x.Courriel).IsUnique();
            client.Property(x => x.Telephone).HasMaxLength(30).IsRequired();
            client.Property(x => x.MotDePasseHache).HasColumnName("MotDePasse").IsRequired();
            client.Property(x => x.Version).IsConcurrencyToken();
            client.Ignore(x => x.AdressePrincipale);
            client
                .HasMany(x => x.Adresses)
                .WithOne()
                .HasForeignKey(x => x.ClientId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            client.Navigation(x => x.Adresses).HasField("_adresses").UsePropertyAccessMode(PropertyAccessMode.Field);

            var adresse = modelBuilder.Entity<Adresse>();
            adresse.Property(x => x.Libelle).HasMaxLength(60).IsRequired();
            adresse.Property(x => x.Rue).HasMaxLength(200).IsRequired();
            adresse.Property(x => x.Ville).HasMaxLength(100).IsRequired();
            adresse.Property(x => x.Province).HasMaxLength(60);
            adresse.Property(x => x.CodePostal).HasMaxLength(20).IsRequired();
            adresse.Property(x => x.Pays).HasMaxLength(60).IsRequired();
            // « Une seule adresse principale » est garantie par l'agrégat Client (ValiderEcritures).
            // Pas d'index unique filtré : EF peut ordonner les UPDATE d'un changement de principale
            // de façon à violer temporairement l'index.

            // ---------- Catalogue ----------
            var categorie = modelBuilder.Entity<Categorie>();
            categorie.Property(x => x.Nom).HasMaxLength(80).IsRequired();

            var produit = modelBuilder.Entity<Produit>();
            produit.Property(x => x.Nom).HasMaxLength(150).IsRequired();
            produit.Property(x => x.Description).HasMaxLength(1000);
            produit.Property(x => x.Prix).HasPrecision(18, 2);
            produit.Property(x => x.ImageUrl).HasMaxLength(300);
            produit.Property(x => x.Version).IsConcurrencyToken();
            produit.Ignore(x => x.Disponibilite);
            produit.HasOne(x => x.Categorie).WithMany().HasForeignKey(x => x.CategorieId).OnDelete(DeleteBehavior.Restrict);
            produit.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Produits_Prix", "[Prix] > 0");
                t.HasCheckConstraint("CK_Produits_Stock", "[QuantiteEnStock] >= 0");
            });

            // ---------- Panier (un seul panier actif par client) ----------
            var panier = modelBuilder.Entity<Panier>();
            panier.HasIndex(x => x.ClientId).IsUnique();
            panier.HasOne<Client>().WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Cascade);
            panier.Property(x => x.Version).IsConcurrencyToken();
            panier.Property(x => x.DateModification).HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
            panier.Ignore(x => x.EstVide);
            panier.Ignore(x => x.NombreArticles);
            panier.Ignore(x => x.SousTotal);
            panier.Ignore(x => x.Montants);
            panier
                .HasMany(x => x.Lignes)
                .WithOne()
                .HasForeignKey(x => x.PanierId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            panier.Navigation(x => x.Lignes).HasField("_lignes").UsePropertyAccessMode(PropertyAccessMode.Field);

            var lignePanier = modelBuilder.Entity<LignePanier>();
            lignePanier.ToTable("LignesPanier", t => t.HasCheckConstraint("CK_LignesPanier_Quantite", "[Quantite] > 0"));
            lignePanier.Property(x => x.NomProduit).HasMaxLength(150).IsRequired();
            lignePanier.Property(x => x.ImageUrl).HasMaxLength(300);
            lignePanier.Property(x => x.PrixUnitaire).HasPrecision(18, 2);
            lignePanier.Ignore(x => x.SousTotal);
            lignePanier.HasOne<Produit>().WithMany().HasForeignKey(x => x.ProduitId).OnDelete(DeleteBehavior.Restrict);
            lignePanier.HasIndex(x => new { x.PanierId, x.ProduitId }).IsUnique();

            // ---------- Commande ----------
            var commande = modelBuilder.Entity<Commande>();
            commande.Property(x => x.Numero).HasMaxLength(30).IsRequired();
            commande.HasIndex(x => x.Numero).IsUnique();
            commande.HasIndex(x => x.CleSoumission).IsUnique();
            commande.HasOne<Client>().WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
            commande.Property(x => x.Etat).HasConversion<string>().HasMaxLength(20);
            commande.Property(x => x.ModeLivraison).HasConversion<string>().HasMaxLength(20);
            commande.Property(x => x.ChoixClient).HasConversion<string>().HasMaxLength(30);
            commande.Property(x => x.DateCommande).HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
            commande.Property(x => x.DateLimiteReponse).HasConversion(
                v => v, v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);
            commande.Property(x => x.DateLivraisonPrevue).HasColumnType("date");
            foreach (var montant in new[] { "SousTotal", "Tps", "Tvq", "FraisLivraison", "Total", "MontantPaye" })
                commande.Property<decimal>(montant).HasPrecision(18, 2);
            commande.Property(x => x.ReferencePaiement).HasMaxLength(60);
            commande.Property(x => x.CarteMasquee).HasMaxLength(30);
            commande.Property(x => x.NumeroSuivi).HasMaxLength(60);
            commande.Property(x => x.Version).IsConcurrencyToken();
            commande.Ignore(x => x.EstEnCours);
            commande.Ignore(x => x.InfoModeLivraison);
            commande.Ignore(x => x.LignesIndisponibles);
            commande.Ignore(x => x.MontantIndisponibles);
            commande.OwnsOne(x => x.AdresseLivraison, a =>
            {
                a.Property(p => p.Libelle).HasColumnName("Livraison_Libelle").HasMaxLength(60);
                a.Property(p => p.Rue).HasColumnName("Livraison_Rue").HasMaxLength(200).IsRequired();
                a.Property(p => p.Ville).HasColumnName("Livraison_Ville").HasMaxLength(100).IsRequired();
                a.Property(p => p.Province).HasColumnName("Livraison_Province").HasMaxLength(60);
                a.Property(p => p.CodePostal).HasColumnName("Livraison_CodePostal").HasMaxLength(20).IsRequired();
                a.Property(p => p.Pays).HasColumnName("Livraison_Pays").HasMaxLength(60).IsRequired();
            });
            commande.Navigation(x => x.AdresseLivraison).IsRequired();
            commande.OwnsOne(x => x.Remboursement, r =>
            {
                r.Property(p => p.Montant).HasColumnName("Remboursement_Montant").HasPrecision(18, 2);
                r.Property(p => p.Etat).HasColumnName("Remboursement_Etat").HasConversion<string>().HasMaxLength(20);
                r.Property(p => p.Motif).HasColumnName("Remboursement_Motif").HasMaxLength(200);
            });
            commande
                .HasMany(x => x.Lignes)
                .WithOne()
                .HasForeignKey(x => x.CommandeId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            commande.Navigation(x => x.Lignes).HasField("_lignes").UsePropertyAccessMode(PropertyAccessMode.Field);

            var ligneCommande = modelBuilder.Entity<LigneCommande>();
            ligneCommande.ToTable("LignesCommande", t => t.HasCheckConstraint("CK_LignesCommande_Quantite", "[Quantite] > 0"));
            ligneCommande.Property(x => x.NomProduit).HasMaxLength(150).IsRequired();
            ligneCommande.Property(x => x.ImageUrl).HasMaxLength(300);
            ligneCommande.Property(x => x.PrixUnitaire).HasPrecision(18, 2);
            ligneCommande.Ignore(x => x.SousTotal);
            ligneCommande.HasOne<Produit>().WithMany().HasForeignKey(x => x.ProduitId).OnDelete(DeleteBehavior.Restrict);

            DonneesInitiales.Appliquer(modelBuilder);
        }

        /// <summary>Dernier filet de sécurité : un client n'est jamais enregistré sans mot de passe ni adresse principale.</summary>
        private void ValiderEcritures()
        {
            ChangeTracker.DetectChanges();
            foreach (var entree in ChangeTracker.Entries<Client>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified))
                entree.Entity.VerifierPretPourPersistance();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            ValiderEcritures();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            ValiderEcritures();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
    }
}
