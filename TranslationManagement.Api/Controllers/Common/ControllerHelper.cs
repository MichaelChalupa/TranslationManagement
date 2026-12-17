using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using TranslationManagement.Domain.Common;

namespace TranslationManagement.Api.Controllers.Common;

public static class ControllerHelper
{
    public static ActionResult ToErrorResponse(this ControllerBase controller, Error error)
    {
        return error.Type switch
        {
            ErrorType.Validation => controller.ValidationProblem(CreateValidationProblem(error)),
            ErrorType.NotFound => controller.NotFound(
                CreateProblemDetails(error, "Resource not found", 404)),
            ErrorType.Conflict => controller.Conflict(
                CreateProblemDetails(error, "Request conflict", 409)),
            _ => controller.StatusCode(
                500,
                CreateProblemDetails(error, "An unexpected error occurred.", 500))
        };
    }

    private static ValidationProblemDetails CreateValidationProblem(Error error)
    {
        var problemDetails = new ValidationProblemDetails(
            new Dictionary<string, string[]>
            {
                [error.Field ?? "request"] = [error.Message]
            });

        problemDetails.Extensions["code"] = error.Code;
        return problemDetails;
    }

    private static ProblemDetails CreateProblemDetails(
        Error error,
        string title,
        int status)
    {
        var problemDetails = new ProblemDetails
        {
            Title = title,
            Detail = error.Message,
            Status = status
        };

        problemDetails.Extensions["code"] = error.Code;
        return problemDetails;
    }
}
