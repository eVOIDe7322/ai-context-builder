using CleanArchitectureTemplate.Api;
using CleanArchitectureTemplate.Api.ExceptionHandling;
using CleanArchitectureTemplate.Application;
using CleanArchitectureTemplate.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.MapControllers();
app.MapHealthChecks("/health");

await app.InitialiseDatabaseAsync();
await app.RunAsync();

public partial class Program;
