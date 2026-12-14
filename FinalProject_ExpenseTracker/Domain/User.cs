namespace FinalProject_ExpenseTracker.Domain;

public class User
{
    public int Id { get; }
    public string Username { get; }

    // We never store the real password. We store a scrambled version (a hash)
    // and the random salt that was used to scramble it.
    public string PasswordHash { get; }
    public string PasswordSalt { get; }

    // Either "User" or "Admin".
    public string Role { get; }

    public User(int id, string username, string passwordHash, string passwordSalt, string role = "User")
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ArgumentException("Username cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(passwordHash) || string.IsNullOrWhiteSpace(passwordSalt))
        {
            throw new ArgumentException("Password data cannot be empty.");
        }

        if (role != "User" && role != "Admin")
        {
            throw new ArgumentException("Role must be User or Admin.");
        }

        Id = id;
        Username = username;
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        Role = role;
    }
}