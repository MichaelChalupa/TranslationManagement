using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TranslationManagement.Api.Controlers;
using TranslationManagement.Api.Requests;
using TranslationManagement.Application.Translators;
using TranslationManagement.Application.Translators.Common;
using TranslationManagement.Application.Translators.DTO;
using TranslationManagement.Domain.Common;
using TranslationManagement.Domain.Model.Translators;

namespace UnitTests;

public sealed class TranslatorLookupTests
{
    [Test]
    public async Task GetById_ExistingTranslator_ReturnsTranslator()
    {
        var translator = CreateTranslator(42, "Ada");
        var repository = new Mock<ITranslatorRepository>();
        repository.Setup(x => x.GetByIdAsync(42, CancellationToken.None)).ReturnsAsync(translator);

        var result = await new GetTranslatorByIdHandler(repository.Object)
            .HandleAsync(new GetTranslatorByIdCommand(42), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value!.Id, Is.EqualTo(42));
        Assert.That(result.Value.Name, Is.EqualTo("Ada"));
    }

    [Test]
    public async Task GetById_MissingTranslator_ReturnsNotFound()
    {
        var repository = new Mock<ITranslatorRepository>();

        var result = await new GetTranslatorByIdHandler(repository.Object)
            .HandleAsync(new GetTranslatorByIdCommand(42), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }

    [Test]
    public async Task AddTranslator_ReturnsLocationForCreatedId()
    {
        var repository = new Mock<ITranslatorRepository>();
        repository.Setup(x => x.AddAsync(It.IsAny<Translator>(), CancellationToken.None))
            .Callback<Translator, CancellationToken>((translator, _) => SetId(translator, 42))
            .Returns(Task.CompletedTask);
        var controller = new TranslatorManagementController();
        var request = new CreateTranslatorRequest { Name = "Ada", HourlyRate = 10, CreditCardNumber = "123" };

        var result = await controller.AddTranslator(request, new CreateTranslatorHandler(repository.Object), CancellationToken.None);

        var created = (CreatedAtActionResult)result.Result!;
        Assert.That(created.ActionName, Is.EqualTo(nameof(TranslatorManagementController.GetTranslator)));
        Assert.That(created.RouteValues!["id"], Is.EqualTo(42));
    }

    [Test]
    public async Task GetTranslators_WithName_SearchesForThatName()
    {
        var repository = new Mock<ITranslatorRepository>();
        repository.Setup(x => x.GetByNameAsync("Ada", CancellationToken.None))
            .ReturnsAsync(new[] { CreateTranslator(1, "Ada"), CreateTranslator(2, "Ada") });
        var controller = new TranslatorManagementController
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        var result = await controller.GetTranslators("Ada", new GetTranslatorsHandler(repository.Object),
            new GetTranslatorsByNameHandler(repository.Object), CancellationToken.None);

        var ok = (OkObjectResult)result.Result!;
        Assert.That(((IReadOnlyList<TranslatorDto>)ok.Value!).Select(x => x.Id), Is.EquivalentTo(new[] { 1, 2 }));
        repository.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private static Translator CreateTranslator(int id, string name)
    {
        var translator = Translator.CreateApplicant(name, 10, "123").Value!;
        SetId(translator, id);
        return translator;
    }

    private static void SetId(Translator translator, int id) =>
        typeof(Translator).GetProperty(nameof(Translator.Id), BindingFlags.Instance | BindingFlags.Public)!
            .SetValue(translator, id);
}
