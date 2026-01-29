using DotNetEnv;
using Microsoft.AspNetCore.Http.Json;
using System.Text.Json.Serialization;
using TodosApi.Endpoints;
using TodosApi.Infrastructure;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = null;
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddDbConnection();
builder.Services.AddScoped<TaskRepository>();

var app = builder.Build();

var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
app.Urls.Add($"http://*:{port}");

app.MapGet("/", () => Results.Ok(new { Message = "Todos API running" }));

app.MapTaskEndpoints();

app.Run();
