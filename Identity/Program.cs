using Identity.Database;
using Identity.Endpoints;
using Identity.Helpers;
using Identity.Options;
using Identity.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Logging.AddConsole();

// wen someon inject iotion it will trigger the configuration of JwtOptions using the JwtOptionsSetup class, which binds the configuration values from appsettings.json to the JwtOptions class.
builder.Services.ConfigureOptions<JwtOptionsSetup>();
// add identity services
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secretkey"]!))
        };
    });
// When you call .RequireAuthorization() without specifying anything, ASP.NET Core uses the default authorization policy. That default policy does not automatically say “use JWT”. It uses whatever the default authentication scheme is at that moment.
// Because you’re using AddIdentity, the default scheme is typically the Identity cookie scheme, not JWT.
// So what was happening?
// .RequireAuthorization() triggered authorization.
// Authorization tried to authenticate using the cookie scheme.
// You sent a Bearer token, not a cookie.
// No valid authentication occurred.

//The endpoint effectively became unreachable.
builder.Services.AddAuthorization(options =>
{
    options.DefaultPolicy = new AuthorizationPolicyBuilder(JwtBearerDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser()
        .Build();
});


builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
    /// <summary>
    /// registers the required services and dependencies for the Identity API endpoints introduced in .NET 10
    /// ensures that the backend services for Identity API endpoints are registered.
    //.AddApiEndpoints();

// register dbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// register auth service
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.RunMigrations();
}

/// <summary>
/// confgure identity api endpoints
/// ensures that the routes for identity endpoints are added to the application's middleware pipeline
/// </summary> 
// app.MapIdentityApi<ApplicationUser>();


app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.RegisterUser();
app.LogIn();
app.GetUsers();

app.Run();
