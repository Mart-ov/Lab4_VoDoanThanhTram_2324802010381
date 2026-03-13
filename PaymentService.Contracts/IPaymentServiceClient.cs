using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OrderService.Contracts.Enums;
using PaymentService.Contracts.DTOs;


namespace PaymentService.Contracts
{
    public interface IPaymentServiceClient
    {
        Task<PaymentResponseDTO> InitiatePaymentAsync(CreatePaymentRequestDTO request, string token);
        Task<PaymentInfoDTO> GetPaymentInfoAsync(PaymentInfoRequestDTO request, string accessToken);
    }

    public class CreatePaymentRequestDTO { public Guid OrderId { get; set; } public Guid UserId { get; set; } public decimal Amount { get; set; } public PaymentMethodEnum PaymentMethod { get; set; } }
    public class PaymentResponseDTO { public string PaymentUrl { get; set; } }
    public class PaymentInfoRequestDTO { public Guid OrderId { get; set; } }
    public class PaymentInfoResponseDTO { public PaymentStatusEnum PaymentStatus { get; set; } }
    public enum PaymentStatusEnum { Pending, Completed, Failed }
}