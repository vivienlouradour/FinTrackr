namespace FinTrackr.Domain.Common.Models;

/// <summary>
/// Represents an entity which can be audited, providing properties for tracking creation and update timestamps.
/// </summary>
public abstract class AuditableEntity : Entity
{
    /// <summary>
    /// Gets the entity creation time.
    /// </summary>
    public DateTime CreatedAt { get; }

    /// <summary>
    /// Gets the time when the entity was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; }
}
