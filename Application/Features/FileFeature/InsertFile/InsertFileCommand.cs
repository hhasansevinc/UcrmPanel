using Application.ResultPattern;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Features.FileFeature.InsertFile;

public class InsertFileCommand : IRequest<DataResult<InsertFileCommandResponse>>
{
    public IFormFile file { get; set; }
}
