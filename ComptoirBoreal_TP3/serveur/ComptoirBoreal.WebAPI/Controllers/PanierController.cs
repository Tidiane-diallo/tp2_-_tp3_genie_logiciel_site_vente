using System.Threading.Tasks;
using AutoMapper;
using ComptoirBoreal.Core.Entities;
using ComptoirBoreal.Core.Interfaces;
using ComptoirBoreal.WebAPI.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace ComptoirBoreal.WebAPI.Controllers
{
    /// <summary>P7 Panier. Chaque opération renvoie le panier à jour, montants calculés par Core.</summary>
    [Route("api/panier")]
    public class PanierController : ControleurClient
    {
        private readonly IPanierService _paniers;
        private readonly IMapper _mapper;

        public PanierController(IPanierService paniers, IMapper mapper)
        {
            _paniers = paniers;
            _mapper = mapper;
        }

        private PanierDto Dto(Panier panier) => _mapper.Map<PanierDto>(panier);

        [HttpGet]
        [ProducesResponseType(typeof(PanierDto), 200)]
        public async Task<IActionResult> GetPanier() => Ok(Dto(await _paniers.GetPanierAsync(ClientId)));

        [HttpPost("lignes")]
        [ProducesResponseType(typeof(PanierDto), 200)]
        public async Task<IActionResult> Ajouter(AjoutPanierDto dto) =>
            Ok(Dto(await _paniers.AjouterProduitAsync(ClientId, dto.ProduitId, dto.Quantite)));

        [HttpPut("lignes/{produitId:int:min(1)}")]
        [ProducesResponseType(typeof(PanierDto), 200)]
        public async Task<IActionResult> ModifierQuantite(int produitId, QuantiteDto dto) =>
            Ok(Dto(await _paniers.ModifierQuantiteAsync(ClientId, produitId, dto.Quantite)));

        [HttpDelete("lignes/{produitId:int:min(1)}")]
        [ProducesResponseType(typeof(PanierDto), 200)]
        public async Task<IActionResult> Retirer(int produitId) =>
            Ok(Dto(await _paniers.RetirerProduitAsync(ClientId, produitId)));

        [HttpDelete]
        [ProducesResponseType(typeof(PanierDto), 200)]
        public async Task<IActionResult> Vider() => Ok(Dto(await _paniers.ViderAsync(ClientId)));
    }
}
