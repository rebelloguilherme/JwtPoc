namespace Jwt_Token_POC.Models;

/// <summary>
/// Resposta contendo os tokens JWT
/// </summary>
public class AuthResponse
{
    /// <summary>
    /// Access Token - usado para autenticar requisições à API
    /// Tem vida curta (15-30 minutos)
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Refresh Token - usado para obter um novo Access Token sem fazer login novamente
    /// Tem vida longa (7-30 dias)
    /// </summary>
    public string RefreshToken { get; set; } = string.Empty;

    /// <summary>
    /// Tipo do token (sempre "Bearer" para JWT)
    /// </summary>
    public string TokenType { get; set; } = "Bearer";

    /// <summary>
    /// Tempo de expiração do Access Token em segundos
    /// </summary>
    public int ExpiresIn { get; set; }

    /// <summary>
    /// Data e hora de expiração do Access Token
    /// </summary>
    public DateTime AccessTokenExpiresAt { get; set; }

    /// <summary>
    /// Data e hora de expiração do Refresh Token
    /// </summary>
    public DateTime RefreshTokenExpiresAt { get; set; }
}