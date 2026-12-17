/* =====================================================================================
   Comptoir Boréal — création et initialisation de la base ComptoirBorealDB (SQL Server)
   -------------------------------------------------------------------------------------
   1. Dans SSMS, créez la base vide ComptoirBorealDB.
   2. Ouvrez ce fichier, sélectionnez ComptoirBorealDB dans la liste des bases, puis Exécuter (F5).
   Le script est relançable : il supprime puis recrée les tables (les données de test sont rechargées).

   Schéma identique au modèle EF Core de ComptoirBoreal.Infrastructure (ComptoirBorealContext)
   et données initiales de DonneesInitiales.cs.
   Compte de démonstration : amadoutidiane@uqar.ca / Boreal2026!
   ===================================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

-- ---------- Suppression (ordre inverse des clés étrangères) ----------
IF OBJECT_ID(N'[LignesCommande]') IS NOT NULL DROP TABLE [LignesCommande];
IF OBJECT_ID(N'[Commandes]')      IS NOT NULL DROP TABLE [Commandes];
IF OBJECT_ID(N'[LignesPanier]')   IS NOT NULL DROP TABLE [LignesPanier];
IF OBJECT_ID(N'[Paniers]')        IS NOT NULL DROP TABLE [Paniers];
IF OBJECT_ID(N'[Produits]')       IS NOT NULL DROP TABLE [Produits];
IF OBJECT_ID(N'[Categories]')     IS NOT NULL DROP TABLE [Categories];
IF OBJECT_ID(N'[Adresses]')       IS NOT NULL DROP TABLE [Adresses];
IF OBJECT_ID(N'[Clients]')        IS NOT NULL DROP TABLE [Clients];
GO

BEGIN TRANSACTION;

-- ---------- Agrégat Client ----------
CREATE TABLE [Clients] (
    [Id]         int              NOT NULL IDENTITY,
    [Nom]        nvarchar(120)    NOT NULL,
    [Courriel]   nvarchar(254)    NOT NULL,
    [Telephone]  nvarchar(30)     NOT NULL,
    [MotDePasse] nvarchar(max)    NOT NULL,   -- hachage PBKDF2 (ASP.NET Core Identity), jamais le mot de passe
    [Version]    uniqueidentifier NOT NULL,   -- jeton de concurrence optimiste
    CONSTRAINT [PK_Clients] PRIMARY KEY ([Id])
);
CREATE UNIQUE INDEX [IX_Clients_Courriel] ON [Clients] ([Courriel]);   -- courriel unique

CREATE TABLE [Adresses] (
    [Id]            int           NOT NULL IDENTITY,
    [Libelle]       nvarchar(60)  NOT NULL,
    [Rue]           nvarchar(200) NOT NULL,
    [Ville]         nvarchar(100) NOT NULL,
    [Province]      nvarchar(60)  NULL,
    [CodePostal]    nvarchar(20)  NOT NULL,
    [Pays]          nvarchar(60)  NOT NULL,
    [EstPrincipale] bit           NOT NULL,
    [ClientId]      int           NOT NULL,
    CONSTRAINT [PK_Adresses] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Adresses_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([Id]) ON DELETE CASCADE
);
CREATE INDEX [IX_Adresses_ClientId] ON [Adresses] ([ClientId]);

-- ---------- Catalogue ----------
CREATE TABLE [Categories] (
    [Id]  int          NOT NULL IDENTITY,
    [Nom] nvarchar(80) NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
);

CREATE TABLE [Produits] (
    [Id]              int              NOT NULL IDENTITY,
    [Nom]             nvarchar(150)    NOT NULL,
    [Description]     nvarchar(1000)   NULL,
    [Prix]            decimal(18,2)    NOT NULL,
    [ImageUrl]        nvarchar(300)    NULL,
    [CategorieId]     int              NOT NULL,
    [QuantiteEnStock] int              NOT NULL,
    [Version]         uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Produits] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Produits_Prix] CHECK ([Prix] > 0),
    CONSTRAINT [CK_Produits_Stock] CHECK ([QuantiteEnStock] >= 0),
    CONSTRAINT [FK_Produits_Categories_CategorieId] FOREIGN KEY ([CategorieId]) REFERENCES [Categories] ([Id])
);
CREATE INDEX [IX_Produits_CategorieId] ON [Produits] ([CategorieId]);

-- ---------- Agrégat Panier (un seul panier actif par client) ----------
CREATE TABLE [Paniers] (
    [Id]               int              NOT NULL IDENTITY,
    [ClientId]         int              NOT NULL,
    [DateModification] datetime2        NOT NULL,
    [Version]          uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Paniers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Paniers_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([Id]) ON DELETE CASCADE
);
CREATE UNIQUE INDEX [IX_Paniers_ClientId] ON [Paniers] ([ClientId]);

CREATE TABLE [LignesPanier] (
    [Id]           int           NOT NULL IDENTITY,
    [ProduitId]    int           NOT NULL,
    [NomProduit]   nvarchar(150) NOT NULL,
    [ImageUrl]     nvarchar(300) NULL,
    [PrixUnitaire] decimal(18,2) NOT NULL,
    [Quantite]     int           NOT NULL,
    [PanierId]     int           NOT NULL,
    CONSTRAINT [PK_LignesPanier] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_LignesPanier_Quantite] CHECK ([Quantite] > 0),
    CONSTRAINT [FK_LignesPanier_Paniers_PanierId] FOREIGN KEY ([PanierId]) REFERENCES [Paniers] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_LignesPanier_Produits_ProduitId] FOREIGN KEY ([ProduitId]) REFERENCES [Produits] ([Id])
);
CREATE UNIQUE INDEX [IX_LignesPanier_PanierId_ProduitId] ON [LignesPanier] ([PanierId], [ProduitId]);
CREATE INDEX [IX_LignesPanier_ProduitId] ON [LignesPanier] ([ProduitId]);

-- ---------- Agrégat Commande (montants figés à la confirmation) ----------
CREATE TABLE [Commandes] (
    [Id]                    int              NOT NULL IDENTITY,
    [Numero]                nvarchar(30)     NOT NULL,
    [ClientId]              int              NOT NULL,
    [DateCommande]          datetime2        NOT NULL,
    [Etat]                  nvarchar(20)     NOT NULL,   -- Confirmee, EnPreparation, Expediee, Livree, Annulee
    [ModeLivraison]         nvarchar(20)     NOT NULL,   -- Standard, Express
    [Livraison_Libelle]     nvarchar(60)     NULL,
    [Livraison_Rue]         nvarchar(200)    NOT NULL,
    [Livraison_Ville]       nvarchar(100)    NOT NULL,
    [Livraison_Province]    nvarchar(60)     NULL,
    [Livraison_CodePostal]  nvarchar(20)     NOT NULL,
    [Livraison_Pays]        nvarchar(60)     NOT NULL,
    [SousTotal]             decimal(18,2)    NOT NULL,
    [Tps]                   decimal(18,2)    NOT NULL,
    [Tvq]                   decimal(18,2)    NOT NULL,
    [FraisLivraison]        decimal(18,2)    NOT NULL,
    [Total]                 decimal(18,2)    NOT NULL,
    [MontantPaye]           decimal(18,2)    NOT NULL,
    [ReferencePaiement]     nvarchar(60)     NULL,
    [CarteMasquee]          nvarchar(30)     NULL,       -- **** 1111 : le numéro complet n'est jamais conservé
    [NumeroSuivi]           nvarchar(60)     NULL,
    [DateLivraisonPrevue]   date             NULL,
    [ActionRequise]         bit              NOT NULL,
    [DateLimiteReponse]     datetime2        NULL,
    [ChoixClient]           nvarchar(30)     NULL,       -- LivraisonPartielle, AnnulationComplete
    [Remboursement_Montant] decimal(18,2)    NULL,
    [Remboursement_Etat]    nvarchar(20)     NULL,       -- EnCours, Effectue
    [Remboursement_Motif]   nvarchar(200)    NULL,
    [CleSoumission]         uniqueidentifier NOT NULL,   -- idempotence de la publication XML
    [Version]               uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Commandes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Commandes_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([Id])
);
CREATE UNIQUE INDEX [IX_Commandes_Numero] ON [Commandes] ([Numero]);   -- numéro unique
CREATE UNIQUE INDEX [IX_Commandes_CleSoumission] ON [Commandes] ([CleSoumission]);
CREATE INDEX [IX_Commandes_ClientId] ON [Commandes] ([ClientId]);

CREATE TABLE [LignesCommande] (
    [Id]              int           NOT NULL IDENTITY,
    [ProduitId]       int           NOT NULL,
    [NomProduit]      nvarchar(150) NOT NULL,
    [ImageUrl]        nvarchar(300) NULL,
    [PrixUnitaire]    decimal(18,2) NOT NULL,
    [Quantite]        int           NOT NULL,
    [EstIndisponible] bit           NOT NULL,
    [CommandeId]      int           NOT NULL,
    CONSTRAINT [PK_LignesCommande] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_LignesCommande_Quantite] CHECK ([Quantite] > 0),
    CONSTRAINT [FK_LignesCommande_Commandes_CommandeId] FOREIGN KEY ([CommandeId]) REFERENCES [Commandes] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_LignesCommande_Produits_ProduitId] FOREIGN KEY ([ProduitId]) REFERENCES [Produits] ([Id])
);
CREATE INDEX [IX_LignesCommande_CommandeId] ON [LignesCommande] ([CommandeId]);
CREATE INDEX [IX_LignesCommande_ProduitId] ON [LignesCommande] ([ProduitId]);

-- =====================================================================================
-- Données de test
-- =====================================================================================
SET IDENTITY_INSERT [Categories] ON;
INSERT INTO [Categories] ([Id], [Nom]) VALUES
    (1, N'Électronique'), (2, N'Maison'), (3, N'Sport'), (4, N'Livres');
SET IDENTITY_INSERT [Categories] OFF;

-- Stock choisi pour les scénarios : Montre = stock limité (3), Tasse = rupture (0).
SET IDENTITY_INSERT [Produits] ON;
INSERT INTO [Produits] ([Id], [Nom], [CategorieId], [Prix], [ImageUrl], [QuantiteEnStock], [Description], [Version]) VALUES
 (1, N'Casque sans fil Pulse',  1,  89.99, N'/images/ecouteurs.jpg', 42, N'Casque Bluetooth à réduction de bruit active, 30 h d’autonomie, pliable avec étui de transport.', '00000000-0000-0000-0000-000000000001'),
 (2, N'Montre connectée Orbit', 1, 199.99, N'/images/montre.jpg',     3, N'Suivi de l’activité et du sommeil, GPS intégré, étanche jusqu’à 50 m.', '00000000-0000-0000-0000-000000000002'),
 (3, N'Clavier mécanique K7',   1, 129.99, N'/images/clavier.jpg',   18, N'Clavier mécanique rétroéclairé, disposition canadienne-française, touches remplaçables.', '00000000-0000-0000-0000-000000000003'),
 (4, N'Lampe de bureau Lumo',   2,  49.99, N'/images/lampe.jpg',     25, N'Lampe DEL à intensité réglable, bras articulé et port USB de recharge.', '00000000-0000-0000-0000-000000000004'),
 (5, N'Tasse en grès Nordik',   2,  24.99, N'/images/tasse.jpg',      0, N'Tasse en grès émaillé de 350 ml, compatible lave-vaisselle et micro-ondes.', '00000000-0000-0000-0000-000000000005'),
 (6, N'Tapis de yoga Zen',      3,  39.99, N'/images/yoga.jpg',      30, N'Tapis antidérapant de 6 mm, matériau recyclé, sangle de transport incluse.', '00000000-0000-0000-0000-000000000006'),
 (7, N'Gourde inox 1 L',        3,  19.99, N'/images/gourde.jpg',    60, N'Gourde isotherme sans BPA, garde l’eau froide pendant 24 h.', '00000000-0000-0000-0000-000000000007'),
 (8, N'Roman « Le fleuve »',    4,  22.95, N'/images/roman.jpg',     12, N'Roman québécois contemporain, édition brochée de 320 pages.', '00000000-0000-0000-0000-000000000008');
SET IDENTITY_INSERT [Produits] OFF;

-- Mot de passe de démonstration : Boreal2026!
SET IDENTITY_INSERT [Clients] ON;
INSERT INTO [Clients] ([Id], [Nom], [Courriel], [Telephone], [MotDePasse], [Version]) VALUES
 (1, N'Amadou Tidiane Diallo', N'amadoutidiane@uqar.ca', N'418 555-0142',
  N'AQAAAAIAAzRQAAAAEDJ8lfcAaHds3x2g47iO0M9oPaR6jXGU4RoNn+UGV/Oolawyx3z1YrdNOkVoAhR7bA==',
  '6f1d1b0e-2a51-4c8e-9a1a-0c5b2f4d7e11');
SET IDENTITY_INSERT [Clients] OFF;

SET IDENTITY_INSERT [Adresses] ON;
INSERT INTO [Adresses] ([Id], [ClientId], [Libelle], [Rue], [Ville], [Province], [CodePostal], [Pays], [EstPrincipale]) VALUES
 (1, 1, N'Domicile', N'1595, boulevard Alphonse-Desjardins', N'Lévis',  N'QC', N'G6V 0A6', N'Canada', 1),
 (2, 1, N'Travail',  N'2500, boulevard de l’Université',     N'Québec', N'QC', N'G1V 0A6', N'Canada', 0);
SET IDENTITY_INSERT [Adresses] OFF;

COMMIT;
GO

SELECT 'Clients' AS [Table], COUNT(*) AS [Lignes] FROM [Clients]
UNION ALL SELECT 'Adresses', COUNT(*) FROM [Adresses]
UNION ALL SELECT 'Categories', COUNT(*) FROM [Categories]
UNION ALL SELECT 'Produits', COUNT(*) FROM [Produits];
GO
