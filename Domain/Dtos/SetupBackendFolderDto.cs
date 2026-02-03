using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Dtos
{
    public class SetupBackendFolderDto
    {
        public string FirstUserEmail { get; set; }
        public string FirstUserName { get; set; }
        public string FirstUserSurName { get; set; }
        public string TargetFolderPath { get; set; }
        public int newMemberNumber { get; set; }
    }
}
