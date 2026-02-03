using Application.ResultPattern;
using MediatR;

namespace Application.Features.AnnouncmentFeature.AddAnnouncment;

public sealed record AddAnnouncmentCommand(string Title, string Content, DateTime PublicationDate) : IRequest<Result>;
