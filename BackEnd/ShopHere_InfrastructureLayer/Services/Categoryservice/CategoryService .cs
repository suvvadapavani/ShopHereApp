using ShopHere_ApplicationLayer.DTOs.CategoryDtos;
using ShopHere_ApplicationLayer.Repository_Interfaces.CategoryRepository;
using ShopHere_ApplicationLayer.Service_Interfaces.Categoryservice;
using ShopHere_DomainLayer.Entities.Catalog;
using ShopHere_InfrastructureLayer.Repositories.CategoryRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopHere_InfrastructureLayer.Services.Categoryservice
{
    public class CategoryService:ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<List<CategoryDto>> GetCategoriesAsync()
        {
            var categories = await _categoryRepository.GetCategoriesAsync();
            return categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name
            }).ToList();
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto)
        {
            var category = new Category { Name = dto.Name };
            var created = await _categoryRepository.CreateCategoryAsync(category);

            return new CategoryDto { Id = created.Id, Name = created.Name };
        }

        public async Task<CategoryDto> UpdateCategoryNameAsync(int categoryId, UpdateCategoryDto dto)
        {
            var updated = await _categoryRepository.UpdateCategoryNameAsync(categoryId, dto.NewName);
            return new CategoryDto { Id = updated.Id, Name = updated.Name };
        }

        public async Task<bool> DeleteCategoryAsync(int categoryId)
        {
            return await _categoryRepository.DeleteCategoryAsync(categoryId);
        }
    }
}

