using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models; // For Swagger

using ChatHub.Hubs;
using ChatHub.Models;
using ChatHub.Repositories;
using ChatHub.Services;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "http://localhost:8080", "http://localhost:5173") // <-- your frontend origin here
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // very important for SignalR auth
    });
});


// -------------------------
// Database
// -------------------------
builder.Services.AddDbContext<ChatHubContext>(options =>
    options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

// -------------------------
// Dependency Injection (SOLID)
// -------------------------
builder.Services.AddScoped<IChatRepository, ChatRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();

builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IAdminService, AdminService>();

// -------------------------
// Controllers & SignalR
// -------------------------
builder.Services.AddControllers();
builder.Services.AddSignalR();

// -------------------------
// Swagger
// -------------------------
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ChatHub API",
        Version = "v1",
        Description = "API for ChatHub with SignalR and JWT Authentication"
    });

    // JWT Authentication in Swagger
    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    };

    c.AddSecurityDefinition("Bearer", securityScheme);

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { securityScheme, new string[] { } }
    });
});

// -------------------------
// JWT Authentication
// -------------------------
var jwtKey = config["Jwt:Key"] ?? "A8f9D4gH1JkLmN2PqRsTuVwXyZ0aBcDeFgHiJkLmNoPqRsTuVwXyZ0123456789AB,";
var keyBytes = Encoding.ASCII.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        ValidateLifetime = true
    };

    // Allow JWT token in query string for SignalR
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;

            if (!string.IsNullOrEmpty(accessToken) &&
                path.StartsWithSegments("/chathub"))
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

// -------------------------
// Build App
// -------------------------
var app = builder.Build();

app.UseRouting();

// Enable Swagger middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ChatHub API v1");
        c.RoutePrefix = string.Empty; // Swagger at root URL
    });
}

app.UseCors("AllowSpecificOrigins");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<ChatHub.Hubs.ChatHub>("/chathub");

app.Run();
