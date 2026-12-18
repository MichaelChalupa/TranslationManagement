using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using TranslationManagement.Api.Middleware;

namespace UnitTests;

public class ExceptionHandlerLoggingTests
{
    [Test]
    public async Task LogsExceptionAsErrorAndReturnsProblemResponse()
    {
        var logger = new Mock<ILogger<GlobalExceptionHandler>>();
        var handler = new GlobalExceptionHandler(logger.Object);
        var exception = new InvalidOperationException("private error");
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        var handled = await handler.TryHandleAsync(context, exception, CancellationToken.None);

        logger.Verify(l => l.Log(LogLevel.Error, It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((_, _) => true), exception,
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
        context.Response.Body.Position = 0;
        using var body = await JsonDocument.ParseAsync(context.Response.Body);
        Assert.That(handled, Is.True);
        Assert.That(context.Response.StatusCode, Is.EqualTo(500));
        Assert.That(context.Response.ContentType, Does.StartWith("application/problem+json"));
        Assert.That(body.RootElement.ToString(), Does.Not.Contain("private error"));
    }
}
