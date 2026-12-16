using Application.Dukkan.DTOs;
using Application.Dukkan.Interfaces;
using Application.Dukkan.Mappings;
using Domain.Dukkan.Models.ProductModule;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dukkan.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepositary _product;

        public ProductService(IProductRepositary product)
        {
            _product = product;
        }

        public async Task<IReadOnlyList<ProductDtos>> GetAllProductsAsync()
        {
            var list = await _product.GetAllProductsAsync();
            return list.Select(i => i.ToDto()).ToList();
        }

        public async Task<ProductDtos?> GetProductByIdAsync(int id)
        {
            var product = await _product.GetProductByIdAsync(id);
            return product?.ToDto();
        }

        public async Task<ProductDtos> CreateAsync(ProductDtosForCreation productDto)
        {
            var product = new Product
            {
                Name = productDto.Name,
                Description = productDto.Description,
                Price = productDto.Price,
                StockQuantity = productDto.StockQuantity,
                CategoryId = productDto.CategoryId
            };

            await _product.AddAsync(product);
            await _product.SaveChangesAsync();

            return product.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, ProductDtosForUpdate productDto)
        {
            var product = await _product.GetProductByIdAsync(id);
            if (product is null)
            {
                return false;
            }

            product.Name = productDto.Name;
            product.Description = productDto.Description;
            product.Price = productDto.Price;
            product.StockQuantity = productDto.StockQuantity;
            product.CategoryId = productDto.CategoryId;

            _product.Update(product);
            return await _product.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _product.GetProductByIdAsync(id);
            if (product is null)
            {
                return false;
            }

            _product.Delete(product);
            return await _product.SaveChangesAsync() > 0;
        }
    }
}
