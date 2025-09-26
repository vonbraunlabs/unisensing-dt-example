namespace VBL.DigitalTwin.Api.Endpoints;

public static class HealthEndpoint
{
    public static void MapHealthEndpoint(this WebApplication app)
    {
        app.MapGet("/health", () => Results.Ok(new { status = "ok", timestamp = DateTime.UtcNow }))
            .WithTags("Health")
            .AllowAnonymous();
    }
}