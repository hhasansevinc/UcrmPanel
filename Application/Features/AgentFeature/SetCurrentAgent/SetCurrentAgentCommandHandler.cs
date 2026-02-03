using Application.ResultPattern;
using Domain.Abstract;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Features.AgentFeature.SetCurrentAgent
{
    public class SetCurrentAgentCommandHandler(IAgentDal agentDal , IUnitOfWork unitOfWork) : IRequestHandler<SetCurrentAgentCommand, Result>
    {
        public async Task<Result> Handle(SetCurrentAgentCommand request, CancellationToken cancellationToken)
        {
            var agent = await agentDal.FindAsync(x=>x.Id == request.AgentId);


            List<Agent> AssociatedAgents = await agentDal.GetWhere(x=>x.IntegratedProgram == agent.IntegratedProgram);
            foreach (var associatedAgent in AssociatedAgents)
            {
                associatedAgent.IsCurrentAgent = false;
            }
            agent.IsCurrentAgent = true;
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Succeed();
        }
    }
}
