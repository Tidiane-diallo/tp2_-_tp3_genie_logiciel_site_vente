using System.Threading.Tasks;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.Core.Modeles;
using ComptoirBoreal.Infrastructure.Integration;
using ComptoirBoreal.WebAPI.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace ComptoirBoreal.WebAPI.Controllers
{
    /// <summary>
    /// Outil de démonstration (Swagger) : joue le rôle de l'entrepôt et du transporteur.
    /// Il ne modifie pas la commande lui-même : il dépose un message XML dans le dossier des retours,
    /// que SurveillanceRetoursProcessus applique ensuite comme un vrai message du processus.
    /// Actif seulement si Integration:SimulateurActif = true.
    /// </summary>
    [AllowAnonymous, ApiController, Route("api/simulateur")]
    public class SimulateurController : ControllerBase
    {
        private readonly SimulateurProcessus _simulateur;
        private readonly IConfiguration _config;

        public SimulateurController(SimulateurProcessus simulateur, IConfiguration config)
        {
            _simulateur = simulateur;
            _config = config;
        }

        /// <summary>
        /// Exemples : POST /api/simulateur/commandes/CB-261217-A1B2C3/PreparationDebutee
        /// puis ProduitsIndisponibles avec { "produitsIndisponibles": [2] },
        /// CommandeExpediee avec { "numeroSuivi": "PUR7745 1209 3381" }, CommandeLivree, RemboursementEffectue.
        /// </summary>
        [HttpPost("commandes/{numero}/{type}")]
        [ProducesResponseType(202)]
        public async Task<IActionResult> Deposer(
            string numero,
            TypeRetourProcessus type,
            [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] RetourSimuleDto dto = null)
        {
            if (!_config.GetValue<bool>("Integration:SimulateurActif"))
                return NotFound();
            var fichier = await _simulateur.DeposerRetourAsync(new RetourProcessus(
                numero, type, dto?.ProduitsIndisponibles, dto?.NumeroSuivi, dto?.DateLivraisonPrevue, null, dto?.Motif));
            return Accepted(new { message = "Message déposé dans le dossier des retours.", fichier });
        }
    }
}
