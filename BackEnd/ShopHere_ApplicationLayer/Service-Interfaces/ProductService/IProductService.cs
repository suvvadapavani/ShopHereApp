using ShopHere_ApplicationLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopHere_ApplicationLayer.Service_Interfaces.ProductService
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllProductsAsync();
        Task<ProductDto> AddProductAsync(CreateProductDto dto);
    }
}
