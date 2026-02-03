using Application.ResultPattern;
using Application.Services;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using MindFile;

namespace Application.Features.FileFeature.InsertFile;

public class InsertFileCommandHandler(IMindFileProcessor mindFileProcessor, IWebHostEnvironment hostingEnvironment , ICurrentUserService currentUserService) : IRequestHandler<InsertFileCommand, DataResult<InsertFileCommandResponse>>
{
    public async Task<DataResult<InsertFileCommandResponse>> Handle(InsertFileCommand request, CancellationToken cancellationToken)
    {
        var uploadpath = Path.Combine(hostingEnvironment.WebRootPath, "Uploads", currentUserService.DistributorId.ToString());
        string fileName = await mindFileProcessor.UploadFileAsync(request.file, uploadpath);
        var response = new InsertFileCommandResponse
        {
            FileSize = request.file.Length,
            FileUrl = Path.Combine(uploadpath, fileName)
        };
        return DataResult<InsertFileCommandResponse>.Succeed(response);
    }
}
