# Non-JWT Identity API Endpoints
- *Not* configured for Aspire
- Add 'Authentication':'Bearer LONGTOKENSTRINGHERE' header to requests protected by RequireAuthorization()

  ## Migrations
  ```
  dotnet ef migrations add Init \
  --project src/Infrastructure \
  --startup-project src/Api
  ```

  ## AppDbContext

```csharp  
  public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options), IAppDbContext
{
    public DbSet<Quote> Quotes => throw new NotImplementedException();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        int result = await base.SaveChangesAsync(ct);

        return result;
    }
}
```

## Endpoint Extensions  

  ```csharp
  public static class EndpointExtensions
{
    public static IServiceCollection AddEndpoints(this IServiceCollection services, Assembly assembly)
    {
        ServiceDescriptor[] serviceDescriptors = assembly
            .DefinedTypes
            .Where(type => type is { IsAbstract: false, IsInterface: false } &&
                           type.IsAssignableTo(typeof(IEndpoint)))
            .Select(type => ServiceDescriptor.Transient(typeof(IEndpoint), type))
            .ToArray();

        services.TryAddEnumerable(serviceDescriptors);

        return services;
    }

    public static IApplicationBuilder MapEndpoints(
        this WebApplication app,
        RouteGroupBuilder? routeGroupBuilder = null)
    {
        IEnumerable<IEndpoint> endpoints = app.Services.GetRequiredService<IEnumerable<IEndpoint>>();

        IEndpointRouteBuilder builder = routeGroupBuilder is null ? app : routeGroupBuilder;

        foreach (IEndpoint endpoint in endpoints)
        {
            endpoint.MapEndpoint(builder);
        }

        return app;
    }
}
  ```  

# API Identity
- Define a user base that extends IdentityUser
- Refactor AppDbContext to extend IdentityDbContext
- Update src/Api/Program.cs to use the identity endpoints
- Add migration (MUST run this after including .AddIdentityApiEndpoints)
- Update database
```csharp
// Define this user on the Infrastructure layer for now. 
// Perhaps Infrastructure/Identity/AppUser.cs
public class AppUser : IdentityUser
{
    // Add customisations here later
}

                            // 👇 Change from DbContext to IdentityDbContext<>
public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
}

// in src/Api/Program.cs
builder.Servcices
  .AddIdentityApiEndpoints<AppUser>()
  .AddEntityFrameworkStores<AppDbContext>();

// later in src/Api/Program
app.MapGroup("/account").MapIdentityApi<AppUser>();
```  
