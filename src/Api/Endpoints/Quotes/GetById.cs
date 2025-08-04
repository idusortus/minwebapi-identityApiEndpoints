
using Application.Abstractions;

namespace Api.Endpoints.Quotes;

internal sealed class GetQuoteByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("quotes/{id:int}", async (IAppDbContext context, int id, CancellationToken ct) =>
        {
            var result = await context.Quotes.FindAsync(id, ct);
            return Results.Ok(result);
        })
        .WithTags("Quotes")
        .WithName("GetQuoteById");
    }
}
