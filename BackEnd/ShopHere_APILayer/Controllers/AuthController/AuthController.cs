using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using ShopHere_ApplicationLayer.DTOs;
using ShopHere_ApplicationLayer.Service_Interfaces;

namespace ShopHere_APILayer.Controllers.AuthController
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto request)
        {
            try
            {
                var (jwt, refreshToken) = await _authService.RegisterAsync(request);

                // Set refresh token cookie
                Response.Cookies.Append("refreshToken", refreshToken.Token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = refreshToken.Expires
                });

                return Ok(new { token = jwt.Token, userId = jwt.UserId, email = jwt.Email, roles = jwt.Roles });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var result = await _authService.LoginAsync(dto.Email, dto.Password);

                var (jwt, refreshToken) = result.Value;

                Response.Cookies.Append("refreshToken", refreshToken.Token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = refreshToken.Expires
                });

                // ✅ Return full DTO including roles
                var response = new AuthResponseDto
                {
                    Token = jwt.Token,
                    UserId = jwt.UserId,
                    Email = jwt.Email,
                    Roles = jwt.Roles
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("User not found"))
                    return NotFound(new { error = "User not found. Please register first." });

                if (ex.Message.Contains("Invalid password"))
                    return Unauthorized(new { error = "Invalid password. Please try again." });

                return BadRequest(new { error = $"Login failed: {ex.Message}" });
            }
        }



        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (refreshToken == null) return Unauthorized();

            var result = await _authService.RefreshAsync(refreshToken);
            if (result == null) return Unauthorized();

            var (jwt, newRefreshToken) = result.Value;

            Response.Cookies.Append("refreshToken", newRefreshToken.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = newRefreshToken.Expires
            });


            return Ok(jwt);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (refreshToken != null)
            {
                await _authService.LogoutAsync(refreshToken);
                Response.Cookies.Delete("refreshToken");
            }
            return Ok(new { message = "Logged out successfully" });
        }
    }

}


