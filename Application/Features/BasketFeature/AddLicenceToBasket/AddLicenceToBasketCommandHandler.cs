using Application.ResultPattern;
using Domain.Abstract;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.BasketFeature.AddLicenceToBasket;

public class AddLicenceToBasketCommandHandler(IUnitOfWork unitOfWork, IBasketDal basketDal, IBasketItemDal basketItemDal, ILicenceDal licenceDal) : IRequestHandler<AddLicenceToBasketCommand, Result>
{
    public async Task<Result> Handle(AddLicenceToBasketCommand request, CancellationToken cancellationToken)
    {
        Licence licence = await licenceDal.FindAsync(x => x.Id == request.LicenceId);
        Basket basket = await basketDal.FindAsync(x => x.MemberId == request.MemberId && x.Status == true);
        if (basket == null)
        {
            basket = new Basket() { MemberId = request.MemberId };
            await basketDal.AddAsync(basket);
            await unitOfWork.SaveChangesAsync();
        }
        BasketItem basketItem = new()
        {
            BasketId = basket.Id,
            LicenceId = request.LicenceId,
            LicenceQuantity = request.Quantity,
            Description = request.Description,
            CrmUserId = request.UserId,
        };
        await basketItemDal.AddAsync(basketItem);
        await unitOfWork.SaveChangesAsync();
        return Result.Succeed();
    }
}
