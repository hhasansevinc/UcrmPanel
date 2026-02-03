using Dapper;
using Domain.Entities;
using Domain.RepositoriesDp;
using Persistance.Context;

namespace Persistance.DpRepository
{
    public class DpLicenceKeyDal(IDapperContext dapperContext) : IDpLicenceKeyDal
    {
        public async Task<LicenceKey> GetAvailableKey(int LicenceId)
        {
            const string query = """ 
                                 SELECT TOP 1 LK.*
                                 FROM [PanelDb].[dbo].[LicenceKeys] LK
                                 WHERE LK.LicenceId = @LicenceId
                                 AND LK.IsActivated = 0
                                 AND LK.IsExpired = 0
                                 AND LK.DeleteAt IS NULL
                                 AND LK.SaleId IS NULL -- satış yapılmamış
                                 ORDER BY LK.CreateAt ASC
                                 """;

            using (var connection = await dapperContext.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<LicenceKey>(query, new { LicenceId = LicenceId });
            }
        }
    }
}
