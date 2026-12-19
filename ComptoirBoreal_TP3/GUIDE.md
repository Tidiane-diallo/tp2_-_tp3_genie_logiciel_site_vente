# Guide d'installation et de test — Comptoir Boréal (TP3)

Ce guide permet d'installer la base de données, de démarrer l'API et le client Web, puis de vérifier chaque cas d'utilisation.

## 1. Prérequis

| Outil | Version | Usage |
|---|---|---|
| Visual Studio 2022 | charge « Développement ASP.NET et web » | serveur (`serveur/ComptoirBoreal.sln`) |
| SDK .NET | 8.0 (x64) | compilation de l'API |
| SQL Server + SSMS | Express ou Developer | base `ComptoirBorealDB` |
| Node.js + npm | 22 LTS ou 24 | client Web (Vite) |

Une connexion Internet est requise au premier lancement (paquets NuGet et npm).

## 2. Créer et initialiser la base de données

La base est créée avec les migrations EF Core, sur **SQL Server LocalDB** (`(localdb)\MSSQLLocalDB`), installé avec la charge
de travail « Développement ASP.NET et web » de Visual Studio. Aucune base n'est à créer à la main.

1. Ouvrez **`serveur/ComptoirBoreal.sln`** dans Visual Studio et compilez la solution (*Générer › Générer la solution*).
2. Ouvrez *Outils › Gestionnaire de package NuGet › Console du Gestionnaire de package*.
3. Dans la liste **Projet par défaut** de la console, choisissez **`ComptoirBoreal.Infrastructure`**.
4. Exécutez, dans l'ordre :

   ```powershell
   Add-Migration CreationInitiale -StartupProject ComptoirBoreal.WebAPI
   Update-Database -StartupProject ComptoirBoreal.WebAPI
   ```

   `Add-Migration` génère le dossier `serveur/ComptoirBoreal.Infrastructure/Migrations` à partir du modèle ;
   `Update-Database` crée la base **`ComptoirBorealDB`** et ses tables.
5. Les données de démonstration (1 client, 2 adresses, 4 catégories, 8 produits) sont incluses dans le modèle
   (`DonneesInitiales.cs`) et insérées par la migration.

Pour **remettre la base à zéro** : `Drop-Database -StartupProject ComptoirBoreal.WebAPI`, puis de nouveau `Update-Database …`.

