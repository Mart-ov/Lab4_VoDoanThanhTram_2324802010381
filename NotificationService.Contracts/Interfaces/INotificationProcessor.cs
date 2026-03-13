using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService.Contracts.Interfaces
{
    public interface INotificationProcessor
    {
        // Process a batch of pending notifications from the queue.
        // take: Max number of notifications to process
        // skip: Number of notifications to skip (for pagination)
        Task ProcessQueueBatchAsync(int take, int skip);
    }
}
