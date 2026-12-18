using External.ThirdParty.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using System.Text.Json.Serialization;
using TranslationManagement.Api.Services;
using TranslationManagement.Api.Middleware;
using TranslationManagement.Application.TranslationJobs;
using TranslationManagement.Application.TranslationJobs.Abstractions;
using TranslationManagement.Application.TranslationJobs.FileParsing;
using TranslationManagement.Application.Translators;
using TranslationManagement.Application.Translators.Common;
using TranslationManagement.Infrastructure.Persistence;
using TranslationManagement.Infrastructure.Persistence.Repositories;

namespace TranslationManagement.Api;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.AddControllers()
            .AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter()));
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "TranslationManagement.Api", Version = "v1" });
        });

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(
                Configuration.GetConnectionString("TranslationManagement") ??
                "Data Source=translation-management.db"));

        services.AddScoped<ITranslatorRepository, EfTranslatorRepository>();
        services.AddScoped<ITranslationJobRepository, EfTranslationJobRepository>();

        services.AddScoped<CreateTranslatorHandler>();
        services.AddScoped<GetTranslatorsHandler>();
        services.AddScoped<GetTranslatorByIdHandler>();
        services.AddScoped<GetTranslatorsByNameHandler>();
        services.AddScoped<UpdateTranslatorStatusHandler>();
        services.AddScoped<AssignTranslationJobHandler>();
        services.AddScoped<GetTranslatorJobsHandler>();

        services.AddSingleton<INotificationService, UnreliableNotificationService>();
        services.AddScoped<IJobCreatedNotificationPublisher, UnreliableJobCreatedNotificationPublisher>();
        services.AddSingleton<ITranslationJobFileParser, TextTranslationJobFileParser>();
        services.AddSingleton<ITranslationJobFileParser, XmlTranslationJobFileParser>();
        services.AddSingleton<ITranslationJobFileParserFactory, TranslationJobFileParserFactory>();
        services.AddScoped<CreateTranslationJobHandler>();
        services.AddScoped<CreateTranslationJobFromFileHandler>();
        services.AddScoped<GetTranslationJobsHandler>();
        services.AddScoped<GetTranslationJobByIdHandler>();
        services.AddScoped<UpdateTranslationJobStatusHandler>();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseExceptionHandler();

        app.UseSwagger();
        app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "TranslationManagement.Api v1"));

        app.UseRouting();
        app.UseAuthorization();
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }
}
