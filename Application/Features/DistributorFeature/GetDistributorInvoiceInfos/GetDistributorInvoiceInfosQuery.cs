using Application.ResultPattern;
using MediatR;

namespace Application.Features.DistributorFeature.GetDistributorInvoiceInfos;

public sealed record GetDistributorInvoiceInfosQuery(int DistributorId) : IRequest<DataResult<List<GetDistributorInvoiceInfosQueryResponse>>>;
