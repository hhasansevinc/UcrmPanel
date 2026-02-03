using Domain.Abstract;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class MailBox : BaseEntity
    {
        public string Subject { get; set; } = string.Empty;             // Konu
        public string Body { get; set; } = string.Empty;                // İçerik (HTML veya düz metin)
        public string To { get; set; } = string.Empty;                  // Kime (virgülle ayrılmış)
        public string Cc { get; set; } = string.Empty;                  // CC (opsiyonel)
        public string Bcc { get; set; } = string.Empty;                 // BCC (opsiyonel)
        public DateTime MailDate { get; set; }                          // Gönderilme veya alınma zamanı
        public bool IsSuccess { get; set; }                             // Gönderim başarılı mı (gidenler için)?
        public MailBoxType MailBoxType { get; set; }
        public int MailParamId { get; set; }
        public MailParameter MailParam { get; set; }
        public ICollection<MailBoxAttachment> Attachments { get; set; }
    }
}
