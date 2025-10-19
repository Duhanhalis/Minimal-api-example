using minimal_api_dto;
public static class GenericEndpoints
{
    public static void MapGenericEndpoints<T>(this WebApplication app, string routePrefix) where T : class
    {
        // Route mapping sırasında dependency injection kullan
        app.MapGet($"/{routePrefix}", async (IServiceProvider serviceProvider) =>
        {
            using var scope = serviceProvider.CreateScope();
            var genericServices = scope.ServiceProvider.GetRequiredService<IGenericServices<T>>();
            return Results.Ok(await genericServices.GetAll());
        });

        app.MapGet($"/{routePrefix}/{{id}}", async (IServiceProvider serviceProvider, int id) =>
        {
            using var scope = serviceProvider.CreateScope();
            var genericServices = scope.ServiceProvider.GetRequiredService<IGenericServices<T>>();
            return Results.Ok(await genericServices.GetById(id));
        });

        app.MapPost($"/{routePrefix}", async (IServiceProvider serviceProvider, T entity) =>
        {
            using var scope = serviceProvider.CreateScope();
            var genericServices = scope.ServiceProvider.GetRequiredService<IGenericServices<T>>();
            return Results.Ok(await genericServices.Create(entity));
        });

        app.MapPut($"/{routePrefix}/{{id}}", async (IServiceProvider serviceProvider, int id, T entity) =>
        {
            using var scope = serviceProvider.CreateScope();
            var genericServices = scope.ServiceProvider.GetRequiredService<IGenericServices<T>>();
            return Results.Ok(await genericServices.Update(entity));
        });

        app.MapDelete($"/{routePrefix}/{{id}}", async (IServiceProvider serviceProvider, int id) =>
        {
            using var scope = serviceProvider.CreateScope();
            var genericServices = scope.ServiceProvider.GetRequiredService<IGenericServices<T>>();
            return Results.Ok(await genericServices.Delete(id));
        });
    }
}