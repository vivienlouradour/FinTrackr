using FinTrackr.Application.Common.Exceptions;
using FinTrackr.Application.Common.Interfaces;
using FinTrackr.Domain.Accounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FinTrackr.Application.Accounts.Update;

/// <summary>
/// Handles commands for updating an account.
/// </summary>
/// <param name="dbContext">The database context used to store the account.</param>
/// <param name="logger">The logger used to report the outcome.</param>
public partial class UpdateAccountHandler(IFinTrackrDbContext dbContext, ILogger<UpdateAccountHandler> logger)
{
    /// <summary>
    /// Handles the update account command.
    /// </summary>
    /// <param name="command">The command for updating the account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated account.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when the account does not exist.</exception>
    /// <exception cref="ConflictException">Thrown when another account has the same name.</exception>
    public async Task<AccountDto> HandleAsync(UpdateAccountCommand command, CancellationToken cancellationToken)
    {
        var account = await dbContext.Accounts
            .FirstOrDefaultAsync(a => a.Id == command.Id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Account), command.Id);

        account.Update(
            name: command.Name,
            type: command.Type,
            currency: command.Currency,
            description: command.Description);

        if (await dbContext.Accounts.AnyAsync(a => a.Id != account.Id && a.Name == account.Name, cancellationToken))
        {
            throw new ConflictException("An account with the same name already exists");
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        LogAccountUpdated(account.Id);

        return AccountDto.FromModel(account);
    }

    [LoggerMessage(LogLevel.Information, "Account {AccountId} updated")]
    private partial void LogAccountUpdated(Guid accountId);
}
