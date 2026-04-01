using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class StudentIssue : BaseEntity<int>
    {
        public string IssueType { get; set; }
        public string Describtion { get; set; }
        public DateTime CreatedAt { get; set; }


        // Admin    <Manager>   StudentIssueSubmittion
        public int? AdminId { get; set; }    //FK 
        public User Admin {  get; set; }


        // User    <Submitte>   StudentIssueSubmittion
        public int UserId { get; set; }   //FK
        public User User {  get; set; }

    }
}
