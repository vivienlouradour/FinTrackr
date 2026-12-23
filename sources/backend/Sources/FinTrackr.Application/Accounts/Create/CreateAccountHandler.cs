using FinTrackr.Application.Common.Exceptions;
using FinTrackr.Application.Common.Interfaces;
using FinTrackr.Domain.Accounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FinTrackr.Application.Accounts.Create;

/// <summary>
/// Handles commands for creating an account.
/// </summary>
/// <param name="dbContext">The database context used to store the account.</param>
/// <param name="logger">The logger used to report the outcome.</param>
public partial class CreateAccountHandler(IFinTrackrDbContext dbContext, ILogger<CreateAccountHandler> logger)
{
    /// <summary>
    /// Handles the create account command.
    /// </summary>
    /// <param name="command">The command for creating the account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created account.</returns>
    /// <exception cref="ConflictException">Thrown when another account has the same name.</exception>
    public async Task<AccountDto> HandleAsync(CreateAccountCommand command, CancellationToken cancellationToken)
    {
        var account = Account.Create(
            name: command.Name,
            type: command.Type,
            currency: command.Currency,
            description: command.Description);

        if (await dbContext.Accounts.AnyAsync(a => a.Name == account.Name, cancellationToken))
        {
            throw new ConflictException("An account with the same name already exists");
        }

        dbContext.Accounts.Add(account);
        await dbContext.SaveChangesAsync(cancellationToken);

        LogAccountCreated(account.Id);

        return AccountDto.FromModel(account);
    }

    [LoggerMessage(LogLevel.Information, "Account {AccountId} created")]
    private partial void LogAccountCreated(Guid accountId);
}
