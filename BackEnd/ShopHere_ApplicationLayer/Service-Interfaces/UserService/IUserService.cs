using ShopHere_ApplicationLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopHere_ApplicationLayer.Service_Interfaces.UserService
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllUsersAsync();
    }
}
