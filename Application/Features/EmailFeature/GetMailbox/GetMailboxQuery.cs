using Application.ResultPattern;
using MediatR;

namespace Application.Features.EmailFeature.GetMailInbox;

public class GetMailboxQuery() : IRequest<DataResult<List<GetMailboxQueryResponse>>>;

