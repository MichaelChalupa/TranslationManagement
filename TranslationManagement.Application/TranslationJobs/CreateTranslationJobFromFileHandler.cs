using TranslationManagement.Application.TranslationJobs.Abstractions;
using TranslationManagement.Application.TranslationJobs.DTO;
using TranslationManagement.Domain.Common;

namespace TranslationManagement.Application.TranslationJobs;

public sealed record CreateTranslationJobFromFileCommand(
    string? FileName,
    string? CustomerName,
    Stream FileContent);

public sealed class CreateTranslationJobFromFileHandler
{
    private readonly CreateTranslationJobHandler _createTranslationJobHandler;
    private readonly ITranslationJobFileParserFactory _fileParserFactory;

    public CreateTranslationJobFromFileHandler(
        CreateTranslationJobHandler createTranslationJobHandler,
        ITranslationJobFileParserFactory fileParserFactory)
    {
        _createTranslationJobHandler = createTranslationJobHandler;
        _fileParserFactory = fileParserFactory;
    }

    public async Task<Result<TranslationJobDto>> HandleAsync(
        CreateTranslationJobFromFileCommand command,
        CancellationToken cancellationToken)
    {
        if (command.FileContent.Length == 0)
        {
            return Result<TranslationJobDto>.Failure(new Error(
                "TranslationJob.FileEmpty",
                "A file is empty.",
                ErrorType.Validation,
                nameof(command.FileContent)));
        }

        var parserResult = _fileParserFactory.GetParser(command.FileName);
        if (!parserResult.IsSuccess)
        {
            return Result<TranslationJobDto>.Failure(parserResult.Error!);
        }

        var parsingResult = await parserResult.Value!.ParseAsync(
            command.FileContent,
            command.CustomerName,
            cancellationToken);

        if (!parsingResult.IsSuccess)
        {
            return Result<TranslationJobDto>.Failure(parsingResult.Error!);
        }

        return await _createTranslationJobHandler.HandleAsync(
            new CreateTranslationJobCommand(
                parsingResult.Value!.CustomerName,
                parsingResult.Value.OriginalContent),
            cancellationToken);
    }
}
