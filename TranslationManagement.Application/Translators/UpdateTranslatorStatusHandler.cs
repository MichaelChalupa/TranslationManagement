using System;
using TranslationManagement.Application.Translators.Common;
using TranslationManagement.Application.Translators.DTO;
using TranslationManagement.Domain.Common;
using TranslationManagement.Domain.Model.Translators;

namespace TranslationManagement.Application.Translators;

public sealed record UpdateTranslatorStatusCommand(
    int translatorId,
    string status);

public sealed class UpdateTranslatorStatusHandler
{
    private readonly ITranslatorRepository _translators;

    public UpdateTranslatorStatusHandler(ITranslatorRepository translators)
    {
        _translators = translators;
    }

    public async Task<Result<TranslatorDto>> HandleAsync(
        UpdateTranslatorStatusCommand command,
        CancellationToken cancellationToken)
    {
        var translator = await _translators.GetByIdAsync(command.translatorId, cancellationToken);

        if (translator == null)
        {
            return Result<TranslatorDto>.Failure(
                new Error("Translator.NotFound", "Translator not found", ErrorType.NotFound, nameof(command.translatorId)));
        }

        var status = Translator.TryParseStatus(command.status);

        if (status == null)
        {
            return Result<TranslatorDto>.Failure(
                new Error("Translator.InvalidStatus", "Invalid translator status", ErrorType.Validation, nameof(command.status)));
        }

        translator.UpdateStatus(status.Value);
        await _translators.SaveChangesAsync(cancellationToken);

        return Result<TranslatorDto>.Success(translator.ToDto());
    }
}
