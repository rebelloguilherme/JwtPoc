using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace Jwt_Token_POC.Infra;

public class JwtTokenHandler : IJwtTokenHandler
{
    private readonly JwtSecurityTokenHandler _jwtSecurityTokenHandler;

    public JwtTokenHandler(JwtSecurityTokenHandler jwtSecurityTokenHandler)
    {
        _jwtSecurityTokenHandler = jwtSecurityTokenHandler;
    }

    public string WriteToken(JwtSecurityToken token)
    {
        return _jwtSecurityTokenHandler.WriteToken(token);
    }

    public ClaimsPrincipal ValidateToken(string token, TokenValidationParameters validationParameters,
        out SecurityToken validatedToken)
    {
        return _jwtSecurityTokenHandler.ValidateToken(token, validationParameters, out validatedToken);
    }
}