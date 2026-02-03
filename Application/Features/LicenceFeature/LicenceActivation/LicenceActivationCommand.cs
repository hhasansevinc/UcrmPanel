using Application.ResultPattern;
using MediatR;

namespace Application.Features.LicenceFeature.LicenceActivation;

public sealed record LicenceActivationCommand(string LicenceKey , int MemberId , int CrmUserId) : IRequest<DataResult<LicenceActivationResponse>>;
