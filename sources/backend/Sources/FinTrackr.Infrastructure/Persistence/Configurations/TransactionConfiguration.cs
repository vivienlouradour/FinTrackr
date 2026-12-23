using FinTrackr.Domain.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinTrackr.Infrastructure.Persistence.Configurations;

#pragma warning disable SA1600 // Elements should be documented

internal sealed class TransactionConfiguration : AuditableEntityConfiguration<Transaction>
{
    public override void Configure(EntityTypeBuilder<Transaction> builder)
    {
        base.Configure(builder);

        builder.ToTable("Transaction");

        builder.Property(x => x.AccountId)
            .IsRequired();

        builder.Property(x => x.AssetId)
            .IsRequired();

        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.Time)
            .IsRequired();

        builder.Property(x => x.Quantity)
            .HasPrecision(28, 12)
            .IsRequired();

        builder.Property(x => x.Price)
            .HasPrecision(28, 12)
            .IsRequired();

        builder.Property(x => x.Fees)
            .HasPrecision(28, 12)
            .HasDefaultValue(0m)
            .IsRequired();

        builder.Property(x => x.Comment)
            .HasMaxLength(Transaction.CommentMaxLength);

        builder.Ignore(x => x.Cost);
        builder.Ignore(x => x.TotalCost);

        // Relations
        builder.HasOne(x => x.Account)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        // Indexes
        builder.HasIndex(x => x.AccountId);
        builder.HasIndex(x => x.AssetId);
    }
}

#pragma warning restore SA1600
