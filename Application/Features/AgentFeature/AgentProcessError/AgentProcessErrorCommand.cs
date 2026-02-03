using Application.ResultPattern;
using Domain.Enums;
using MediatR;

namespace Application.Features.AgentFeature.AgentProcessError;

public sealed record AgentProcessErrorCommand(int MemberNumber, string ExMessage, string StackTrace) : IRequest<Result>;
