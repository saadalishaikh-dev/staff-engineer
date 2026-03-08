using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TaskManager.API.Data;
using TaskManager.API.Mappings;
using TaskManager.API.Middleware;
using TaskManager.API.Repositories;
using TaskManager.API.Services;

var builder = WebApplication.CreateBuilder(args);

// ──────────────────────────────────────────────
// 1. DATABASE (EF Core + SQLite)
//    Interview: EF Core is an ORM. Alternatives: Dapper (micro-ORM), ADO.NET (raw).
// ──────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ──────────────────────────────────────────────
// 2. REPOSITORIES (Repository pattern via DI)
//    Interview: AddScoped = one instance per HTTP request (correct for EF Core DbContext).
//    AddTransient = new instance each time. AddSingleton = single instance for app lifetime.
// ──────────────────────────────────────────────
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// ──────────────────────────────────────────────
// 3. SERVICES
// ──────────────────────────────────────────────
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// ──────────────────────────────────────────────
// 4. AUTOMAPPER
// ──────────────────────────────────────────────
builder.Services.AddAutoMapper(typeof(MappingProfile));

// ──────────────────────────────────────────────
// 5. JWT AUTHENTICATION
//    Interview: JWT = stateless. Server doesn't store sessions.
//    Alternatives: Cookie auth (stateful with session), OAuth2/OIDC for third-party login.
// ──────────────────────────────────────────────
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"]!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

builder.Services.AddAuthorization();

// ──────────────────────────────────────────────
// 6. CONTROLLERS + SWAGGER
// ──────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Task Manager API",
        Version = "v1",
        Description = "A .NET 8 REST API for interview preparation — featuring JWT auth, EF Core, Repository pattern, and clean architecture."
    });

    // Add JWT support to Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header. Enter: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

// ──────────────────────────────────────────────
// 7. CORS (required for Angular frontend)
// ──────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// ──────────────────────────────────────────────
// BUILD
// ──────────────────────────────────────────────
var app = builder.Build();

// ──────────────────────────────────────────────
// MIDDLEWARE PIPELINE (order matters!)
//    Interview: Why does middleware order matter?
//    Exception handler must be first (catches errors from everything downstream).
//    Auth must come before Authorization.
// ──────────────────────────────────────────────
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Task Manager API v1");
        c.RoutePrefix = string.Empty; // Swagger at root /
    });
}

app.UseCors("AllowAngular");
app.UseAuthentication();  // Must come before UseAuthorization
app.UseAuthorization();
app.MapControllers();

// ──────────────────────────────────────────────
// AUTO-MIGRATE on startup (dev convenience)
//    Interview: In production, use explicit migration scripts instead.
// ──────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();
