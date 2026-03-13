using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductService.Contracts
{
    public interface IProductServiceClient
    {
        Task<List<ProductStockValidationResponse>> CheckProductsAvailabilityAsync(List<ProductStockVerificationRequestDTO> requests, string token);
        Task<List<ProductDetailDTO>> GetProductsByIdsAsync(List<Guid> productIds, string token);
    }

    public class ProductStockVerificationRequestDTO { public Guid ProductId { get; set; } public int Quantity { get; set; } }
    public class ProductStockValidationResponse { public bool IsValidProduct { get; set; } public bool IsQuantityAvailable { get; set; } }
    public class ProductDetailDTO { public Guid Id { get; set; } public string Name { get; set; } public decimal Price { get; set; } public decimal DiscountedPrice { get; set; } }
}
