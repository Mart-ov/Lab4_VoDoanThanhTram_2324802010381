using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService.Application.DTOs
{
    public class CreateNotificationRequestDTO
    {
        public Guid UserId { get; set; }
        public int TypeId { get; set; }
        public int Channel { get; set; }
        public int TemplateVersion { get; set; }
        public Dictionary<string, object> TemplateData { get; set; } = new();
        public List<RecipientDTO> Recipients { get; set; } = new();
        public int Priority { get; set; }
        public DateTime? ScheduledAtUtc { get; set; }
        public string? CreatedBy { get; set; }
    }
}
