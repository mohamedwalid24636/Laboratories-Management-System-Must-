using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Software : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;

        // Software - Lab Software
        [InverseProperty(nameof(LabSoftware.Software))]
        public ICollection<LabSoftware> LabSoftwares { get; set; } = new List<LabSoftware>();
    }
}
