using Application.ResultPattern;
using Domain.Abstract;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Features.DistributorFeature.CreateDistributor;

public class CreateDistributorCommandHandler(IDistributorDal distributorDal , IUnitOfWork unitOfWork) : IRequestHandler<CreateDistributorCommand, Result>
{
    public async Task<Result> Handle(CreateDistributorCommand request, CancellationToken cancellationToken)
    {
        Distributor distributor = new()
        {
            Name = request.Name,
            PhoneNumber = request.PhoneNumber,
            Email = request.Email
        };
        await distributorDal.AddAsync(distributor);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Succeed();
    }
}
