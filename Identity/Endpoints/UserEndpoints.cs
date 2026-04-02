using Identity.Database;
using Identity.Models;
using Identity.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace Identity.Endpoints
{
    public static class UserEndpoints
    {
        public static void GetActiveUsers(this WebApplication app)
        {
            app.MapGet("/active-users", async (UserManager<ApplicationUser> userManager) =>
            {
                var users = await userManager.Users.Where(u => u.IsActive).ToListAsync();
                return Results.Ok(users);
            });//.RequireAuthorization("AdminPolicy");
        }

        public static void RegisterUser(this WebApplication app)
        {
            app.MapPost("/user", async (ApplicationUserDto user) => {
                using var scope = app.Services.CreateScope();
                var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
                return Results.Ok(await authService.RegisterUser(user));
            });
        }

        public static void LogIn( this WebApplication app)
        {
            app.MapPost("/login", async (IAuthService authService, SignInUserModel request) => Results.Ok(await authService.LoginUser(request)));
        }

        public static void GetUsers(this WebApplication app)
        {
            Console.WriteLine("Setting up GetUsers endpoint");
            app.MapGet("/users", async (HttpContext context, IAuthService authService) =>
            {
                Console.WriteLine("User identity: " + context.User.Identity?.IsAuthenticated);
                return Results.Ok(await authService.GetUsers());
            }).RequireAuthorization();
        }
    }
}
