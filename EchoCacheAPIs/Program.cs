using Domain.Implementation;
using Domain.Interface;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using System.Runtime;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Swagger (Swashbuckle)
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddScoped<ITataAuthService, TataAuthService>();
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);
builder.Services.AddHttpClient<ITataAuthService, TataAuthService>();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EchoCache API",
        Version = "v1",
        Description = "API for Tata SmartFlo Integration"
    });
});

var app = builder.Build();

// Enable Swagger only in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "EchoCache API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);