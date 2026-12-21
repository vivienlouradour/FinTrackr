using FinTrackr.Application.Common.Interfaces;
using FinTrackr.Domain.Transactions;

using Microsoft.EntityFrameworkCore;

namespace FinTrackr.Infrastructure.Persistence;

/// <summary>
/// Represents the Entity Framework Core database context used by FinTrackr.
/// </summary>
/// <param name="options">The options for configuring the database context.</param>
internal class FinTrackrDbContext(DbContextOptions<FinTrackrDbContext> options) : DbContext(options), IFinTrackrDbContext
{
    /// <inheritdoc />
    public DbSet<Transaction> Transactions => this.Set<Transaction>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FinTrackrDbContext).Assembly);
    }
}
