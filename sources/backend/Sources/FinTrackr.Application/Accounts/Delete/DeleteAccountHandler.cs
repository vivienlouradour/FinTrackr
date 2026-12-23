using FinTrackr.Application.Common.Exceptions;
using FinTrackr.Application.Common.Interfaces;
using FinTrackr.Domain.Accounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FinTrackr.Application.Accounts.Delete;

/// <summary>
/// Handles commands for deleting an account.
/// </summary>
/// <param name="dbContext">The database context used to delete the account.</param>
/// <param name="logger">The logger used to report the outcome.</param>
public partial class DeleteAccountHandler(IFinTrackrDbContext dbContext, ILogger<DeleteAccountHandler> logger)
{
    /// <summary>
    /// Handles the delete account command.
    /// </summary>
    /// <param name="command">The command for deleting the account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when the account does not exist.</exception>
    public async Task HandleAsync(DeleteAccountCommand command, CancellationToken cancellationToken)
    {
        var account = await dbContext.Accounts
            .FirstOrDefaultAsync(a => a.Id == command.Id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Account), command.Id);

        dbContext.Accounts.Remove(account);
        await dbContext.SaveChangesAsync(cancellationToken);

        LogAccountDeleted(account.Id);
    }

    [LoggerMessage(LogLevel.Information, "Account {AccountId} deleted")]
    private partial void LogAccountDeleted(Guid accountId);
}
