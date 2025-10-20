using Jwt_Token_POC.Models;
using Jwt_Token_POC.RecordsMock;

namespace Jwt_Token_POC.Services;

public class UserService : IUserService
{
    private readonly ILogger<UserService> _logger;
    private static readonly User[] _users = UserRecords.AllUsers;

    public UserService(ILogger<UserService> logger)
    {
        _logger = logger;
    }

    public Task<User?> AuthenticateAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            _logger.LogWarning("Tentativa de autenticação com credenciais vazias");
            return Task.FromResult<User?>(null);
        }

        var user = _users.FirstOrDefault(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
            u.PasswordHash == password
        );

        if (user == null)
        {
            _logger.LogWarning("Falha na autenticação para usuário: {Username}", username);
            return Task.FromResult<User?>(null);
        }

        _logger.LogInformation("Usuário {Username} autenticado com sucesso", username);
        return Task.FromResult<User?>(user);
    }

    public Task<User?> GetByIdAsync(Guid userId)
    {
        var user = _users.FirstOrDefault(u => u.Id == userId);
        return Task.FromResult(user);
    }
}