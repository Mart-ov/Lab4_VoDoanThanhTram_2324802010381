using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NotificationService.Application.DTOs;

namespace NotificationService.Application.Interfaces
{
    public interface INotificationService
    {
        Task CreateAsync(CreateNotificationRequestDTO request);
    }
}
