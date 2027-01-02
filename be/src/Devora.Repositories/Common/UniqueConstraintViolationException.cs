namespace Devora.Repositories.Common;

/// <summary>A save was rejected because the same value already exists. Nothing was stored.</summary>
public class UniqueConstraintViolationException(string constraintName, Exception innerException)
    : Exception($"The unique constraint '{constraintName}' was violated.", innerException)
{
    /// <summary>Name of the constraint or unique index in schema.sql.</summary>
    public string ConstraintName { get; } = constraintName;
}
