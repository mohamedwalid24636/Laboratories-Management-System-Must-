using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Image : BaseEntity<int>
    {
        public string ImgUrl { get; set; }


        // Lab <Has>  Images 
        public int LabId { get; set; }   //FK 
        public Lab Lab { get; set; }
    }
}
