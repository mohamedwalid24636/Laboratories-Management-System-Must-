using System.ComponentModel.DataAnnotations;

namespace Shared
{
    public class TimeSlotDto
    {
        public int Id { get; set; }

        [Range(0, 23)]
        public int StartTime { get; set; }

        [Range(0, 23)]
        public int EndTime { get; set; }

        public int? AdminId { get; set; }
    }
}
