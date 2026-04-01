using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Lab : BaseEntity<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
        public bool HasBoard { get; set; }
        public bool HasSoundSystem { get; set; }


        // Admin   <Manage>   Lab 
        public int? AdminId {  get; set; }
        public User Admin {  get; set; }


        // Lab <Has>  Devices 
        [InverseProperty(nameof(Device.Lab))]
       public ICollection<Device>  Devices { get; set; }


        // Lab <Has>  Appionments 
        [InverseProperty(nameof(Appiontment.Lab))]
        public ICollection<Appiontment> Appiontments { get; set; }




        // Lab <Has>  Images 
        [InverseProperty(nameof(Image.Lab))]
        public ICollection<Image> Images { get; set; }


        // Building <Has>  Labs 
        public int BuildingId { get; set; }   //FK
        public Building Building { get; set; }
    }
}
