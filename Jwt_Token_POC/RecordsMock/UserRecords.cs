using Jwt_Token_POC.Models;

namespace Jwt_Token_POC.RecordsMock;

public static class UserRecords
{
    public static User Admin =
        new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            Email = "admin@email.com",
            // Senha: "admin123" (em produção, usar hash real com BCrypt ou similar)
            PasswordHash = "admin123",
            Roles = new Roles[] { Roles.Admin, Roles.User }
        };

    public static User User =
        new User
        {
            Id = Guid.NewGuid(),
            Username = "user",
            Email = "user@email.com",
            // Senha: "user123"
            PasswordHash = "user123",
            Roles = new Roles[] { Roles.User }
        };
    
    public static readonly User[] AllUsers =
    [
        UserRecords.Admin,
        UserRecords.User
    ];
}