namespace TranslationManagement.Application.TranslationJobs.Abstractions;

public interface IJobCreatedNotificationPublisher
{
    Task PublishAsync(int jobId, CancellationToken cancellationToken);
}
