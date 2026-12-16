using TranslationManagement.Domain.Model.Translator;

namespace TranslationManagement.Application.Translators.Abstractions;

public interface ITranslatorRepository
{
    Task<Translator?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Translator>> GetAllAsync(
        CancellationToken cancellationToken);

    Task AddAsync(
        Translator translator,
        CancellationToken cancellationToken);

    void Update(Translator translator);

    void Remove(Translator translator);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}
