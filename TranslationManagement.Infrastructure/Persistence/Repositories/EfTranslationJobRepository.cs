using Microsoft.EntityFrameworkCore;
using System;
using TranslationManagement.Application.TranslationJobs.Abstractions;
using TranslationManagement.Application.Translators.DTO;
using TranslationManagement.Domain.Model.Job;

namespace TranslationManagement.Infrastructure.Persistence.Repositories;

public sealed class EfTranslationJobRepository : ITranslationJobRepository
{
    private readonly AppDbContext _dbContext;

    public EfTranslationJobRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TranslationJob?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _dbContext.TranslationJobs.SingleOrDefaultAsync(
            translationJob => translationJob.Id == id,
            cancellationToken);
    }

    public async Task<IReadOnlyList<TranslationJob>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.TranslationJobs.AsNoTracking()
            .ToListAsync(cancellationToken); // TODO: continuation token
    }

    public async Task<IReadOnlyList<AssignedTranslationJobDto>> GetByTranslatorIdAsync(
        int translatorId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.TranslationJobs
            .AsNoTracking()
            .Where(job => job.TranslatorId == translatorId)
            .OrderBy(job => job.Id)
            .Select(job => new AssignedTranslationJobDto(
                job.Id,
                job.CustomerName,
                job.Status,
                job.Price))
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(TranslationJob translationJob, CancellationToken cancellationToken)
    {
        await _dbContext.TranslationJobs.AddAsync(translationJob, cancellationToken);
    }

    public void Remove(TranslationJob translationJob)
    {
        _dbContext.TranslationJobs.Remove(translationJob);
    }

    public void Update(TranslationJob translationJob)
    {
        _dbContext.TranslationJobs.Update(translationJob);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
