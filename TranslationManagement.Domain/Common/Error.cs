namespace TranslationManagement.Domain.Common;

public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    Failure
}

public sealed record Error(
    string Code,
    string Message,
    ErrorType Type,
    string? Field = null);
