using TranslationManagement.Application.TranslationJobs.Abstractions;
using TranslationManagement.Application.TranslationJobs.DTO;
using TranslationManagement.Domain.Common;
using TranslationManagement.Domain.Model.Job;

namespace TranslationManagement.Application.TranslationJobs;

public sealed record CreateTranslationJobCommand(
    string CustomerName,
    string OriginalContent);

public sealed class CreateTranslationJobHandler
{
    private readonly ITranslationJobRepository _translationJobs;
    private readonly IJobCreatedNotificationPublisher _notificationPublisher;

    public CreateTranslationJobHandler(
        ITranslationJobRepository translationJobs,
        IJobCreatedNotificationPublisher notificationPublisher)
    {
        _translationJobs = translationJobs;
        _notificationPublisher = notificationPublisher;
    }

    public async Task<Result<TranslationJobDto>> HandleAsync(
        CreateTranslationJobCommand command,
        CancellationToken cancellationToken)
    {
        var creationResult = TranslationJob.CreateNew(
            command.CustomerName,
            command.OriginalContent);

        if (!creationResult.IsSuccess)
        {
            return Result<TranslationJobDto>.Failure(creationResult.Error!);
        }

        var translationJob = creationResult.Value!;

        await _translationJobs.AddAsync(translationJob, cancellationToken);
        await _translationJobs.SaveChangesAsync(cancellationToken);
        await _notificationPublisher.PublishAsync(translationJob.Id, cancellationToken);

        return Result<TranslationJobDto>.Success(translationJob.ToDto());
    }
}
