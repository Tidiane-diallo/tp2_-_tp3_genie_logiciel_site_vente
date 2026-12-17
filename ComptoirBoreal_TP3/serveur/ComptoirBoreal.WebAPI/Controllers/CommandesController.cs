using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.Core.Exceptions;
using ComptoirBoreal.Core.Interfaces;
using ComptoirBoreal.Core.Modeles;
using ComptoirBoreal.WebAPI.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComptoirBoreal.WebAPI.Controllers
{
    /// <summary>P8 à P15 : livraison, vérification du stock, récapitulatif, paiement, suivi et choix.</summary>
    [Route("api")]
    public class CommandesController : ControleurClient
    {
        private readonly ICommandeService _commandes;
        private readonly IClientService _clients;
        private readonly IMapper _mapper;

        public CommandesController(ICommandeService commandes, IClientService clients, IMapper mapper)
        {
            _commandes = commandes;
            _clients = clients;
            _mapper = mapper;
        }

        [HttpGet("livraison/modes"), AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<ModeLivraisonDto>), 200)]
        public IActionResult GetModesLivraison() =>
            Ok(_mapper.Map<IEnumerable<ModeLivraisonDto>>(_commandes.GetModesLivraison()));

        /// <summary>409 StockInsuffisant avec la liste des articles à corriger.</summary>
        [HttpPost("commandes/verification-stock")]
        [ProducesResponseType(typeof(VerificationStockDto), 200)]
        public async Task<IActionResult> VerifierStock()
        {
            var verification = await _commandes.VerifierStockAsync(ClientId);
            if (!verification.EstValide)
                throw new StockInsuffisantException(verification.ProduitsInsuffisants);
            return Ok(_mapper.Map<VerificationStockDto>(verification));
        }

        /// <summary>GET /api/commandes/recapitulatif?mode=Express&amp;adresseId=1</summary>
        [HttpGet("commandes/recapitulatif")]
        [ProducesResponseType(typeof(RecapitulatifCommandeDto), 200)]
        public async Task<IActionResult> GetRecapitulatif([FromQuery] ModeLivraison mode, [FromQuery] int adresseId) =>
            Ok(_mapper.Map<RecapitulatifCommandeDto>(await _commandes.GetRecapitulatifAsync(ClientId, mode, adresseId)));

        /// <summary>P10 Paiement : 402 PaiementRefuse (panier conservé), 409 StockInsuffisant, sinon confirmation.</summary>
        [HttpPost("commandes/paiement")]
        [ProducesResponseType(typeof(ConfirmationCommandeDto), 200)]
        public async Task<IActionResult> Payer(PaiementDto dto)
        {
            var c = dto.Carte;
            var commande = await _commandes.PasserCommandeAsync(ClientId, new DemandeCommande(
                dto.AdresseId,
                dto.AdresseId.HasValue ? null : dto.NouvelleAdresse?.VersDonnees(),
                dto.ModeLivraison,
                new CartePaiement(c.Numero, c.Titulaire, c.Expiration, c.Cvc)));
            var confirmation = _mapper.Map<ConfirmationCommandeDto>(commande);
            confirmation.CourrielConfirmation = (await _clients.GetClientAsync(ClientId)).Courriel;
            return Ok(confirmation);
        }

        /// <summary>GET /api/commandes?statut=en-cours (P12) ou ?statut=terminees (P15).</summary>
        [HttpGet("commandes")]
        [ProducesResponseType(typeof(IEnumerable<CommandeResumeDto>), 200)]
        public async Task<IActionResult> GetCommandes([FromQuery] string statut = "en-cours")
        {
            var liste = statut == "terminees"
                ? await _commandes.GetHistoriqueAsync(ClientId)
                : await _commandes.GetCommandesEnCoursAsync(ClientId);
            return Ok(_mapper.Map<IEnumerable<CommandeResumeDto>>(liste));
        }

        [HttpGet("commandes/{numero}")]
        [ProducesResponseType(typeof(CommandeDetailDto), 200)]
        public async Task<IActionResult> GetCommande(string numero) =>
            Ok(_mapper.Map<CommandeDetailDto>(await _commandes.GetCommandeAsync(ClientId, numero)));

        /// <summary>P14 : LivraisonPartielle ou AnnulationComplete, transmis au processus en XML.</summary>
        [HttpPost("commandes/{numero}/choix-indisponibles")]
        [ProducesResponseType(typeof(CommandeDetailDto), 200)]
        public async Task<IActionResult> ChoisirIndisponibles(string numero, ChoixIndisponiblesDto dto) =>
            Ok(_mapper.Map<CommandeDetailDto>(
                await _commandes.ChoisirTraitementIndisponiblesAsync(ClientId, numero, dto.Choix.Value)));
    }
}
