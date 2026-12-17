using System.Reflection;
using Moq;
using TranslationManagement.Application.TranslationJobs;
using TranslationManagement.Application.TranslationJobs.Abstractions;
using TranslationManagement.Domain.Model.Job;

namespace UnitTests;

public sealed class TranslationJobWorkflowTests
{
    [Test]
    public async Task HandleAsync_ValidNewJob_SavesBeforePublishingNotification()
    {
        var events = new List<string>();
        TranslationJob? addedJob = null;
        var repository = new Mock<ITranslationJobRepository>();
        var publisher = new Mock<IJobCreatedNotificationPublisher>();
        repository.Setup(x => x.AddAsync(It.IsAny<TranslationJob>(), CancellationToken.None))
            .Callback<TranslationJob, CancellationToken>((job, _) => { addedJob = job; events.Add("add"); })
            .Returns(Task.CompletedTask);
        repository.Setup(x => x.SaveChangesAsync(CancellationToken.None))
            .Callback(() => { SetId(addedJob!, 42); events.Add("save"); })
            .Returns(Task.CompletedTask);
        publisher.Setup(x => x.PublishAsync(42, CancellationToken.None))
            .Callback(() => events.Add("publish:42"))
            .Returns(Task.CompletedTask);
        var handler = new CreateTranslationJobHandler(repository.Object, publisher.Object);

        var result = await handler.HandleAsync(new("Northwind", "Translate this"), CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Value!.Id, Is.EqualTo(42));
            Assert.That(addedJob!.CustomerName, Is.EqualTo("Northwind"));
            Assert.That(events, Is.EqualTo(new[] { "add", "save", "publish:42" }));
        });
        publisher.Verify(x => x.PublishAsync(42, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task HandleAsync_NewJobMovedToInProgress_SavesNewStatus()
    {
        var job = CreateJob();
        var repository = RepositoryWith(job);
        var handler = new UpdateTranslationJobStatusHandler(repository.Object);

        var result = await handler.HandleAsync(new(job.Id, "inprogress"), CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Value!.Status, Is.EqualTo(JobStatus.InProgress));
            Assert.That(job.Status, Is.EqualTo(JobStatus.InProgress));
        });
        repository.Verify(x => x.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task HandleAsync_NewJobMovedDirectlyToCompleted_RejectsWithoutSaving()
    {
        var job = CreateJob();
        var repository = RepositoryWith(job);
        var handler = new UpdateTranslationJobStatusHandler(repository.Object);

        var result = await handler.HandleAsync(new(job.Id, "completed"), CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Error!.Code, Is.EqualTo("TranslationJob.InvalidStatusTransition"));
            Assert.That(job.Status, Is.EqualTo(JobStatus.New));
        });
        repository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private static Mock<ITranslationJobRepository> RepositoryWith(TranslationJob job)
    {
        var repository = new Mock<ITranslationJobRepository>();
        repository.Setup(x => x.GetByIdAsync(job.Id, CancellationToken.None)).ReturnsAsync(job);
        return repository;
    }

    private static TranslationJob CreateJob()
    {
        var job = TranslationJob.CreateNew("Northwind", "Translate this").Value!;
        SetId(job, 7);
        return job;
    }

    private static void SetId(TranslationJob job, int id) =>
        typeof(TranslationJob).GetProperty(nameof(TranslationJob.Id), BindingFlags.Instance | BindingFlags.Public)!
            .SetValue(job, id);
}
