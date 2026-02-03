using Application.ResultPattern;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using MediatR;
using Microsoft.AspNetCore.Hosting;

namespace Application.Features.AgentFeature.DownloadAgent
{
    internal sealed class DownloadAgentCommandHandler(IAgentDal agentDal , IMemberDal memberDal , IWebHostEnvironment webHostEnvironment) : IRequestHandler<DownloadAgentCommand, DataResult<byte[]>>
    {
        public async Task<DataResult<byte[]>> Handle(DownloadAgentCommand request, CancellationToken cancellationToken)
        {
            Member member = await memberDal.FindAsync(x => x.MemberNumber == request.MemberNumber);
            Agent agent = await agentDal.FindAsync(x => x.IntegratedProgram == (int)member.IntegratedProgram && x.IsCurrentAgent == true);
            var fileName = member.IntegratedProgram.ToString();
            var fileBytes = await File.ReadAllBytesAsync(Path.Combine(Directory.GetCurrentDirectory(), webHostEnvironment.WebRootPath, agent.FileUrl));
            return DataResult<byte[]>.Succeed(fileBytes, fileName);
        }
    }
}
