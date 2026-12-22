namespace FinTrackr.Domain.Common.Exceptions;

/// <summary>
/// Represents an error raised when an argument violates a domain rule.
/// </summary>
/// <param name="message">The message that describes the error.</param>
/// <param name="paramName">The name of the invalid parameter.</param>
public class DomainArgumentException(string message, string paramName) : ArgumentException(message, paramName)
{
    /// <summary>
    /// Throws an exception if the value is null or the default value of its type.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value to validate.</param>
    /// <param name="parameterName">The name of the validated parameter.</param>
    /// <exception cref="DomainArgumentException">Thrown when the value is null or default.</exception>
    public static void ThrowIfNullOrDefault<T>(T value, string parameterName)
    {
        if (EqualityComparer<T>.Default.Equals(value, default(T)))
        {
            throw new DomainArgumentException($"Cannot be null or default.", parameterName);
        }
    }

    /// <summary>
    /// Throws an exception if the date is not in UTC.
    /// </summary>
    /// <param name="dateTime">The date to validate.</param>
    /// <param name="parameterName">The name of the validated parameter.</param>
    /// <exception cref="DomainArgumentException">Thrown when the date is not in UTC.</exception>
    public static void ThrowIfNotUtc(DateTime dateTime, string parameterName)
    {
        if (dateTime.Kind != DateTimeKind.Utc)
        {
            throw new DomainArgumentException($"Must be in UTC format (found '{dateTime.Kind}').", parameterName);
        }
    }
}
