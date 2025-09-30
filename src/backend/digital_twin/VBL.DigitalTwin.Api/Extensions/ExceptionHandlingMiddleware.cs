using System.Net;
using System.Text.Json;
using VBL.DigitalTwin.Api.Exceptions;
using VBL.DigitalTwin.Api.Models;

namespace VBL.DigitalTwin.Api.Extensions;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (EventApiBadRequestException ex)
        {
            // Repassa o erro exatamente no formato esperado
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";

            var result = new
            {
                type = "BadRequest",
                title = ex.Message,
                status = ex.StatusCode,
                detail = ex.Detail
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(result));
        }
        catch (EventApiUnavailableException ex)
        {
            // Para indisponibilidade, retorna 503
            context.Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
            context.Response.ContentType = "application/json";

            var result = new
            {
                type = "ServiceUnavailable",
                title = ex.Message,
                status = 503,
                detail = ex.InnerException?.Message
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(result));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro inesperado");

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var result = new
            {
                type = "InternalServerError",
                title = "Unexpected error",
                status = 500,
                detail = ex.Message
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(result));
        }
    }
}