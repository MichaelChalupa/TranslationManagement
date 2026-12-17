using System.Linq;
using TranslationManagement.Application.Translators.Common;
using TranslationManagement.Application.Translators.DTO;
using TranslationManagement.Domain.Common;

namespace TranslationManagement.Application.Translators;

public sealed record GetTranslatorsByNameCommand(
    string Name);

public sealed class GetTranslatorsByNameHandler
{
    private readonly ITranslatorRepository _translators;

    public GetTranslatorsByNameHandler(ITranslatorRepository translators)
    {
        _translators = translators;
    }

    public async Task<Result<IReadOnlyList<TranslatorDto>>> HandleAsync(
        GetTranslatorsByNameCommand command,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Name))
        {
            return Result<IReadOnlyList<TranslatorDto>>.Failure(
                new Error("Translator.NameRequired", "Name is required.", ErrorType.Validation, nameof(command.Name)));
        }

        var translators = await _translators.GetByNameAsync(
            command.Name.Trim(),
            cancellationToken);

        var translatorDtos = translators
            .Select(translator => translator.ToDto())
            .ToArray();

        return Result<IReadOnlyList<TranslatorDto>>.Success(translatorDtos);
    }
}
