using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace CelsiaInternet.Api.Common;

public class ExceptionHandlingMiddleware
{
    private const int MySqlDuplicateEntry = 1062;
    private const int MySqlForeignKeyRestrict = 1451;

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (RegistroExistenteException ex)
        {
            await WriteProblemAsync(context, HttpStatusCode.Conflict, ex.Message);
        }
        catch (RecursoNoEncontradoException ex)
        {
            await WriteProblemAsync(context, HttpStatusCode.NotFound, ex.Message);
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: MySqlDuplicateEntry })
        {
            await WriteProblemAsync(context, HttpStatusCode.Conflict, "El registro ya existe");
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: MySqlForeignKeyRestrict })
        {
            await WriteProblemAsync(context, HttpStatusCode.Conflict,
                "No se puede eliminar: el cliente tiene servicios contratados asociados");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado procesando {Path}", context.Request.Path);
            await WriteProblemAsync(context, HttpStatusCode.InternalServerError, "Ocurrió un error inesperado");
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, HttpStatusCode statusCode, string message)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var payload = JsonSerializer.Serialize(new { mensaje = message });
        await context.Response.WriteAsync(payload);
    }
}
