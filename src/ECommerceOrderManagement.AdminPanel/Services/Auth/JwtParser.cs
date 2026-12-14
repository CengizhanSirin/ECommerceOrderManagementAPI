using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace ECommerceOrderManagement.AdminPanel.Services.Auth;

public static class JwtParser
{
    private static readonly string[] RoleClaimKeys = [ClaimTypes.Role, "role"];

    public static IReadOnlyList<Claim> ParseClaims(string jwt)
    {
        var parts = jwt.Split('.');

        if (parts.Length != 3)
        {
            return [];
        }

        var payloadJson = Encoding.UTF8.GetString(DecodeBase64Url(parts[1]));

        using var document = JsonDocument.Parse(payloadJson);

        var claims = new List<Claim>();

        foreach (var property in document.RootElement.EnumerateObject())
        {
            var claimType = RoleClaimKeys.Contains(property.Name) ? ClaimTypes.Role : property.Name;

            // Birden fazla rol varsa JSON'da dizi olarak gelir.
            if (property.Value.ValueKind == JsonValueKind.Array)
            {
                claims.AddRange(property.Value.EnumerateArray().Select(item => new Claim(claimType, item.ToString())));
            }
            else
            {
                claims.Add(new Claim(claimType, property.Value.ToString()));
            }
        }

        return claims;
    }

    private static byte[] DecodeBase64Url(string value)
    {
        var base64 = value.Replace('-', '+').Replace('_', '/');

        base64 = (base64.Length % 4) switch
        {
            2 => base64 + "==",
            3 => base64 + "=",
            _ => base64
        };

        return Convert.FromBase64String(base64);
    }
}