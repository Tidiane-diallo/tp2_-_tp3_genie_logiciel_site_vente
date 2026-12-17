using System;
using ComptoirBoreal.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace ComptoirBoreal.Infrastructure.Donnees
{
    /// <summary>
    /// Données de test incluses dans la migration (et donc dans le script SQL) :
    /// 4 catégories, 8 produits et un compte de démonstration.
    /// Identifiants de démonstration : amadoutidiane@uqar.ca / Boreal2026!
    /// </summary>
    internal static class DonneesInitiales
    {
        public const string CourrielDemo = "amadoutidiane@uqar.ca";

        // Hachage PBKDF2 (ASP.NET Core Identity v3, 210 000 itérations) de « Boreal2026! ».
        private const string HacheDemo =
            "AQAAAAIAAzRQAAAAEDJ8lfcAaHds3x2g47iO0M9oPaR6jXGU4RoNn+UGV/Oolawyx3z1YrdNOkVoAhR7bA==";

        public static void Appliquer(ModelBuilder mb)
        {
            mb.Entity<Categorie>().HasData(
                new { Id = 1, Nom = "Électronique" },
                new { Id = 2, Nom = "Maison" },
                new { Id = 3, Nom = "Sport" },
                new { Id = 4, Nom = "Livres" }
            );

            // Stock choisi pour les scénarios de test : Montre = stock limité (3), Tasse = rupture (0).
            mb.Entity<Produit>().HasData(
                P(1, "Casque sans fil Pulse", 1, 89.99m, "ecouteurs.jpg", 42,
                    "Casque Bluetooth à réduction de bruit active, 30 h d’autonomie, pliable avec étui de transport."),
                P(2, "Montre connectée Orbit", 1, 199.99m, "montre.jpg", 3,
                    "Suivi de l’activité et du sommeil, GPS intégré, étanche jusqu’à 50 m."),
                P(3, "Clavier mécanique K7", 1, 129.99m, "clavier.jpg", 18,
                    "Clavier mécanique rétroéclairé, disposition canadienne-française, touches remplaçables."),
                P(4, "Lampe de bureau Lumo", 2, 49.99m, "lampe.jpg", 25,
                    "Lampe DEL à intensité réglable, bras articulé et port USB de recharge."),
                P(5, "Tasse en grès Nordik", 2, 24.99m, "tasse.jpg", 0,
                    "Tasse en grès émaillé de 350 ml, compatible lave-vaisselle et micro-ondes."),
                P(6, "Tapis de yoga Zen", 3, 39.99m, "yoga.jpg", 30,
                    "Tapis antidérapant de 6 mm, matériau recyclé, sangle de transport incluse."),
                P(7, "Gourde inox 1 L", 3, 19.99m, "gourde.jpg", 60,
                    "Gourde isotherme sans BPA, garde l’eau froide pendant 24 h."),
                P(8, "Roman « Le fleuve »", 4, 22.95m, "roman.jpg", 12,
                    "Roman québécois contemporain, édition brochée de 320 pages.")
            );

            mb.Entity<Client>().HasData(new
            {
                Id = 1,
                Nom = "Amadou Tidiane Diallo",
                Courriel = CourrielDemo,
                Telephone = "418 555-0142",
                MotDePasseHache = HacheDemo,
                Version = new Guid("6f1d1b0e-2a51-4c8e-9a1a-0c5b2f4d7e11"),
            });

            mb.Entity<Adresse>().HasData(
                new
                {
                    Id = 1, ClientId = 1, Libelle = "Domicile", Rue = "1595, boulevard Alphonse-Desjardins",
                    Ville = "Lévis", Province = "QC", CodePostal = "G6V 0A6", Pays = "Canada", EstPrincipale = true,
                },
                new
                {
                    Id = 2, ClientId = 1, Libelle = "Travail", Rue = "2500, boulevard de l’Université",
                    Ville = "Québec", Province = "QC", CodePostal = "G1V 0A6", Pays = "Canada", EstPrincipale = false,
                }
            );
        }

        private static object P(int id, string nom, int categorieId, decimal prix, string image, int stock, string description) =>
            new
            {
                Id = id,
                Nom = nom,
                CategorieId = categorieId,
                Prix = prix,
                ImageUrl = "/images/" + image,
                QuantiteEnStock = stock,
                Description = description,
                // Valeur fixe : une donnée initiale doit être identique d'une migration à l'autre.
                Version = new Guid($"00000000-0000-0000-0000-{id:D12}"),
            };
    }
}
