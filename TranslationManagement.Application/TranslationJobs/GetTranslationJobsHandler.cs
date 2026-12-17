using System.Linq;
using TranslationManagement.Application.TranslationJobs.Abstractions;
using TranslationManagement.Application.TranslationJobs.DTO;
using TranslationManagement.Domain.Common;

namespace TranslationManagement.Application.TranslationJobs;

public sealed class GetTranslationJobsHandler
{
    private readonly ITranslationJobRepository _translationJobs;

    public GetTranslationJobsHandler(ITranslationJobRepository translationJobs)
    {
        _translationJobs = translationJobs;
    }

    public async Task<Result<IReadOnlyList<TranslationJobDto>>> HandleAsync(
        CancellationToken cancellationToken)
    {
        var translationJobs = await _translationJobs.GetAllAsync(cancellationToken);

        return Result<IReadOnlyList<TranslationJobDto>>.Success(
            translationJobs.Select(translationJob => translationJob.ToDto()).ToArray());
    }
}
