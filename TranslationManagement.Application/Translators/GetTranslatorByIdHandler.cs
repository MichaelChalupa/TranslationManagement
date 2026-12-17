using TranslationManagement.Application.Translators.Common;
using TranslationManagement.Application.Translators.DTO;
using TranslationManagement.Domain.Common;

namespace TranslationManagement.Application.Translators;

public sealed record GetTranslatorByIdCommand(int Id);

public sealed class GetTranslatorByIdHandler
{
    private readonly ITranslatorRepository _translators;

    public GetTranslatorByIdHandler(ITranslatorRepository translators)
    {
        _translators = translators;
    }

    public async Task<Result<TranslatorDto>> HandleAsync(
        GetTranslatorByIdCommand command,
        CancellationToken cancellationToken)
    {
        if (command.Id <= 0)
        {
            return Result<TranslatorDto>.Failure(new Error(
                "Translator.InvalidId", "Translator id must be greater than zero.",
                ErrorType.Validation, nameof(command.Id)));
        }

        var translator = await _translators.GetByIdAsync(command.Id, cancellationToken);
        if (translator is null)
        {
            return Result<TranslatorDto>.Failure(new Error(
                "Translator.NotFound", "Translator not found.",
                ErrorType.NotFound, nameof(command.Id)));
        }

        return Result<TranslatorDto>.Success(translator.ToDto());
    }
}
