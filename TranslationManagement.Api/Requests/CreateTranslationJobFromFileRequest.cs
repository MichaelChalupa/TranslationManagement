using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace TranslationManagement.Api.Requests;

public sealed class CreateTranslationJobFromFileRequest
{
    [Required]
    public required IFormFile File { get; init; }

    public string? CustomerName { get; init; }
}
