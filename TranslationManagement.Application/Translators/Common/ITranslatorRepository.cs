using TranslationManagement.Domain.Model.Translators;

namespace TranslationManagement.Application.Translators.Common;

public interface ITranslatorRepository
{
    Task<Translator?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Translator>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Translator>> GetByNameAsync(
        string name,
        CancellationToken cancellationToken);

    Task AddAsync(
        Translator translator,
        CancellationToken cancellationToken);

    void Update(Translator translator);

    void Remove(Translator translator);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}
