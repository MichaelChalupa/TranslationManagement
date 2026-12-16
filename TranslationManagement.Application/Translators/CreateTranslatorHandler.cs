using System;
using TranslationManagement.Application.Translators.Abstractions;
using TranslationManagement.Application.Translators.DTO;
using TranslationManagement.Domain.Common;
using TranslationManagement.Domain.Model.Translator;

namespace TranslationManagement.Application.Translators;

public sealed record CreateTranslatorCommand(
    string Name,
    decimal HourlyRate,
    string CreditCardNumber);

public sealed class CreateTranslatorHandler
{
    private readonly ITranslatorRepository _translators;

    public CreateTranslatorHandler(ITranslatorRepository translators)
    {
        _translators = translators;
    }

    public async Task<Result<TranslatorDto>> Handle(
        CreateTranslatorCommand command,
        CancellationToken cancellationToken)
    {
        var creationResult = Translator.CreateApplicant(
            command.Name,
            command.HourlyRate,
            command.CreditCardNumber);

        if (!creationResult.IsSuccess)
        {
            return Result<TranslatorDto>.ValidationFailure([.. creationResult.Errors]);
        }

        var translator = creationResult.Value!;

        await _translators.AddAsync(translator, cancellationToken);
        await _translators.SaveChangesAsync(cancellationToken);

        return Result<TranslatorDto>.Success(new TranslatorDto(
            translator.Id,
            translator.Name,
            translator.HourlyRate,
            translator.Status));
    }
}
