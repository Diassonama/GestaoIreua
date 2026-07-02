using System.Security.Claims;
using IREUA.Infrastructure.Persistence.Legacy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace IREUA.WebAPI.Security;

public sealed class MenuPermissionFilter : IAsyncAuthorizationFilter
{
    private static readonly IReadOnlyDictionary<string, string[]> ControllerMenuRoutes =
        new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["DocumentosEmitido"] = ["/documentos"],
            ["TemplatesDocumento"] = ["/templates-documento"],
            ["PrecosDocumento"] = ["/precos-documento"],
            ["Comunidade"] = ["/comunidades"],
            ["Pessoa"] = ["/pessoas"],
            ["EstruturasIgreja"] = ["/estruturas"],
            ["Funco"] = ["/funcoes", "/pessoas"],
            ["TipoPessoa"] = ["/tipos-pessoa", "/pessoas"],
            ["FormacaoAcademica"] = ["/formacoes-academicas", "/pessoas"],
            ["FormacaoReligiosa"] = ["/formacoes-religiosas", "/pessoas"],
            ["Genero"] = ["/generos", "/pessoas"],
            ["EstadosCivi"] = ["/estados-civis", "/pessoas"],
            ["Endereco"] = ["/enderecos", "/comunidades", "/estruturas"],
            ["Municipio"] = ["/municipios", "/enderecos", "/comunidades", "/estruturas"],
            ["Contacto"] = ["/contactos", "/comunidades", "/estruturas"],
            ["Visitante"] = ["/visitantes"],
            ["AnexosMinistro"] = ["/anexos-ministro"],
            ["TiposDocumentosAnexo"] = ["/tipos-documentos-anexo", "/anexos-ministro"],
            ["LogsAuditorium"] = ["/logs-auditoria"],
            ["Menu"] = ["/menus"],
            ["Profile"] = ["/perfis"],
            ["User"] = ["/utilizadores"],
            ["ProfileMenus"] = ["/permissoes"],
            ["Relatorios"] = ["/relatorios", "/mapas-inar"],
            ["ConfiguracaoSistema"] = ["/configuracoes"]
        };

    private readonly IREUADbContext _dbContext;

    public MenuPermissionFilter(IREUADbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (context.ActionDescriptor.EndpointMetadata.Any(metadata => metadata is AllowAnonymousAttribute))
        {
            return;
        }

        var user = context.HttpContext.User;
        if (user.Identity?.IsAuthenticated != true)
        {
            return;
        }

        if (IsAdministrador(user))
        {
            return;
        }

        var requiredRoutes = ResolveRequiredRoutes(context);
        if (requiredRoutes.Length == 0)
        {
            return;
        }

        var profileClaim = user.FindFirstValue("ProfileId");
        if (!int.TryParse(profileClaim, out var profileId) || profileId <= 0)
        {
            context.Result = Forbidden("O token não contém um perfil válido.");
            return;
        }

        var allowedRoutes = await _dbContext.Profiles
            .AsNoTracking()
            .Where(profile => profile.Id == profileId)
            .SelectMany(profile => profile.Menus)
            .Where(menu => menu.IsActive && menu.Route != null)
            .Select(menu => menu.Route!)
            .ToListAsync(context.HttpContext.RequestAborted);

        var allowedSet = allowedRoutes
            .Select(NormalizePath)
            .Where(route => route is not null)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (!requiredRoutes.Any(route => allowedSet.Contains(route)))
        {
            context.Result = Forbidden("O perfil do utilizador não tem permissão para aceder a este recurso.");
        }
    }

    private static string[] ResolveRequiredRoutes(AuthorizationFilterContext context)
    {
        var controller = context.RouteData.Values["controller"]?.ToString();
        if (string.IsNullOrWhiteSpace(controller))
        {
            return [];
        }

        if (controller.Equals("Auth", StringComparison.OrdinalIgnoreCase)
            || controller.Equals("Users", StringComparison.OrdinalIgnoreCase))
        {
            return [];
        }

        if (controller.Equals("Financeiro", StringComparison.OrdinalIgnoreCase))
        {
            return ResolveFinanceiroRoutes(context.HttpContext.Request.Path.Value);
        }

        return ControllerMenuRoutes.TryGetValue(controller, out var routes)
            ? routes
            : [];
    }

    private static bool IsAdministrador(ClaimsPrincipal user)
    {
        var role = user.FindFirstValue(ClaimTypes.Role)
            ?? user.FindFirstValue("Role")
            ?? string.Empty;

        var normalizedRole = role
            .Replace(" ", string.Empty)
            .Replace("_", string.Empty)
            .Replace("-", string.Empty)
            .ToUpperInvariant();

        return normalizedRole is "ADMINISTRADOR" or "ADMINGERAL";
    }

    private static string[] ResolveFinanceiroRoutes(string? requestPath)
    {
        var path = (requestPath ?? string.Empty).ToLowerInvariant();

        if (path.Contains("/documentos/pagar"))
        {
            return ["/documentos"];
        }

        if (path.Contains("/cotas/pagar"))
        {
            return ["/financeiro/cotas/pagar"];
        }

        if (path.Contains("/movimentos"))
        {
            return ["/financeiro/movimentos"];
        }

        if (path.Contains("/caixa") || path.Contains("/balanco") || path.Contains("/balancete"))
        {
            return ["/financeiro/caixa"];
        }

        if (path.Contains("/cotas"))
        {
            return ["/financeiro/dividas", "/financeiro/cotas/pagar"];
        }

        return ["/financeiro/caixa"];
    }

    private static string? NormalizePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        var normalized = path.Split('?')[0].Split('#')[0].Trim();
        if (normalized.Length == 0)
        {
            return null;
        }

        if (!normalized.StartsWith('/'))
        {
            normalized = $"/{normalized}";
        }

        return normalized.Length > 1 ? normalized.TrimEnd('/') : normalized;
    }

    private static ObjectResult Forbidden(string message)
    {
        return new ObjectResult(new { mensagem = message })
        {
            StatusCode = StatusCodes.Status403Forbidden
        };
    }
}
