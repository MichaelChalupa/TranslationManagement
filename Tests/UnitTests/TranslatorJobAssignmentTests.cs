using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Moq;
using TranslationManagement.Application.TranslationJobs.Abstractions;
using TranslationManagement.Application.Translators;
using TranslationManagement.Application.Translators.Common;
using TranslationManagement.Application.Translators.DTO;
using TranslationManagement.Domain.Common;
using TranslationManagement.Domain.Model.Job;
using TranslationManagement.Domain.Model.Translators;
using TranslationManagement.Infrastructure.Persistence;

namespace UnitTests;

public sealed class TranslatorJobAssignmentTests
{
    [Test]
    public async Task HandleAsync_CertifiedTranslatorAndUnassignedJob_SavesAssignment()
    {
        var translator = CreateTranslator(1, TranslatorStatus.Certified);
        var job = CreateJob(10);
        var translators = new Mock<ITranslatorRepository>();
        var jobs = new Mock<ITranslationJobRepository>();
        translators.Setup(x => x.GetByIdAsync(translator.Id, CancellationToken.None)).ReturnsAsync(translator);
        jobs.Setup(x => x.GetByIdAsync(job.Id, CancellationToken.None)).ReturnsAsync(job);
        var handler = new AssignTranslationJobHandler(translators.Object, jobs.Object);

        var result = await handler.HandleAsync(new(translator.Id, job.Id), CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Value!.JobId, Is.EqualTo(job.Id));
            Assert.That(job.TranslatorId, Is.EqualTo(translator.Id));
            Assert.That(translator.AssignedJobs, Does.Contain(job));
        });
        jobs.Verify(x => x.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task HandleAsync_NonCertifiedTranslator_RejectsAssignmentWithoutSaving()
    {
        var translator = CreateTranslator(1, TranslatorStatus.Applicant);
        var job = CreateJob(10);
        var translators = new Mock<ITranslatorRepository>();
        var jobs = new Mock<ITranslationJobRepository>();
        translators.Setup(x => x.GetByIdAsync(translator.Id, CancellationToken.None)).ReturnsAsync(translator);
        jobs.Setup(x => x.GetByIdAsync(job.Id, CancellationToken.None)).ReturnsAsync(job);
        var handler = new AssignTranslationJobHandler(translators.Object, jobs.Object);

        var result = await handler.HandleAsync(new(translator.Id, job.Id), CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Error!.Code, Is.EqualTo("TranslationJob.TranslatorNotCertified"));
            Assert.That(job.TranslatorId, Is.Null);
        });
        jobs.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task HandleAsync_ExistingTranslator_ReturnsJobsFromRepositoryForThatTranslator()
    {
        var translator = CreateTranslator(1, TranslatorStatus.Certified);
        var expected = new AssignedTranslationJobDto(10, "Customer", JobStatus.New, 1.0);
        var translators = new Mock<ITranslatorRepository>();
        var jobs = new Mock<ITranslationJobRepository>();
        translators.Setup(x => x.GetByIdAsync(translator.Id, CancellationToken.None)).ReturnsAsync(translator);
        jobs.Setup(x => x.GetByTranslatorIdAsync(translator.Id, CancellationToken.None))
            .ReturnsAsync((IReadOnlyList<AssignedTranslationJobDto>)[expected]);
        var handler = new GetTranslatorJobsHandler(translators.Object, jobs.Object);

        var result = await handler.HandleAsync(new(translator.Id), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.EqualTo(new[] { expected }));
        jobs.Verify(x => x.GetByTranslatorIdAsync(translator.Id, CancellationToken.None), Times.Once);
    }

    [Test]
    public void AssignTo_JobAssignedToAnotherTranslator_ReturnsConflict()
    {
        var first = CreateTranslator(1, TranslatorStatus.Certified);
        var second = CreateTranslator(2, TranslatorStatus.Certified);
        var job = CreateJob(10);
        job.AssignTo(first);

        var result = job.AssignTo(second);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.Conflict));
            Assert.That(job.TranslatorId, Is.EqualTo(first.Id));
            Assert.That(first.AssignedJobs, Does.Contain(job));
            Assert.That(second.AssignedJobs, Is.Empty);
        });
    }

    [Test]
    public async Task SaveChangesAsync_AssignedJob_PersistsOneToManyRelationship()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite("Data Source=:memory:").Options;
        await using var context = new AppDbContext(options);
        await context.Database.OpenConnectionAsync();
        await context.Database.EnsureCreatedAsync();
        var translator = CreateTranslator(0, TranslatorStatus.Certified);
        var job = CreateJob(0);
        job.AssignTo(translator);
        context.AddRange(translator, job);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var storedTranslator = await context.Translators.Include(x => x.AssignedJobs).SingleAsync();
        var storedJob = await context.TranslationJobs.SingleAsync();

        Assert.Multiple(() =>
        {
            Assert.That(storedJob.TranslatorId, Is.EqualTo(storedTranslator.Id));
            Assert.That(storedTranslator.AssignedJobs.Select(x => x.Id), Is.EquivalentTo(new[] { storedJob.Id }));
        });
    }

    private static Translator CreateTranslator(int id, TranslatorStatus status)
    {
        var translator = Translator.CreateApplicant("Ada Lovelace", 100m, "4111111111111111").Value!;
        translator.UpdateStatus(status);
        SetId(translator, id);
        return translator;
    }

    private static TranslationJob CreateJob(int id)
    {
        var job = TranslationJob.CreateNew("Customer", "Translate this text").Value!;
        SetId(job, id);
        return job;
    }

    private static void SetId<T>(T entity, int id) =>
        typeof(T).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public)!.SetValue(entity, id);
}
