using Jwt_Token_POC.Configuration;
using Jwt_Token_POC.Models;
using Jwt_Token_POC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Jwt_Token_POC.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ITokenService _tokenService;
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IUserService userService,
        ITokenService tokenService,
        IOptions<JwtSettings> jwtSettings,
        ILogger<AuthController> logger)
    {
        _userService = userService;
        _tokenService = tokenService;
        _jwtSettings = jwtSettings.Value;
        _logger = logger;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        _logger.LogInformation("Tentativa de login para usuário: {Username}", request.Username);

        var user = await _userService.AuthenticateAsync(request.Username, request.Password);
        if (user == null)
        {
            _logger.LogWarning("Login falhou para usuário: {Username}", request.Username);
            return Unauthorized(new { message = "Credenciais inválidas" });
        }

        var refreshToken = _tokenService.GenerateRefreshToken();
        var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);

        await _tokenService.StoreRefreshTokenAsync(refreshToken, user.Id, refreshTokenExpiresAt);

        var response = new AuthResponse
        {
            AccessToken = _tokenService.GenerateAccessToken(user),
            RefreshToken = refreshToken,
            TokenType = "Bearer",
            ExpiresIn = _jwtSettings.AccessTokenExpirationMinutes * 60,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            RefreshTokenExpiresAt = refreshTokenExpiresAt
        };

        _logger.LogInformation("Login bem-sucedido para usuário: {Username}", request.Username);
        return Ok(response);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
    {
        _logger.LogInformation("Tentativa de refresh token");

        var userId = _tokenService.GetUserIdByAccessToken(request.AccessToken);

        var refreshTokenUserId = await _tokenService.ValidateRefreshTokenAsync(request.RefreshToken);
        if (refreshTokenUserId == null || refreshTokenUserId == Guid.Empty)
        {
            _logger.LogWarning("Refresh Token inválido");
            return Unauthorized(new { message = "Refresh Token inválido ou expirado" });
        }

        if (userId != refreshTokenUserId)
        {
            _logger.LogWarning("Tentativa de usar Refresh Token de outro usuário");
            return Unauthorized(new { message = "Tokens não correspondem" });
        }

        var user = await _userService.GetByIdAsync(userId);
        if (user == null)
        {
            _logger.LogWarning("Usuário não encontrado: {UserId}", userId);
            return Unauthorized(new { message = "Usuário não encontrado" });
        }

        await _tokenService.RevokeRefreshTokenAsync(request.RefreshToken);

        var newAccessToken = _tokenService.GenerateAccessToken(user);
        var newRefreshToken = _tokenService.GenerateRefreshToken();

        var accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes);
        var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);

        await _tokenService.StoreRefreshTokenAsync(newRefreshToken, user.Id, refreshTokenExpiresAt);

        var response = new AuthResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            TokenType = "Bearer",
            ExpiresIn = _jwtSettings.AccessTokenExpirationMinutes * 60,
            AccessTokenExpiresAt = accessTokenExpiresAt,
            RefreshTokenExpiresAt = refreshTokenExpiresAt
        };

        _logger.LogInformation("Tokens renovados com sucesso para usuário: {UserId}", userId);
        return Ok(response);
    }

    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request)
    {
        _logger.LogInformation("Tentativa de logout");

        await _tokenService.RevokeRefreshTokenAsync(request.RefreshToken);

        _logger.LogInformation("Logout realizado com sucesso");
        return Ok(new { message = "Logout realizado com sucesso" });
    }

    [HttpPost("logout-all")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> LogoutAll()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        _logger.LogInformation("Tentativa de logout de todos os dispositivos para usuário: {UserId}", userId);

        await _tokenService.RevokeAllUserRefreshTokensAsync(userId);

        _logger.LogInformation("Logout de todos os dispositivos realizado para usuário: {UserId}", userId);
        return Ok(new { message = "Logout realizado em todos os dispositivos" });
    }
}