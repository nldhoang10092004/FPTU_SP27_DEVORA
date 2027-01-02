using BCryptAlgorithm = BCrypt.Net.BCrypt;

namespace Devora.Services.Authentication;

public class BCryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;

    private static readonly string PlaceholderHash =
        BCryptAlgorithm.HashPassword(Guid.NewGuid().ToString(), WorkFactor);

    public string Hash(string password)
    {
        return BCryptAlgorithm.HashPassword(password, WorkFactor);
    }

    public bool Verify(string password, string? passwordHash)
    {
        if (passwordHash is null)
        {
            BCryptAlgorithm.Verify(password, PlaceholderHash);
            return false;
        }

        return BCryptAlgorithm.Verify(password, passwordHash);
    }
}
