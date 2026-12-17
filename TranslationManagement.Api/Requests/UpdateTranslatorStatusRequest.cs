using System.ComponentModel.DataAnnotations;

namespace TranslationManagement.Api.Requests;

public class UpdateTranslatorStatusRequest
{
    [Required]
    public required string Status { get; init; }
}
