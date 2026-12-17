using System;
using ComptoirBoreal.Core.Entities;
using ComptoirBoreal.Core.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ComptoirBoreal.Infrastructure.Securite
{
    /// <summary>Hachage PBKDF2 d'ASP.NET Core Identity (même réglage que l'EAISolution).</summary>
    public class ServiceMotDePasse : IServiceMotDePasse
    {
        private readonly PasswordHasher<Client> _hacheur = new PasswordHasher<Client>(
            Options.Create(new PasswordHasherOptions { IterationCount = 210000 })
        );

        public string Hacher(Client client, string motDePasse) => _hacheur.HashPassword(client, motDePasse);

        public bool Verifier(Client client, string motDePasse)
        {
            try
            {
                return _hacheur.VerifyHashedPassword(client, client.MotDePasseHache, motDePasse)
                    != PasswordVerificationResult.Failed;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
