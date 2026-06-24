using System.Reflection;
using System.Security.Claims;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace IREUA.WebAPI.Security;

public sealed class AuditLogFilter : IAsyncActionFilter
{
    private static readonly HashSet<string> AuditedMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        HttpMethods.Post,
        HttpMethods.Put,
        HttpMethods.Patch,
        HttpMethods.Delete
    };

    private readonly IREUADbContext _dbContext;

    public AuditLogFilter(IREUADbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executedContext = await next();

        if (executedContext.Exception is not null || !AuditedMethods.Contains(context.HttpContext.Request.Method))
        {
            return;
        }

        var controller = context.RouteData.Values["controller"]?.ToString();
        if (string.IsNullOrWhiteSpace(controller) || controller.Equals("LogsAuditorium", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var utilizadorId = ObterUtilizadorId(context.HttpContext.User);
        if (utilizadorId <= 0)
        {
            return;
        }

        var statusCode = ObterStatusCode(executedContext.Result);
        if (statusCode is < 200 or >= 400)
        {
            return;
        }

        var acao = context.HttpContext.Request.Method.ToUpperInvariant();
        var registroId = ObterRegistroId(context, executedContext.Result);
        var descricao = $"{acao} em {controller}";

        _dbContext.LogsAuditoria.Add(new LogsAuditorium(utilizadorId, acao, controller, registroId, descricao));
        await _dbContext.SaveChangesAsync(context.HttpContext.RequestAborted);
    }

    private static int ObterUtilizadorId(ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? user.FindFirstValue("sub")
            ?? user.FindFirstValue("UserId");

        return int.TryParse(value, out var id) ? id : 0;
    }

    private static int ObterStatusCode(IActionResult? result)
    {
        return result switch
        {
            ObjectResult objectResult => objectResult.StatusCode ?? StatusCodes.Status200OK,
            StatusCodeResult statusCodeResult => statusCodeResult.StatusCode,
            EmptyResult => StatusCodes.Status200OK,
            _ => StatusCodes.Status200OK
        };
    }

    private static string ObterRegistroId(ActionExecutingContext context, IActionResult? result)
    {
        if (context.RouteData.Values.TryGetValue("id", out var routeId) && routeId is not null)
        {
            return routeId.ToString() ?? "N/A";
        }

        if (result is ObjectResult { Value: not null } objectResult)
        {
            var id = objectResult.Value.GetType()
                .GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase)
                ?.GetValue(objectResult.Value);

            if (id is not null)
            {
                return id.ToString() ?? "N/A";
            }
        }

        return "N/A";
    }
}
