using Application.Dukkan.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dukkan.Services
{
    public interface IProductService
    {

        Task<IReadOnlyList<ProductDtos>> GetAllProductsAsync(); 

        Task<ProductDtos?> GetProductByIdAsync(int id);

        Task<ProductDtos> CreateAsync(ProductDtosForCreation product);

        Task<bool> UpdateAsync(int id, ProductDtosForUpdate product);

        Task<bool> DeleteProductAsync(int id);

    }
}
