using Microsoft.AspNetCore.Identity;
using ShopHere_ApplicationLayer.DTOs;
using ShopHere_DomainLayer.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace ShopHere_ApplicationLayer.Service_Interfaces
{
    public interface IAuthService
    {
        Task<(AuthResponseDto jwt, RefreshToken refreshToken)> RegisterAsync(RegisterDto request);
        Task<(AuthResponseDto jwt, RefreshToken refreshToken)?> LoginAsync(string email, string password);
        Task<(AuthResponseDto jwt, RefreshToken refreshToken)?> RefreshAsync(string refreshToken);
        Task<bool> LogoutAsync(string refreshToken);
    }

}
