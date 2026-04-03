using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.TimeSlot
{
    public class TimeSlotCreateDto
    {
        [Range(0, 23)]
        public int StartTime { get; set; }

        [Range(0, 23)]
        public int EndTime { get; set; }
    }
}