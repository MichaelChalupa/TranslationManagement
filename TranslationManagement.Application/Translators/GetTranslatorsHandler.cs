using System;
using TranslationManagement.Application.Translators.Common;
using TranslationManagement.Application.Translators.DTO;
using TranslationManagement.Domain.Common;

namespace TranslationManagement.Application.Translators;

public sealed class GetTranslatorsHandler
{
    ITranslatorRepository _translators;

    public GetTranslatorsHandler(ITranslatorRepository translators)
    {
        _translators = translators;
    }

    public async Task<Result<IReadOnlyList<TranslatorDto>>> HandleAsync(
        CancellationToken cancellationToken)
    {
        var translators = await _translators.GetAllAsync(cancellationToken);
        var translatorDtos = translators
            .Select(translator => translator.ToDto())
            .ToList();

        return Result<IReadOnlyList<TranslatorDto>>.Success(translatorDtos);
    }
}
