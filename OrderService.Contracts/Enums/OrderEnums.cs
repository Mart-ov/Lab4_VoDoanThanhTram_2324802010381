using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Contracts.Enums
{
    public enum PaymentMethodEnum { COD, Online }
    public enum OrderStatusEnum { Pending, Confirmed, Shipped, Delivered, Cancelled }
}
