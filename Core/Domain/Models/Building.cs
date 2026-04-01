using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Building : BaseEntity<int>
    {
        public string Location { get; set; }
        public string LabNumber { get; set; }
        public string Name { get; set; }


        // Admin   <Manage>  Building 

        public int? AdminId { get; set; }  //FK
        public User Admin { get; set; }



        // Building <Has>  Labs 
        [InverseProperty(nameof(Lab.Building))]
        public ICollection<Lab> labs { get; set; }
    }
}
