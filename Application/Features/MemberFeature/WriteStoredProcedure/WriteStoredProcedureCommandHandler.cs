using Application.ResultPattern;
using Application.Services;
using Domain.Enums;
using MediatR;

namespace Application.Features.MemberFeature.WriteStoredProcedure;

public class WriteStoredProcedureCommandHandler(IDataBaseService dataBaseService) : IRequestHandler<WriteStoredProcedureCommand, Result>
{
    public async Task<Result> Handle(WriteStoredProcedureCommand request, CancellationToken cancellationToken)
    {
        switch (request.StoredProcedures)
        {
            case StoredProcedures.sp_SyncFirms:
                await dataBaseService.CreateFirmSyncProcedure(request.MemberNumber);
                break;
            case StoredProcedures.sp_SyncContactPersons:
                await dataBaseService.CreateContactPersonSyncProcedure(request.MemberNumber);
                break;
            case StoredProcedures.sp_SyncFirmAdress:
                await dataBaseService.CreateFirmAdressSyncProcedure(request.MemberNumber);
                break;
            case StoredProcedures.sp_SyncPlacedOrder:
                await dataBaseService.CreatePlacedOrderSyncProcedure(request.MemberNumber);
                break;
            case StoredProcedures.sp_SyncReceivedOrder:
                await dataBaseService.CreateReceivedOrderSyncProcedure(request.MemberNumber);
                break;
            case StoredProcedures.sp_GetOfferStatistics:
                await dataBaseService.CreateGetOfferStatisticsProcedure(request.MemberNumber);
                break;
        }
        return Result.Succeed();
    }
}