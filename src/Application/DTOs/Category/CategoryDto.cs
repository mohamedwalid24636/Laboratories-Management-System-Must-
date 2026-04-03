using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Category
{
    public class CategoryDto
    {
        public int Id { get; set; }

        public int NumberOfLabs { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;
    }
}
