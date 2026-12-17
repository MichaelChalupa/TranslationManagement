using TranslationManagement.Application.Translators.DTO;
using TranslationManagement.Domain.Model.Job;

namespace TranslationManagement.Application.TranslationJobs.Abstractions;

public interface ITranslationJobRepository
{
    Task<TranslationJob?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<TranslationJob>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<AssignedTranslationJobDto>> GetByTranslatorIdAsync(
        int translatorId,
        CancellationToken cancellationToken);

    Task AddAsync(
        TranslationJob translationJob,
        CancellationToken cancellationToken);

    void Update(TranslationJob translationJob);

    void Remove(TranslationJob translationJob);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}
