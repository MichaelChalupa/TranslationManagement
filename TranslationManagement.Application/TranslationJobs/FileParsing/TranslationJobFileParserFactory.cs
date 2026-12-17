using TranslationManagement.Application.TranslationJobs.Abstractions;
using TranslationManagement.Domain.Common;

namespace TranslationManagement.Application.TranslationJobs.FileParsing;

public sealed class TranslationJobFileParserFactory : ITranslationJobFileParserFactory
{
    private readonly IReadOnlyDictionary<string, ITranslationJobFileParser> _parsers;

    public TranslationJobFileParserFactory(IEnumerable<ITranslationJobFileParser> parsers)
    {
        _parsers = parsers.ToDictionary(
            parser => parser.FileExtension,
            StringComparer.OrdinalIgnoreCase);
    }

    public Result<ITranslationJobFileParser> GetParser(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return Result<ITranslationJobFileParser>.Failure(new Error(
                "File.NameRequired",
                "A file name is required.",
                ErrorType.Validation,
                "FileName"));
        }

        var fileExtension = Path.GetExtension(fileName);
        if (_parsers.TryGetValue(fileExtension, out var parser))
        {
            return Result<ITranslationJobFileParser>.Success(parser);
        }

        return Result<ITranslationJobFileParser>.Failure(new Error(
            "File.UnsupportedExtension",
            $"Files with the '{fileExtension}' extension are not supported.",
            ErrorType.Validation,
            "FileName"));
    }
}
