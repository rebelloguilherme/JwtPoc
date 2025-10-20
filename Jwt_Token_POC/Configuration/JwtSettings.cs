namespace Jwt_Token_POC.Configuration;

public class JwtSettings
{
    /// <summary>
    /// Chave secreta usada para assinar os tokens.
    /// Em produção, deve vir de variáveis de ambiente ou Azure Key Vault
    /// </summary>
    public string SecretKey { get; set; } = string.Empty;

    /// <summary>
    /// Emissor do token (quem criou o token)
    /// </summary>
    public string Issuer { get; set; } = string.Empty;

    /// <summary>
    /// Audiência do token (para quem o token é destinado)
    /// </summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Tempo de expiração do Access Token em minutos
    /// Recomendado: 15-30 minutos para produção
    /// </summary>
    public int AccessTokenExpirationMinutes { get; set; }

    /// <summary>
    /// Tempo de expiração do Refresh Token em dias
    /// Recomendado: 7-30 dias para produção
    /// </summary>
    public int RefreshTokenExpirationDays { get; set; }
}