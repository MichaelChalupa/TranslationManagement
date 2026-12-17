using TranslationManagement.Application.TranslationJobs.Abstractions;
using TranslationManagement.Application.Translators.Common;
using TranslationManagement.Application.Translators.DTO;
using TranslationManagement.Domain.Common;

namespace TranslationManagement.Application.Translators;

public sealed record GetTranslatorJobsCommand(int TranslatorId);

public sealed class GetTranslatorJobsHandler
{
    private readonly ITranslatorRepository _translators;
    private readonly ITranslationJobRepository _translationJobs;

    public GetTranslatorJobsHandler(
        ITranslatorRepository translators,
        ITranslationJobRepository translationJobs)
    {
        _translators = translators;
        _translationJobs = translationJobs;
    }

    public async Task<Result<IReadOnlyList<AssignedTranslationJobDto>>> HandleAsync(
        GetTranslatorJobsCommand command,
        CancellationToken cancellationToken)
    {
        var translator = await _translators.GetByIdAsync(command.TranslatorId, cancellationToken);
        if (translator is null)
        {
            return Result<IReadOnlyList<AssignedTranslationJobDto>>.Failure(new Error(
                "Translator.NotFound",
                "Translator not found.",
                ErrorType.NotFound,
                nameof(command.TranslatorId)));
        }

        var translationJobsDtos = await _translationJobs.GetByTranslatorIdAsync(
            translator.Id,
            cancellationToken);

        return Result<IReadOnlyList<AssignedTranslationJobDto>>.Success(translationJobsDtos);
    }
}
