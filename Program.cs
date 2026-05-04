using BackendApi.Settings;
using BackendApi.Data;                  // Your custom namespace
using BackendApi.Services;              // Your custom namespace

using Microsoft.AspNetCore.Builder;     // WebApplication
using Microsoft.Extensions.DependencyInjection; // Services methods
using Microsoft.Extensions.Hosting;     // Environment methods

var builder = WebApplication.CreateBuilder(args);

// Add services to the container

// Controllers
builder.Services.AddControllers();

// Swagger / API documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MongoDB services
builder.Services.AddSingleton<MongoDbContext>();
builder.Services.AddScoped<ClientService>();
builder.Services.Configure<MongoDbSettings>(
builder.Configuration.GetSection("MongoDbSettings"));

// CORS for React frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Configure middleware pipeline

// Swagger only in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Enable HTTPS redirection
app.UseHttpsRedirection();

// Enable CORS
app.UseCors("AllowReactApp");

// Enable authorization
app.UseAuthorization();

// Map controller routes
app.MapControllers();

// Run application
app.Run();