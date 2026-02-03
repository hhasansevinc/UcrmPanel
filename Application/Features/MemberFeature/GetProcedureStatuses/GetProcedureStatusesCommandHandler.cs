using Application.ResultPattern;
using Application.Services;
using Domain.Dtos;
using MediatR;

namespace Application.Features.MemberFeature.GetProcedureStatuses;

public class GetProcedureStatusesCommandHandler(IDataBaseService dataBaseService) : IRequestHandler<GetProcedureStatusesCommand, DataResult<List<StoredProcedureCheckResult>>>
{
    public async Task<DataResult<List<StoredProcedureCheckResult>>> Handle(GetProcedureStatusesCommand request, CancellationToken cancellationToken)
    {
        var result = await dataBaseService.CheckProcedureStatuses(request.MemberNumber);
        return DataResult<List<StoredProcedureCheckResult>>.Succeed(result);
    }
}
