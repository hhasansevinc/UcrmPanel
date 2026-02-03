using Application.ResultPattern;
using Domain.Enums;
using MediatR;

namespace Application.Features.AgentFeature.CreateAgent;

public sealed record CreateAgentCommand(
     string Version,
     string Name,
     string FileUrl,
     DateTime? PublicatedDate,
     IntegrationPrograms IntegratedProgram,
     bool IsCurrentAgent) : IRequest<Result>;
