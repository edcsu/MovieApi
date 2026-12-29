using Microsoft.AspNetCore.OutputCaching;
using Movie.Api.Mappings;
using Movies.Application.Services;
using Movies.Contracts.Requests;
using Movies.Contracts.Responses;

namespace Movie.Api.Endpoints.Movies;

public static class CreateMovieEndpoint
{
    public const string Name = "CreateMovie";

    public static IEndpointRouteBuilder MapCreateMovie(this IEndpointRouteBuilder app)
    {
        app.MapPost(ApiEndpoints.V1.Movies.Create, HandleAsync)
            .WithName(Name)
            .Produces<MovieResponse>(StatusCodes.Status201Created)
            .Produces<ValidationFailureResponse>(StatusCodes.Status400BadRequest)
            .RequireAuthorization(ApiConstants.TrustedUserPolicy)
            .HasApiVersion(1.0);

        app.MapPost(ApiEndpoints.V2.Movies.Create, HandleAsync)
            .WithName($"{Name}V2")
            .Produces<MovieResponse>(StatusCodes.Status201Created)
            .Produces<ValidationFailureResponse>(StatusCodes.Status400BadRequest)
            .AddEndpointFilter<ApiKeyAuthFilter>()
            .HasApiVersion(2.0);

        return app;
    }

    private static async Task<IResult> HandleAsync(
        CreateMovieRequest request,
        IMovieService movieService,
        IOutputCacheStore outputCacheStore,
        HttpContext context,
        CancellationToken token)
    {
        var getRouteName = context.ApiVersioningFeature.RequestedApiVersion?.MajorVersion == 2
            ? $"{GetMovieEndpoint.Name}V2"
            : GetMovieEndpoint.Name;

        var movie = request.MapToMovie();
        await movieService.CreateAsync(movie, token);
        await outputCacheStore.EvictByTagAsync("movies", token);
        var response = movie.MapToResponse();
        return TypedResults.CreatedAtRoute(response, getRouteName, new { idOrSlug = movie.Id });
    }
}
