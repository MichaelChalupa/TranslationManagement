using TranslationManagement.Application.TranslationJobs.Abstractions;
using TranslationManagement.Application.TranslationJobs.DTO;
using TranslationManagement.Domain.Common;
using TranslationManagement.Domain.Model.Job;

namespace TranslationManagement.Application.TranslationJobs;

public sealed record UpdateTranslationJobStatusCommand(
    int Id,
    string Status);

public sealed class UpdateTranslationJobStatusHandler
{
    private readonly ITranslationJobRepository _translationJobs;

    public UpdateTranslationJobStatusHandler(ITranslationJobRepository translationJobs)
    {
        _translationJobs = translationJobs;
    }

    public async Task<Result<TranslationJobDto>> HandleAsync(
        UpdateTranslationJobStatusCommand command,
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

        var status = TranslationJob.TryParseStatus(command.Status);
        if (status is null)
        {
            return Result<TranslationJobDto>.Failure(new Error(
                "TranslationJob.InvalidStatus",
                "Invalid translation job status.",
                ErrorType.Validation,
                nameof(command.Status)));
        }

        var statusUpdateResult = translationJob.UpdateStatus(status.Value);
        if (!statusUpdateResult.IsSuccess)
        {
            return Result<TranslationJobDto>.Failure(statusUpdateResult.Error!);
        }

        await _translationJobs.SaveChangesAsync(cancellationToken);

        return Result<TranslationJobDto>.Success(translationJob.ToDto());
    }
}
