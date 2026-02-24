using IFS.File.WebApi.Common.Interfaces;
using IFS.File.WebApi.Domain.Services;
using IFS.File.WebApi.Infrastructure;
using IFS.File.WebApi.Infrastructure.Filters;
using Microsoft.OpenApi.Models;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
{
    builder.Services
        .AddInfrastructure(builder.Configuration);

    builder.Services.AddControllers(opt => opt.Filters.Add(typeof(ApiKeyAuthFilter)));
    builder.Services.AddCors(options => 
    { 
        options.AddPolicy("AllowAllOrigin", corsPolicyBuilder => corsPolicyBuilder.AllowAnyMethod().AllowAnyHeader().AllowAnyOrigin()); 
    });


    // Swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(cfg =>
    {
        var scheme = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            Description = "AWS ApiKey Scheme (x-api-key: \"{token}\")",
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
        cfg.SwaggerDoc("v1", new OpenApiInfo { Title = "IFS File Api", Version = "v1", Description = "Internal version 0.0.1" });

    });
    builder.Services.AddAutoMapper(typeof(Program));
    builder.Services.AddScoped<IDocumentService, DocumentService>();

    builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());
}
var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSerilogRequestLogging();
app.UseCors("AllowAllOrigin");
app.UseSwagger();
app.UseSwaggerUI(c => { c.SwaggerEndpoint("v1/swagger.json", "IFS File Api"); });


app.UseAuthorization();

app.MapControllers();

app.Run();
