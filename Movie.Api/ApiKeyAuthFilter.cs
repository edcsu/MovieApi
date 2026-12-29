namespace Movie.Api;

public class ApiKeyAuthFilter(IConfiguration configuration) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue(ApiConstants.ApiKeyHeaderName,
                out var extractedApiKey))
        {
            return Results.Json("API Key missing", statusCode: StatusCodes.Status401Unauthorized);
        }

        if (configuration["ApiKey"] != extractedApiKey)
        {
            return Results.Json("Invalid API Key", statusCode: StatusCodes.Status401Unauthorized);
        }

        return await next(context);
    }
}
