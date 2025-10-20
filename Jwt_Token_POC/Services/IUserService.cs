using Jwt_Token_POC.Models;

namespace Jwt_Token_POC.Services;

public interface IUserService
{
    Task<User?> AuthenticateAsync(string username, string password);
    Task<User?> GetByIdAsync(Guid userId);
}