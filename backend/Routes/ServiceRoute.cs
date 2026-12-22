public static class ServiceRoute 
{
	public static void MapServiceRoute(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/service");

		group.MapGet("/all", ServiceController.GetAllServices);
	}
}