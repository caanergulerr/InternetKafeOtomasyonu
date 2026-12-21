using Galaxy.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using OllamaSharp;
using İnternetKafeOtomasyonu.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Database
builder.Services.AddDbContext<AppDbContext>();

// Seat suggestions use a local Ollama model
builder.Services.AddSingleton<IChatClient>(_ =>
    new ChatClientBuilder(new OllamaApiClient(
            builder.Configuration["Ai:Endpoint"] ?? "http://localhost:11434/",
            builder.Configuration["Ai:Model"] ?? "qwen3:4b-instruct"))
        .ConfigureOptions(o => o.Temperature = 0)
        .Build());
builder.Services.AddScoped<SeatAdvisor>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
// The installed version serves the built website from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();
