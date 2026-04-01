using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class User : BaseEntity<int>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; } // Enum




        // Admin     <Manage>      MintorReport

        [InverseProperty(nameof(MintorReport.Admin))]
        public ICollection<MintorReport> AdminMintorReports { get; set; }



        // Teatcher   <Submite>     MintorReport 

        [InverseProperty(nameof(MintorReport.Teatcher))]
        public ICollection<MintorReport>? TeacherMintorReports { get; set; }


        // Admin    <Manager>   StudentIssueSubmittion
        [InverseProperty(nameof(StudentIssue.Admin))]
        public ICollection<StudentIssue> AdminStudentIssueSubmissions { get; set; }





        // User    <Submitte>   StudentIssueSubmittion
        [InverseProperty (nameof(StudentIssue.User)) ]
        public ICollection<StudentIssue>? UserStudentIssueSubmissions { get; set; }


        // Admin     <Manage>    Hardware 
        [InverseProperty(nameof(Hardware.Admin))]
        public ICollection<Hardware> Hardwares { get; set; }





        // Admin   <Manage>   Software 
        [InverseProperty(nameof(Software.Admin))]
        public ICollection<Software> Softwares { get; set; }

        // Admin   <Manage>  Devices
        [InverseProperty(nameof(Device.Admin))]
        public ICollection<Device> Devices { get; set; }




        // Admin   <Manage>   Lab 
        [InverseProperty(nameof(Lab.Admin))]
        public ICollection<Lab> Labs { get; set; }

        // Admin   <Manage>  Building 
        [InverseProperty(nameof(Building.Admin))]
        public ICollection<Building> Buildings { get; set; }




        //  Admin    <Manage>   TimeSlot
        [InverseProperty(nameof(TimeSlot.Admin))]
        public ICollection<TimeSlot> timeSlots { get; set; }


        // Teacher <Reserve> Appointments 
        [InverseProperty(nameof(Appiontment.Teacher))]
        public ICollection<Appiontment>? Appiontments { get; set; }
    }
}
