using Microsoft.AspNetCore.Identity;
using ShopHere_ApplicationLayer.DTOs;
using ShopHere_ApplicationLayer.Repository_Interfaces.UserRepository;
using ShopHere_ApplicationLayer.Service_Interfaces.UserService;
using ShopHere_DomainLayer.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopHere_InfrastructureLayer.Services.UserService
{
    public class UserService:IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(IUserRepository userRepository, UserManager<ApplicationUser> userManager)
        {
            _userRepository = userRepository;
            _userManager = userManager;
        }

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            try
            {
                var users = await _userRepository.GetAllUsersAsync();
                var result = new List<UserDto>();

                foreach (var user in users)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    result.Add(new UserDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        UserName = user.UserName,
                        FullName = user.FullName,
                        Roles = roles.ToList()
                    });
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in service while fetching users: {ex.Message}", ex);
            }
        }
    }
}
