using backend.Models.DTOs;

public static class AccountRoute
{
    public static void MapAccountRoute(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/users/me").RequireAuthorization();
        group.MapGet("", AccountController.GetProfile).Produces<ProfileDTO>();
        group.MapPatch("", AccountController.UpdateProfile).Produces<ProfileDTO>();
        group.MapGet("/oauth-providers", AccountController.GetProviders).Produces<string[]>();
    }
}
