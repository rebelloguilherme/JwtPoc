namespace Jwt_Token_POC.Models;

/// <summary>
/// Requisição para renovar o Access Token usando o Refresh Token
/// </summary>
public class RefreshTokenRequest
{
    /// <summary>
    /// Access Token expirado ou próximo de expirar
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Refresh Token válido
    /// </summary>
    public string RefreshToken { get; set; } = string.Empty;
}