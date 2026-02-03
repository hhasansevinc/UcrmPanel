using Application.ResultPattern;
using MediatR;

namespace Application.Features.DistributorFeature.CreateDistributor;

public sealed record CreateDistributorCommand(string Name , string PhoneNumber, string Email): IRequest<Result>;
