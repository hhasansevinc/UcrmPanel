namespace Domain.Entities
{
    public class MailBoxAttachment
    {
        public int Id { get; set; }
        public int MailBoxId { get; set; }
        public MailBox MailBox { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty; 
        public string MimeType { get; set; } = string.Empty; 
        public long FileSize { get; set; }  
    }
}
