using FinTrackr.Domain.Common.Models;

using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinTrackr.Infrastructure.Persistence.Configurations;

#pragma warning disable SA1600 // Elements should be documented

internal abstract class AuditableEntityConfiguration<TEntity> : EntityConfiguration<TEntity>
    where TEntity : AuditableEntity
{
    public override void Configure(EntityTypeBuilder<TEntity> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.CreatedAt)
          .IsRequired();

        builder.Property(x => x.UpdatedAt);
    }
}

#pragma warning restore SA1600
