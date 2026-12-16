using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TranslationManagement.Api.Requests;
using TranslationManagement.Application.Translators;
using TranslationManagement.Application.Translators.DTO;
using TranslationManagement.Domain.Model.Translator;

namespace TranslationManagement.Api.Controlers;

[ApiController]
[Route("api/TranslatorsManagement/[action]")]
public class TranslatorManagementController : ControllerBase
{
    //private readonly ILogger<TranslatorManagementController> _logger;
    //private AppDbContext _context;

    //public TranslatorManagementController(IServiceScopeFactory scopeFactory, ILogger<TranslatorManagementController> logger)
    //{
    //    _context = scopeFactory.CreateScope().ServiceProvider.GetService<AppDbContext>();
    //    _logger = logger;
    //}

    //[HttpGet]
    //public TranslatorModel[] GetTranslators()
    //{
    //    return _context.Translators.ToArray();
    //}

    [HttpGet]
    public Task<ActionResult<TranslatorDto>> GetTranslatorsByName(string name)
    {
        throw new NotImplementedException();
        //return Task.FromResult(Ok(new TranslatorDto()));
    }

    //[HttpPost]
    //public bool AddTranslator(TranslatorModel translator)
    //{
    //    _context.Translators.Add(translator);
    //    return _context.SaveChanges() > 0;
    //}


    [HttpPost]
    public async Task<ActionResult<TranslatorDto>> AddTranslator(
        CreateTranslatorRequest request,
        [FromServices] CreateTranslatorHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(
            new CreateTranslatorCommand(request.Name, request.HourlyRate, request.CreditCardNumber),
            cancellationToken);
        
        if (!result.IsSuccess)
        {
            var errors = result.Errors
                .GroupBy(error => error.Field)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.Message).ToArray());

            return ValidationProblem(new ValidationProblemDetails(errors));     
        }

        return CreatedAtAction(nameof(GetTranslatorsByName),
            new { name = result.Value!.Name },
            result.Value);
    }

    //[HttpPost]
    //public string UpdateTranslatorStatus(int Translator, string newStatus = "")
    //{
    //    _logger.LogInformation("User status update request: " + newStatus + " for user " + Translator.ToString());
    //    if (TranslatorStatuses.Where(status => status == newStatus).Count() == 0)
    //    {
    //        throw new ArgumentException("unknown status");
    //    }

    //    var job = _context.Translators.Single(j => j.Id == Translator);
    //    job.Status = newStatus;
    //    _context.SaveChanges();

    //    return "updated";
    //}
}
