namespace Bu.Kys.Application.Common;

/// <summary>Kullanıcı giriş yapmış ama bu işlem için yetkisi yok (HTTP 403).</summary>
public sealed class ForbiddenException(string message) : Exception(message);
