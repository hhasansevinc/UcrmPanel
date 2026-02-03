using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.RepositoriesDp
{
    public interface IDpLicenceKeyDal
    {
        Task<LicenceKey> GetAvailableKey(int LicenceId);
    }
}
