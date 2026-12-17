using TranslationManagement.Domain.Common;
using TranslationManagement.Domain.Model.Translators;

namespace TranslationManagement.Domain.Model.Job;

public sealed class TranslationJob
{
    private const double PricePerCharacter = 0.01; // TODO: Configurable?

    public int Id { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;
    public JobStatus Status { get; private set; } // TODO: can change status without assigned translator
    public string OriginalContent { get; private set; } = string.Empty;
    public string TranslatedContent { get; private set; } = string.Empty;
    public double Price { get; private set; }
    public int? TranslatorId { get; private set; }
    public Translator? Translator { get; private set; }

    private TranslationJob() { }

    private TranslationJob(string customerName, string originalContent)
    {
        CustomerName = customerName;
        OriginalContent = originalContent;
        TranslatedContent = string.Empty;
        Status = JobStatus.New;
        Price = originalContent.Length * PricePerCharacter;
    }

    public static Result<TranslationJob> CreateNew(
        string customerName,
        string originalContent)
    {
        if (string.IsNullOrWhiteSpace(customerName))
        {
            return Result<TranslationJob>.Failure(
                new Error("TranslationJob.CustomerNameRequired", "Customer name is required.", ErrorType.Validation, nameof(customerName)));
        }

        if (string.IsNullOrWhiteSpace(originalContent))
        {
            return Result<TranslationJob>.Failure(
                new Error("TranslationJob.OriginalContentRequired", "Original content is required.", ErrorType.Validation, nameof(originalContent)));
        }

        return Result<TranslationJob>.Success(
            new TranslationJob(customerName.Trim(), originalContent));
    }

    public Result<TranslationJob> UpdateStatus(JobStatus newStatus) // TODO: can change status without assigned translator
    {
        var isValidTransition = (Status, newStatus) switch
        {
            (JobStatus.New, JobStatus.InProgress) => true,
            (JobStatus.InProgress, JobStatus.Completed) => true,
            _ => false
        };

        if (!isValidTransition)
        {
            return Result<TranslationJob>.Failure(new Error(
                "TranslationJob.InvalidStatusTransition",
                $"Cannot change a job from {Status} to {newStatus}.",
                ErrorType.Validation,
                nameof(newStatus)));
        }

        Status = newStatus;
        return Result<TranslationJob>.Success(this);
    }

    public Result<TranslationJob> AssignTo(Translator translator)
    {
        ArgumentNullException.ThrowIfNull(translator);

        if (translator.Status != TranslatorStatus.Certified)
        {
            return Result<TranslationJob>.Failure(new Error(
                "TranslationJob.TranslatorNotCertified",
                "Only certified translators can be assigned to a job.",
                ErrorType.Validation,
                nameof(translator)));
        }

        if (TranslatorId == translator.Id)
        {
            return Result<TranslationJob>.Success(this);
        }

        if (TranslatorId is not null)
        {
            return Result<TranslationJob>.Failure(new Error(
                "TranslationJob.AlreadyAssigned",
                "This job is already assigned to another translator.",
                ErrorType.Conflict,
                nameof(TranslatorId)));
        }

        Translator = translator;
        TranslatorId = translator.Id;
        translator.AddAssignedJob(this);

        return Result<TranslationJob>.Success(this);
    }

    public static JobStatus? TryParseStatus(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return null;
        }

        return status.Trim().ToLowerInvariant() switch
        {
            "new" => JobStatus.New,
            "inprogress" => JobStatus.InProgress,
            "completed" => JobStatus.Completed,
            _ => null
        };
    }
}
