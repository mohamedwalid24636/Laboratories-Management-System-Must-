using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Software
{
    public class SoftwareCreateDto
    {
        [MaxLength(2000)]
        public string? JsonResponse { get; set; }
    }
}