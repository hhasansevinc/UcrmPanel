using Application.ResultPattern;
using Domain.Abstract;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Features.AgentFeature.AgentProcessError;

public class AgentProcessErrorCommandHandler(IAgentExceptionDal agentExceptionDal , IUnitOfWork unitOfWork) : IRequestHandler<AgentProcessErrorCommand, Result>
{
    public async Task<Result> Handle(AgentProcessErrorCommand request, CancellationToken cancellationToken)
    {
        AgentException agentException = new AgentException()
        {
            MemberNumber = request.MemberNumber,
            StackTrace = request.StackTrace,
            ExMessage = request.ExMessage,
        };
        await agentExceptionDal.AddAsync(agentException);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Succeed();
    }
}
