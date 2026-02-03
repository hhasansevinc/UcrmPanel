using Application.ResultPattern;
using Domain.Dtos.LicenceDtos;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.BasketFeature.GetMemberBasket;

public class GetMemberBasketQueryHandler(IBasketItemDal basketItemDal, IBasketDal basketDal , ILicencePriceDal licencePriceDal) : IRequestHandler<GetMemberBasketQuery, DataResult<List<GetMemberBasketQueryResponse>>>
{
    public async Task<DataResult<List<GetMemberBasketQueryResponse>>> Handle(GetMemberBasketQuery request, CancellationToken cancellationToken)
    {
        Basket memberBasket = await basketDal.FindAsync(x => x.MemberId == request.MemberId && x.Status == true);
        if (memberBasket == null) { return DataResult<List<GetMemberBasketQueryResponse>>.Failure("Sepetinizde ürün bulunmamaktadır"); }
        List<BasketItem> memberBasketItems = await basketItemDal.GetWhereBasketWithLicenceAsync(x => x.BasketId == memberBasket!.Id && x.Status == true, cancellationToken);
        var memberBasketItemList = new List<GetMemberBasketQueryResponse>();
        foreach (var basketItem in memberBasketItems)
        {
            LicencePriceDto price = await licencePriceDal.GetLicencePriceByDate(basketItem.LicenceId, DateTime.Now);

            memberBasketItemList.Add(new GetMemberBasketQueryResponse
            {
                BasketItemId = basketItem.Id,
                LicenceName = basketItem.Licence.Name,
                Description = basketItem.Description,
                LicenceQuantity = basketItem.LicenceQuantity,
                TotalAmount = price.MemberPrice * basketItem.LicenceQuantity,
                LicenceCode = basketItem.Licence.Code,
                UserId = basketItem.CrmUserId,
                LicenceId = basketItem.LicenceId,
                LicencePeriodeDay = basketItem.Licence.PeriodeDay
            });
        }
        return DataResult<List<GetMemberBasketQueryResponse>>.Succeed(memberBasketItemList.ToList() , "işlem başarılı", memberBasketItemList.Count);
    }
}
