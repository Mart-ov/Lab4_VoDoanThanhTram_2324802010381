using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Contracts.Models
{
    public class OrderItem
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal PriceAtPurchase { get; set; }
        public decimal DiscountedPrice { get; set; }
        public int Quantity { get; set; }
        public int ItemStatusId { get; set; }
    }
}
