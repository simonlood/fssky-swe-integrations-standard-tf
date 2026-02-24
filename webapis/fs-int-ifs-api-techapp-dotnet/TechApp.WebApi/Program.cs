using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi.Models;
using Microsoft.Extensions.Logging.ApplicationInsights;
using System.Threading.RateLimiting;
using TechApp.Application.Common.DependencyInjection;
using TechApp.Infrastructure.DependencyInjection;
using TechApp.Infrastructure.Filters;
using TechApp.Infrastructure.Settings;
using TechApp.WebApi.Infrastructure;
using TechApp.WebApi.Mappings;

var builder = WebApplication.CreateBuilder(args);
{ 
    // Add services to the container.
    builder.Services
        .AddMappings()
        .AddApplication()
        .AddInfrastructure(builder.Configuration);

    // Http Context Accesor
    builder.Services.AddHttpContextAccessor();

    // Global Exception Handler
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    // Rate limiting
    builder.Services.AddRateLimiter(options =>
    {
        options.AddFixedWindowLimiter(policyName: "fixed", options =>
        {
            options.PermitLimit = 2;
            options.Window = TimeSpan.FromSeconds(30);
            options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            options.QueueLimit = 2;
        });
    });

    builder.Services
        .AddControllers(options => options.Filters.Add(typeof(ApiKeyAuthFilter)))
        .AddJsonOptions(options =>
         {
             options.JsonSerializerOptions.PropertyNamingPolicy = null;
         });

    /* Add AppInsights and Logging */
    var appSettings = new AppSettings();
    builder.Configuration.Bind(AppSettings.SectionName, appSettings);
    builder.Logging.AddApplicationInsights(
        configureTelemetryConfiguration: (config) =>
            config.ConnectionString = appSettings.AppInsightConnectionString,
            configureApplicationInsightsLoggerOptions: (options) => { }
    );

    /* Logging application insights */
    builder.Logging
        .AddFilter<ApplicationInsightsLoggerProvider>("IFS.Service.Application.Common.Middleware.LoggingBehaviour", LogLevel.Information)
        .AddFilter<ApplicationInsightsLoggerProvider>("Microsoft", LogLevel.None)
        .AddFilter<ApplicationInsightsLoggerProvider>("System", LogLevel.Error)
        .AddConsole();

    // Health checks
    builder.Services
        .AddHealthChecks()
        .AddCheck<AppHealthCheck>("app_health_check", tags: ["live"]);

    // Swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(cfg =>
    {
        var scheme = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            Description = "ApiKey scheme (x-api-key: \"{token}\")",
            Name = "x-api-key",
            In = ParameterLocation.Header
        };

        cfg.AddSecurityDefinition("x-api-key", scheme);
        cfg.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "x-api-key"
                    }
                },
                Array.Empty<string>()
            }
        });

        cfg.EnableAnnotations();
        cfg.SwaggerDoc("v1", new OpenApiInfo
        { 
            Title = "IFS Tech App API", 
            Version = "v1", 
            Description = "Based on IFS 10" 
        });

        cfg.UseAllOfToExtendReferenceSchemas();
    });
}
var app = builder.Build();
{
    app.UseSwagger();
    app.UseSwaggerUI(c => { c.SwaggerEndpoint("v1/swagger.json", "Tech App Api"); });
    app.UseHttpsRedirection();
    app.UseExceptionHandler();
    app.UseAuthorization();
    app.UseRateLimiter();
    app.MapControllers();
    app.Run();
}
