using TranslationManagement.Domain.Model.Job;

namespace TranslationManagement.Application.Translators.DTO;

public sealed record AssignedTranslationJobDto(
    int JobId,
    string CustomerName,
    JobStatus Status,
    double Price);
