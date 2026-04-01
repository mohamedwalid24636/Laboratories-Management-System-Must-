namespace Domain.Models
{
    public class Image : BaseEntity<int>
    {
        public string ImgUrl { get; set; } = string.Empty;


        // Lab <Has>  Images 
        public int LabId { get; set; }   //FK 
        public Lab Lab { get; set; } = null!;
    }
}
