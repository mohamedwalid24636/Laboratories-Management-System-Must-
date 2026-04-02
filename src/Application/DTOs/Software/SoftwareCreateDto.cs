using System.ComponentModel.DataAnnotations;

namespace Shared
{
    public class SoftwareCreateDto
    {
        [MaxLength(2000)]
        public string? JsonResponse { get; set; }
    }
}