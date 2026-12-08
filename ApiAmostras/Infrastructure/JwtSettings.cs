using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace ApiAmostras.Infrastructure;

internal sealed record JwtSettings(SymmetricSecurityKey Key, string Issuer, string Audience)
{
    internal static JwtSettings Load(IConfiguration configuration, IHostEnvironment environment)
    {
        var configuredKey = configuration["Jwt:Key"];
        var key = string.IsNullOrWhiteSpace(configuredKey) && environment.IsDevelopment()
            ? RandomNumberGenerator.GetBytes(32)
            : Encoding.UTF8.GetBytes(configuredKey ?? string.Empty);

        if (key.Length < 32)
        {
            throw new InvalidOperationException("Configure Jwt:Key com uma chave de pelo menos 32 bytes.");
        }

        var issuer = configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("Configure Jwt:Issuer.");
        var audience = configuration["Jwt:Audience"] ?? throw new InvalidOperationException("Configure Jwt:Audience.");
        return new(new SymmetricSecurityKey(key), issuer, audience);
    }
}
