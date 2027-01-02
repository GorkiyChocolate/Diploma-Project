using backend.Models.DTOs;

public static class AuthRoute
{
	public static void MapAuthRoute(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/auth");

		group.MapPost("/reg" , AuthController.Register)
		.Produces<SessionDTO>()
		.AddEndpointFilter<FluentValidationFilter<UserRegisterDTO>>();

		group.MapPost("/login" , AuthController.Login)
		.Produces<SessionDTO>()
		.AddEndpointFilter<FluentValidationFilter<UserLoginDTO>>();

		group.MapGet("/logout" , AuthController.Logout).RequireAuthorization();
		group.MapPost("/logout", AuthController.Logout).RequireAuthorization();

		group.MapGet("/google" , AuthController.Google);
		group.MapGet("/github" , AuthController.Github);

		group.MapGet("/callback" , AuthController.Callback);
	}
}
