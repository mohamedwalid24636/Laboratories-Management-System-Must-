using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class User : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // Enum




        // Admin     <Manage>      MintorReport

        [InverseProperty(nameof(MintorReport.Admin))]
        public ICollection<MintorReport> AdminMintorReports { get; set; } = new List<MintorReport>();



        // Teatcher   <Submite>     MintorReport 

        [InverseProperty(nameof(MintorReport.Teatcher))]
        public ICollection<MintorReport> TeacherMintorReports { get; set; } = new List<MintorReport>();


        // Admin    <Manager>   StudentIssueSubmittion
        [InverseProperty(nameof(StudentIssue.Admin))]
        public ICollection<StudentIssue> AdminStudentIssueSubmissions { get; set; } = new List<StudentIssue>();





        // User    <Submitte>   StudentIssueSubmittion
        [InverseProperty(nameof(StudentIssue.User))]
        public ICollection<StudentIssue> UserStudentIssueSubmissions { get; set; } = new List<StudentIssue>();


        // Admin     <Manage>    Hardware 
        [InverseProperty(nameof(Hardware.Admin))]
        public ICollection<Hardware> Hardwares { get; set; } = new List<Hardware>();





        // Admin   <Manage>   Software 
        [InverseProperty(nameof(Software.Admin))]
        public ICollection<Software> Softwares { get; set; } = new List<Software>();

        // Admin   <Manage>  Devices
        [InverseProperty(nameof(Device.Admin))]
        public ICollection<Device> Devices { get; set; } = new List<Device>();




        // Admin   <Manage>   Lab 
        [InverseProperty(nameof(Lab.Admin))]
        public ICollection<Lab> Labs { get; set; } = new List<Lab>();

        // Admin   <Manage>  Building 
        [InverseProperty(nameof(Building.Admin))]
        public ICollection<Building> Buildings { get; set; } = new List<Building>();




        //  Admin    <Manage>   TimeSlot
        [InverseProperty(nameof(TimeSlot.Admin))]
        public ICollection<TimeSlot> timeSlots { get; set; } = new List<TimeSlot>();


        // Teacher <Reserve> Appointments 
        [InverseProperty(nameof(Appiontment.Teacher))]
        public ICollection<Appiontment> Appiontments { get; set; } = new List<Appiontment>();
    }
}
