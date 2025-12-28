using Microsoft.OpenApi.Models;

namespace AutoServiceFlow.Billing.Api.Swagger;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerServices(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "AutoServiceFlow Billing Service",
                Version = "v1",
                Description = "API para gerenciamento de Orcamentos e Pagamentos"
            });

            var securityScheme = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Insira apenas o token JWT. Nao inclua 'Bearer '.",
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            };

            c.AddSecurityDefinition("Bearer", securityScheme);
            c.OperationFilter<AuthorizeOperationFilter>();
        });

        return services;
    }
}

