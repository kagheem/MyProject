using FinalProject_ExpenseTracker.Domain;
using FinalProject_ExpenseTracker.Infrastructure;

namespace FinalProject_ExpenseTracker.Application;

public class AuthService
{
    private readonly UserRepository _users;
    private readonly TokenService _tokens;

    public AuthService(UserRepository users, TokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    // Creates a normal user. Admins are created separately.
    public void Register(string username, string password)
    {
        string cleanName = username.Trim();

        if (cleanName.Length < 3)
        {
            throw new ArgumentException("Username must have at least 3 characters.");
        }

        if (password.Length < 6)
        {
            throw new ArgumentException("Password must have at least 6 characters.");
        }

        if (_users.FindByUsername(cleanName) != null)
        {
            throw new ArgumentException("That username is already taken.");
        }

        var (hash, salt) = PasswordHasher.CreateHash(password);

        User user = new User(_users.GetNextId(), cleanName, hash, salt, "User");
        _users.Add(user);
    }

    // Returns a token when the login is correct, or null when it is not.
    public string? Login(string username, string password)
    {
        User? user = _users.FindByUsername(username.Trim());

        if (user == null)
        {
            return null;
        }

        if (!PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
        {
            return null;
        }

        return _tokens.CreateToken(user);
    }
}