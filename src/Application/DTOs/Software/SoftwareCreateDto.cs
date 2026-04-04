using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Software
{
    public class SoftwareCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
    }
}