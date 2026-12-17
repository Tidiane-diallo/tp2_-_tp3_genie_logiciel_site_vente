using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using ComptoirBoreal.Core.Interfaces;
using ComptoirBoreal.Core.Modeles;
using ComptoirBoreal.WebAPI.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComptoirBoreal.WebAPI.Controllers
{
    /// <summary>P1 Inscription, P3 Mon profil, P4 Mes adresses.</summary>
    [Route("api/clients")]
    public class ClientsController : ControleurClient
    {
        private readonly IClientService _clients;
        private readonly IMapper _mapper;

        public ClientsController(IClientService clients, IMapper mapper)
        {
            _clients = clients;
            _mapper = mapper;
        }

        /// <summary>Créer un compte (profil + adresse principale). 409 CourrielDejaUtilise.</summary>
        [HttpPost, AllowAnonymous]
        [ProducesResponseType(typeof(ClientDto), 201)]
        public async Task<IActionResult> Inscrire(InscriptionDto dto)
        {
            var client = await _clients.InscrireAsync(new InscriptionClient(
                dto.Nom, dto.Courriel, dto.MotDePasse, dto.Telephone, dto.Adresse.VersDonnees()));
            return Created("/api/clients/moi", _mapper.Map<ClientDto>(client));
        }

        [HttpGet("moi")]
        [ProducesResponseType(typeof(ClientDto), 200)]
        public async Task<IActionResult> GetProfil() =>
            Ok(_mapper.Map<ClientDto>(await _clients.GetClientAsync(ClientId)));

        [HttpPut("moi")]
        [ProducesResponseType(typeof(ClientDto), 200)]
        public async Task<IActionResult> ModifierProfil(ModifierProfilDto dto) =>
            Ok(_mapper.Map<ClientDto>(await _clients.ModifierProfilAsync(ClientId, dto.Nom, dto.Telephone)));

        [HttpGet("moi/adresses")]
        [ProducesResponseType(typeof(IEnumerable<AdresseDto>), 200)]
        public async Task<IActionResult> GetAdresses()
        {
            var client = await _clients.GetClientAsync(ClientId);
            return Ok(_mapper.Map<IEnumerable<AdresseDto>>(
                client.Adresses.OrderByDescending(a => a.EstPrincipale).ThenBy(a => a.Id)));
        }

        [HttpPost("moi/adresses")]
        [ProducesResponseType(typeof(AdresseDto), 200)]
        public async Task<IActionResult> AjouterAdresse(AdresseSaisieDto dto) =>
            Ok(_mapper.Map<AdresseDto>(await _clients.AjouterAdresseAsync(ClientId, dto.VersDonnees())));

        [HttpPut("moi/adresses/{id:int:min(1)}")]
        [ProducesResponseType(typeof(AdresseDto), 200)]
        public async Task<IActionResult> ModifierAdresse(int id, AdresseSaisieDto dto) =>
            Ok(_mapper.Map<AdresseDto>(await _clients.ModifierAdresseAsync(ClientId, id, dto.VersDonnees())));

        [HttpDelete("moi/adresses/{id:int:min(1)}")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> SupprimerAdresse(int id)
        {
            await _clients.SupprimerAdresseAsync(ClientId, id);
            return NoContent();
        }

        [HttpPut("moi/adresses/{id:int:min(1)}/principale")]
        [ProducesResponseType(typeof(AdresseDto), 200)]
        public async Task<IActionResult> DefinirPrincipale(int id) =>
            Ok(_mapper.Map<AdresseDto>(await _clients.DefinirAdressePrincipaleAsync(ClientId, id)));
    }
}
