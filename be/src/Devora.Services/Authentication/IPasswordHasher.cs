namespace Devora.Services.Authentication;

public interface IPasswordHasher
{
    string Hash(string password);

    /// <summary>
    /// Checks a password. Without a stored hash it still does the same amount of work and returns false,
    /// so that the response time does not reveal whether an account exists.
    /// </summary>
    bool Verify(string password, string? passwordHash);
}
