using Galaxy.API.Services;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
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

// Customer accounts: signed tokens and a limit on sign-in attempts per address
builder.Services.AddDataProtection();
builder.Services.AddScoped<CustomerAuth>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("account", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
    options.OnRejected = (context, _) => new ValueTask(context.HttpContext.Response.WriteAsync("Çok fazla deneme yaptın. Bir dakika sonra yeniden dene."));
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().EnsureDatabase();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseRateLimiter();
// The installed version serves the built website from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();
