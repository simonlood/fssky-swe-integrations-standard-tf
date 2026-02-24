using FluentValidation.AspNetCore;
using IFS.Supplier.WebApi;
using IFS.Supplier.WebApi.Domain.Services;
using IFS.Supplier.WebApi.Domain.Services.Interfaces;
using IFS.Supplier.WebApi.Infrastructure.Filters;
using IFS.Supplier.WebApi.Infrastructure.Managers;
using IFS.Supplier.WebApi.Infrastructure.Managers.Interfaces;
using IFS.Supplier.WebApi.Repository.SupplierRepository;
using IFS.Supplier.WebApi.Repository.SupplierRepository.Interfaces;
using MicroElements.Swashbuckle.FluentValidation.AspNetCore;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Reflection;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.

builder.Services.AddControllers(options => options.Filters.Add(typeof(ApiKeyAuthFilter))).AddFluentValidation(options =>
{
    options.RegisterValidatorsFromAssembly(Assembly.GetExecutingAssembly());
    options.ImplicitlyValidateChildProperties = true;
}).AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddCors(options => { options.AddPolicy("AllowAllOrigin", corsPolicyBuilder => corsPolicyBuilder.AllowAnyMethod().AllowAnyHeader().AllowAnyOrigin()); });
builder.Services.AddOptions();
builder.Configuration.AddEnvironmentVariables("Settings");
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("Settings"));
builder.Services.AddHttpClient("IFSHttpClient", config => { config.BaseAddress = new Uri(builder.Configuration.GetValue<string>("Settings:IFSUri")); });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    var scheme = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        Description = "AWS ApiKey scheme (x-api-key: \"{token}\")",
        Name = "x-api-key",
        In = ParameterLocation.Header
    };

    c.AddSecurityDefinition("x-api-key", scheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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

    c.EnableAnnotations();
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "IFS Supplier Api", Version = "v1", Description = " Internal version 0.0.1" });
});
builder.Services.AddFluentValidationRulesToSwagger();

builder.Services.AddScoped<IHttpClientManager, HttpClientManager>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();

builder.Services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSerilogRequestLogging();
app.UseCors("AllowAllOrigin");
app.UseSwagger();
app.UseSwaggerUI(c => { c.SwaggerEndpoint("v1/swagger.json", "IFS Supplier Api"); });

app.UseAuthorization();

app.MapControllers();

app.Run();
