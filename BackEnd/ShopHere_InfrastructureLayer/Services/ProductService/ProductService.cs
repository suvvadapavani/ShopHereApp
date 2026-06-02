using ShopHere_ApplicationLayer.DTOs;
using ShopHere_ApplicationLayer.Repository_Interfaces;
using ShopHere_ApplicationLayer.Service_Interfaces.ProductService;
using ShopHere_DomainLayer.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopHere_InfrastructureLayer.Services.ProductService
{
    public class ProductService:IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<List<ProductDto>> GetAllProductsAsync()
        {
            try
            {
                var products = await _productRepository.GetProductsAsync();

                var productDtos = products.Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    CategoryName = p.Category?.Name ?? "Uncategorized",
                    ImageUrls = p.ProductImages.Select(img => img.ImageUrl).ToList()
                }).ToList();

                return productDtos;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error mapping products in service: {ex.Message}", ex);
            }
        }
        public async Task<ProductDto> AddProductAsync(CreateProductDto dto)
        {
            try
            {
                var product = new Product
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    Price = dto.Price,
                    StockQuantity = dto.StockQuantity,
                    CategoryId = dto.CategoryId,
                    ProductImages = dto.ImageUrls?.Select(url => new ProductImage { ImageUrl = url }).ToList() ?? new List<ProductImage>()
                };

                var savedProduct = await _productRepository.AddProductAsync(product);

                return new ProductDto
                {
                    Id = savedProduct.Id,
                    Name = savedProduct.Name,
                    Description = savedProduct.Description,
                    Price = savedProduct.Price,
                    StockQuantity = savedProduct.StockQuantity,
                    CategoryName = savedProduct.Category?.Name ?? "Uncategorized",
                    ImageUrls = savedProduct.ProductImages.Select(img => img.ImageUrl).ToList()
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in service while adding product: {ex.Message}", ex);
            }
        }

    }
    
}
