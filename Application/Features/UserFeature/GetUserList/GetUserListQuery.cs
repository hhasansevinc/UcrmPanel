using Application.ResultPattern;
using MediatR;
using System.Collections.Generic;

namespace Application.Features.UserFeature.GetUserList;

public record GetUserListQuery() : IRequest<DataResult<List<GetUserListQueryResponse>>>;
