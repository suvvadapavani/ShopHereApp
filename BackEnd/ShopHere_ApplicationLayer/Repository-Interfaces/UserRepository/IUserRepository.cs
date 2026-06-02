using ShopHere_DomainLayer.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopHere_ApplicationLayer.Repository_Interfaces.UserRepository
{
    public interface IUserRepository
    {
        Task<List<ApplicationUser>> GetAllUsersAsync();
    }
}
