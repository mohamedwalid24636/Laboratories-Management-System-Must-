using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Software
{
    public class SoftwareDto
    {
        public int Id { get; set; }

        [MaxLength(2000)]
        public string? JsonResponse { get; set; }
    }
}