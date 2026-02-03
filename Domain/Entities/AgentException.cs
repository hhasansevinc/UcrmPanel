using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Abstract;

namespace Domain.Entities
{
    public class AgentException : BaseEntity
    {
        public int MemberNumber { get; set; }
        public string ExMessage { get; set; }
        public string StackTrace { get; set; }
    }
}
