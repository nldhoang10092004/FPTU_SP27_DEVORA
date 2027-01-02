namespace Devora.Services.Common;

/// <summary>
/// An expected business error that the client can show. The code is stable, and the web and mobile apps
/// use it to choose the Vietnamese or English text. The message is a fallback and must not hold secrets.
/// </summary>
public class BusinessException(BusinessErrorType type, string code, string message) : Exception(message)
{
    public BusinessErrorType Type { get; } = type;

    public string Code { get; } = code;
}
