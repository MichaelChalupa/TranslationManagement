using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TranslationManagement.Api.Controllers.Common;
using TranslationManagement.Api.Requests;
using TranslationManagement.Application.Translators;
using TranslationManagement.Application.Translators.DTO;

namespace TranslationManagement.Api.Controlers;

[ApiController]
[Route("api/translators")]
public class TranslatorManagementController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TranslatorDto>>> GetTranslators(
        [FromQuery] string name,
        [FromServices] GetTranslatorsHandler handler,
        [FromServices] GetTranslatorsByNameHandler searchHandler,
        CancellationToken cancellationToken)
    {
        var result = name is null && !Request.Query.ContainsKey("name")
            ? await handler.HandleAsync(cancellationToken)
            : await searchHandler.HandleAsync(new GetTranslatorsByNameCommand(name ?? string.Empty), cancellationToken);

        if (!result.IsSuccess)
        {
            return this.ToErrorResponse(result.Error!);
        }

        return Ok(result.Value);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TranslatorDto>> GetTranslator(
        int id,
        [FromServices] GetTranslatorByIdHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new GetTranslatorByIdCommand(id),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return this.ToErrorResponse(result.Error!);
        }

        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<ActionResult<TranslatorDto>> AddTranslator(
        CreateTranslatorRequest request,
        [FromServices] CreateTranslatorHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new CreateTranslatorCommand(request.Name, request.HourlyRate, request.CreditCardNumber),
            cancellationToken);
        
        if (!result.IsSuccess)
        {
            return this.ToErrorResponse(result.Error!);
        }

        return CreatedAtAction(nameof(GetTranslator),
            new { id = result.Value!.Id },
            result.Value);
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<TranslatorDto>> UpdateTranslatorStatus(
        int id,
        UpdateTranslatorStatusRequest request,
        [FromServices] UpdateTranslatorStatusHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new UpdateTranslatorStatusCommand(id, request.Status),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return this.ToErrorResponse(result.Error!);
        }

        return Ok(result.Value);
    }

    [HttpGet("{id:int}/jobs")]
    public async Task<ActionResult<IReadOnlyList<AssignedTranslationJobDto>>> GetTranslatorJobs(
        int id,
        [FromServices] GetTranslatorJobsHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new GetTranslatorJobsCommand(id),
            cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToErrorResponse(result.Error!);
        }
        return Ok(result.Value);
    }

    [HttpPut("{translatorId:int}/jobs/{jobId:int}")]
    public async Task<ActionResult<AssignedTranslationJobDto>> AssignJobToTranslator(
        int translatorId,
        int jobId,
        [FromServices] AssignTranslationJobHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new AssignTranslationJobCommand(translatorId, jobId),
            cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToErrorResponse(result.Error!);
        }

        return Ok(result.Value);
    }
}
