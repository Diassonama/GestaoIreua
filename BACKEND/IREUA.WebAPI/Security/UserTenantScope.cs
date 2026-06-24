using System.Security.Claims;

namespace IREUA.WebAPI.Security;

public sealed record UserTenantScope(int? ComunidadeId, int? EstruturaIgrejaId)
{
    public bool RestritoEstrutura => ComunidadeId.HasValue && EstruturaIgrejaId.HasValue;

    public bool RestritoComunidade => ComunidadeId.HasValue && !EstruturaIgrejaId.HasValue;

    public bool SemRestricao => !ComunidadeId.HasValue && !EstruturaIgrejaId.HasValue;
}

public static class UserTenantScopeReader
{
    public static UserTenantScope GetTenantScope(this ClaimsPrincipal user)
    {
        return new UserTenantScope(
            TryGetPositiveInt(user.FindFirstValue("ComunidadeId")),
            TryGetPositiveInt(user.FindFirstValue("EstruturaIgrejaId")));
    }

    private static int? TryGetPositiveInt(string? value)
    {
        return int.TryParse(value, out var id) && id > 0 ? id : null;
    }
}
