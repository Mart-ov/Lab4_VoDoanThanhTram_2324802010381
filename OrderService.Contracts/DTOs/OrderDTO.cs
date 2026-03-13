using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OrderService.Contracts.Enums;

namespace OrderService.Contracts.DTOs
{
    public class CreateOrderRequestDTO
    {
        public Guid UserId { get; set; }
        public List<OrderItemRequestDTO> Items { get; set; }
        public PaymentMethodEnum PaymentMethod { get; set; }
        public Guid? ShippingAddressId { get; set; }
        public AddressDTO? ShippingAddress { get; set; }
        public Guid? BillingAddressId { get; set; }
        public AddressDTO? BillingAddress { get; set; }
    }

    public class OrderItemRequestDTO
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class AddressDTO
    {
        public Guid UserId { get; set; }
        public string Details { get; set; }
    }

    public class OrderResponseDTO
    {
        public Guid OrderId { get; set; }
        public OrderStatusEnum OrderStatus { get; set; }
        public PaymentMethodEnum PaymentMethod { get; set; }
        public string? PaymentUrl { get; set; }
    }
}
