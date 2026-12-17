using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ComptoirBoreal.WebAPI
{
    public class OpenApiContractFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            if (
                context
                    .MethodInfo.DeclaringType.GetCustomAttributes(true)
                    .OfType<AuthorizeAttribute>()
                    .Any()
            )
            {
                operation.Security = new List<OpenApiSecurityRequirement>
                {
                    new OpenApiSecurityRequirement
                    {
                        [
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer",
                                },
                            }
                        ] = Array.Empty<string>(),
                    },
                };
                foreach (var status in new[] { "401", "403", "404" })
                    operation.Responses[status] = new OpenApiResponse
                    {
                        Description =
                            status == "401" ? "Authentication required"
                            : status == "403" ? "Forbidden account"
                            : "Resource not found or not owned",
                    };
            }
            foreach (var status in new[] { "400", "402", "409", "500", "503" })
                operation.Responses[status] = new OpenApiResponse
                {
                    Description =
                        status == "409" ? "Domain or concurrency conflict"
                        : status == "400" ? "Invalid input"
                        : status == "402" ? "Payment refused"
                        : status == "503" ? "External system unavailable"
                        : "Unexpected error",
                    Content = new Dictionary<string, OpenApiMediaType>
                    {
                        ["application/problem+json"] = new OpenApiMediaType
                        {
                            Schema = context.SchemaGenerator.GenerateSchema(
                                status == "400"
                                    ? typeof(Microsoft.AspNetCore.Mvc.ValidationProblemDetails)
                                    : typeof(Microsoft.AspNetCore.Mvc.ProblemDetails),
                                context.SchemaRepository
                            ),
                        },
                    },
                };
        }
    }

    public class PasswordSchemaFilter : ISchemaFilter
    {
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            if (
                schema.Properties != null
                && schema.Properties.TryGetValue("motDePasse", out var password)
            )
            {
                password.WriteOnly = true;
                password.Format = "password";
            }
        }
    }
}
