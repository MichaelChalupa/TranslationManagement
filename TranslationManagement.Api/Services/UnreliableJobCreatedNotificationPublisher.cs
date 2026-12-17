using System;
using System.Threading;
using System.Threading.Tasks;
using External.ThirdParty.Services;
using Microsoft.Extensions.Logging;
using TranslationManagement.Application.TranslationJobs.Abstractions;

namespace TranslationManagement.Api.Services;

public sealed class UnreliableJobCreatedNotificationPublisher : IJobCreatedNotificationPublisher
{
    private const int MaximumAttempts = 3;

    private readonly INotificationService _notificationService;
    private readonly ILogger<UnreliableJobCreatedNotificationPublisher> _logger;

    public UnreliableJobCreatedNotificationPublisher(
        INotificationService notificationService,
        ILogger<UnreliableJobCreatedNotificationPublisher> logger)
    {
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task PublishAsync(int jobId, CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaximumAttempts; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                if (await _notificationService.SendNotification($"Job created: {jobId}"))
                {
                    _logger.LogInformation("Job-created notification sent for job {JobId}.", jobId);
                    return;
                }
            }
            catch (Exception exception)
            {
                _logger.LogWarning(
                    exception,
                    "Job-created notification attempt {Attempt} failed for job {JobId}.",
                    attempt,
                    jobId);
            }
        }

        _logger.LogError(
            "Job-created notification could not be sent after {MaximumAttempts} attempts for job {JobId}.",
            MaximumAttempts,
            jobId);
    }
}
