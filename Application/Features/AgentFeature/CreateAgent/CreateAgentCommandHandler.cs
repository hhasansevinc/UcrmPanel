using Application.ResultPattern;
using Domain.Abstract;
using Domain.Entities;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.AgentFeature.CreateAgent;

internal sealed class CreateAgentCommandHandler(IAgentDal agentDal, IUnitOfWork unitOfWork) : IRequestHandler<CreateAgentCommand, Result>
{
    public async Task<Result> Handle(CreateAgentCommand request, CancellationToken cancellationToken)
    {
        Agent response = request.Adapt<Agent>();
        await agentDal.AddAsync(response);
        int result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result > 0) return Result.Succeed();
        return Result.Failure();
    }
}
