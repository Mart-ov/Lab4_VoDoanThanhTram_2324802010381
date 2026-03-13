using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Contracts.DTOs
{
    public class PaymentInfoRequestDTO
    {
        public Guid OrderId { get; set; }
    }

    public class PaymentInfoDTO
    {
        public Guid OrderId { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }
    }
}
