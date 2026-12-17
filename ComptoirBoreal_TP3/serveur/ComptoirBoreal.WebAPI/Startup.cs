using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ComptoirBoreal.Core.Interfaces;
using ComptoirBoreal.Core.Services;
using ComptoirBoreal.Infrastructure.Donnees;
using ComptoirBoreal.Infrastructure.Integration;
using ComptoirBoreal.Infrastructure.Securite;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace ComptoirBoreal.WebAPI
{
    /// <summary>
    /// Racine de composition : c'est le seul endroit qui connaît à la fois Core et Infrastructure.
    /// Les implémentations concrètes y sont assemblées et injectées au démarrage de l'hôte.
    /// </summary>
    public class Startup
    {
        private readonly IWebHostEnvironment _environnement;

        public Startup(IConfiguration configuration, IWebHostEnvironment environnement)
        {
            Configuration = configuration;
            _environnement = environnement;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            // ---------- Clé de signature JWT (même politique que l'EAISolution) ----------
            var token = Configuration["AppSettings:Token"];
            byte[] cle;
            if (string.IsNullOrWhiteSpace(token) && _environnement.IsDevelopment())
                cle = RandomNumberGenerator.GetBytes(64); // clé de séance : un redémarrage invalide les jetons
            else
            {
                if (string.IsNullOrWhiteSpace(token) || Encoding.UTF8.GetByteCount(token) < 64)
                    throw new InvalidOperationException("Configurez AppSettings__Token avec au moins 64 octets UTF-8.");
                cle = Encoding.UTF8.GetBytes(token);
            }
            var cleSignature = new SymmetricSecurityKey(cle);
            services.AddSingleton(new SigningCredentials(cleSignature, SecurityAlgorithms.HmacSha512Signature));

            if (string.IsNullOrWhiteSpace(Configuration["AppSettings:Issuer"])
                || string.IsNullOrWhiteSpace(Configuration["AppSettings:Audience"])
                || string.IsNullOrWhiteSpace(Configuration.GetConnectionString("DefaultConnection")))
                throw new InvalidOperationException("L'émetteur, l'audience et la chaîne de connexion doivent être configurés.");

            // ---------- Présentation ----------
            services
                .AddControllers()
                .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
                .ConfigureApiBehaviorOptions(o => o.InvalidModelStateResponseFactory = ReponsesErreur.Validation);
            services.AddAuthorization();
            services.AddSwaggerGen(o =>
            {
                o.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Comptoir Boréal — Web API", Version = "v1" });
                o.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                });
                o.OperationFilter<OpenApiContractFilter>();
                o.SchemaFilter<PasswordSchemaFilter>();
            });
            services.AddCors(o => o.AddPolicy("Frontend", p => p
                .WithOrigins(Configuration.GetSection("Cors:Origins").Get<string[]>() ?? new[] { "http://localhost:5173" })
                .AllowAnyMethod()
                .AllowAnyHeader()));
            services.AddAutoMapper(cfg => cfg.LicenseKey = Configuration["AutoMapper:LicenseKey"], typeof(AutoMapperProfiles).Assembly);

            // ---------- Infrastructure : persistance SQL Server ----------
            var connexion = Configuration.GetConnectionString("DefaultConnection");
            if (_environnement.IsDevelopment() && Configuration.GetValue<bool>("LocalSql:TrustServerCertificate"))
            {
                var sql = new SqlConnectionStringBuilder(connexion);
                var hote = sql.DataSource.Split('\\')[0];
                if ((hote == "." || hote == "(local)" || string.Equals(hote, "localhost", StringComparison.OrdinalIgnoreCase))
                    && !sql.ShouldSerialize("TrustServerCertificate"))
                {
                    // Le profil de laboratoire accepte le certificat de l'instance locale.
                    sql.TrustServerCertificate = true;
                    connexion = sql.ConnectionString;
                }
            }
            services.AddDbContext<ComptoirBorealContext>(o => o.UseSqlServer(connexion));
            services.AddScoped<IClientRepository, ClientRepository>();
            services.AddScoped<ICategorieRepository, CategorieRepository>();
            services.AddScoped<IProduitRepository, ProduitRepository>();
            services.AddScoped<IPanierRepository, PanierRepository>();
            services.AddScoped<ICommandeRepository, CommandeRepository>();

            // ---------- Infrastructure : participants externes (simulés) ----------
            services.Configure<OptionsIntegration>(Configuration.GetSection(OptionsIntegration.Section));
            services.AddScoped<IServiceMotDePasse, ServiceMotDePasse>();
            services.AddScoped<IServicePaiement, ServicePaiementSimule>();
            services.AddScoped<IServiceCourriel, ServiceCourrielFichier>();
            services.AddScoped<IServicePublicationXml, ServicePublicationXml>();
            services.AddSingleton<SimulateurProcessus>();
            services.AddHostedService<SurveillanceRetoursProcessus>();

            // ---------- Core : cas d'utilisation ----------
            services.AddScoped<IClientService, ClientService>();
            services.AddScoped<ICatalogueService, CatalogueService>();
            services.AddScoped<IPanierService, PanierService>();
            services.AddScoped<ICommandeService, CommandeService>();
            services.AddScoped<ISuiviCommandeService, SuiviCommandeService>();

            // ---------- Authentification ----------
            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = cleSignature,
                    ValidateIssuer = true,
                    ValidIssuer = Configuration["AppSettings:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = Configuration["AppSettings:Audience"],
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha512 },
                });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILogger<Startup> journal)
        {
            app.UseExceptionHandler(new ExceptionHandlerOptions
            {
                AllowStatusCode404Response = true,
                ExceptionHandler = async contexte =>
                {
                    var erreur = contexte.Features.Get<IExceptionHandlerFeature>()?.Error;
                    var probleme = ReponsesErreur.Depuis(erreur, contexte.TraceIdentifier);
                    if (probleme.Status >= 500)
                        journal.LogError(erreur, "Échec de la requête. Trace {TraceId}", contexte.TraceIdentifier);
                    else
                        journal.LogInformation("Requête refusée ({Code}) : {Message}", probleme.Extensions["code"], erreur?.Message);
                    contexte.Response.StatusCode = probleme.Status ?? 500;
                    contexte.Response.ContentType = "application/problem+json";
                    await contexte.Response.WriteAsync(JsonSerializer.Serialize(probleme, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
                },
            });

            // Option de confort pour les tests (Database:MigrerAuDemarrage) : applique les migrations EF au démarrage.
            // La voie normale reste le script SQL de docs/ exécuté dans SSMS.
            if (Configuration.GetValue<bool>("Database:MigrerAuDemarrage"))
            {
                using var portee = app.ApplicationServices.CreateScope();
                var bd = portee.ServiceProvider.GetRequiredService<ComptoirBorealContext>().Database;
                if (bd.GetMigrations().Any())
                    bd.Migrate();
                else
                    bd.EnsureCreated(); // aucune migration dans le projet : création directe depuis le modèle
            }

            app.UseSwagger();
            if (env.IsDevelopment())
                app.UseSwaggerUI(o => o.SwaggerEndpoint("/swagger/v1/swagger.json", "Comptoir Boréal v1"));
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors("Frontend");
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseEndpoints(endpoints => endpoints.MapControllers());
        }
    }
}
