namespace FinTrackr.Application.Common.Exceptions;

/// <summary>
/// Represents an error raised when a requested entity does not exist.
/// </summary>
/// <param name="entityName">The name of the entity type.</param>
/// <param name="entityId">The identifier that matches no entity.</param>
public class EntityNotFoundException(string entityName, Guid entityId) : Exception($"{entityName} {entityId} not found")
{
    /// <summary>
    /// Gets the name of the entity type.
    /// </summary>
    public string EntityName { get; } = entityName;

    /// <summary>
    /// Gets the identifier that matches no entity.
    /// </summary>
    public Guid EntityId { get; } = entityId;
}
