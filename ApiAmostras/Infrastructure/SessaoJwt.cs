using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;

namespace ApiAmostras.Infrastructure;

internal static class SessaoJwt
{
    internal const string ClaimVersao = "amostras_versao_conta";

    internal static string? Versao(ApplicationUser user)
    {
        if (string.IsNullOrEmpty(user.SecurityStamp))
        {
            return null;
        }

        var estado = $"{user.SecurityStamp}:{user.TwoFactorEnabled}";
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(estado)));
    }

    internal static async Task ValidarAsync(TokenValidatedContext context)
    {
        var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
        var principal = context.Principal;
        var versaoToken = principal?.FindFirst(ClaimVersao)?.Value;
        var user = principal is null || versaoToken is null ? null : await userManager.GetUserAsync(principal);
        if (user is null || !user.EmailConfirmed ||
            !string.Equals(versaoToken, Versao(user), StringComparison.Ordinal))
        {
            context.Fail("A sessão foi encerrada. Entre novamente.");
        }
    }
}
