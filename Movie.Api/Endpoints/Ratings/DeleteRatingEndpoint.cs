using Movies.Application.Services;

namespace Movie.Api.Endpoints.Ratings;

public static class DeleteRatingEndpoint
{
    public const string Name = "DeleteRating";
    
    public static IEndpointRouteBuilder MapDeleteRating(this IEndpointRouteBuilder app)
    {
        app.MapDelete(ApiEndpoints.V1.Movies.DeleteRating, HandleAsync)
            .WithName(Name)
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .RequireAuthorization()
            .HasApiVersion(1.0);

        app.MapDelete(ApiEndpoints.V2.Movies.DeleteRating, HandleAsync)
            .WithName($"{Name}V2")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .RequireAuthorization()
            .HasApiVersion(2.0);

        return app;
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        HttpContext context,
        IRatingService ratingService,
        CancellationToken token)
    {
            var userId = context.GetUserId();
            var result = await ratingService.DeleteRatingAsync(id, userId!.Value, token);
            return result ? Results.Ok() : Results.NotFound();
    }
}
