using Ceppec.Domain.Users;

namespace Ceppec.Application.Abstractions.Authentication;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}

public interface ITokenProvider
{
    string Create(Usuario usuario);
    string GenerateRefreshToken();
}

public interface IUserContext
{
    Guid UserId { get; }
}
