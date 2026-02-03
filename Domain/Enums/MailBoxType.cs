using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum MailBoxType
    {
        Incoming = 1, // Gelen Posta
        Outgoing = 2, // Giden Posta
        Draft = 3,    // Taslak
        Spam = 4,     // Spam
        Trash = 5     // Çöp Kutusu
    }
}
