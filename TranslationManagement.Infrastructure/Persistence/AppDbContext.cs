using Microsoft.EntityFrameworkCore;
using TranslationManagement.Domain.Model.Job;
using TranslationManagement.Domain.Model.Translator;

namespace TranslationManagement.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TranslationJob> TranslationJobs => Set<TranslationJob>();
    public DbSet<Translator> Translators => Set<Translator>();
}
