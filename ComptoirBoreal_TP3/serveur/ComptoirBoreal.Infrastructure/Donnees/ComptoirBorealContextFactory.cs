using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ComptoirBoreal.Infrastructure.Donnees
{
    /// <summary>Utilisée par les outils EF (Add-Migration, Update-Database, Script-Migration).</summary>
    public class ComptoirBorealContextFactory : IDesignTimeDbContextFactory<ComptoirBorealContext>
    {
        public ComptoirBorealContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<ComptoirBorealContext>()
                .UseSqlServer(
                    Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                        ?? ComptoirBorealContext.ChaineParDefaut
                )
                .Options;
            return new ComptoirBorealContext(options);
        }
    }
}
