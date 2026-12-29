using Movie.Api.Endpoints.Movies;
using Movie.Api.Endpoints.Ratings;

namespace Movie.Api.Endpoints;

public static class EndpointsExtensions
{
    public static IEndpointRouteBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        var versioned = app.MapGroup(string.Empty)
            .WithApiVersionSet(ApiVersioning.VersionSet);

        versioned.MapMovieEndpoints();
        versioned.MapRatingEndpoints();
        return app;
    }
}
