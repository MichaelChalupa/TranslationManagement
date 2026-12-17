using System;
using TranslationManagement.Application.Translators.Common;
using TranslationManagement.Application.Translators.DTO;
using TranslationManagement.Domain.Common;
using TranslationManagement.Domain.Model.Translators;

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

    public async Task<Result<TranslatorDto>> HandleAsync(
        CreateTranslatorCommand command,
        CancellationToken cancellationToken)
    {
        var creationResult = Translator.CreateApplicant(
            command.Name,
            command.HourlyRate,
            command.CreditCardNumber);

        if (!creationResult.IsSuccess)
        {
            return Result<TranslatorDto>.Failure(creationResult.Error!);
        }

        var translator = creationResult.Value!;

        await _translators.AddAsync(translator, cancellationToken);
        await _translators.SaveChangesAsync(cancellationToken);

        return Result<TranslatorDto>.Success(translator.ToDto());
    }
}
