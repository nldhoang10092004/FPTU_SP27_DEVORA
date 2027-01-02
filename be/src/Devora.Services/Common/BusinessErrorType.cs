namespace Devora.Services.Common;

/// <summary>Kind of business error. The API layer translates it to an HTTP status.</summary>
public enum BusinessErrorType
{
    InvalidInput,
    Unauthenticated,
    Forbidden,
    NotFound,
    Conflict
}
