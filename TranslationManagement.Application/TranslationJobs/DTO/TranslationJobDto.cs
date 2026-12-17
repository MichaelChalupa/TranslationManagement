using TranslationManagement.Domain.Model.Job;

namespace TranslationManagement.Application.TranslationJobs.DTO;

public sealed record TranslationJobDto(
    int Id,
    string CustomerName,
    JobStatus Status,
    string OriginalContent,
    string TranslatedContent,
    double Price);
