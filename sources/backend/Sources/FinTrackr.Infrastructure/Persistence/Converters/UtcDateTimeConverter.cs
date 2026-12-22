using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FinTrackr.Infrastructure.Persistence.Converters;

/// <summary>
/// Marks the dates read from the database as UTC, because SQLite does not store the kind of a date.
/// </summary>
internal sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
