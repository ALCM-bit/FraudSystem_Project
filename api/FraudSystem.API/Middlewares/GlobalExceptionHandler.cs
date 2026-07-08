using FraudSystem.Application.Exceptions;
using FraudSystem.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace FraudSystem.API.Middlewares;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger = logger;

    private static readonly List<ExceptionMapping> ExceptionMappings =
    [
        new (typeof(NotFoundException), StatusCodes.Status404NotFound, LogLevel.Warning),
        new (typeof(ConflictException), StatusCodes.Status409Conflict, LogLevel.Warning),
        new (typeof(AccountAlreadyExistsException), StatusCodes.Status409Conflict, LogLevel.Warning),
        new (typeof(DomainException), StatusCodes.Status400BadRequest, LogLevel.Warning),
    ];

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var mapping = ExceptionMappings.FirstOrDefault(m => m.ExceptionType.IsAssignableFrom(exception.GetType()));
        var statusCode = mapping?.StatusCode ?? StatusCodes.Status500InternalServerError;
        var message = mapping is not null ? exception.Message : "Internal Server Error";
        var logLevel = mapping?.LogLevel ?? LogLevel.Error;
        
        _logger.Log(logLevel, exception, "Exception caught. Path: {Path} | Status: {StatusCode}", 
            httpContext.Request.Path, statusCode);
        
        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(new
        {
            error = message,
            statusCode
        }, cancellationToken);
        
        return true;
    }
    
    public record ExceptionMapping(Type ExceptionType, int StatusCode, LogLevel LogLevel);
}
