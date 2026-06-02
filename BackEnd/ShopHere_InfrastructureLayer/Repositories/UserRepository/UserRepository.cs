using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopHere_ApplicationLayer.Repository_Interfaces.UserRepository;
using ShopHere_DomainLayer.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopHere_InfrastructureLayer.Repositories.UserRepository
{
    public class UserRepository:IUserRepository
    {
        private readonly ShopHereDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public UserRepository(ShopHereDbContext context,UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
                
        }
      
            public async Task<List<ApplicationUser>> GetAllUsersAsync()
            {
            try
             {
                // UserManager.Users is IQueryable<ApplicationUser>
                return await Task.FromResult(_userManager.Users.ToList());
              }
            catch (Exception ex)
             {
                throw new Exception($"Error fetching users from repository: {ex.Message}", ex);
              }
            }
    }
}
