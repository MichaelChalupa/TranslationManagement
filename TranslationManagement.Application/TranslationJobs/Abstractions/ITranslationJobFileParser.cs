using TranslationManagement.Application.TranslationJobs.FileParsing;
using TranslationManagement.Domain.Common;

namespace TranslationManagement.Application.TranslationJobs.Abstractions;

public interface ITranslationJobFileParser
{
    string FileExtension { get; }

    Task<Result<ParsedTranslationJob>> ParseAsync(
        Stream fileContent,
        string? customerName,
        CancellationToken cancellationToken);
}
