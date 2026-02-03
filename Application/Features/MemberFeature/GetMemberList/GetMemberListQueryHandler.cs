using Application.ResultPattern;
using Domain.Entities;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.MemberFeature.GetMemberList;

public class GetMemberListQueryHandler(IMemberDal memberDal) : IRequestHandler<GetMemberListQuery, DataResult<List<GetMemberListQueryResponse>>>
{
    public async Task<DataResult<List<GetMemberListQueryResponse>>> Handle(GetMemberListQuery request, CancellationToken cancellationToken)
    {
        List<Member> members = new();
        if (request.OnlyActive)
            members = await memberDal.GetWhere(x => x.Status == request.OnlyActive);
        else
            members = await memberDal.GetAllAsync();
        List<GetMemberListQueryResponse> response = members.Adapt<List<GetMemberListQueryResponse>>();
        return DataResult<List<GetMemberListQueryResponse>>.Succeed(response, "işlem başarılı", response.Count());
    }
}
