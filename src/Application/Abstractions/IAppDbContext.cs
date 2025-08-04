using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Abstractions;

public interface IAppDbContext
{
    DbSet<Quote> Quotes { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}