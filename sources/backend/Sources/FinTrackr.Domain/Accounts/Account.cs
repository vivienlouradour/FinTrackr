using FinTrackr.Domain.Common.Exceptions;
using FinTrackr.Domain.Common.Models;
using FinTrackr.Domain.Transactions;

namespace FinTrackr.Domain.Accounts;

/// <summary>
/// Represents an account that holds assets.
/// </summary>
public sealed class Account : AuditableEntity
{
    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 100;

    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 1000;

    private readonly List<Transaction> _transactions = [];

    private Account()
        : base()
    {
    }

    /// <summary>
    /// Gets the name of the account.
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the type of account.
    /// </summary>
    public AccountType Type { get; private set; }

    /// <summary>
    /// Gets the currency of the account.
    /// </summary>
    public Currency Currency { get; private set; }

    /// <summary>
    /// Gets the description of the account, or <see langword="null"/> if it has none.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the transactions of the account. Empty unless they are explicitly loaded.
    /// </summary>
    public IReadOnlyCollection<Transaction> Transactions => _transactions;

    /// <summary>
    /// Creates an account.
    /// </summary>
    /// <param name="name">The name of the account. Leading and trailing spaces are removed.</param>
    /// <param name="type">The type of account.</param>
    /// <param name="currency">The currency of the account.</param>
    /// <param name="description">An optional description of the account. A blank description is replaced by <see langword="null"/>.</param>
    /// <returns>A new account populated with the supplied values.</returns>
    /// <exception cref="DomainArgumentException">Thrown when validation fails.</exception>
    public static Account Create(string name, AccountType type, Currency currency, string? description = null)
    {
        var account = new Account();
        account.Update(name, type, currency, description);

        return account;
    }

    /// <summary>
    /// Replaces the values of the account.
    /// </summary>
    /// <param name="name">The name of the account. Leading and trailing spaces are removed.</param>
    /// <param name="type">The type of account.</param>
    /// <param name="currency">The currency of the account.</param>
    /// <param name="description">An optional description of the account. A blank description is replaced by <see langword="null"/>.</param>
    /// <exception cref="DomainArgumentException">Thrown when validation fails.</exception>
    public void Update(string name, AccountType type, Currency currency, string? description)
    {
        DomainArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

        name = name.Trim();
        description = string.IsNullOrWhiteSpace(description) ? null : description;

        DomainArgumentException.ThrowIfLongerThan(name, NameMaxLength, nameof(name));
        DomainArgumentException.ThrowIfNotDefined(type, nameof(type));
        DomainArgumentException.ThrowIfNotDefined(currency, nameof(currency));
        DomainArgumentException.ThrowIfLongerThan(description, DescriptionMaxLength, nameof(description));

        Name = name;
        Type = type;
        Currency = currency;
        Description = description;
    }
}
