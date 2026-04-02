using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Shared
{
    public class RequestDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public DateTime Date { get; set; } = DateTime.Now;

        [Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [Range(1, int.MaxValue)]
        public int DeviceId { get; set; }
    }
}
