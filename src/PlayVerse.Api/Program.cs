using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PlayVerse.Application.Interfaces;
using PlayVerse.Application.Services;
using PlayVerse.Infrastructure.Realtime;
using PlayVerse.Infrastructure.Security;
using PlayVerse.Infrastructure.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddSignalR()
    .AddJsonProtocol(options =>
    {
        options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddOpenApi();

// Clean Architecture DI registrations
builder.Services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
builder.Services.AddSingleton<ITokenService, JwtTokenService>();
builder.Services.AddSingleton<IPlayVerseStore, InMemoryPlayVerseStore>();
builder.Services.AddSingleton<IGameRoomManager, GameRoomManager>();

// Server-side anti-cheat game engines
builder.Services.AddSingleton<WordleEngine>();
builder.Services.AddSingleton<MemoryEngine>();
builder.Services.AddSingleton<TriviaEngine>();

// CORS for Vite frontend (local dev + configurable origins)
var allowedOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
    ?? ["http://localhost:5173", "http://127.0.0.1:5173", "http://localhost:3000"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("OmniPlayCors", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// HMAC-SHA256 JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? JwtTokenService.DefaultSecret;
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "PlayVerse";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "PlayVerseClient";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("OmniPlayCors");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<GameHub>("/hubs/game");
app.MapHub<LobbyHub>("/hubs/lobby");

app.MapGet("/api/health", () => Results.Ok(new { status = "ok", service = "OmniPlay (PlayVerse) API", timestamp = DateTime.UtcNow }));

app.Run();
