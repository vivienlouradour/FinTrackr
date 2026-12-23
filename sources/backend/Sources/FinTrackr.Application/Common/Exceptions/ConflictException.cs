namespace FinTrackr.Application.Common.Exceptions;

/// <summary>
/// Represents an error raised when a request conflicts with existing data.
/// </summary>
/// <param name="message">The message that describes the conflict. It is logged, so it must not contain user data.</param>
public class ConflictException(string message) : Exception(message);
