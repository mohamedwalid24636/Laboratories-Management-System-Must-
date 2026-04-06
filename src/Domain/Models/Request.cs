using Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class Request : BaseEntity<int>
    {
        public string Description { get; set; } = string.Empty;
        public string HardwareNeeded { get; set; } = string.Empty;
        public string SoftwareNeeded { get; set; } = string.Empty;
        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public DateTime Date { get; set; } = DateTime.Now;
        // User <Make> Requests
        public int UserId { get; set; }    //FK
        public User User { get; set; } = null!;
        // Device <Has> Requests
        public int DeviceId { get; set; }    //FK
        public Device Device { get; set; } = null!;

        // Lab <Has> Requests
        public int LabId { get; set; }    //FK
        public Lab Lab { get; set; } = null!;
    }
}
