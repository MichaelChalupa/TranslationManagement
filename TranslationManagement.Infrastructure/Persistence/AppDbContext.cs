using Microsoft.EntityFrameworkCore;
using TranslationManagement.Domain.Model.Job;
using TranslationManagement.Domain.Model.Translators;

namespace TranslationManagement.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TranslationJob> TranslationJobs => Set<TranslationJob>();
    public DbSet<Translator> Translators => Set<Translator>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TranslationJob>(builder =>
        {
            builder.HasOne(job => job.Translator)
                .WithMany(translator => translator.AssignedJobs)
                .HasForeignKey(job => job.TranslatorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(job => job.TranslatorId);

            builder.Property(job => job.CustomerName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(job => job.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(job => job.Price)
                .IsRequired();

            builder.Property(job => job.OriginalContent)
                .IsRequired();
        });

        modelBuilder.Entity<Translator>(builder =>
        {
            builder.Navigation(translator => translator.AssignedJobs)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.Property(translator => translator.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.HasIndex(translator => translator.Name);

            builder.Property(translator => translator.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(translator => translator.HourlyRate)
                .IsRequired();
        });
            
    }
}
