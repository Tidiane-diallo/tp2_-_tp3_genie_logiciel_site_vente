# Comptoir Boréal — site de gestion des commandes (INF37607, TP3)

Site Web de gestion des commandes décrit à la section 4.1 du TP1, construit à partir du prototype du TP2.

| Partie | Technologie | Dossier |
|---|---|---|
| Client Web | React 19 + Vite, patron MVVM | `src/` |
| Serveur | ASP.NET Core 8 Web API, architecture Clean, EF Core 8 + SQL Server | `serveur/` |
| Base de données | SQL Server (`ComptoirBorealDB`) | `serveur/docs/CreationBaseDeDonnees.sql` |

**Installation, démarrage et scénarios de test : voir [`GUIDE.md`](GUIDE.md).**
Compte de démonstration : `amadoutidiane@uqar.ca` / `Boreal2026!`.

## Architecture du serveur (Clean, comme l'EAISolution du cours)

```
ComptoirBoreal.WebAPI ──► ComptoirBoreal.Infrastructure ──► ComptoirBoreal.Core ──► ComptoirBoreal.SharedKernel
        └────────────────────────────────────────────────────►┘
```

| Projet | Contenu |
|---|---|
| **SharedKernel** | Code de départ du cours, inchangé : `BaseEntity`, `ValueObject`, `IAggregateRoot`, `IAsyncRepository<T>`, `ISpecification<T>` |
| **Core** | Entités et agrégats : `Client` (+ `Adresse`), `Produit`, `Categorie`, `Panier` (+ `LignePanier`), `Commande` (+ `LigneCommande`). Objets-valeurs `AdresseLivraison` et `Remboursement`. Règles : `Tarification` (TPS 5 %, TVQ 9,975 %, standard 8 $, express 15 $) et transitions d'état de la commande. Services applicatifs (un par groupe de cas d'utilisation), spécifications, exceptions métier. Contrats : dépôts, `IServicePaiement`, `IServiceCourriel`, `IServicePublicationXml`, `IServiceMotDePasse`. Aucune dépendance à EF, ASP.NET ou au système de fichiers. |
| **Infrastructure** | `ComptoirBorealContext` (EF Core, SQL Server), mappages et données initiales, `EfRepository<T>` + `SpecificationEvaluator`, dépôts. Partenaires simulés : paiement, courriels `.eml`, publication XML de préparation, lecture des retours du processus (`SurveillanceRetoursProcessus`) et simulateur. |
| **WebAPI** | Racine de composition (`Startup`), JWT, contrôleurs minces, DTO, AutoMapper, traduction des exceptions en réponses HTTP (`ReponsesErreur`). |

### Routes et contrôleurs

| # | Page | Route du client | API |
|---|---|---|---|
| P1 | Inscription | `/inscription` | `POST /api/clients` |
| P2 | Connexion | `/connexion` | `POST /api/auth/connexion` |
| P3 | Mon profil | `/compte` | `GET/PUT /api/clients/moi` |
| P4 | Mes adresses | `/compte/adresses` | `GET/POST /api/clients/moi/adresses`, `PUT/DELETE …/{id}`, `PUT …/{id}/principale` |
| P5 | Catalogue | `/catalogue?q=&categorie=` | `GET /api/produits?q=&categorie=`, `GET /api/categories` |
| P6 | Détail produit | `/produits/:id` | `GET /api/produits/{id}` |
| P7 | Panier | `/panier` | `GET /api/panier`, `POST /api/panier/lignes`, `PUT/DELETE /api/panier/lignes/{produitId}`, `DELETE /api/panier` |
| P8 | Adresse et livraison | `/commande/livraison` | `GET /api/livraison/modes`, `POST /api/commandes/verification-stock` |
| P9 | Récapitulatif | `/commande/recapitulatif` | `GET /api/commandes/recapitulatif?mode=&adresseId=` |
| P10 | Paiement | `/commande/paiement` | `POST /api/commandes/paiement` |
| P11 | Confirmation | `/commande/confirmation/:numero` | `GET /api/commandes/{numero}` |
| P12 | Commandes en cours | `/commandes` | `GET /api/commandes?statut=en-cours` |
| P13 | Détail d'une commande | `/commandes/:numero` | `GET /api/commandes/{numero}` |
| P14 | Produits indisponibles | `/commandes/:numero/indisponibles` | `POST /api/commandes/{numero}/choix-indisponibles` |
| P15 | Historique | `/historique` | `GET /api/commandes?statut=terminees` |

Pages protégées (JWT requis) : P3, P4, P7 à P15. Codes d'erreur renvoyés dans `application/problem+json` (champ `code`) :
`CourrielDejaUtilise` (409), `IdentifiantsInvalides` (401), `StockInsuffisant` (409, avec la liste des articles),
`PaiementRefuse` (402), `ProduitIntrouvable` / `CommandeIntrouvable` (404), `SaisieInvalide` (400).

## Client Web (MVVM)

```
src/
  pages/, components/   View      — affichent l'état et transmettent les gestes
  contexte/, hooks/     ViewModel — SessionContexte (jeton JWT), PanierContexte (store partagé), useCommandes…
  services/             Service client — api.js (fetch + jeton + erreurs), un service par contrôleur
```

Aucun calcul métier dans React : taxes, frais, totaux, disponibilité et remboursements arrivent calculés par le serveur.

## Intégration au processus (TP1, section 4.2)

À la confirmation, Infrastructure dépose `Preparation_<numéro>_<clé>.xml` (numéro, produits, quantités, adresse, mode)
dans `serveur/ComptoirBoreal.WebAPI/integration/preparation`. Les retours du processus (préparation, produits indisponibles,
expédition, livraison, annulation, remboursement) sont des messages XML rejouables déposés dans `integration/retours`,
ou produits par le simulateur (`POST /api/simulateur/commandes/{numero}/{type}`). Les courriels simulés sont dans `integration/courriels`.

## Charte graphique

Inchangée depuis le TP2 : toutes les valeurs sont centralisées dans `src/styles.css`.
Couleurs : forêt `#173b32`, cuivre `#b86b35`, crème `#f7f5f0`, encre `#18221f`. Polices : Fraunces et Plus Jakarta Sans.
Photos Unsplash (licence libre) copiées dans `public/images/`.
