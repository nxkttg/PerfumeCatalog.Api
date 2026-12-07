using Api.Filters;
using Api.Settings;
using Application;
using FluentValidation;
using Infrastructure;
using Infrastructure.Persistence;
using Scalar.AspNetCore;

const string CorsPolicyName = "DefaultCorsPolicy";

var builder = WebApplication.CreateBuilder(args);

var settingsSection = builder.Configuration.GetSection(ApplicationSettings.SectionName);
builder.Services.Configure<ApplicationSettings>(settingsSection);
var settings = settingsSection.Get<ApplicationSettings>() ?? new ApplicationSettings();

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<FluentValidationActionFilter>();
    options.Filters.Add<ValidationExceptionFilter>();
});

builder.Services.AddOpenApi();

builder.Services.AddCors(options => options.AddPolicy(CorsPolicyName, policy => policy
    .WithOrigins(settings.Cors.AllowedOrigins)
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

await app.Services.InitialiseDatabaseAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseCors(CorsPolicyName);
app.MapControllers();

await app.RunAsync();

public partial class Program
{
}
