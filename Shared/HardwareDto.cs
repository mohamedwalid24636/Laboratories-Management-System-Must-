using System.ComponentModel.DataAnnotations;

namespace Shared
{
    public class HardwareDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public int? AdminId { get; set; }
    }
}
