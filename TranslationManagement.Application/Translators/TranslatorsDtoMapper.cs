using TranslationManagement.Application.Translators.DTO;
using TranslationManagement.Domain.Model.Translators;

namespace TranslationManagement.Application.Translators;

internal static class TranslatorsDtoMapper
{
    public static TranslatorDto ToDto(this Translator translator)
    {
        return new TranslatorDto(
            translator.Id,
            translator.Name,
            translator.HourlyRate,
            translator.Status);
    }
}
