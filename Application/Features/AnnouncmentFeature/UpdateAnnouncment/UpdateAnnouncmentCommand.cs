using Application.ResultPattern;
using MediatR;

namespace Application.Features.AnnouncmentFeature.UpdateAnnouncment;

public sealed record UpdateAnnouncmentCommand(int Id, string Title, string Content, DateTime PublicationDate, bool Status) : IRequest<Result>;
