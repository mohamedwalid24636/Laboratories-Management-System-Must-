using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Equipment
{
    public class EquipmentDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
    }
}