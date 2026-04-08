using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Equipment
{
    public class EquipmentCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
    }
}