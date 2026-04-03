using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Appointment
{
    public class AppointmentCreateDto
    {
        [Required]
        public DateTime Date { get; set; }

        [Required]
        [MaxLength(100)]
        public string State { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Purpose { get; set; } = string.Empty;

        [Required]
        public DateTime ReservationDate { get; set; }

        public int? TeacherId { get; set; }

        [Range(1, int.MaxValue)]
        public int LabId { get; set; }
    }
}