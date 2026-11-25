using FinalProject_ExpenseTracker.Domain;
using FinalProject_ExpenseTracker.Infrastructure;

namespace FinalProject_ExpenseTracker.Application;

public class AuthService
{
    private readonly UserRepository _users;

    // The person using the app right now. Null means nobody is logged in.
    public User? CurrentUser { get; private set; }

    public bool IsLoggedIn => CurrentUser != null;

    public AuthService(UserRepository users)
    {
        _users = users;
    }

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

        User user = new User(_users.GetNextId(), cleanName, hash, salt);
        _users.Add(user);
    }

    public bool Login(string username, string password)
    {
        User? user = _users.FindByUsername(username.Trim());

        if (user == null)
        {
            return false;
        }

        if (!PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
        {
            return false;
        }

        CurrentUser = user;
        return true;
    }

    public void Logout()
    {
        CurrentUser = null;
    }
}