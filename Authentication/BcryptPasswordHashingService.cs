namespace robot_controller_api.Authentication;

/// <summary>
/// Password hashing implementation using BCrypt (Blowfish cipher based KDF)
/// via the BCrypt.Net-Next library.
///
/// Algorithm: BCrypt (based on the Blowfish cipher, designed by Niels Provos
///            and David Mazières, 1999)
/// Salt:      128-bit randomly generated and embedded in the output hash string
/// Work factor (cost): 12 (2^12 = 4,096 rounds of key schedule expansion)
///            Higher cost = slower hashing = harder to brute-force.
///            Cost 12 is the current industry recommendation (2024).
/// Output:    60-character string in Modular Crypt Format:
///            $2a$12$<22-char salt><31-char hash>
///
/// Pros:
///   - Adaptive: the cost factor can be increased as hardware improves,
///     keeping hashing slow enough to resist brute-force attacks without
///     changing stored hashes
///   - Memory-hard enough to resist simple GPU parallelisation (unlike PBKDF2)
///   - Very widely adopted — considered the industry standard for password
///     hashing in web applications for 25+ years
///   - Salt is embedded in the output string — no separate salt storage needed
///   - BCrypt.Net-Next is actively maintained and well-audited for .NET
///
/// Cons:
///   - Maximum password length of 72 bytes (characters beyond 72 are ignored).
///     This is a fundamental BCrypt limitation, not a library bug.
///     Mitigated here by using EnhancedHashPassword/EnhancedVerify which
///     pre-hashes with SHA-384 before BCrypt, removing the length restriction.
///   - Not NIST-standardised (PBKDF2 and Argon2 are), which matters in
///     regulated/compliance environments
///   - Slower key setup than PBKDF2 at equivalent security levels, though
///     this is intentional and generally a positive property
///   - BCrypt was designed before GPUs were common; Argon2 (winner of the
///     Password Hashing Competition, 2015) provides stronger memory-hardness
///     guarantees for modern threat models
/// </summary>
public class BcryptPasswordHashingService : IPasswordHashingService
{
    // Work factor (cost parameter). Each increment doubles the computation time.
    // Cost 12 requires ~250ms on modern hardware — slow enough to frustrate
    // attackers, fast enough to be imperceptible to legitimate users.
    private const int WorkFactor = 12;

    public string Hash(string plainTextPassword)
    {
        // EnhancedHashPassword pre-hashes with SHA-384 before BCrypt to work
        // around the 72-byte password length limit. Hash and Verify must both
        // use the Enhanced variants together to stay compatible with each other.
        return BCrypt.Net.BCrypt.EnhancedHashPassword(plainTextPassword, WorkFactor);
    }

    public bool Verify(string plainTextPassword, string storedHash)
    {
        // Must match the Enhanced variant used in Hash() above.
        return BCrypt.Net.BCrypt.EnhancedVerify(plainTextPassword, storedHash);
    }
}