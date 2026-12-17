using TranslationManagement.Application.TranslationJobs.Abstractions;
using TranslationManagement.Application.Translators.Common;
using TranslationManagement.Application.Translators.DTO;
using TranslationManagement.Domain.Common;

namespace TranslationManagement.Application.Translators;

public sealed record AssignTranslationJobCommand(int TranslatorId, int JobId);

public sealed class AssignTranslationJobHandler
{
    private readonly ITranslatorRepository _translators;
    private readonly ITranslationJobRepository _translationJobs;

    public AssignTranslationJobHandler(
        ITranslatorRepository translators,
        ITranslationJobRepository translationJobs)
    {
        _translators = translators;
        _translationJobs = translationJobs;
    }

    public async Task<Result<AssignedTranslationJobDto>> HandleAsync(
        AssignTranslationJobCommand command,
        CancellationToken cancellationToken)
    {
        var translator = await _translators.GetByIdAsync(command.TranslatorId, cancellationToken);
        if (translator is null)
        {
            return Result<AssignedTranslationJobDto>.Failure(new Error(
                "Translator.NotFound",
                "Translator not found.",
                ErrorType.NotFound,
                nameof(command.TranslatorId)));
        }

        // TODO: Concurrent assignments can overwrite each other, use atomic conditional update
        var translationJob = await _translationJobs.GetByIdAsync(command.JobId, cancellationToken);
        if (translationJob is null)
        {
            return Result<AssignedTranslationJobDto>.Failure(new Error(
                "TranslationJob.NotFound",
                "Translation job not found.",
                ErrorType.NotFound,
                nameof(command.JobId)));
        }

        var assignmentResult = translationJob.AssignTo(translator);
        if (!assignmentResult.IsSuccess)
        {
            return Result<AssignedTranslationJobDto>.Failure(assignmentResult.Error!);
        }

        await _translationJobs.SaveChangesAsync(cancellationToken);

        return Result<AssignedTranslationJobDto>.Success(translationJob.ToAssignedDto());
    }
}
