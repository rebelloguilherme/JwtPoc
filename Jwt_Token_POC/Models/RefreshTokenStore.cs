namespace Jwt_Token_POC.Models;

/// <summary>
/// Armazena informações sobre Refresh Tokens ativos
/// Em produção, isso deve ser armazenado em banco de dados (Redis, SQL, etc)
/// </summary>
public class RefreshTokenStore
{
    public string Token { get; set; } = string.Empty;
    public  Guid UserId { get; set; } = Guid.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsRevoked { get; set; }
    public string? RevokedAt { get; set; }
}