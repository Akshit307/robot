using Microsoft.AspNetCore.Identity;

namespace robot_controller_api.Authentication;

/// <summary>
/// Password hashing implementation using ASP.NET Core Identity's PasswordHasher.
///
/// Algorithm: PBKDF2 with HMAC-SHA256
/// Salt:      128-bit randomly generated per password
/// Iterations: 10,000 rounds (v3 format, .NET 8 default)
/// Output:    256-bit derived key, stored as Base64 with format marker
///
/// Pros:
///   - Built into ASP.NET Core — no extra dependencies required
///   - NIST-recommended algorithm (SP 800-132)
///   - Iteration count is embedded in the hash, making future upgrades possible
///   - Well-audited, widely deployed in production .NET applications
///
/// Cons:
///   - PBKDF2 is parallelisable on GPUs — attackers with hardware can
///     run many guesses simultaneously more easily than with BCrypt
///   - Default iteration count (10,000) may need increasing over time
///     as hardware becomes faster
///   - Does not use memory-hardness, making it weaker than Argon2 or scrypt
///     against modern GPU/ASIC attacks
/// </summary>
public class Pbkdf2PasswordHashingService : IPasswordHashingService
{
    // PasswordHasher<T> requires a user object to bind the hash to,
    // but for our purposes an empty UserModel is sufficient.
    private readonly PasswordHasher<UserModel> _hasher = new();

    public string Hash(string plainTextPassword)
    {
        // Bind to a temporary empty user — the hasher only uses the user object
        // as a key derivation context if the subclass overrides it; the default
        // implementation ignores it entirely.
        return _hasher.HashPassword(new UserModel(), plainTextPassword);
    }

    public bool Verify(string plainTextPassword, string storedHash)
    {
        var result = _hasher.VerifyHashedPassword(new UserModel(), storedHash, plainTextPassword);
        return result != PasswordVerificationResult.Failed;
    }
}
