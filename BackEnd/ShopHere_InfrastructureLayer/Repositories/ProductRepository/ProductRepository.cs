using Microsoft.EntityFrameworkCore;
using ShopHere_ApplicationLayer.Repository_Interfaces;
using ShopHere_DomainLayer.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ShopHere_InfrastructureLayer.Repositories.ProductRepository
{
    public class ProductRepository:IProductRepository
    {
        private readonly ShopHereDbContext _context;
        public ProductRepository(ShopHereDbContext shopHereDbContext)
        {
            _context = shopHereDbContext;
        }
        public async Task<List<Product>> GetProductsAsync()
        {
            try
            {
                return await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.ProductImages)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching products from DB: {ex.Message}", ex);
            }
        }
        public async Task<Product> AddProductAsync(Product product)
        {
            try
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                return product;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding product: {ex.Message}", ex);
            }
        }
    }
}
