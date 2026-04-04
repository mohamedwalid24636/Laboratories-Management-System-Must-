using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Software
{
    public class SoftwareDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
    }
}