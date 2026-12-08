using Microsoft.AspNetCore.WebUtilities;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Amostras.Shared;

internal static class CodigoDeConta
{
    private static readonly Encoding Utf8 = new UTF8Encoding(false, true);

    internal static bool TentarDecodificar(string? codigo, [NotNullWhen(true)] out string? token)
    {
        token = null;
        if (string.IsNullOrWhiteSpace(codigo))
        {
            return false;
        }

        try
        {
            token = Utf8.GetString(WebEncoders.Base64UrlDecode(codigo));
            return token.Length > 0;
        }
        catch (FormatException)
        {
            return false;
        }
        catch (DecoderFallbackException)
        {
            return false;
        }
    }
}
