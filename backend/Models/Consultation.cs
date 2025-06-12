namespace backend.Models
{
    public class Consultation
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public DateTime Date { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; } // e.g., "Pending", "Completed", "Canceled"
        public string Attachments { get; set; } // Storing as a string for simplicity, can be a list of URLs or file paths

        // Navigation property
        public Patient? Patient { get; set; }
    }
}
