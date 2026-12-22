namespace FinTrackr.Domain.Common.Models;

public abstract class Entity
{
    protected Entity() => this.Id = Guid.CreateVersion7();

    public Guid Id { get; protected set; }

    public override bool Equals(object? obj)
    {
        return obj is Entity entity &&
            entity.GetType() == this.GetType() &&
            this.Id.Equals(entity.Id);
    }

    public override int GetHashCode()
    {
        return this.Id.GetHashCode();
    }

    public static bool operator ==(Entity? a, Entity? b) => Equals(a, b);

    public static bool operator !=(Entity? a, Entity? b) => !Equals(a, b);
}
