using Identity.Database;
using Identity.Models;
using Identity.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Identity.Services
{
    public interface IAuthService
    {
        Task<ApplicationUser> RegisterUser (ApplicationUserDto request);
        Task<string> LoginUser (SignInUserModel user);
        Task<IEnumerable<UserInfoModel>> GetUsers();
    }

    public class AuthService(UserManager<ApplicationUser> userManager, IConfiguration configuration, IOptions<JwtOptions> options) : IAuthService
    {
        public async Task<IEnumerable<UserInfoModel>> GetUsers()
        {
            return await userManager.Users
                .Select(u => new UserInfoModel
                {
                    Username = u.UserName ?? "N/A",
                    Email = u.Email ?? "N/A",
                    PhoneNumber = u.PhoneNumber ?? "N/A"
                })
                .ToListAsync();
        }

        public async Task<string> LoginUser(SignInUserModel request)
        {
            var user = await userManager.Users.FirstOrDefaultAsync(u => u.Email == request.EmailUsername || u.UserName == request.EmailUsername);
            if (user == null || !user.IsActive)
            {
                throw new Exception("Invalid email or user is inactive.");
            }
            if (new PasswordHasher<ApplicationUser>().VerifyHashedPassword(user, user.PasswordHash!, request.Password) == PasswordVerificationResult.Failed)
            {
                throw new Exception("Invalid password.");
            }

            return CreateToken(user);
        }

        public async Task<ApplicationUser> RegisterUser(ApplicationUserDto request)
        {
            if (await userManager.Users.AnyAsync(u => u.Email == request.Email))
            {
                throw new Exception("User with this email already exists.");
            }

            var user = new ApplicationUser
            {
                UserName = request.Username,
                Email = request.Email,
                IsActive = request.IsActive
            };

            // user.PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(user, request.Password);

            await userManager.CreateAsync(user, request.Password);

            return user;
        }

        private string CreateToken(ApplicationUser user)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Name, user.UserName ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.NameId, user.Id.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration.GetValue<string>("Jwt:Secretkey")!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("Jwt:Issuer"),
                audience: configuration.GetValue<string>("Jwt:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
    }
}
