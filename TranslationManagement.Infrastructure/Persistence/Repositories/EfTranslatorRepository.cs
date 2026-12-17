using Microsoft.EntityFrameworkCore;
using TranslationManagement.Application.Translators.Common;
using TranslationManagement.Domain.Model.Translators;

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
            .ToListAsync(cancellationToken); //TODO: consider continuation token
    }

    public async Task<IReadOnlyList<Translator>> GetByNameAsync(
        string name,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Translators
            .AsNoTracking()
            .Where(translator => translator.Name == name) // TODO: consider case insensitive comparison, needs indexing
            .OrderBy(translator => translator.Name)
            .ToListAsync(cancellationToken);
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
