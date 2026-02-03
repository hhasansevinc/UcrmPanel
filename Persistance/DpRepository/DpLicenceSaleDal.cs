using Dapper;
using Domain.Dtos;
using Domain.RepositoriesDp;
using Persistance.Context;

namespace Persistance.DpRepository;

public class DpLicenceSaleDal(IDapperContext dapperContext) : IDpLicenceSaleDal
{
    public async Task<List<MemberLicenceSaleDto>> GetPaymentHistoryForMember(int memberId)
    {
        string query = """
                         SELECT
                            	Ls.Id AS SaleId,
                            	Ls.SaleDate,
                            	D.Name AS DistributorName,
                            	D.Id AS DistributorId,
                            	Ls.SaleDiscountRate AS DiscountRate,
                        	    SUM(ISNULL(Lp.NetPrice, 0)) AS TotalRawPrice,
                                SUM(ISNULL(Lp.NetPrice, 0) - (ISNULL(Lp.NetPrice, 0) * Ls.SaleDiscountRate)) AS TotalDiscountedPrice
                         FROM [PanelDb].[dbo].LicenceSales Ls
                         INNER JOIN [PanelDb].[dbo].LicenceKeys Lk ON Ls.Id = Lk.SaleId
                         INNER JOIN [PanelDb].[dbo].[Licences] L ON L.Id = Lk.LicenceId 
                         INNER JOIN [PanelDb].[dbo].[Members] M ON M.Id = Lk.MemberId
                         INNER JOIN [PanelDb].[dbo].[Distributors] D ON D.Id = Lk.DistributorId
                        OUTER APPLY (
                        	SELECT TOP 1 NetPrice
                        	FROM [PanelDb].[dbo].[LicencePrices] Lp
                        	WHERE Lp.LicenceId = L.Id
                        	  AND Lp.Status = 1
                        	  AND CAST(GETDATE() AS DATE) BETWEEN Lp.StartDate AND ISNULL(Lp.EndDate, '9999-12-31')
                        	ORDER BY Lp.StartDate DESC
                        ) Lp
                         WHERE M.Id = @MemberId
                         GROUP BY Ls.Id, Ls.SaleDate, Ls.SaleDiscountRate, M.FirmName, M.Id , D.Name,D.Id
                        """;
        using (var connection = await dapperContext.CreateConnection())
        {
            var result = await connection.QueryAsync<MemberLicenceSaleDto>(query, new { MemberId = memberId });
            return result.ToList();
        }
    }
}
