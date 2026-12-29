using Movie.Api.Mappings;
using Movies.Application.Services;
using Movies.Contracts.Requests;
using Movies.Contracts.Responses;

namespace Movie.Api.Endpoints.Movies;

public static class GetAllMoviesEndpoint
{
    public const string Name = "GetMovies";

    public static IEndpointRouteBuilder MapGetAllMovies(this IEndpointRouteBuilder app)
    {
        app.MapGet(ApiEndpoints.V1.Movies.GetAll, HandleAsync)
            .WithName($"{Name}V1")
            .Produces<MoviesResponse>(StatusCodes.Status200OK)
            .HasApiVersion(1.0);

        app.MapGet(ApiEndpoints.V1.Movies.GetAll, HandleAsync)
            .WithName($"{Name}V2")
            .Produces<MoviesResponse>(StatusCodes.Status200OK)
            .CacheOutput("MovieCache")
            .HasApiVersion(2.0);

        app.MapGet(ApiEndpoints.V2.Movies.GetAll, HandleAsync)
            .WithName($"{Name}V2Route")
            .Produces<MoviesResponse>(StatusCodes.Status200OK)
            .CacheOutput("MovieCache")
            .HasApiVersion(2.0);

        return app;
    }

    private static async Task<IResult> HandleAsync(
        [AsParameters] GetAllMoviesRequest request,
        IMovieService movieService,
        HttpContext context,
        CancellationToken token)
    {
        var userId = context.GetUserId();
        var options = request.MapToOptions()
            .WithUser(userId);
        var movies = await movieService.GetAllAsync(options, token);
        var movieCount = await movieService.GetCountAsync(options.Title, options.YearOfRelease, token);
        var moviesResponse = movies.MapToResponse(
            request.Page.GetValueOrDefault(PagedRequest.DefaultPage), 
            request.PageSize.GetValueOrDefault(PagedRequest.DefaultPageSize), 
            movieCount);
        return TypedResults.Ok(moviesResponse);
    }
}
