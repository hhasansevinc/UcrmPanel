using Application.ResultPattern;
using MediatR;

namespace Application.Features.DistributorFeature.SetDefaultDistributorInvoice;

public record SetDefaultDistributorInvoiceCommand(int InvoiceId) : IRequest<Result>;
