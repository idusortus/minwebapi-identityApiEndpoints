using System.Reflection;
using Api.Extensions;
using Infrastructure.Database;
using Infrastructure.Identity;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;

namespace Api;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configutation)
    {
        // services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddOpenApi();
        services.AddProblemDetails();    
        // add identity services
        services
            .AddIdentityApiEndpoints<AppUser>()
            .AddEntityFrameworkStores<AppDbContext>();  

        services.AddEndpoints(Assembly.GetExecutingAssembly());
        return services;
    }
}