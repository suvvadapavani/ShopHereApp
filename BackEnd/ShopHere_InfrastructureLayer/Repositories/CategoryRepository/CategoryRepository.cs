using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using ShopHere_ApplicationLayer.Repository_Interfaces.CategoryRepository;
using ShopHere_DomainLayer.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopHere_InfrastructureLayer.Repositories.CategoryRepository
{
    public class CategoryRepository:ICategoryRepository
    {
        private readonly ShopHereDbContext _context;
        public CategoryRepository(ShopHereDbContext context)
        {
            _context = context;
              
        }
        public async Task<List<Category>> GetCategoriesAsync()
        {
            try
            {
                return await _context.Categories.ToListAsync();

            }
            catch (Exception ex)
            {

                throw new Exception($"Error fetching Categories from DB: {ex.Message}", ex);
            }
        }
        public async Task<Category> CreateCategoryAsync(Category category)
        {
            try
            {
                await _context.Categories.AddAsync(category);
                await _context.SaveChangesAsync();
                return category;

            }
            catch (Exception ex)
            {

                throw new Exception($"Error adding category: {ex.Message}", ex);
            }
        }

        public async Task<Category> UpdateCategoryNameAsync(int categoryId, string newName)
        {
            try
            {
                var category = await _context.Categories.FindAsync(categoryId);

                if (category == null)
                {
                    throw new Exception($"Category with ID {categoryId} not found.");
                }

                category.Name = newName; // update the property

                await _context.SaveChangesAsync(); // persist changes

                return category; // return the updated entity
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating category: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteCategoryAsync(int categoryId)
        {
            bool status = false;

            try
            {
                var category = await _context.Categories.FindAsync(categoryId);
                if (category != null)
                {
                     _context.Categories.Remove(category); // synchronous
                    await _context.SaveChangesAsync();          // async database call
                    status = true;

                }


            }
            catch (Exception ex)
            {
                status= false;
                throw new Exception($"Error deleting category: {ex.Message}", ex);
            }
            return status;
        }
    }
}
