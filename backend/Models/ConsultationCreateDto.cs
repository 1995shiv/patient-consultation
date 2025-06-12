namespace backend.Models
{
    public class ConsultationCreateDto
    {
        public int PatientId { get; set; }
        public DateTime Date { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
        public IFormFile? AttachmentFile { get; set; } // The uploaded file
    }
}
