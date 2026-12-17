using System.ComponentModel.DataAnnotations;

namespace TranslationManagement.Api.Requests;

public sealed class CreateTranslationJobRequest
{
    [Required]
    public required string CustomerName { get; init; }

    [Required]
    public required string OriginalContent { get; init; }
}
