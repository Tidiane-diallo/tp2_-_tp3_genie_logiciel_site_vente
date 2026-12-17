using System;
using System.Collections.Generic;
using ComptoirBoreal.Core.Modeles;

namespace ComptoirBoreal.Core.Exceptions
{
    /// <summary>
    /// Violation d'une règle métier. Le code (ex. « PaiementRefuse ») est renvoyé tel quel au client Web;
    /// la WebAPI choisit le statut HTTP selon le type d'exception. Core ne connaît pas HTTP.
    /// </summary>
    public abstract class ExceptionMetier : InvalidOperationException
    {
        protected ExceptionMetier(string code, string message)
            : base(message)
        {
            Code = code;
        }

        public string Code { get; }
    }

    /// <summary>Opération incompatible avec l'état actuel d'un agrégat (HTTP 409).</summary>
    public class ConflitOperationException : ExceptionMetier
    {
        public ConflitOperationException(string message, string code = "ConflitOperation")
            : base(code, message) { }
    }

    public class CourrielDejaUtiliseException : ConflitOperationException
    {
        public CourrielDejaUtiliseException()
            : base("Cette adresse courriel est déjà associée à un compte.", "CourrielDejaUtilise") { }
    }

    public class StockInsuffisantException : ConflitOperationException
    {
        public StockInsuffisantException(IReadOnlyList<ProduitInsuffisant> produits)
            : base(
                "Certains produits ne sont plus disponibles dans les quantités demandées.",
                "StockInsuffisant"
            )
        {
            ProduitsInsuffisants = produits;
        }

        public IReadOnlyList<ProduitInsuffisant> ProduitsInsuffisants { get; }
    }

    /// <summary>Refus du service de paiement (HTTP 402). Le panier est conservé.</summary>
    public class PaiementRefuseException : ExceptionMetier
    {
        public PaiementRefuseException(string motif)
            : base("PaiementRefuse", motif) { }
    }

    /// <summary>Ressource absente ou n'appartenant pas au client (HTTP 404).</summary>
    public class IntrouvableException : ExceptionMetier
    {
        public IntrouvableException(string code, string message)
            : base(code, message) { }
    }
}
