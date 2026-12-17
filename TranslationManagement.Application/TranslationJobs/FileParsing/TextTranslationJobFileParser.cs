using TranslationManagement.Application.TranslationJobs.Abstractions;
using TranslationManagement.Domain.Common;

namespace TranslationManagement.Application.TranslationJobs.FileParsing;

public sealed class TextTranslationJobFileParser : ITranslationJobFileParser
{
    public string FileExtension => ".txt";

    public async Task<Result<ParsedTranslationJob>> ParseAsync(
        Stream fileContent,
        string? customerName,
        CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(fileContent, leaveOpen: true);
        var originalContent = await reader.ReadToEndAsync(cancellationToken);

        return Result<ParsedTranslationJob>.Success(
            new ParsedTranslationJob(customerName ?? string.Empty, originalContent));
    }
}
