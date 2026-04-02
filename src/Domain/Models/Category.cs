namespace Domain.Models
{
    public class Category : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public string Discription { get; set; } = string.Empty;

        // Category <Has> Labs
        public ICollection<Lab> Labs { get; set; } = new List<Lab>();

    }
}
