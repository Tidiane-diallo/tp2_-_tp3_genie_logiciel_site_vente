using System;
using System.Collections.Generic;

namespace ComptoirBoreal.WebAPI.Dtos
{
    // DTO renvoyés au client Web. Les noms et la forme sont ceux du prototype du TP2 (src/mocks/donnees.js),
    // pour que les pages React n'aient pas à changer. Les montants arrivent déjà calculés par Core.

    public class CategorieDto
    {
        public int Id { get; set; }
        public string Nom { get; set; }
    }

    public class ProduitDto
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public int CategorieId { get; set; }
        public decimal Prix { get; set; }
        public string ImageUrl { get; set; }
        public string Disponibilite { get; set; }
        public int QuantiteDisponible { get; set; }
        public string Description { get; set; }
    }

    public class ClientDto
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Courriel { get; set; }
        public string Telephone { get; set; }
    }

    public class AdresseDto
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public string Rue { get; set; }
        public string Ville { get; set; }
        public string Province { get; set; }
        public string CodePostal { get; set; }
        public string Pays { get; set; }
        public bool EstPrincipale { get; set; }
    }

    public class ConnexionReponseDto
    {
        public string Jeton { get; set; }
        public ClientDto Client { get; set; }
    }

    public class LigneDto
    {
        public int ProduitId { get; set; }
        public string Nom { get; set; }
        public string ImageUrl { get; set; }
        public decimal PrixUnitaire { get; set; }
        public int Quantite { get; set; }
        public decimal SousTotal { get; set; }
        public bool EstIndisponible { get; set; }
    }

    public class TaxesDto
    {
        public decimal Tps { get; set; }
        public decimal Tvq { get; set; }
        public decimal Total { get; set; }
    }

    public class PanierDto
    {
        public List<LigneDto> Lignes { get; set; }
        public int NombreArticles { get; set; }
        public decimal SousTotal { get; set; }
        public TaxesDto Taxes { get; set; }
        public decimal TotalAvantLivraison { get; set; }
    }

    public class ModeLivraisonDto
    {
        public string Code { get; set; }
        public string Libelle { get; set; }
        public decimal Frais { get; set; }
        public string Delai { get; set; }
    }

    public class RecapitulatifCommandeDto
    {
        public List<LigneDto> Lignes { get; set; }
        public AdresseDto Adresse { get; set; }
        public ModeLivraisonDto ModeLivraison { get; set; }
        public decimal SousTotal { get; set; }
        public TaxesDto Taxes { get; set; }
        public decimal FraisLivraison { get; set; }
        public decimal Total { get; set; }
    }

    public class ProduitInsuffisantDto
    {
        public int ProduitId { get; set; }
        public string Nom { get; set; }
        public int QuantiteDemandee { get; set; }
        public int QuantiteDisponible { get; set; }
    }

    public class VerificationStockDto
    {
        public bool EstValide { get; set; }
        public List<ProduitInsuffisantDto> ProduitsInsuffisants { get; set; }
    }

    public class ConfirmationCommandeDto
    {
        public string Numero { get; set; }
        public decimal MontantPaye { get; set; }
        public AdresseDto Adresse { get; set; }
        public ModeLivraisonDto ModeLivraison { get; set; }
        public string CourrielConfirmation { get; set; }
        public DateTime? DateLivraisonPrevue { get; set; }
    }

    public class RemboursementDto
    {
        public decimal Montant { get; set; }
        public string Etat { get; set; }
        public string Motif { get; set; }
    }

    public class CommandeResumeDto
    {
        public string Numero { get; set; }
        public DateTime Date { get; set; }
        public decimal MontantTotal { get; set; }
        public string Etat { get; set; }
        public bool ActionRequise { get; set; }
        public RemboursementDto Remboursement { get; set; }
    }

    public class ProduitIndisponibleDto
    {
        public int ProduitId { get; set; }
        public string Nom { get; set; }
        public int Quantite { get; set; }
        public decimal Montant { get; set; }
    }

    public class CommandeDetailDto
    {
        public string Numero { get; set; }
        public DateTime Date { get; set; }
        public string Etat { get; set; }
        public List<LigneDto> Lignes { get; set; }
        public AdresseDto Adresse { get; set; }
        public ModeLivraisonDto ModeLivraison { get; set; }
        public decimal SousTotal { get; set; }
        public TaxesDto Taxes { get; set; }
        public decimal FraisLivraison { get; set; }
        public decimal MontantTotal { get; set; }
        public decimal MontantPaye { get; set; }
        public string NumeroSuivi { get; set; }
        public DateTime? DateLivraisonPrevue { get; set; }
        public bool ActionRequise { get; set; }
        public DateTime? DateLimiteReponse { get; set; }
        public List<ProduitIndisponibleDto> ProduitsIndisponibles { get; set; }
        public decimal MontantRemboursementPartiel { get; set; }
        public string ChoixClient { get; set; }
        public RemboursementDto Remboursement { get; set; }
    }
}
