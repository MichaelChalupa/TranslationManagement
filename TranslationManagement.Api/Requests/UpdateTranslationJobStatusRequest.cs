using System.ComponentModel.DataAnnotations;

namespace TranslationManagement.Api.Requests;

public sealed class UpdateTranslationJobStatusRequest
{
    [Required]
    public required string Status { get; init; }
}
