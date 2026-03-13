using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService.Application.DTOs
{
    public class RecipientDTO
    {
        public int RecipientTypeId { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
