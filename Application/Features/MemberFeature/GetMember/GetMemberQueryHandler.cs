using Application.ResultPattern;
using Domain.Entities;
using Domain.Repositories;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.MemberFeature.GetMember;

public class GetMemberQueryHandler(IMemberDal memberDal, IDistributorDal distributorDal , UserManager<AppUser> userManager) : IRequestHandler<GetMemberQuery, DataResult<GetMemberQueryResponse>>
{
    public async Task<DataResult<GetMemberQueryResponse>> Handle(GetMemberQuery request, CancellationToken cancellationToken)
    {
        Member result = await memberDal.FindAsync(x => x.Id == request.MemberId);
        if (result == null) return DataResult<GetMemberQueryResponse>.Failure("Aradığınız firma bulunamadı");

        GetMemberQueryResponse response = result.Adapt<GetMemberQueryResponse>();
        response.IntegratedProgramName = result.IntegratedProgram.ToString();
        var distributor = await distributorDal.FindAsync(x => x.Id == response.CreatedDistributorId);
        var user = await userManager.FindByIdAsync(result.CreatedUserId.ToString());
        response.CreatedUserName = user?.UserName;
        response.CreatedDistributorName = distributor.Name;
        return DataResult<GetMemberQueryResponse>.Succeed(response);
    }
}