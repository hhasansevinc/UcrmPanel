using Application.Helpers;
using Application.ResultPattern;
using Application.Services;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.UserFeature.GetUserList;

public class GetUserListQueryHandler(UserManager<AppUser> userManager , ICurrentUserService currentUserService) : IRequestHandler<GetUserListQuery, DataResult<List<GetUserListQueryResponse>>>
{
    public async Task<DataResult<List<GetUserListQueryResponse>>> Handle(GetUserListQuery request, CancellationToken cancellationToken)
    {
        UserType? userType = EnumHelper.GetEnumValueFromDescription<UserType>(currentUserService.UserType);
        var query = userManager.Users
                    .Include(x => x.Distributor)
                    .AsQueryable();
        query = userType == UserType.Admin
                            ? query
                            : query.Where(x => x.DistributorId == currentUserService.DistributorId);
        var response = await query
                      .Select(user => new GetUserListQueryResponse
                      {
                          Name = user.Name ?? string.Empty,
                          Surname = user.Surname ?? string.Empty,
                          DistributorId = user.DistributorId,
                          PhoneNumber = user.PhoneNumber ?? string.Empty,
                          DistributorName = user.Distributor.Name ?? string.Empty,
                          Email = user.Email ?? string.Empty
                      })
                      .ToListAsync(cancellationToken);

        return DataResult<List<GetUserListQueryResponse>>.Succeed(response);
    }
}
