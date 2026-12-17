using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComptoirBoreal.WebAPI.Controllers
{
    /// <summary>
    /// Base des contrôleurs protégés : l'identité du client vient uniquement du jeton JWT,
    /// jamais d'un identifiant transmis dans l'URL ou le corps de la requête.
    /// </summary>
    [Authorize, ApiController]
    public abstract class ControleurClient : ControllerBase
    {
        protected int ClientId =>
            int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) && id > 0
                ? id
                : throw new System.UnauthorizedAccessException("Jeton sans identifiant de client.");
    }
}
