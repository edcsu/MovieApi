using Movies.Application.Services;
using Movies.Contracts.Requests;

namespace Movie.Api.Endpoints.Ratings;

public static class RateMovieEndpoint
{
    public const string Name = "RateMovie";
    
    public static IEndpointRouteBuilder MapRateMovie(this IEndpointRouteBuilder app)
    {
        app.MapPut(ApiEndpoints.V1.Movies.Rate, HandleAsync)
            .WithName(Name)
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .RequireAuthorization()
            .HasApiVersion(1.0);

        app.MapPut(ApiEndpoints.V2.Movies.Rate, HandleAsync)
            .WithName($"{Name}V2")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .RequireAuthorization()
            .HasApiVersion(2.0);

        return app;
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        RateMovieRequest request,
        HttpContext context,
        IRatingService ratingService,
        CancellationToken token)
    {
            var userId = context.GetUserId();
            var result = await ratingService.RateMovieAsync(id, request.Rating, userId!.Value, token);
            return result ? Results.Ok() : Results.NotFound();
    }
}
