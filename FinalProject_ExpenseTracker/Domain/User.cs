namespace FinalProject_ExpenseTracker.Domain;

public class User
{
    public int Id { get; }
    public string Username { get; }

    // We never store the real password. We store a scrambled version (a hash)
    // and the random salt that was used to scramble it. This comes in a later step.
    public string PasswordHash { get; }
    public string PasswordSalt { get; }

    public User(int id, string username, string passwordHash, string passwordSalt)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ArgumentException("Username cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(passwordHash) || string.IsNullOrWhiteSpace(passwordSalt))
        {
            throw new ArgumentException("Password data cannot be empty.");
        }

        Id = id;
        Username = username;
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
    }
}