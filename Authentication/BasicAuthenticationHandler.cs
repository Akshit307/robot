using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using robot_controller_api.Persistence;

namespace robot_controller_api.Authentication;

public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly IPasswordHashingService _hashingService;

    public BasicAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock,
        IPasswordHashingService hashingService)
        : base(options, logger, encoder, clock)
    {
        _hashingService = hashingService;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var endpoint = Context.GetEndpoint();
        if (endpoint?.Metadata.GetMetadata<IAllowAnonymous>() is not null)
            return Task.FromResult(AuthenticateResult.NoResult());

        Response.Headers.Add("WWW-Authenticate", @"Basic realm=""Access to the robot controller.""");

        var authHeader = Request.Headers["Authorization"].ToString();

        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
        {
            Response.StatusCode = 401;
            return Task.FromResult(AuthenticateResult.Fail("Missing or invalid Authorization header."));
        }

        string base64Credentials = authHeader["Basic ".Length..].Trim();
        string decodedCredentials;

        try
        {
            byte[] credentialBytes = Convert.FromBase64String(base64Credentials);
            decodedCredentials = Encoding.UTF8.GetString(credentialBytes);
        }
        catch
        {
            Response.StatusCode = 401;
            return Task.FromResult(AuthenticateResult.Fail("Malformed Base64 credentials."));
        }

        int separatorIndex = decodedCredentials.IndexOf(':');
        if (separatorIndex < 0)
        {
            Response.StatusCode = 401;
            return Task.FromResult(AuthenticateResult.Fail("Credentials must be in email:password format."));
        }

        string email    = decodedCredentials[..separatorIndex];
        string password = decodedCredentials[(separatorIndex + 1)..];

        Console.WriteLine($"DEBUG: email='{email}' password='{password}'");

        var user = UserDataAccess.GetUserByEmail(email);

        Console.WriteLine($"DEBUG: user found = {user is not null}");

        if (user is null)
        {
            Response.StatusCode = 401;
            return Task.FromResult(AuthenticateResult.Fail("Authentication failed."));
        }

        Console.WriteLine($"DEBUG: stored hash = {user.PasswordHash}");

        bool passwordValid = _hashingService.Verify(password, user.PasswordHash);

        Console.WriteLine($"DEBUG: password valid = {passwordValid}");

        if (!passwordValid)
        {
            Response.StatusCode = 401;
            return Task.FromResult(AuthenticateResult.Fail("Authentication failed."));
        }

        var claims = new[]
        {
            new Claim("name",                      $"{user.FirstName} {user.LastName}"),
            new Claim(ClaimTypes.NameIdentifier,   user.Id.ToString()),
            new Claim(ClaimTypes.Email,            user.Email),
            new Claim(ClaimTypes.Role,             user.Role ?? "User"),
            new Claim(ClaimTypes.GivenName,        user.FirstName),
            new Claim(ClaimTypes.Surname,          user.LastName)
        };

        var identity        = new ClaimsIdentity(claims, "Basic");
        var claimsPrincipal = new ClaimsPrincipal(identity);
        var authTicket      = new AuthenticationTicket(claimsPrincipal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(authTicket));
    }
}