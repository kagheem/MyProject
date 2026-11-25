using System.Security.Cryptography;

namespace FinalProject_ExpenseTracker.Application;

public static class PasswordHasher
{
    private const int Iterations = 100000;
    private const int HashSize = 32;
    private const int SaltSize = 16;

    // Blends a new password. Returns the smoothie (hash) and the pinch (salt).
    public static (string Hash, string Salt) CreateHash(string password)
    {
        byte[] saltBytes = RandomNumberGenerator.GetBytes(SaltSize);

        byte[] hashBytes = Rfc2898DeriveBytes.Pbkdf2(
            password, saltBytes, Iterations, HashAlgorithmName.SHA256, HashSize);

        return (Convert.ToBase64String(hashBytes), Convert.ToBase64String(saltBytes));
    }

    // Blends the typed password with the saved salt and compares with the saved hash.
    public static bool Verify(string password, string savedHash, string savedSalt)
    {
        byte[] saltBytes = Convert.FromBase64String(savedSalt);
        byte[] expectedHash = Convert.FromBase64String(savedHash);

        byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
            password, saltBytes, Iterations, HashAlgorithmName.SHA256, HashSize);

        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
}