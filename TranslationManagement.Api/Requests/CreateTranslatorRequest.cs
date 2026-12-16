using System.ComponentModel.DataAnnotations;

namespace TranslationManagement.Api.Requests;

public class CreateTranslatorRequest
{
    [Required]
    public required string Name { get; init; }

    [Range(0, double.MaxValue)]
    public required decimal HourlyRate { get; init; }

    [Required]
    public required string CreditCardNumber { get; init; }
}