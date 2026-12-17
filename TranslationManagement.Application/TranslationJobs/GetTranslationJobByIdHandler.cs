using TranslationManagement.Application.TranslationJobs.Abstractions;
using TranslationManagement.Application.TranslationJobs.DTO;
using TranslationManagement.Domain.Common;

namespace TranslationManagement.Application.TranslationJobs;

public sealed record GetTranslationJobByIdCommand(int Id);

public sealed class GetTranslationJobByIdHandler
{
    private readonly ITranslationJobRepository _translationJobs;

    public GetTranslationJobByIdHandler(ITranslationJobRepository translationJobs)
    {
        _translationJobs = translationJobs;
    }

    public async Task<Result<TranslationJobDto>> HandleAsync(
        GetTranslationJobByIdCommand command,
        CancellationToken cancellationToken)
    {
        if (command.Id <= 0)
        {
            return Result<TranslationJobDto>.Failure(new Error(
                "TranslationJob.InvalidId",
                "Translation job id must be greater than zero.",
                ErrorType.Validation,
                nameof(command.Id)));
        }

        var translationJob = await _translationJobs.GetByIdAsync(command.Id, cancellationToken);

        if (translationJob is null)
        {
            return Result<TranslationJobDto>.Failure(new Error(
                "TranslationJob.NotFound",
                "Translation job not found.",
                ErrorType.NotFound,
                nameof(command.Id)));
        }

        return Result<TranslationJobDto>.Success(translationJob.ToDto());
    }
}
