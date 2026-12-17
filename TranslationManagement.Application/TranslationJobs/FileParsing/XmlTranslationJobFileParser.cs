using System.Xml;
using System.Xml.Linq;
using TranslationManagement.Application.TranslationJobs.Abstractions;
using TranslationManagement.Domain.Common;

namespace TranslationManagement.Application.TranslationJobs.FileParsing;

public sealed class XmlTranslationJobFileParser : ITranslationJobFileParser
{
    public string FileExtension => ".xml";

    public async Task<Result<ParsedTranslationJob>> ParseAsync(
        Stream fileContent,
        string? customerName,
        CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(fileContent, leaveOpen: true);
        var fileText = await reader.ReadToEndAsync(cancellationToken);

        XDocument document;

        try
        {
            document = XDocument.Parse(fileText);
        }
        catch (XmlException)
        {
            return Result<ParsedTranslationJob>.Failure(new Error(
                "File.InvalidXml",
                "The XML file is malformed.",
                ErrorType.Validation,
                "file"));
        }

        var parsedCustomerName = document.Root?.Element("Customer")?.Value;
        var originalContent = document.Root?.Element("Content")?.Value;

        if (string.IsNullOrWhiteSpace(parsedCustomerName) || string.IsNullOrWhiteSpace(originalContent))
        {
            return Result<ParsedTranslationJob>.Failure(new Error(
                "File.MissingRequiredXmlElements",
                "XML files must contain non-empty Customer and Content elements.",
                ErrorType.Validation,
                "file"));
        }

        return Result<ParsedTranslationJob>.Success(
            new ParsedTranslationJob(parsedCustomerName, originalContent));
    }
}
