using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Category
{
    public class CategoryCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;
    }
}
