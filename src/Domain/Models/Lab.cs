using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class Lab : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Floor { get; set; }
        public int Capacity { get; set; }


        // Lab <Has>  Devices 
        [InverseProperty(nameof(Device.Lab))]
        public ICollection<Device> Devices { get; set; } = new List<Device>();


        // Lab <Has> Appointments
        [InverseProperty(nameof(Appointment.Lab))]
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

        // Lab <Has> Requests
        [InverseProperty(nameof(Request.Lab))]
        public ICollection<Request> Requests { get; set; } = new List<Request>();




        // Lab <Has>  Images 
        [InverseProperty(nameof(Image.Lab))]
        public ICollection<Image> Images { get; set; } = new List<Image>();

        // Lab - Lab_Facility
        [InverseProperty(nameof(LabFacility.Lab))]
        public ICollection<LabFacility> LabFacilities { get; set; } = new List<LabFacility>();


        // Building <Has>  Labs 
        public int BuildingId { get; set; }   //FK
        public Building Building { get; set; } = null!;

        // Category <Has> Labs
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
