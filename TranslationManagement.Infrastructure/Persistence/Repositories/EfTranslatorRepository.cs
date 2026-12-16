using Microsoft.EntityFrameworkCore;
using TranslationManagement.Application.Translators.Abstractions;
using TranslationManagement.Domain.Model.Translator;

namespace TranslationManagement.Infrastructure.Persistence.Repositories;

public sealed class EfTranslatorRepository : ITranslatorRepository
{
    private readonly AppDbContext _dbContext;

    public EfTranslatorRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Translator?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return _dbContext.Translators.SingleOrDefaultAsync(
            translator => translator.Id == id,
            cancellationToken);
    }

    public async Task<IReadOnlyList<Translator>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await _dbContext.Translators
            .AsNoTracking()
            .OrderBy(translator => translator.Name)
            .ToListAsync(cancellationToken); //TODO: continuation token
    }

    public async Task AddAsync(
        Translator translator,
        CancellationToken cancellationToken)
    {
        await _dbContext.Translators.AddAsync(translator, cancellationToken);
    }

    public void Update(Translator translator)
    {
        _dbContext.Translators.Update(translator);
    }

    public void Remove(Translator translator)
    {
        _dbContext.Translators.Remove(translator);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
