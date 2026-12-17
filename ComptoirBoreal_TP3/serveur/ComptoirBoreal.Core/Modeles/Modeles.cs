using System;
using System.Collections.Generic;
using ComptoirBoreal.Core.Entities;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.Core.Regles;
using ComptoirBoreal.Core.ValueObjects;

namespace ComptoirBoreal.Core.Modeles
{
    // Objets d'échange entre la présentation et les cas d'utilisation de Core.
    // Ce ne sont pas des DTO HTTP : la WebAPI les traduit vers ses propres DTO.

    public sealed record DonneesAdresse(
        string Libelle,
        string Rue,
        string Ville,
        string Province,
        string CodePostal,
        string Pays
    );

    public sealed record InscriptionClient(
        string Nom,
        string Courriel,
        string MotDePasse,
        string Telephone,
        DonneesAdresse AdressePrincipale
    );

    public sealed record ProduitInsuffisant(
        int ProduitId,
        string Nom,
        int QuantiteDemandee,
        int QuantiteDisponible
    );

    public sealed record VerificationStock(bool EstValide, IReadOnlyList<ProduitInsuffisant> ProduitsInsuffisants);

    public sealed record Recapitulatif(
        IReadOnlyCollection<LignePanier> Lignes,
        AdresseLivraison Adresse,
        InfoModeLivraison ModeLivraison,
        Montants Montants
    );

    /// <summary>Carte de débit ou de crédit fictive. Elle n'est jamais enregistrée en base.</summary>
    public sealed record CartePaiement(string Numero, string Titulaire, string Expiration, string Cvc);

    public sealed record DemandeCommande(
        int? AdresseId,
        DonneesAdresse NouvelleAdresse,
        ModeLivraison Mode,
        CartePaiement Carte
    );

    public sealed record DemandePaiement(string ReferenceCommande, decimal Montant, CartePaiement Carte);

    public sealed record ResultatPaiement(bool EstAccepte, string Reference, string Motif, string CarteMasquee)
    {
        public static ResultatPaiement Accepte(string reference, string carteMasquee) =>
            new(true, reference, null, carteMasquee);

        public static ResultatPaiement Refuse(string motif) => new(false, null, motif, null);
    }

    /// <summary>Message reçu du processus de préparation et de livraison, associé à une commande par son numéro.</summary>
    public sealed record RetourProcessus(
        string NumeroCommande,
        TypeRetourProcessus Type,
        IReadOnlyList<int> ProduitsIndisponibles = null,
        string NumeroSuivi = null,
        DateTime? DateLivraisonPrevue = null,
        DateTime? DateLimiteReponse = null,
        string Motif = null
    );
}
