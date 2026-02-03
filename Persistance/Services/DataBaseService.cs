using System.Data;
using Application.Services;
using Dapper;
using Domain.Dtos;
using Persistance.Context;

namespace Persistance.Services;

public class DataBaseService(IDapperContext dapperContext) : IDataBaseService
{
    public async Task CreateMemberDatabaseAsync(int memberNumber)
    {
        using (var connection = await dapperContext.CreateConnection())
        {
            var parameters = new DynamicParameters();
            parameters.Add("@NEWDATABASENAME", memberNumber.ToString());
            await connection.ExecuteAsync(
                   "dbo.CreateCustomDatabase",
                   parameters,
                   commandType: CommandType.StoredProcedure
               );
        }
    }
    public async Task AddDefaultDataToMemberDatabaseAsync(int memberNumber)
    {
        using (var connection = await dapperContext.CreateConnection())
        {
            var parameters = new DynamicParameters();
            parameters.Add("@NEWDATABASENAME", memberNumber.ToString());
            await connection.ExecuteAsync(
                   "dbo.AddDefaultDataCustomDatabase",
                   parameters,
                   commandType: CommandType.StoredProcedure
               );
        }
    }

    public async Task CreateContactPersonSyncProcedure(int memberNumber)
    {
        using (var connection = await dapperContext.CreateConnection())
        {
            var parameters = new DynamicParameters();
            parameters.Add("@TargetDbName", memberNumber.ToString());
            await connection.ExecuteAsync(
                   "dbo.sp_InstallSyncContactPersonProcedures",
                   parameters,
                   commandType: CommandType.StoredProcedure
               );
        }
    }

    public async Task CreateFirmAdressSyncProcedure(int memberNumber)
    {
        using (var connection = await dapperContext.CreateConnection())
        {
            var parameters = new DynamicParameters();
            parameters.Add("@TargetDbName", memberNumber.ToString());
            await connection.ExecuteAsync(
                   "dbo.sp_InstallSyncFirmAddressProcedures",
                   parameters,
                   commandType: CommandType.StoredProcedure
               );
        }
    }

    public async Task CreateFirmSyncProcedure(int memberNumber)
    {
        using (var connection = await dapperContext.CreateConnection())
        {
            var parameters = new DynamicParameters();
            parameters.Add("@TargetDbName", memberNumber.ToString());
            await connection.ExecuteAsync(
                   "dbo.sp_InstallSyncFirmProcedures",
                   parameters,
                   commandType: CommandType.StoredProcedure
               );
        }
    }

    public async Task CreatePlacedOrderSyncProcedure(int memberNumber)
    {
        using (var connection = await dapperContext.CreateConnection())
        {
            var parameters = new DynamicParameters();
            parameters.Add("@TargetDbName", memberNumber.ToString());
            await connection.ExecuteAsync(
                   "dbo.sp_InstallSyncPlacedOrderProcedures",
                   parameters,
                   commandType: CommandType.StoredProcedure
               );
        }
    }

    public async Task CreateReceivedOrderSyncProcedure(int memberNumber)
    {
        using (var connection = await dapperContext.CreateConnection())
        {
            var parameters = new DynamicParameters();
            parameters.Add("@TargetDbName", memberNumber.ToString());
            await connection.ExecuteAsync(
                   "dbo.sp_InstallSyncReceivedOrderProcedures",
                   parameters,
                   commandType: CommandType.StoredProcedure
               );
        }
    }

    public async Task<List<StoredProcedureCheckResult>> CheckProcedureStatuses(int memberNumber)
    {
        using (var connection = await dapperContext.CreateConnection())
        {
            var parameters = new DynamicParameters();
            parameters.Add("@DatabaseName", memberNumber.ToString());
            var result = await connection.QueryAsync<StoredProcedureCheckResult>(
                    "dbo.CheckProceduresByDatabase",  // Stored procedure adı
                    parameters,
                    commandType: CommandType.StoredProcedure);

            return result.ToList();
        }
    }

    public async Task CreateGetOfferStatisticsProcedure(int memberNumber)
    {
        using (var connection = await dapperContext.CreateConnection())
        {
            var parameters = new DynamicParameters();
            parameters.Add("@TargetDbName", memberNumber.ToString());
            await connection.ExecuteAsync(
                   "dbo.sp_InstallGetOfferStatistics",
                   parameters,
                   commandType: CommandType.StoredProcedure
               );
        }
    }
}
