using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace VBL.DigitalTwin.Api.Extensions;

public class ApiKeyAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    ISystemClock clock,
    IConfiguration configuration)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder, clock)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (Request != null && (!Request.Headers.ContainsKey("X-Api-Key") || !Request.Headers.ContainsKey("X-Api-Secret")))
        {
            return Task.FromResult(AuthenticateResult.Fail("Missing API Key or Secret"));
        }

        var apiKey = Request.Headers["X-Api-Key"].ToString();
        var apiSecret = Request.Headers["X-Api-Secret"].ToString();

        var validKey = configuration["ApiAuth:Key"];
        var validSecret = configuration["ApiAuth:Secret"];

        if (apiKey != validKey || apiSecret != validSecret)
            return Task.FromResult(AuthenticateResult.Fail("Invalid API Key or Secret"));
        
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, "ApiClient"),
            new Claim("auth_type", "ApiKey")
        };

        var identity = new ClaimsIdentity(claims, nameof(ApiKeyAuthenticationHandler));
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));

    }
}