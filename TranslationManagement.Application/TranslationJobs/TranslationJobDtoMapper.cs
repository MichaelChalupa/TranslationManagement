using TranslationManagement.Application.TranslationJobs.DTO;
using TranslationManagement.Domain.Model.Job;

namespace TranslationManagement.Application.TranslationJobs;

internal static class TranslationJobDtoMapper
{
    public static TranslationJobDto ToDto(this TranslationJob translationJob)
    {
        return new TranslationJobDto(
            translationJob.Id,
            translationJob.CustomerName,
            translationJob.Status,
            translationJob.OriginalContent,
            translationJob.TranslatedContent,
            translationJob.Price);
    }
}
