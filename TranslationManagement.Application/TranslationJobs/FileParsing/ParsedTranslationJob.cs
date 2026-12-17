namespace TranslationManagement.Application.TranslationJobs.FileParsing;

public sealed record ParsedTranslationJob(
    string CustomerName,
    string OriginalContent);
