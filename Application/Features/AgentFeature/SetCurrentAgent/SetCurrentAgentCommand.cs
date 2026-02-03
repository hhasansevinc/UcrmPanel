using Application.ResultPattern;
using MediatR;

namespace Application.Features.AgentFeature.SetCurrentAgent;

public sealed record SetCurrentAgentCommand(int AgentId) : IRequest<Result>;
