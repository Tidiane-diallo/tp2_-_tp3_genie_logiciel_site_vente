using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using ComptoirBoreal.Core.Interfaces;
using ComptoirBoreal.WebAPI.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComptoirBoreal.WebAPI.Controllers
{
    /// <summary>P5 Catalogue (recherche, filtre) et P6 Détail produit. Accès public.</summary>
    [AllowAnonymous, ApiController, Route("api")]
    public class ProduitsController : ControllerBase
    {
        private readonly ICatalogueService _catalogue;
        private readonly IMapper _mapper;

        public ProduitsController(ICatalogueService catalogue, IMapper mapper)
        {
            _catalogue = catalogue;
            _mapper = mapper;
        }

        [HttpGet("categories")]
        [ProducesResponseType(typeof(IEnumerable<CategorieDto>), 200)]
        public async Task<IActionResult> GetCategories() =>
            Ok(_mapper.Map<IEnumerable<CategorieDto>>(await _catalogue.GetCategoriesAsync()));

        /// <summary>GET /api/produits?q=casque&amp;categorie=1</summary>
        [HttpGet("produits")]
        [ProducesResponseType(typeof(IEnumerable<ProduitDto>), 200)]
        public async Task<IActionResult> Rechercher([FromQuery] string q, [FromQuery] int? categorie) =>
            Ok(_mapper.Map<IEnumerable<ProduitDto>>(await _catalogue.RechercherAsync(q, categorie)));

        [HttpGet("produits/{id:int:min(1)}")]
        [ProducesResponseType(typeof(ProduitDto), 200)]
        public async Task<IActionResult> GetProduit(int id) =>
            Ok(_mapper.Map<ProduitDto>(await _catalogue.GetProduitAsync(id)));
    }
}
