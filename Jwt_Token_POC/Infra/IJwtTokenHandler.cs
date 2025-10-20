using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace Jwt_Token_POC.Infra;

public interface IJwtTokenHandler
{
    string WriteToken(JwtSecurityToken token);
    ClaimsPrincipal ValidateToken(
        string token, 
        TokenValidationParameters validationParameters, 
        out SecurityToken validatedToken);
}