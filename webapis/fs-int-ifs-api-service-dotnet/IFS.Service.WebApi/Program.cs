using IFS.Service.Application;
using IFS.Service.Infrastructure;
using IFS.Service.Infrastructure.Filters;
using IFS.Service.Infrastructure.Settings;
using IFS.Service.WebApi.Mapping;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Logging.ApplicationInsights;
using Microsoft.OpenApi.Models;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
{
    /* Load env variables */
    builder.Configuration
        .AddJsonFile("appsettings.json", optional: false)
        .AddEnvironmentVariables();

    // Add services to the container.
    builder.Services
        .AddMappings()
        .AddApplication()
        .AddInfrastructure(builder.Configuration);

    /* HttpContext Accessor */
    builder.Services.AddHttpContextAccessor();

    /* Global exception handler */
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    /* Rate limiting */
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

    builder.Services.AddControllers(options => options.Filters.Add(typeof(ApiKeyAuthFilter)));

    /* Add AppInsights and Logging */
    var AppSettings = new AppSettings();
    builder.Configuration.Bind(AppSettings.SectionName, AppSettings);
    builder.Logging.AddApplicationInsights(
        configureTelemetryConfiguration: (config) =>
            config.ConnectionString = AppSettings.AppInsightConnectionString,
            configureApplicationInsightsLoggerOptions: (options) => { }
    );

    /* Logging application insights */
    builder.Logging
        .AddFilter<ApplicationInsightsLoggerProvider>("IFS.Service.Application.Common.Middleware.LoggingBehaviour", LogLevel.Information)
        .AddFilter<ApplicationInsightsLoggerProvider>("Microsoft", LogLevel.None)
        .AddFilter<ApplicationInsightsLoggerProvider>("System", LogLevel.Error)
        .AddConsole();

    /* Health checks */
    builder.Services.AddHealthChecks()
        .AddCheck<AppHealthCheck>("app_health_check", tags: ["live"]);

    /* Swagger */
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(cfg =>
    {
        var scheme = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            Description = "AWS ApiKey scheme (x-api-key: \"{token}\")",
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
        { Title = "IFS Service API", Version = "v1", Description = "Based on IFS 10" });
    });
}

var app = builder.Build();
{
    // Configure the HTTP request pipeline.
    app.UseSwagger();
    app.UseSwaggerUI(c => { c.SwaggerEndpoint("v1/swagger.json", "IFS Service Api"); });
    app.UseHttpsRedirection();
    app.UseExceptionHandler();
    app.UseAuthorization();
    app.UseRateLimiter();
    app.MapControllers();
    app.Run();
}
