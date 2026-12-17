namespace ComptoirBoreal.Core.Enums
{
    /// <summary>États de la commande (section 4.1 du TP1).</summary>
    public enum EtatCommande
    {
        Confirmee,
        EnPreparation,
        Expediee,
        Livree,
        Annulee,
    }

    /// <summary>Disponibilité affichée sur la fiche produit.</summary>
    public enum Disponibilite
    {
        EnStock,
        StockLimite,
        Rupture,
    }

    public enum ModeLivraison
    {
        Standard,
        Express,
    }

    public enum EtatRemboursement
    {
        EnCours,
        Effectue,
    }

    /// <summary>Décision du client lorsque l'entrepôt signale des produits indisponibles.</summary>
    public enum ChoixIndisponibles
    {
        LivraisonPartielle,
        AnnulationComplete,
    }

    /// <summary>Messages renvoyés par le processus de préparation et de livraison (section 4.2 du TP1).</summary>
    public enum TypeRetourProcessus
    {
        PreparationDebutee,
        ProduitsIndisponibles,
        CommandeExpediee,
        CommandeLivree,
        CommandeAnnulee,
        RemboursementEffectue,
    }
}
