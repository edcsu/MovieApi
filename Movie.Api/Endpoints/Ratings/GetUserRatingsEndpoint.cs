using Movies.Application.Services;
using Movies.Contracts.Requests;

namespace Movie.Api.Endpoints.Ratings;

public static class GetUserRatingsEndpoint
{
    public const string Name = "GetUserRatings";
    
    public static IEndpointRouteBuilder MapGetUserRatings(this IEndpointRouteBuilder app)
    {
        app.MapGet(ApiEndpoints.V1.Ratings.GetUserRatings, HandleAsync)
            .WithName(Name)
            .Produces<MovieRatingResponse>(StatusCodes.Status200OK)
            .RequireAuthorization()
            .HasApiVersion(1.0);

        app.MapGet(ApiEndpoints.V2.Ratings.GetUserRatings, HandleAsync)
            .WithName($"{Name}V2")
            .Produces<MovieRatingResponse>(StatusCodes.Status200OK)
            .RequireAuthorization()
            .HasApiVersion(2.0);

        return app;
    }

    private static async Task<IResult> HandleAsync(
        HttpContext context,
        IRatingService ratingService,
        CancellationToken token)
    {
            var userId = context.GetUserId();
            var ratings = await ratingService.GetRatingsForUserAsync(userId!.Value, token);
            return TypedResults.Ok(ratings);
    }
}
