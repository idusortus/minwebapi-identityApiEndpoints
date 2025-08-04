using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration) =>
        services.AddAuthenticationInternal(configuration)
            .AddAuthorizationInternal();

    private static IServiceCollection AddAuthenticationInternal(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication();
        services.AddHttpContextAccessor();
        return services;
    }

    private static IServiceCollection AddAuthorizationInternal(
        this IServiceCollection services)
    {
        services
            .AddAuthorization();
        return services;    
    }
    
}