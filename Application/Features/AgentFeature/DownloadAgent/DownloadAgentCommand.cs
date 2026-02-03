using Application.ResultPattern;
using MediatR;

namespace Application.Features.AgentFeature.DownloadAgent;

public sealed record DownloadAgentCommand(int MemberNumber) : IRequest<DataResult<byte[]>>;
