using System.Security.Cryptography;
using System.Text;

namespace Bu.Kys.Application.Auth;

/// <summary>
/// Oturum belirteci üretir. İstemciye rastgele belirteç verilir; veritabanında yalnız SHA-256 özeti tutulur.
/// </summary>
public static class SessionTokens
{
    public static (string Token, string TokenHash) Create()
    {
        var token = Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        return (token, Hash(token));
    }

    public static string Hash(string token) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
