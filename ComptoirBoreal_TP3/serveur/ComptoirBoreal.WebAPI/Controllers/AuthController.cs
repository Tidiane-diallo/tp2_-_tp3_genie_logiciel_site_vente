using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.Tasks;
using AutoMapper;
using ComptoirBoreal.Core.Interfaces;
using ComptoirBoreal.WebAPI.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ComptoirBoreal.WebAPI.Controllers
{
    /// <summary>P2 Connexion : POST /api/auth/connexion → jeton JWT.</summary>
    [Route("api/auth"), AllowAnonymous, ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IClientService _clients;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly SigningCredentials _signature;

        public AuthController(IClientService clients, IMapper mapper, IConfiguration config, SigningCredentials signature)
        {
            _clients = clients;
            _mapper = mapper;
            _config = config;
            _signature = signature;
        }

        [HttpPost("connexion")]
        [ProducesResponseType(typeof(ConnexionReponseDto), 200)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> Connexion(ConnexionDto dto)
        {
            var client = await _clients.AuthentifierAsync(dto.Courriel, dto.MotDePasse);
            if (client == null)
                return Unauthorized(ReponsesErreur.Creer(
                    401, "IdentifiantsInvalides", "Courriel ou mot de passe incorrect.", null, HttpContext.TraceIdentifier));
            return Ok(new ConnexionReponseDto { Jeton = CreerJeton(client.Id, client.Courriel), Client = _mapper.Map<ClientDto>(client) });
        }

        /// <summary>Le jeton est sans état côté serveur : la déconnexion consiste à l'oublier côté client.</summary>
        [HttpPost("deconnexion")]
        [ProducesResponseType(204)]
        public IActionResult Deconnexion() => NoContent();

        private string CreerJeton(int clientId, string courriel)
        {
            var descripteur = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, clientId.ToString()),
                    new Claim(ClaimTypes.Name, courriel),
                }),
                Expires = DateTime.UtcNow.AddHours(8),
                Issuer = _config["AppSettings:Issuer"],
                Audience = _config["AppSettings:Audience"],
                SigningCredentials = _signature,
            };
            var gestionnaire = new JwtSecurityTokenHandler();
            return gestionnaire.WriteToken(gestionnaire.CreateToken(descripteur));
        }
    }
}
