
using Application.Abstractions;
using Domain.Entities;

namespace Api.Endpoints.Quotes;

public sealed record CreateQuoteCommand(string Content, string Author);

internal sealed class CreateQuoteEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("quotes", async (IAppDbContext context, CreateQuoteCommand command, CancellationToken ct) =>
        {
            var quote = new Quote { Content = command.Content, Author = command.Author };
            await context.Quotes.AddAsync(quote, ct);
            await context.SaveChangesAsync(ct);
            return Results.CreatedAtRoute("GetQuoteById", new { id = quote.Id }, quote.Id);
        })
        .WithTags("Quotes")
        .RequireAuthorization();
    }
}
