using TranslationManagement.Domain.Common;

namespace TranslationManagement.Application.TranslationJobs.Abstractions;

public interface ITranslationJobFileParserFactory
{
    Result<ITranslationJobFileParser> GetParser(string? fileName);
}
