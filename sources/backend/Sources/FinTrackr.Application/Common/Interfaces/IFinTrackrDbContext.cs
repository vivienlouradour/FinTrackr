using FinTrackr.Domain.Accounts;
using FinTrackr.Domain.Transactions;
using Microsoft.EntityFrameworkCore;

namespace FinTrackr.Application.Common.Interfaces;

/// <summary>
/// Provides database access and persistence operations for FinTrackr application data.
/// </summary>
public interface IFinTrackrDbContext
{
    /// <summary>
    /// Gets the collection of accounts.
    /// </summary>
    DbSet<Account> Accounts { get; }

    /// <summary>
    /// Gets the collection of transactions.
    /// </summary>
    DbSet<Transaction> Transactions { get; }

    /// <summary>
    /// Saves all changes made in the context asynchronously.
    /// </summary>
    /// <param name="cancellationToken">A token to observe while waiting for the operation to complete.</param>
    /// <returns>A task that represents the asynchronous save operation. The task result contains the number of state entries
    /// written to the database.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
