using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Jwt_Token_POC.Configuration;
using Jwt_Token_POC.Infra;
using Jwt_Token_POC.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Jwt_Token_POC.Services;

public class TokenService : ITokenService
{
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<TokenService> _logger;
    private readonly IJwtTokenHandler _tokenHandler;

    private static readonly Dictionary<string, RefreshTokenStore> _refreshTokens = new();

    public TokenService(
        IJwtTokenHandler tokenHandler,
        IOptions<JwtSettings> jwtSettings, 
        ILogger<TokenService> logger)
    {
        _tokenHandler = tokenHandler;
        _jwtSettings = jwtSettings.Value;
        _logger = logger;
    }

    public string GenerateAccessToken(User user)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString())
        };

        foreach (var role in user.Roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role.ToString()));
        }

        var expirationTime = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expirationTime,
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        _logger.LogInformation(
            "Access Token gerado para usuário {UserId}. Expira em {ExpirationTime}",
            user.Id,
            expirationTime
        );

        return tokenString;
    }

    public string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        
        var refreshToken = Convert.ToBase64String(randomBytes);
        
        _logger.LogInformation("Refresh Token gerado");
        
        return refreshToken;
    }

    private ClaimsPrincipal ValidateAccessTokenStructure(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            _logger.LogWarning("Tentativa de validar token nulo ou vazio");
            throw new ArgumentException("Token não pode ser nulo ou vazio", nameof(token));
        }

        try
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = false,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _jwtSettings.Issuer,
                ValidAudience = _jwtSettings.Audience,
                IssuerSigningKey = securityKey,
                ClockSkew = TimeSpan.Zero
            };
            
            var principal = _tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);

            if (validatedToken is not JwtSecurityToken jwtToken ||
                !jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                _logger.LogWarning("Token com algoritmo de assinatura incorreto");
                throw new SecurityTokenException("Algoritmo de assinatura do token inválido");
            }

            _logger.LogDebug("Token validado com sucesso");
            return principal;
        }
        catch (SecurityTokenException ex)
        {
            _logger.LogWarning(ex, "Erro ao validar Access Token: {Message}", ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado ao validar Access Token");
            throw new SecurityTokenException("Erro ao validar token", ex);
        }
    }

    public Guid GetUserIdByAccessToken(string token)
    {
        var principal = ValidateAccessTokenStructure(token);

        var userIdClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            _logger.LogWarning("Token válido mas userId não encontrado nos claims");
            throw new SecurityTokenException("UserId não encontrado no token");
        }

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            _logger.LogWarning("Token válido mas userId não é um Guid válido: {UserId}", userIdClaim);
            throw new SecurityTokenException($"UserId no token não é um Guid válido: {userIdClaim}");
        }

        _logger.LogInformation("UserId {UserId} extraído do Access Token com sucesso", userId);
        return userId;
    }

    public Task StoreRefreshTokenAsync(string refreshToken, Guid userId, DateTime expiresAt)
    {
        var tokenStore = new RefreshTokenStore
        {
            Token = refreshToken,
            UserId = userId,
            ExpiresAt = expiresAt,
            CreatedAt = DateTime.UtcNow,
            IsRevoked = false
        };

        _refreshTokens[refreshToken] = tokenStore;

        _logger.LogInformation(
            "Refresh Token armazenado para usuário {UserId}. Expira em {ExpirationTime}",
            userId,
            expiresAt
        );

        return Task.CompletedTask;
    }

    public Task<Guid?> ValidateRefreshTokenAsync(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return Task.FromResult<Guid?>(null);
        }

        if (!_refreshTokens.TryGetValue(refreshToken, out var tokenStore))
        {
            _logger.LogWarning("Refresh Token não encontrado");
            return Task.FromResult<Guid?>(null);
        }

        if (tokenStore.IsRevoked)
        {
            _logger.LogWarning("Refresh Token foi revogado");
            return Task.FromResult<Guid?>(null);
        }

        if (tokenStore.ExpiresAt < DateTime.UtcNow)
        {
            _logger.LogWarning("Refresh Token expirado");
            return Task.FromResult<Guid?>(null);
        }

        _logger.LogInformation("Refresh Token válido para usuário {UserId}", tokenStore.UserId);
        return Task.FromResult<Guid?>(tokenStore.UserId);
    }

    public Task RevokeRefreshTokenAsync(string refreshToken)
    {
        if (_refreshTokens.TryGetValue(refreshToken, out var tokenStore))
        {
            tokenStore.IsRevoked = true;
            tokenStore.RevokedAt = DateTime.UtcNow.ToString("O");
            
            _logger.LogInformation("Refresh Token revogado para usuário {UserId}", tokenStore.UserId);
        }

        return Task.CompletedTask;
    }

    public Task RevokeAllUserRefreshTokensAsync(Guid userId)
    {
        var userTokens = _refreshTokens.Values.Where(t => t.UserId == userId).ToList();

        foreach (var token in userTokens)
        {
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow.ToString("O");
        }

        _logger.LogInformation(
            "Todos os Refresh Tokens revogados para usuário {UserId}. Total: {Count}",
            userId,
            userTokens.Count
        );

        return Task.CompletedTask;
    }
}