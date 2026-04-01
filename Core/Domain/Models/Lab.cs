using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class Lab : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Floor { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int Capacity { get; set; }


        // Admin   <Manage>   Lab 
        public int? AdminId { get; set; }
        public User? Admin { get; set; }


        // Lab <Has>  Devices 
        [InverseProperty(nameof(Device.Lab))]
        public ICollection<Device> Devices { get; set; } = new List<Device>();


        // Lab <Has>  Appionments 
        [InverseProperty(nameof(Appiontment.Lab))]
        public ICollection<Appiontment> Appiontments { get; set; } = new List<Appiontment>();




        // Lab <Has>  Images 
        [InverseProperty(nameof(Image.Lab))]
        public ICollection<Image> Images { get; set; } = new List<Image>();

        // Lab - Lab_Facility
        [InverseProperty(nameof(Lab_Facility_Table.Lab))]
        public ICollection<Lab_Facility_Table> Lab_Facilities { get; set; } = new List<Lab_Facility_Table>();


        // Building <Has>  Labs 
        public int BuildingId { get; set; }   //FK
        public Building Building { get; set; } = null!;

        // Category <Has> Labs
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
