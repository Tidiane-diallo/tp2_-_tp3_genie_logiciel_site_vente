using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.Core.Modeles;
using ComptoirBoreal.Core.Services;

namespace ComptoirBoreal.WebAPI.Dtos
{
    // DTO reçus du client Web. Les annotations filtrent les saisies évidentes (400);
    // les règles métier restent dans Core.

    public class ConnexionDto
    {
        [Required(ErrorMessage = "Le courriel est obligatoire.")]
        public string Courriel { get; set; }

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        public string MotDePasse { get; set; }
    }

    public class AdresseSaisieDto
    {
        [StringLength(60)]
        public string Libelle { get; set; }

        [Required(ErrorMessage = "La rue est obligatoire."), StringLength(200)]
        public string Rue { get; set; }

        [Required(ErrorMessage = "La ville est obligatoire."), StringLength(100)]
        public string Ville { get; set; }

        [StringLength(60)]
        public string Province { get; set; }

        [Required(ErrorMessage = "Le code postal est obligatoire."), StringLength(20)]
        public string CodePostal { get; set; }

        [StringLength(60)]
        public string Pays { get; set; }

        public DonneesAdresse VersDonnees() => new(Libelle, Rue, Ville, Province, CodePostal, Pays);
    }

    public class InscriptionDto
    {
        [Required(ErrorMessage = "Le nom est obligatoire."), StringLength(120)]
        public string Nom { get; set; }

        [Required(ErrorMessage = "Le courriel est obligatoire."), EmailAddress(ErrorMessage = "Adresse courriel invalide."), StringLength(254)]
        public string Courriel { get; set; }

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [StringLength(ClientService.LongueurMaximaleMotDePasse, MinimumLength = ClientService.LongueurMinimaleMotDePasse,
            ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
        public string MotDePasse { get; set; }

        [Required(ErrorMessage = "Le téléphone est obligatoire."), StringLength(30)]
        public string Telephone { get; set; }

        [Required(ErrorMessage = "L'adresse principale est obligatoire.")]
        public AdresseSaisieDto Adresse { get; set; }
    }

    public class ModifierProfilDto
    {
        [Required(ErrorMessage = "Le nom est obligatoire."), StringLength(120)]
        public string Nom { get; set; }

        [Required(ErrorMessage = "Le téléphone est obligatoire."), StringLength(30)]
        public string Telephone { get; set; }
    }

    public class AjoutPanierDto
    {
        [Range(1, int.MaxValue)]
        public int ProduitId { get; set; }

        [Range(1, 99, ErrorMessage = "La quantité doit être comprise entre 1 et 99.")]
        public int Quantite { get; set; } = 1;
    }

    public class QuantiteDto
    {
        [Range(1, 99, ErrorMessage = "La quantité doit être comprise entre 1 et 99.")]
        public int Quantite { get; set; }
    }

    public class CarteDto
    {
        [Required(ErrorMessage = "Le numéro de carte est obligatoire.")]
        public string Numero { get; set; }

        [Required(ErrorMessage = "Le nom du titulaire est obligatoire.")]
        public string Titulaire { get; set; }

        [Required(ErrorMessage = "La date d'expiration est obligatoire.")]
        public string Expiration { get; set; }

        [Required(ErrorMessage = "Le code de sécurité est obligatoire.")]
        public string Cvc { get; set; }
    }

    /// <summary>Adresse enregistrée (AdresseId) ou nouvelle adresse saisie, mode de livraison et carte fictive.</summary>
    public class PaiementDto
    {
        public int? AdresseId { get; set; }
        public AdresseSaisieDto NouvelleAdresse { get; set; }
        public ModeLivraison ModeLivraison { get; set; } = ModeLivraison.Standard;

        [Required(ErrorMessage = "Les informations de la carte sont obligatoires.")]
        public CarteDto Carte { get; set; }
    }

    public class ChoixIndisponiblesDto
    {
        [Required]
        public ChoixIndisponibles? Choix { get; set; }
    }

    /// <summary>Message de retour simulé (outil de démonstration du processus).</summary>
    public class RetourSimuleDto
    {
        public List<int> ProduitsIndisponibles { get; set; }
        public string NumeroSuivi { get; set; }
        public DateTime? DateLivraisonPrevue { get; set; }
        public string Motif { get; set; }
    }
}
