using VBL.DigitalTwin.Api.Endpoints;

namespace VBL.DigitalTwin.Api.Extensions;

public static class ApiSetupExtension
{
    public static void AddApiSetup(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new() { Title = "Digital Twin API", Version = "v1" });
        });

        services.AddCoreDependencies(configuration);
        services.AddCorsSetup();
        services.AddAuthSetup(configuration);
    }

    public static void UseApiSetup(this WebApplication app)
    {
        // Middleware de tratamento global
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseCoreDependencies();
        }
        
        app.UseCorsSetup();
        app.UseAuthSetup();
        //app.UseHttpsRedirection();
        app.MapAuthEndpoints();
        app.MapEndpoints();
    }
}