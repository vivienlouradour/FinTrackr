namespace FinTrackr.Domain.Common.Models;

/// <summary>
/// Represents a domain entity with a unique identifier and type-safe equality semantics.
/// </summary>
/// <remarks>Derived entities are considered equal only when they have the same runtime type and
/// identifier.</remarks>
public abstract class Entity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Entity"/> class with a new identifier.
    /// </summary>
    protected Entity() => this.Id = Guid.CreateVersion7();

    /// <summary>
    /// Gets or sets the unique identifier of the entity.
    /// </summary>
    public Guid Id { get; protected set; }

    /// <summary>
    /// Determines whether two entities are equal.
    /// </summary>
    /// <param name="a">The first entity to compare.</param>
    /// <param name="b">The second entity to compare.</param>
    /// <returns><see langword="true"/> if the entities are equal; otherwise, <see langword="false"/>.</returns>
    public static bool operator ==(Entity? a, Entity? b) => Equals(a, b);

    /// <summary>
    /// Determines whether two entities are different.
    /// </summary>
    /// <param name="a">The first entity to compare.</param>
    /// <param name="b">The second entity to compare.</param>
    /// <returns><see langword="true"/> if the entities are different; otherwise, <see langword="false"/>.</returns>
    public static bool operator !=(Entity? a, Entity? b) => !Equals(a, b);

    /// <inheritdoc/>
    public override bool Equals(object? obj)
    {
        return obj is Entity entity &&
            entity.GetType() == this.GetType() &&
            this.Id.Equals(entity.Id);
    }

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        return this.Id.GetHashCode();
    }
}
