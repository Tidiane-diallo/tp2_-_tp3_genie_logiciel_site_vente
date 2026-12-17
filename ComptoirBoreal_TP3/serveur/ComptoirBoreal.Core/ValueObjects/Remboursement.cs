using System;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.SharedKernel;

namespace ComptoirBoreal.Core.ValueObjects
{
    /// <summary>Remboursement partiel (livraison partielle) ou total (annulation).</summary>
    public sealed class Remboursement : ValueObject
    {
        public decimal Montant { get; private set; }
        public EtatRemboursement Etat { get; private set; }
        public string Motif { get; private set; }

        private Remboursement() { } // EF Core

        public Remboursement(decimal montant, EtatRemboursement etat, string motif)
        {
            if (montant < 0)
                throw new ArgumentOutOfRangeException(nameof(montant));
            Montant = montant;
            Etat = etat;
            Motif = motif ?? string.Empty;
        }

        public Remboursement Effectuer() => new(Montant, EtatRemboursement.Effectue, Motif);
    }
}
