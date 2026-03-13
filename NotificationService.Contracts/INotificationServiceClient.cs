using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService.Contracts
{
    public interface INotificationServiceClient
    {
        /// <summary>
        /// Gửi thông báo trực tiếp (thường dùng qua REST/gRPC)
        /// </summary>
        Task<bool> SendOrderNotificationAsync(NotificationRequestDTO request, string accessToken);

        // Bạn có thể thêm các phương thức khác sau này như:
        // Task<bool> SendEmailAsync(EmailRequestDTO email);
    }

    public class NotificationRequestDTO
    {
        public Guid UserId { get; set; }
        public string OrderNumber { get; set; }
        public string Message { get; set; }
        public string NotificationType { get; set; } // Ví dụ: "Email", "SMS", "Push"
    }
}
