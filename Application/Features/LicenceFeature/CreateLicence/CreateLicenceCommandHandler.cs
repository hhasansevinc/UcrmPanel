using Application.ResultPattern;
using Domain.Abstract;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Features.LicenceFeature.CreateLicence;

public class CreateLicenceCommandHandler(ILicenceDal licenceDal, ILicencePriceDal licencePriceDal, IUnitOfWork unitOfWork) : IRequestHandler<CreateLicenceCommand, Result>
{
    public async Task<Result> Handle(CreateLicenceCommand request, CancellationToken cancellationToken)
    {
        bool isLicenceCodeExists = await licenceDal.AnyAsync(x => x.Code == request.Code, cancellationToken);
        if(isLicenceCodeExists) return Result.Failure("Lisans kodu zaten mevcut.");

        Licence licence = new()
        {
            Code = request.Code,
            Description = request.Description,
            Name = request.Name,
            PeriodeDay = request.PeriodeDay,
            ValidityMountCount = request.ValidityMountCount,
            LicenceGroupId = request.LicenceGroupId
        };
        await licenceDal.AddAsync(licence, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        List<LicencePrice> licencePrices = request.LicencePrices.Select(price => new LicencePrice
        {
            LicenceId = licence.Id,
            Price = price.Price,
            DiscountRate = price.DiscountRate,
            NetPrice = price.NetPrice,
            StartDate = price.StartDate,
            EndDate = price.EndDate,
            PriceType = price.PriceType
        }).ToList();

        await licencePriceDal.AddRangeAsync(licencePrices, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Succeed("işlem başarılı");
    }
}