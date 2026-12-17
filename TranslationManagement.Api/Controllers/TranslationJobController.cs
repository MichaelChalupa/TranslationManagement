using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TranslationManagement.Api.Controllers.Common;
using TranslationManagement.Api.Requests;
using TranslationManagement.Application.TranslationJobs;
using TranslationManagement.Application.TranslationJobs.DTO;
using TranslationManagement.Domain.Common;

namespace TranslationManagement.Api.Controllers;

[ApiController]
[Route("api/jobs")]
public sealed class TranslationJobController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TranslationJobDto>>> GetJobs(
        [FromServices] GetTranslationJobsHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(cancellationToken);

        if (!result.IsSuccess)
        {
            return this.ToErrorResponse(result.Error!);
        }

        return Ok(result.Value);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TranslationJobDto>> GetJob(
        int id,
        [FromServices] GetTranslationJobByIdHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new GetTranslationJobByIdCommand(id),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return this.ToErrorResponse(result.Error!);
        }

        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<ActionResult<TranslationJobDto>> CreateJob(
        CreateTranslationJobRequest request,
        [FromServices] CreateTranslationJobHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new CreateTranslationJobCommand(request.CustomerName, request.OriginalContent),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return this.ToErrorResponse(result.Error!);
        }

        return CreatedAtAction(nameof(GetJob), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPost("from-file")]
    public async Task<ActionResult<TranslationJobDto>> CreateJobFromFile(
        [FromForm] CreateTranslationJobFromFileRequest request,
        [FromServices] CreateTranslationJobFromFileHandler handler,
        CancellationToken cancellationToken)
    {
        await using var fileContent = request.File.OpenReadStream();
        var result = await handler.HandleAsync(
            new CreateTranslationJobFromFileCommand(
                request.File.FileName,
                request.CustomerName,
                fileContent),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return this.ToErrorResponse(result.Error!);
        }

        return CreatedAtAction(nameof(GetJob), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}/status")]
    public async Task<ActionResult<TranslationJobDto>> UpdateJobStatus(
        int id,
        UpdateTranslationJobStatusRequest request,
        [FromServices] UpdateTranslationJobStatusHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new UpdateTranslationJobStatusCommand(id, request.Status),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return this.ToErrorResponse(result.Error!);
        }

        return Ok(result.Value);
    }
}
