namespace backend.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int? Age { get; set; }
        public required string Gender { get; set; }
    }
}
