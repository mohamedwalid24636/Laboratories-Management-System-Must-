using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Image
{
    public class ImageDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        public string ImgUrl { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int? LabId { get; set; }
    }
}