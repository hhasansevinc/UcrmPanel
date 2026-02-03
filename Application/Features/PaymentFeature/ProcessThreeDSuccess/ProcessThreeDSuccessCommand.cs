using System.Xml;
using Application.ResultPattern;
using MediatR;

namespace Application.Features.PaymentFeature.ProcessThreeDSuccess;

public sealed record ProcessThreeDSuccessCommand(string XmlContent) : IRequest<Result>;