> **Autre instance SQL Server** (`.` ou `.\SQLEXPRESS`) : modifiez la chaîne de connexion **aux deux endroits**, avec la même valeur :
> `ConnectionStrings › DefaultConnection` dans `serveur/ComptoirBoreal.WebAPI/appsettings.json` (utilisée par l'API) et
> `ChaineParDefaut` dans `serveur/ComptoirBoreal.Infrastructure/Donnees/ComptoirBorealContext.cs` (utilisée par `Add-Migration` et `Update-Database`).
> Exemple : `Server=.\SQLEXPRESS;Database=ComptoirBorealDB;Trusted_Connection=True;TrustServerCertificate=True;`.

> **Méthode de secours (script SQL).** Dans SSMS, connectez-vous à `(localdb)\MSSQLLocalDB`, créez une base vide
> **`ComptoirBorealDB`**, ouvrez `serveur/docs/CreationBaseDeDonnees.sql`, sélectionnez la base, puis **Exécuter**.
> Utilisez **l'une ou l'autre** méthode, pas les deux sur la même base.

## 3. Démarrer l'API

1. Ouvrez **`serveur/ComptoirBoreal.sln`** dans Visual Studio.
2. Vérifiez que **ComptoirBoreal.WebAPI** est le projet de démarrage, avec le profil du même nom.
3. Appuyez sur **F5**. Swagger s'ouvre sur `https://localhost:5001/swagger`. Acceptez le certificat de développement si Visual Studio le demande
   (ou exécutez `dotnet dev-certs https --trust`).

En ligne de commande : `cd serveur/ComptoirBoreal.WebAPI` puis `dotnet run --launch-profile ComptoirBoreal.WebAPI`.

### Fichiers de configuration (`appsettings.json`)

| Clé | Rôle | Valeur fournie |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | base SQL Server (authentification Windows) | `Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ComptoirBorealDB;Integrated Security=True;TrustServerCertificate=True;` (même valeur que `ChaineParDefaut`) |
| `AppSettings:Token` | clé de signature JWT (vide en développement : clé générée au démarrage) | `""` |
| `Integration:DossierPreparation` | XML de préparation transmis à l'entrepôt | `./integration/preparation` |
| `Integration:DossierRetours` | messages XML renvoyés par le processus (lus toutes les 2 s) | `./integration/retours` |
| `Integration:DossierCourriels` | courriels simulés (`.eml`) | `./integration/courriels` |
| `Integration:SimulateurActif` | active `POST /api/simulateur/…` dans Swagger | `true` |
| `Cors:Origins` | adresse du client Web | `http://localhost:5173` |
| `Database:MigrerAuDemarrage` | crée/met à jour la base au démarrage (option de dépannage) | `false` |

Les dossiers `integration/` sont créés sous `serveur/ComptoirBoreal.WebAPI/` au premier usage.

## 4. Démarrer le client Web

Gardez l’API en cours d’exécution. Dans un terminal, dans le dossier `ComptoirBoreal_TP3` (celui qui contient `package.json`) :

```bash
npm ci          # première fois seulement
npm run dev     # http://localhost:5173
```

Le client appelle `https://localhost:5001` (modifiable avec `VITE_API_URL`, voir `.env.example`).

## 5. Données et identifiants de démonstration

| Élément | Valeur |
|---|---|
| Compte client | `amadoutidiane@uqar.ca` / `Boreal2026!` (2 adresses : Domicile, principale, et Travail) |
| Carte acceptée | `4111 1111 1111 1111`, expiration `12/29`, CVC `123` |
| Carte refusée (fonds insuffisants) | `4000 0000 0000 0002`, expiration `12/29`, CVC `123` |
| Produit à stock limité | Montre connectée Orbit (3 en stock) |
| Produit en rupture | Tasse en grès Nordik (0) |

Partenaires simulés :
- **Service de paiement** (`ServicePaiementSimule`) : accepte toute carte valide (Luhn, date non expirée, CVC à 3 ou 4 chiffres) sauf celles qui se terminent par `0002`.
- **Entrepôt et transporteur** : les retours sont des fichiers XML. Utilisez le simulateur dans Swagger (rubrique *Simulateur*) ou copiez un modèle de `serveur/docs/messages-retour/` dans `integration/retours` après avoir remplacé `NUMERO` par le numéro de la commande. Un message traité est déplacé dans `retours/traites` (ou `retours/erreurs` avec la raison) : pour le **rejouer**, recopiez-le dans `retours`.
- **Courriel** : chaque envoi crée un fichier `.eml` (destinataire, sujet, contenu) dans `integration/courriels`.

## 6. Scénarios de test

Connectez-vous avec le compte de démonstration, sauf indication contraire. Les montants sont calculés par le serveur.

| # | Manipulations | Résultat attendu |
|---|---|---|
| 1 | *Créer un compte* : remplissez le formulaire (mot de passe d'au moins 8 caractères, adresse principale). | Retour à la connexion avec « Compte créé ». La connexion avec ce compte fonctionne. |
| 2 | Recommencez l'inscription avec `amadoutidiane@uqar.ca`. | « Cette adresse courriel est déjà associée à un compte. » sous le champ courriel (409). |
| 3 | Connexion avec un mauvais mot de passe. | « Courriel ou mot de passe incorrect. » (401). |
| 4 | *Mon compte* : changez le téléphone et enregistrez. | « Modifications enregistrées. » La valeur est conservée après rechargement. |
| 5 | *Mes adresses* : ajoutez une adresse « Chalet », rendez-la principale, puis supprimez « Travail ». | Une seule adresse porte le badge « Adresse principale ». La suppression est confirmée. L'adresse principale ne peut pas être supprimée. |
| 6 | *Catalogue* : recherchez `lampe`, puis filtrez par *Sport*. | 1 résultat (Lampe de bureau Lumo), puis 2 produits (Tapis, Gourde). |
| 7 | Ouvrez la Tasse en grès Nordik. | « Rupture de stock », bouton *Indisponible* désactivé. |
| 8 | Ajoutez 2 lampes, puis 1 lampe de plus depuis la fiche. Ouvrez le panier. | Une seule ligne de 3 lampes : sous-total 149,97 $, TPS 7,50 $, TVQ 14,96 $, total avant livraison 172,43 $. La pastille de l'en-tête indique 3. |
| 9 | Dans le panier, changez la quantité, retirez une ligne, puis *Vider le panier*. | Les montants sont recalculés à chaque action. Le panier vide affiche « Votre panier est vide ». |
| 10 | *Stock insuffisant* : ajoutez 5 montres, *Passer la commande*, puis *Continuer vers le récapitulatif*. | Retour au panier : « Montre connectée Orbit : 5 demandé(s), 3 disponible(s) », la ligne est surlignée. |
| 11 | Ramenez la montre à 1. Choisissez *Domicile* et *Livraison express*. | Le résumé ajoute 15,00 $ de frais. Le récapitulatif montre produits, quantités, prix, adresse, mode, taxes, frais et total. |
| 12 | *Paiement refusé* : payez avec `4000 0000 0000 0002`. | « Paiement refusé … fonds insuffisants ». Aucune commande créée. Le panier est conservé et un nouvel essai est possible. |
| 13 | *Paiement accepté* : payez avec `4111 1111 1111 1111`. | Page de confirmation avec un numéro unique `CB-AAMMJJ-XXXXXX`, le montant payé et l'adresse. Le panier est vide. Dans `integration/preparation`, un fichier `Preparation_<numéro>_….xml` contient le numéro, les produits et les quantités. Dans `integration/courriels`, un `.eml` est adressé à `amadoutidiane@uqar.ca`. Le stock de la montre passe à 2. |
| 14 | Payez une 2ᵉ commande en saisissant une *nouvelle adresse* à l'étape Livraison. | Commande confirmée à cette adresse, qui est aussi ajoutée au carnet. |
| 15 | *Suivi* : dans Swagger, `POST /api/simulateur/commandes/{numero}/PreparationDebutee`. Après environ 2 s, ouvrez *Mes commandes*. | État « En préparation ». |
| 16 | `POST …/{numero}/CommandeExpediee` avec le corps `{ "numeroSuivi": "PUR7745 1209 3381" }`. | État « Expédiée ». Le détail affiche le numéro de suivi et la date prévue. Un courriel d'avis est créé. |
| 17 | `POST …/{numero}/CommandeLivree`. | État « Livrée ». La commande passe de *Mes commandes* à *Historique*. |
| 18 | *Produits indisponibles* : sur une nouvelle commande contenant la montre et un autre produit, envoyez `PreparationDebutee`, puis `ProduitsIndisponibles` avec `{ "produitsIndisponibles": [2] }`. | Badge « Action requise » et bouton *Indiquer mon choix*. Le courriel indique la date limite (24 h). |
| 19 | Choisissez *Recevoir les autres produits*. | « Votre choix a été transmis », avec le remboursement de la montre taxes incluses (229,94 $). Un fichier `Choix_<numéro>_LivraisonPartielle.xml` est créé dans `integration/preparation`. Remboursement « En cours ». |
| 20 | `POST …/{numero}/RemboursementEffectue`. | Remboursement « Effectué » dans le détail de la commande. |
| 21 | Refaites 18, puis choisissez *Annuler toute la commande* (ou envoyez `CommandeAnnulee`). | État « Annulée ». Remboursement total égal au montant payé. La commande apparaît dans l'historique. |
| 22 | *Messages rejouables* : copiez `serveur/docs/messages-retour/1_PreparationDebutee.xml` dans `integration/retours` en remplaçant `NUMERO`. | Le message est appliqué puis déplacé dans `retours/traites`. Un message invalide va dans `retours/erreurs` avec un fichier `.erreur.txt`. |
| 23 | *Sécurité* : dans Swagger, sans jeton, appelez `GET /api/commandes`. Puis, connecté avec un autre compte, ouvrez l'URL d'une commande du compte de démonstration. | 401, puis « Cette commande est introuvable. » (404). Un client n'accède qu'à ses propres ressources. |

## 7. Dépannage

- **Le client affiche « Le serveur ne répond pas ».** L'API n'est pas démarrée, ou le certificat HTTPS n'est pas approuvé : ouvrez `https://localhost:5001/swagger` une fois dans le navigateur.
- **Erreur SQL au démarrage ou 500 à la connexion.** Vérifiez l'instance et la base dans `DefaultConnection`. Avec F5, le profil fourni accepte le certificat de l'instance locale (`LocalSql__TrustServerCertificate`).
- **Déconnexion après un redémarrage de l'API.** C'est normal en développement : la clé JWT est régénérée à chaque démarrage. Reconnectez-vous.
