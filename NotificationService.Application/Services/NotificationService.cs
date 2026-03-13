using NotificationService.Contracts.Interfaces;
using NotificationService.Application.Interfaces;
using NotificationService.Application.DTOs;

namespace NotificationService.Application.Services
{
    public class NotificationService : INotificationService, INotificationProcessor
    {
        // Code đã có sẵn cho CreateAsync
        public Task CreateAsync(CreateNotificationRequestDTO request)
        {
            // Business logic tạo notification
            return Task.CompletedTask;
        }

        // Implement đúng chữ ký interface
        public Task ProcessQueueBatchAsync(int take, int skip)
        {
            // Business logic xử lý batch từ queue
            return Task.CompletedTask;
        }
    }
}
