using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ShopHere_ApplicationLayer.DTOs;
using ShopHere_ApplicationLayer.Service_Interfaces;
using ShopHere_DomainLayer.Entities.Identity;
using ShopHere_InfrastructureLayer.Services.JWTHelper;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ShopHere_InfrastructureLayer.Services.AuthService
{ 
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ShopHereDbContext _db;
        private readonly JwtHelper _jwtHelper;

        public AuthService(IConfiguration configuration, UserManager<ApplicationUser> userManager, ShopHereDbContext db,JwtHelper jwtHelper)
        {
            _configuration = configuration;
            _userManager = userManager;
            _db = db;
            _jwtHelper = jwtHelper;
        }

       
        // Register new user
        public async Task<(AuthResponseDto jwt, RefreshToken refreshToken)> RegisterAsync(RegisterDto request)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
            }


            // Assign Customer role
            if (!await _userManager.IsInRoleAsync(user, "Customer"))
            {
                await _userManager.AddToRoleAsync(user, "Customer");
            }

            // Generate tokens
            var jwt = await _jwtHelper.GenerateJwtToken(user);
            var refreshToken = _jwtHelper.GenerateRefreshToken(user.Id); 

            // Save refresh token in DB
            _db.RefreshTokens.Add(refreshToken);
            await _db.SaveChangesAsync();


            return (jwt, refreshToken);
        }



        // Login
        public async Task<(AuthResponseDto jwt, RefreshToken refreshToken)?> LoginAsync(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);

            // Case 1: User not found
            if (user == null)
            {
                throw new Exception("User not found");
            }

            // Case 2: Invalid password
            var validPassword = await _userManager.CheckPasswordAsync(user, password);
            if (!validPassword)
            {
                throw new Exception("Invalid password");
            }

            // Case 3: Success
            var jwt = await _jwtHelper.GenerateJwtToken(user);
            var refreshToken = _jwtHelper.GenerateRefreshToken(user.Id);

            _db.RefreshTokens.Add(refreshToken);
            await _db.SaveChangesAsync();

            return (jwt, refreshToken);
        }

        // Refresh
        public async Task<(AuthResponseDto jwt, RefreshToken refreshToken)?> RefreshAsync(string refreshToken)
        {
            var storedToken = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken);
            if (storedToken == null || storedToken.IsRevoked || storedToken.Expires < DateTime.UtcNow)
                return null;

            var user = await _userManager.FindByIdAsync(storedToken.UserId);
            var newJwt = await _jwtHelper.GenerateJwtToken(user);
            var newRefreshToken = _jwtHelper.GenerateRefreshToken(user.Id);

            storedToken.IsRevoked = true;
            _db.RefreshTokens.Add(newRefreshToken);
            await _db.SaveChangesAsync();

            return (newJwt, newRefreshToken);
        }

        // Logout
        public async Task<bool> LogoutAsync(string refreshToken)
        {
            var storedToken = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken);
            if (storedToken != null)
            {
                storedToken.IsRevoked = true;
                await _db.SaveChangesAsync();
            }
            return true;
        }

       
    }
}
