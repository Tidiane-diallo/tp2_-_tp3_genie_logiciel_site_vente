using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ComptoirBoreal.Core.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ComptoirBoreal.WebAPI
{
    /// <summary>
    /// Traduction des résultats de Core en réponses HTTP (application/problem+json).
    /// Chaque réponse porte un « code » stable que le client Web affiche ou interprète :
    /// CourrielDejaUtilise (409), IdentifiantsInvalides (401), StockInsuffisant (409),
    /// PaiementRefuse (402), ProduitIntrouvable / CommandeIntrouvable (404), SaisieInvalide (400).
    /// </summary>
    public static class ReponsesErreur
    {
        public static ProblemDetails Creer(int statut, string code, string message, object details = null, string traceId = null)
        {
            var probleme = new ProblemDetails
            {
                Status = statut,
                Title = code,
                Detail = message,
            };
            probleme.Extensions["code"] = code;
            if (details != null)
                probleme.Extensions["details"] = details;
            if (traceId != null)
                probleme.Extensions["traceId"] = traceId;
            return probleme;
        }

        public static ProblemDetails Depuis(Exception erreur, string traceId)
        {
            switch (erreur)
            {
                case StockInsuffisantException stock:
                    return Creer(409, stock.Code, stock.Message, stock.ProduitsInsuffisants, traceId);
                case PaiementRefuseException refus:
                    return Creer(402, refus.Code, refus.Message, null, traceId);
                case IntrouvableException introuvable:
                    return Creer(404, introuvable.Code, introuvable.Message, null, traceId);
                case ConflitOperationException conflit:
                    return Creer(409, conflit.Code, conflit.Message, null, traceId);
                case DbUpdateConcurrencyException:
                    return Creer(409, "ConflitConcurrence",
                        "Les données ont été modifiées entre-temps. Rechargez la page et réessayez.", null, traceId);
                case DbUpdateException db when db.InnerException is SqlException sql && (sql.Number == 2601 || sql.Number == 2627):
                    return Creer(409, "Doublon", "Cette valeur existe déjà.", null, traceId);
                case UnauthorizedAccessException:
                    return Creer(401, "NonAuthentifie", "Votre session a expiré. Reconnectez-vous.", null, traceId);
                case ArgumentException:
                case OverflowException:
                    return Creer(400, "SaisieInvalide", erreur.Message, null, traceId);
                case IOException:
                    return Creer(503, "ServiceExterneIndisponible",
                        "Un service externe (transmission XML ou courriel) est indisponible. Réessayez.", null, traceId);
                default:
                    return Creer(500, "ErreurServeur", "Une erreur inattendue est survenue.", null, traceId);
            }
        }

        /// <summary>Erreurs de validation des DTO (annotations) : 400 avec le premier message lisible.</summary>
        public static IActionResult Validation(ActionContext contexte)
        {
            var erreurs = contexte.ModelState
                .Where(e => e.Value.Errors.Count > 0)
                .ToDictionary(e => e.Key, e => e.Value.Errors.Select(x => MessageFrancais(e.Key, x.ErrorMessage)).ToArray());
            // Une valeur de mode invalide (ex. ?mode=Gratuit) est signalée en priorité, avec un message clair.
            var premier = erreurs.Where(e => EstChampMode(e.Key)).SelectMany(e => e.Value).FirstOrDefault()
                ?? erreurs.Values.SelectMany(x => x).FirstOrDefault(m => !string.IsNullOrWhiteSpace(m))
                ?? "Certains champs sont invalides.";
            var probleme = Creer(400, "SaisieInvalide", premier, erreurs, contexte.HttpContext.TraceIdentifier);
            return new ObjectResult(probleme) { StatusCode = 400, ContentTypes = { "application/problem+json" } };
        }

        private static bool EstChampMode(string cle) =>
            cle != null && (cle.Equals("mode", StringComparison.OrdinalIgnoreCase)
                || cle.EndsWith("modeLivraison", StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Les messages de liaison de modèle d'ASP.NET Core (« The value 'Gratuit' is not valid. »,
        /// erreurs de conversion JSON…) sont en anglais : ils sont remplacés par un message en français.
        /// Les messages des annotations des DTO, déjà en français, sont conservés.
        /// </summary>
        public static string MessageFrancais(string cle, string message)
        {
            if (EstChampMode(cle))
                return "Mode de livraison invalide.";
            var technique = string.IsNullOrWhiteSpace(message)
                || message.StartsWith("The ", StringComparison.Ordinal)
                || message.StartsWith("A ", StringComparison.Ordinal)
                || message.StartsWith("'", StringComparison.Ordinal);
            if (!technique)
                return message;
            var champ = string.IsNullOrWhiteSpace(cle) ? null : cle.TrimStart('$', '.');
            return champ == null ? "Certains champs sont invalides." : $"La valeur du champ « {champ} » est invalide.";
        }
    }
}
