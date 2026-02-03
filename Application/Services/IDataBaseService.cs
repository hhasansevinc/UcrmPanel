using Domain.Dtos;

namespace Application.Services;

public interface IDataBaseService
{
    Task CreateMemberDatabaseAsync(int memberNumber);
    Task AddDefaultDataToMemberDatabaseAsync(int memberNumber);
    Task CreateContactPersonSyncProcedure(int memberNumber);
    Task CreateFirmAdressSyncProcedure(int memberNumber);
    Task CreateFirmSyncProcedure(int memberNumber);
    Task CreatePlacedOrderSyncProcedure(int memberNumber);
    Task CreateReceivedOrderSyncProcedure(int memberNumber);
    Task CreateGetOfferStatisticsProcedure(int memberNumber);
    Task<List<StoredProcedureCheckResult>> CheckProcedureStatuses(int memberNumber);
}
