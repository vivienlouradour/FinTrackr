namespace FinTrackr.Domain.Common.Exceptions;

/// <summary>
/// Represents an error raised when an argument violates a domain rule.
/// </summary>
public class DomainArgumentException : ArgumentException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DomainArgumentException"/> class with a specified error message and parameter
    /// name.
    /// </summary>
    /// <param name="message">The message that describes the domain rule violation.</param>
    /// <param name="paramName">The name of the argument that caused the exception.</param>
    internal DomainArgumentException(string message, string paramName)
        : base(message, paramName)
    {
    }

    /// <summary>
    /// Throws an exception if the value is null or the default value of its type.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value to validate.</param>
    /// <param name="parameterName">The name of the validated parameter.</param>
    /// <exception cref="DomainArgumentException">Thrown when the value is null or default.</exception>
    internal static void ThrowIfNullOrDefault<T>(T value, string parameterName)
    {
        if (EqualityComparer<T>.Default.Equals(value, default))
        {
            throw new DomainArgumentException($"Cannot be null or default.", parameterName);
        }
    }

    /// <summary>
    /// Throws an exception if the text is null, empty or made of white-space characters only.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="parameterName">The name of the validated parameter.</param>
    /// <exception cref="DomainArgumentException">Thrown when the text is null or blank.</exception>
    internal static new void ThrowIfNullOrWhiteSpace(string? value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainArgumentException("Cannot be null or blank.", parameterName);
        }
    }

    /// <summary>
    /// Throws an exception if the date is not in UTC.
    /// </summary>
    /// <param name="dateTime">The date to validate.</param>
    /// <param name="parameterName">The name of the validated parameter.</param>
    /// <exception cref="DomainArgumentException">Thrown when the date is not in UTC.</exception>
    internal static void ThrowIfNotUtc(DateTime dateTime, string parameterName)
    {
        if (dateTime.Kind != DateTimeKind.Utc)
        {
            throw new DomainArgumentException($"Must be in UTC format (found '{dateTime.Kind}').", parameterName);
        }
    }

    /// <summary>
    /// Throws an exception if the value is not defined in its enumeration.
    /// </summary>
    /// <typeparam name="TEnum">The type of the enumeration.</typeparam>
    /// <param name="value">The value to validate.</param>
    /// <param name="parameterName">The name of the validated parameter.</param>
    /// <exception cref="DomainArgumentException">Thrown when the value is not defined.</exception>
    internal static void ThrowIfNotDefined<TEnum>(TEnum value, string parameterName)
        where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            throw new DomainArgumentException($"Must be a defined {typeof(TEnum).Name} (found '{value}').", parameterName);
        }
    }

    /// <summary>
    /// Throws an exception if the value is negative.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="parameterName">The name of the validated parameter.</param>
    /// <exception cref="DomainArgumentException">Thrown when the value is negative.</exception>
    internal static void ThrowIfNegative(decimal value, string parameterName)
    {
        if (value < 0m)
        {
            throw new DomainArgumentException("Cannot be negative.", parameterName);
        }
    }

    /// <summary>
    /// Throws an exception if the value is negative or zero.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="parameterName">The name of the validated parameter.</param>
    /// <exception cref="DomainArgumentException">Thrown when the value is negative or zero.</exception>
    internal static void ThrowIfNegativeOrZero(decimal value, string parameterName)
    {
        if (value <= 0m)
        {
            throw new DomainArgumentException("Must be greater than zero.", parameterName);
        }
    }

    /// <summary>
    /// Throws an exception if the text exceeds a maximum length.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="maxLength">The maximum number of characters allowed.</param>
    /// <param name="parameterName">The name of the validated parameter.</param>
    /// <exception cref="DomainArgumentException">Thrown when the text is too long.</exception>
    internal static void ThrowIfLongerThan(string? value, int maxLength, string parameterName)
    {
        if (value?.Length > maxLength)
        {
            throw new DomainArgumentException($"Cannot exceed {maxLength} characters (found {value.Length}).", parameterName);
        }
    }
}
