using Microsoft.AspNetCore.Http.Timeouts;
using Serilog;
using SquareEarth.Application.Services;
using SquareEarth.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Replaces the default logging providers; configured in the "Serilog" section of appsettings
builder.Services.AddSerilog(logger => logger.ReadFrom.Configuration(builder.Configuration));

// Add services to the container. 
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddRequestTimeouts(option =>
{
    option.DefaultPolicy = new RequestTimeoutPolicy
    {
        Timeout = TimeSpan.FromSeconds(5),
        TimeoutStatusCode = StatusCodes.Status504GatewayTimeout
    };
});
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<ICoordinatesServices, CoordinateServices>();
builder.Services.AddScoped<ISquareServices, SquareServices>();

var app = builder.Build();

// Creates database  
await app.Services.InitializeDatabaseAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "SquareEarth");
    });
}

app.UseRequestTimeouts();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
