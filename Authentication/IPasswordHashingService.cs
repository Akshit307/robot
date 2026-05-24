namespace robot_controller_api.Authentication;

/// <summary>
/// Abstracts password hashing so that the algorithm can be swapped out
/// without changing the controller or authentication handler code.
/// Two concrete implementations exist:
///   - Pbkdf2PasswordHashingService  (ASP.NET Core Identity PasswordHasher)
///   - BcryptPasswordHashingService  (BCrypt.Net-Next / Blowfish)
/// </summary>
public interface IPasswordHashingService
{
    /// <summary>
    /// Produces a hashed representation of the given plain-text password.
    /// The returned string is safe to store in the database.
    /// </summary>
    string Hash(string plainTextPassword);

    /// <summary>
    /// Verifies a plain-text password against a previously stored hash.
    /// Returns true if the password matches the hash, false otherwise.
    /// </summary>
    bool Verify(string plainTextPassword, string storedHash);
}
