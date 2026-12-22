using System ;

namespace DocuMind.Api.Models
{
    public class Document
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        
        public String FileName { get; set; } = String.Empty;

        public string ContentType { get; set; } = "application/pdf , application/msword , application/vnd.openxmlformats-officedocument.wordprocessingml.document";

        public long FileSize { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Uploaded "; 
    }
}