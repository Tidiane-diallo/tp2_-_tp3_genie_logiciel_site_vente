using System.Threading.Tasks;
using ComptoirBoreal.Core.Entities;
using ComptoirBoreal.Core.Enums;
using ComptoirBoreal.Core.Modeles;

namespace ComptoirBoreal.Core.Interfaces
{
    // Ports vers les participants externes du processus (TP1).
    // Core les utilise sans connaître leur réalisation (fichiers, simulateurs, BizTalk…).

    public interface IServiceMotDePasse
    {
        string Hacher(Client client, string motDePasse);
        bool Verifier(Client client, string motDePasse);
    }

    /// <summary>Participant « Service de paiement ».</summary>
    public interface IServicePaiement
    {
        Task<ResultatPaiement> AutoriserAsync(DemandePaiement demande);
    }

    /// <summary>Envoi des courriels au client.</summary>
    public interface IServiceCourriel
    {
        Task EnvoyerAsync(string destinataire, string sujet, string corps);
    }

    /// <summary>Transmission vers le processus de préparation (entrepôt) au format XML.</summary>
    public interface IServicePublicationXml
    {
        Task PublierPreparationAsync(Commande commande);
        Task PublierChoixIndisponiblesAsync(Commande commande, ChoixIndisponibles choix);
    }
}
