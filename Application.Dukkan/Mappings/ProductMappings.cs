using Application.Dukkan.DTOs;
using Domain.Dukkan.Models.ProductModule;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Application.Dukkan.Mappings
{
    public static class ProductMappings
    {
        public static ProductDtos ToDto(this Product p) => new
            ProductDtos(p.Id, p.Name, p.Description, p.Price, p.StockQuantity, p.Category.Name);

    }
}
