using System.Linq;
using AutoMapper;
using ComptoirBoreal.Core.Entities;
using ComptoirBoreal.Core.Modeles;
using ComptoirBoreal.Core.Regles;
using ComptoirBoreal.Core.ValueObjects;
using ComptoirBoreal.WebAPI.Dtos;

namespace ComptoirBoreal.WebAPI
{
    /// <summary>Traduction des objets de Core vers les DTO de la WebAPI (aucun calcul ici : les montants viennent de Core).</summary>
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Categorie, CategorieDto>();
            CreateMap<Produit, ProduitDto>()
                .ForMember(d => d.Disponibilite, o => o.MapFrom(s => s.Disponibilite.ToString()))
                .ForMember(d => d.QuantiteDisponible, o => o.MapFrom(s => s.QuantiteEnStock));

            CreateMap<Client, ClientDto>();
            CreateMap<Adresse, AdresseDto>();
            CreateMap<AdresseLivraison, AdresseDto>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.EstPrincipale, o => o.Ignore());

            CreateMap<InfoModeLivraison, ModeLivraisonDto>()
                .ForMember(d => d.Code, o => o.MapFrom(s => s.Code.ToString()));

            CreateMap<LignePanier, LigneDto>()
                .ForMember(d => d.Nom, o => o.MapFrom(s => s.NomProduit))
                .ForMember(d => d.EstIndisponible, o => o.Ignore());
            CreateMap<LigneCommande, LigneDto>()
                .ForMember(d => d.Nom, o => o.MapFrom(s => s.NomProduit));

            CreateMap<Montants, TaxesDto>()
                .ForMember(d => d.Total, o => o.MapFrom(s => s.TotalTaxes));

            CreateMap<Panier, PanierDto>()
                .ForMember(d => d.Taxes, o => o.MapFrom(s => s.Montants))
                .ForMember(d => d.SousTotal, o => o.MapFrom(s => s.Montants.SousTotal))
                .ForMember(d => d.TotalAvantLivraison, o => o.MapFrom(s => s.Montants.TotalAvantLivraison));

            CreateMap<Recapitulatif, RecapitulatifCommandeDto>()
                .ForMember(d => d.Taxes, o => o.MapFrom(s => s.Montants))
                .ForMember(d => d.SousTotal, o => o.MapFrom(s => s.Montants.SousTotal))
                .ForMember(d => d.FraisLivraison, o => o.MapFrom(s => s.Montants.FraisLivraison))
                .ForMember(d => d.Total, o => o.MapFrom(s => s.Montants.Total));

            CreateMap<ProduitInsuffisant, ProduitInsuffisantDto>();
            CreateMap<VerificationStock, VerificationStockDto>();

            CreateMap<Remboursement, RemboursementDto>()
                .ForMember(d => d.Etat, o => o.MapFrom(s => s.Etat.ToString()));

            CreateMap<Commande, ConfirmationCommandeDto>()
                .ForMember(d => d.Adresse, o => o.MapFrom(s => s.AdresseLivraison))
                .ForMember(d => d.ModeLivraison, o => o.MapFrom(s => s.InfoModeLivraison))
                .ForMember(d => d.CourrielConfirmation, o => o.Ignore());

            CreateMap<Commande, CommandeResumeDto>()
                .ForMember(d => d.Date, o => o.MapFrom(s => s.DateCommande))
                .ForMember(d => d.MontantTotal, o => o.MapFrom(s => s.Total))
                .ForMember(d => d.Etat, o => o.MapFrom(s => s.Etat.ToString()));

            CreateMap<LigneCommande, ProduitIndisponibleDto>()
                .ForMember(d => d.Nom, o => o.MapFrom(s => s.NomProduit))
                .ForMember(d => d.Montant, o => o.MapFrom(s => Tarification.MontantAvecTaxes(s.SousTotal)));

            CreateMap<Commande, CommandeDetailDto>()
                .ForMember(d => d.Date, o => o.MapFrom(s => s.DateCommande))
                .ForMember(d => d.Etat, o => o.MapFrom(s => s.Etat.ToString()))
                .ForMember(d => d.Lignes, o => o.MapFrom(s => s.Lignes.OrderBy(l => l.Id)))
                .ForMember(d => d.Adresse, o => o.MapFrom(s => s.AdresseLivraison))
                .ForMember(d => d.ModeLivraison, o => o.MapFrom(s => s.InfoModeLivraison))
                .ForMember(d => d.Taxes, o => o.MapFrom(s => new TaxesDto { Tps = s.Tps, Tvq = s.Tvq, Total = s.Tps + s.Tvq }))
                .ForMember(d => d.MontantTotal, o => o.MapFrom(s => s.Total))
                .ForMember(d => d.ProduitsIndisponibles, o => o.MapFrom(s => s.LignesIndisponibles))
                .ForMember(d => d.MontantRemboursementPartiel, o => o.MapFrom(s => s.MontantIndisponibles))
                .ForMember(d => d.ChoixClient, o => o.MapFrom(s => s.ChoixClient.HasValue ? s.ChoixClient.Value.ToString() : null));
        }
    }
}
