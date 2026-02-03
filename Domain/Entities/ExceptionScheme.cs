using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ExceptionScheme
    {
        public Guid Id { get; set; }
        public string ErrorMessage { get; set; }
        public string StackTrace { get; set; }
        public string RequestPath { get; set; }
        public string RequestMethod { get; set; }
        public bool Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
