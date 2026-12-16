using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dukkan.DTOs
{
    public record ProductDtos(
        int Id, String Name, String? Description, decimal Price, int StockQuantity, string CategoryName);

    public record ProductDtosForCreation(
        String Name, String? Description, decimal Price, int StockQuantity, int CategoryId);

    public record ProductDtosForUpdate(
        int Id, String Name, String? Description, decimal Price, int StockQuantity, int CategoryId);


}
