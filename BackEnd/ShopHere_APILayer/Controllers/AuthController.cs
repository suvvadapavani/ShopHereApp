using Microsoft.AspNetCore.Mvc;
using ShopHere_ApplicationLayer.DTOs;
using ShopHere_ApplicationLayer.Service_Interfaces;

namespace ShopHere_APILayer.Controllers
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
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var response = await _authService.RegisterAsync(dto);
            if (response == null)
                return BadRequest(new { message = "Registration failed. Please check your details and try again." });

            return Ok(response);
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var response = await _authService.LoginAsync(dto);
            return Ok(response);
        }
    }

}
