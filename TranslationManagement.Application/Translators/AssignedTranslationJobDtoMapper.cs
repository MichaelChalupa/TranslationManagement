using TranslationManagement.Application.Translators.DTO;
using TranslationManagement.Domain.Model.Job;

namespace TranslationManagement.Application.Translators;

internal static class AssignedTranslationJobDtoMapper
{
    public static AssignedTranslationJobDto ToAssignedDto(this TranslationJob translationJob)
    {
        return new AssignedTranslationJobDto(
            translationJob.Id,
            translationJob.CustomerName,
            translationJob.Status,
            translationJob.Price);
    }
}
