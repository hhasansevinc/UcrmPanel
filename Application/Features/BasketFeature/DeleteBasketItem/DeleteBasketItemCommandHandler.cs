using Application.ResultPattern;
using Domain.Abstract;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.BasketFeature.DeleteBasketItem;

public class DeleteBasketItemCommandHandler(IBasketItemDal basketItemDal, IBasketDal basketDal, IUnitOfWork unitOfWork) : IRequestHandler<DeleteBasketItemCommand, Result>
{
    public async Task<Result> Handle(DeleteBasketItemCommand request, CancellationToken cancellationToken)
    {
        BasketItem currentBasketItem = await basketItemDal.FindAsync(x => x.Id == request.BasketItemId);
        currentBasketItem.Status = false;
        bool isBasketNull = await basketItemDal.AnyAsync(x => x.BasketId == currentBasketItem.BasketId && x.Status == true, cancellationToken);
        if (!isBasketNull)
        {
            Basket basket = await basketDal.FindAsync(x => x.Id == currentBasketItem.BasketId);
            basket.Status = false;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Succeed();
    }
}
