using System.ComponentModel.DataAnnotations;

namespace Shared
{
    public class SoftwareDto
    {
        public int Id { get; set; }

        [MaxLength(2000)]
        public string? JsonResponse { get; set; }

        public int? AdminId { get; set; }
    }
}
