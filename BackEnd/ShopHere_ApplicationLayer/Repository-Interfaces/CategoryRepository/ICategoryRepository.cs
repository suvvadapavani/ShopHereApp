using ShopHere_DomainLayer.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopHere_ApplicationLayer.Repository_Interfaces.CategoryRepository
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetCategoriesAsync();
        Task<Category> CreateCategoryAsync(Category category);
        Task<Category> UpdateCategoryNameAsync(int categoryId, string newName);
        Task<bool> DeleteCategoryAsync(int categoryId);
    }
}
