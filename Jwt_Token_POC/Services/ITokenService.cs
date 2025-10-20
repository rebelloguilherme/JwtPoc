using Jwt_Token_POC.Models;

namespace Jwt_Token_POC.Services;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    Guid GetUserIdByAccessToken(string token);
    Task StoreRefreshTokenAsync(string refreshToken, Guid userId, DateTime expiresAt);
    Task<Guid?> ValidateRefreshTokenAsync(string refreshToken);
    Task RevokeRefreshTokenAsync(string refreshToken);
    Task RevokeAllUserRefreshTokensAsync(Guid userId);
}