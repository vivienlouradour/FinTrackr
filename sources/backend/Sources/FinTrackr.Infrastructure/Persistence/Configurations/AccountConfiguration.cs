using FinTrackr.Domain.Accounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinTrackr.Infrastructure.Persistence.Configurations;

#pragma warning disable SA1600 // Elements should be documented

internal sealed class AccountConfiguration : AuditableEntityConfiguration<Account>
{
    public override void Configure(EntityTypeBuilder<Account> builder)
    {
        base.Configure(builder);

        builder.ToTable("Account");

        // Compare and sort names without case sensitivity (SQLite only supports it for ASCII letters)
        builder.Property(x => x.Name)
            .HasMaxLength(Account.NameMaxLength)
            .UseCollation("NOCASE")
            .IsRequired();

        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.Currency)
            .HasConversion<string>()
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(Account.DescriptionMaxLength);

        // Indexes
        builder.HasIndex(x => x.Name)
            .IsUnique();
    }
}

#pragma warning restore SA1600
