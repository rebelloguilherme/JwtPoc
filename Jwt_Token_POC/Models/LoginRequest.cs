namespace Jwt_Token_POC.Models;

public class LoginRequest
{
    /// <summary>
    /// Nome de usuário ou email
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Senha do usuário
    /// </summary>
    public string Password { get; set; } = string.Empty;
}