using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Movie.Api.OpenApi;

public class ApiInfoDocumentTransformer : IOpenApiDocumentTransformer
{
    private const string SchemeName = "Bearer";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        document.Info.Title = "Movies API";
        document.Info.Description = "An ASP.NET Core Web API for managing movies";
        document.Info.TermsOfService = new Uri("https://example.com/terms");
        document.Info.Contact = new OpenApiContact
        {
            Name = "Ssewannonda Keith Edwin",
            Email = "skeith696@gmail.com",
        };

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[SchemeName] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Please provide a valid token",
        };

        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(SchemeName, document)] = []
        });

        return Task.CompletedTask;
    }
}
