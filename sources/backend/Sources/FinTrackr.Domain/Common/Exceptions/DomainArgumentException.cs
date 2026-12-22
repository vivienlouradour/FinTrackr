namespace FinTrackr.Domain.Common.Exceptions;

public class DomainArgumentException(string message, string paramName) : ArgumentException(message, paramName)
{
    public static void ThrowIfNullOrDefault<T>(T value, string parameterName)
    {
        if (EqualityComparer<T>.Default.Equals(value, default(T)))
        {
            throw new DomainArgumentException($"Cannot be null or default.", parameterName);
        }
    }

    public static void ThrowIfNotUtc(DateTime dateTime, string parameterName)
    {
        if (dateTime.Kind != DateTimeKind.Utc)
        {
            throw new DomainArgumentException($"Must be in UTC format (found '{dateTime.Kind}').", parameterName);
        }
    }
}
