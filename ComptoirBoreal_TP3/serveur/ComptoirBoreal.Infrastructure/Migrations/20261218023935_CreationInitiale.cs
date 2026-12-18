using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ComptoirBoreal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CreationInitiale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Courriel = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    MotDePasse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Produits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Prix = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CategorieId = table.Column<int>(type: "int", nullable: false),
                    QuantiteEnStock = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produits", x => x.Id);
                    table.CheckConstraint("CK_Produits_Prix", "[Prix] > 0");
                    table.CheckConstraint("CK_Produits_Stock", "[QuantiteEnStock] >= 0");
                    table.ForeignKey(
                        name: "FK_Produits_Categories_CategorieId",
                        column: x => x.CategorieId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Adresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Libelle = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Rue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Ville = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Province = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    CodePostal = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Pays = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    EstPrincipale = table.Column<bool>(type: "bit", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Adresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Adresses_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Commandes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    DateCommande = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Etat = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ModeLivraison = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Livraison_Libelle = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    Livraison_Rue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Livraison_Ville = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Livraison_Province = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    Livraison_CodePostal = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Livraison_Pays = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    SousTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Tps = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Tvq = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FraisLivraison = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MontantPaye = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ReferencePaiement = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    CarteMasquee = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    NumeroSuivi = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    DateLivraisonPrevue = table.Column<DateTime>(type: "date", nullable: true),
                    ActionRequise = table.Column<bool>(type: "bit", nullable: false),
                    DateLimiteReponse = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChoixClient = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Remboursement_Montant = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Remboursement_Etat = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Remboursement_Motif = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CleSoumission = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Version = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Commandes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Commandes_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Paniers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    DateModification = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Version = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paniers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Paniers_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LignesCommande",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProduitId = table.Column<int>(type: "int", nullable: false),
                    NomProduit = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    PrixUnitaire = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Quantite = table.Column<int>(type: "int", nullable: false),
                    EstIndisponible = table.Column<bool>(type: "bit", nullable: false),
                    CommandeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LignesCommande", x => x.Id);
                    table.CheckConstraint("CK_LignesCommande_Quantite", "[Quantite] > 0");
                    table.ForeignKey(
                        name: "FK_LignesCommande_Commandes_CommandeId",
                        column: x => x.CommandeId,
                        principalTable: "Commandes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LignesCommande_Produits_ProduitId",
                        column: x => x.ProduitId,
                        principalTable: "Produits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LignesPanier",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProduitId = table.Column<int>(type: "int", nullable: false),
                    NomProduit = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    PrixUnitaire = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Quantite = table.Column<int>(type: "int", nullable: false),
                    PanierId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LignesPanier", x => x.Id);
                    table.CheckConstraint("CK_LignesPanier_Quantite", "[Quantite] > 0");
                    table.ForeignKey(
                        name: "FK_LignesPanier_Paniers_PanierId",
                        column: x => x.PanierId,
                        principalTable: "Paniers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LignesPanier_Produits_ProduitId",
                        column: x => x.ProduitId,
                        principalTable: "Produits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Nom" },
                values: new object[,]
                {
                    { 1, "Électronique" },
                    { 2, "Maison" },
                    { 3, "Sport" },
                    { 4, "Livres" }
                });

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "Id", "Courriel", "MotDePasse", "Nom", "Telephone", "Version" },
                values: new object[] { 1, "amadoutidiane@uqar.ca", "AQAAAAIAAzRQAAAAEDJ8lfcAaHds3x2g47iO0M9oPaR6jXGU4RoNn+UGV/Oolawyx3z1YrdNOkVoAhR7bA==", "Amadou Tidiane Diallo", "418 555-0142", new Guid("6f1d1b0e-2a51-4c8e-9a1a-0c5b2f4d7e11") });

            migrationBuilder.InsertData(
                table: "Adresses",
                columns: new[] { "Id", "ClientId", "CodePostal", "EstPrincipale", "Libelle", "Pays", "Province", "Rue", "Ville" },
                values: new object[,]
                {
                    { 1, 1, "G6V 0A6", true, "Domicile", "Canada", "QC", "1595, boulevard Alphonse-Desjardins", "Lévis" },
                    { 2, 1, "G1V 0A6", false, "Travail", "Canada", "QC", "2500, boulevard de l’Université", "Québec" }
                });

            migrationBuilder.InsertData(
                table: "Produits",
                columns: new[] { "Id", "CategorieId", "Description", "ImageUrl", "Nom", "Prix", "QuantiteEnStock", "Version" },
                values: new object[,]
                {
                    { 1, 1, "Casque Bluetooth à réduction de bruit active, 30 h d’autonomie, pliable avec étui de transport.", "/images/ecouteurs.jpg", "Casque sans fil Pulse", 89.99m, 42, new Guid("00000000-0000-0000-0000-000000000001") },
                    { 2, 1, "Suivi de l’activité et du sommeil, GPS intégré, étanche jusqu’à 50 m.", "/images/montre.jpg", "Montre connectée Orbit", 199.99m, 3, new Guid("00000000-0000-0000-0000-000000000002") },
                    { 3, 1, "Clavier mécanique rétroéclairé, disposition canadienne-française, touches remplaçables.", "/images/clavier.jpg", "Clavier mécanique K7", 129.99m, 18, new Guid("00000000-0000-0000-0000-000000000003") },
                    { 4, 2, "Lampe DEL à intensité réglable, bras articulé et port USB de recharge.", "/images/lampe.jpg", "Lampe de bureau Lumo", 49.99m, 25, new Guid("00000000-0000-0000-0000-000000000004") },
                    { 5, 2, "Tasse en grès émaillé de 350 ml, compatible lave-vaisselle et micro-ondes.", "/images/tasse.jpg", "Tasse en grès Nordik", 24.99m, 0, new Guid("00000000-0000-0000-0000-000000000005") },
                    { 6, 3, "Tapis antidérapant de 6 mm, matériau recyclé, sangle de transport incluse.", "/images/yoga.jpg", "Tapis de yoga Zen", 39.99m, 30, new Guid("00000000-0000-0000-0000-000000000006") },
                    { 7, 3, "Gourde isotherme sans BPA, garde l’eau froide pendant 24 h.", "/images/gourde.jpg", "Gourde inox 1 L", 19.99m, 60, new Guid("00000000-0000-0000-0000-000000000007") },
                    { 8, 4, "Roman québécois contemporain, édition brochée de 320 pages.", "/images/roman.jpg", "Roman « Le fleuve »", 22.95m, 12, new Guid("00000000-0000-0000-0000-000000000008") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Adresses_ClientId",
                table: "Adresses",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_Courriel",
                table: "Clients",
                column: "Courriel",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_CleSoumission",
                table: "Commandes",
                column: "CleSoumission",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_ClientId",
                table: "Commandes",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_Numero",
                table: "Commandes",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LignesCommande_CommandeId",
                table: "LignesCommande",
                column: "CommandeId");

            migrationBuilder.CreateIndex(
                name: "IX_LignesCommande_ProduitId",
                table: "LignesCommande",
                column: "ProduitId");

            migrationBuilder.CreateIndex(
                name: "IX_LignesPanier_PanierId_ProduitId",
                table: "LignesPanier",
                columns: new[] { "PanierId", "ProduitId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LignesPanier_ProduitId",
                table: "LignesPanier",
                column: "ProduitId");

            migrationBuilder.CreateIndex(
                name: "IX_Paniers_ClientId",
                table: "Paniers",
                column: "ClientId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Produits_CategorieId",
                table: "Produits",
                column: "CategorieId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Adresses");

            migrationBuilder.DropTable(
                name: "LignesCommande");

            migrationBuilder.DropTable(
                name: "LignesPanier");

            migrationBuilder.DropTable(
                name: "Commandes");

            migrationBuilder.DropTable(
                name: "Paniers");

            migrationBuilder.DropTable(
                name: "Produits");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
