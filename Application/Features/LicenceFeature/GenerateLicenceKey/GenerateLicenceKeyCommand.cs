using Application.ResultPattern;
using MediatR;

namespace Application.Features.LicenceFeature.GenerateLicenceKey;

public sealed record GenerateLicenceKeyCommand(int LicenceId , int DistributorId , int CreatingLicenceCount , string InvoiceNumber, int InvoiceId) :IRequest<Result>;

