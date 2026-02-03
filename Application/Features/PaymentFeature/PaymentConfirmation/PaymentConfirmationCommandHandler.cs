using Application.Helpers.Kuveyt;
using Application.ResultPattern;
using Application.Services;
using Domain.Abstract;
using Domain.Dtos;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Domain.RepositoriesDp;
using MediatR;

namespace Application.Features.PaymentFeature.PaymentConfirmation;

public class PaymentConfirmationCommandHandler(IBasketItemDal basketItemDal,IInvoiceInfoDal ınvoiceInfoDal, IBasketDal basketDal, ILicencePriceDal licencePriceDal, IPaymentService paymentService, ILicenceKeyDal licenceKeyDal, ILicenceSaleDal licenceSaleDal, KuveytHashHelper kuveytHashHelper, IUnitOfWork unitOfWork) : IRequestHandler<PaymentConfirmationCommand, DataResult<PaymentConfirmationCommandResponse>>
{
    public async Task<DataResult<PaymentConfirmationCommandResponse>> Handle(PaymentConfirmationCommand request, CancellationToken cancellationToken)
    {
        Basket memberBasket = await basketDal.FindAsync(x => x.MemberId == request.MemberId && x.Status == true);
        if (memberBasket == null) return DataResult<PaymentConfirmationCommandResponse>.Failure("Sepetinizde ürün bulunmamaktadır Ödeme Yapamazsınız");
        List<BasketItem> memberBasketItems = await basketItemDal.GetWhereBasketWithLicenceAsync(x => x.BasketId == memberBasket!.Id && x.Status == true, cancellationToken);
        decimal TotalBasketPrice = 0m;

        foreach (var item in memberBasketItems)
        {
            var price = await licencePriceDal.GetLicencePriceByDate(item.LicenceId, DateTime.Now);
            TotalBasketPrice += price.MemberPrice * item.LicenceQuantity;
        }
        if (TotalBasketPrice != request.Price) return DataResult<PaymentConfirmationCommandResponse>.Failure("harcama yapılacak tutar sepet tutarı ile aynı değil lütfen Crm temsilcisi ile iletişime geçin");
        List<LicenceKey> licenceKeys = new List<LicenceKey>();
        bool isNotAvailableKey = false;
        foreach (var item in memberBasketItems)
        {
            LicenceKey licenceKey = await licenceKeyDal.GetAvailableKey(item.LicenceId);
            if (licenceKey.LicenceKeyNumber is null)
            {
                isNotAvailableKey = true;
                break;
            }
            licenceKeys.Add(licenceKey);
        }
        if (isNotAvailableKey == true)
            return DataResult<PaymentConfirmationCommandResponse>.Failure("Almak istediğiniz lisans için stoklarımızda lisans anahtarı bulunmamaktadır. Lütfen Müşteri hizmetleri ile iletişime geçin");
        if (licenceKeys.Count != memberBasketItems.Count)
            return DataResult<PaymentConfirmationCommandResponse>.Failure("Lisans eşleştirme hatası: eşleşen öğe sayısı uyuşmuyor.");
        InvoiceInfo invoiceInfo = await ınvoiceInfoDal.FindAsync(x => x.Id == request.InvoiceId);
        PaymentRequestDto paymentRequestDto = new()
        {
            AddrCity = invoiceInfo.AddressCity,
            AddrLine1 = string.Join(" ", invoiceInfo.AddressAvenue, invoiceInfo.AddressStreet),
            Amount = request.Amount,
            CardExpireMonth = request.CardExpireMonth,
            CardExpireYear = request.CardExpireYear,
            CardHolderName = request.CardHolderName,
            CardNumber = request.CardNumber,
            Cvv = request.Cvv,
            ClientIp = request.ClientIp,
            PhoneNumber = invoiceInfo.PhoneNumber,
            PostCode = invoiceInfo.AddressPostalCode,
            InstallmentCount = request.InstallmentCount,
            Price = request.Price,
            Email = invoiceInfo.EmailAddress,
        };
        paymentRequestDto.MerchantOrderId = MerchantHelper.CreateMerchantOrderId(request.MemberNumber);
        paymentRequestDto.HashData = kuveytHashHelper.GenerateHashData(paymentRequestDto.MerchantOrderId, request.Amount.ToString());

        LicenceSale licenceSale = new()
        {
            SaleDate = DateTime.Now,
            SaleDiscountRate = 0,
            MerchantOrderId = paymentRequestDto.MerchantOrderId,
            LicenceSaleStep = LicenceSaleSteps.Continues,
            HashData = paymentRequestDto.HashData,
            PaymentMethod = PaymentMethod.CreditCart,
            InvoiceId = invoiceInfo.Id
        };
        await licenceSaleDal.AddAsync(licenceSale);
        await unitOfWork.SaveChangesAsync();

        for (int i = 0; i < memberBasketItems.Count; i++)
        {
            var basketItem = memberBasketItems[i];
            var licenceKey = licenceKeys[i];
            licenceKey.SaleId = licenceSale.Id;
            licenceKey.MemberId = request.MemberId;
            licenceKey.CrmUserId = basketItem.CrmUserId;
        }
        licenceKeyDal.UpdateRange(licenceKeys);
        await unitOfWork.SaveChangesAsync();
        var paymentResult = await paymentService.MakePayment(paymentRequestDto);
        PaymentConfirmationCommandResponse response = new()
        {
            ThreeDResponse = paymentResult.Data
        };
        return DataResult<PaymentConfirmationCommandResponse>.Succeed(response , $"{paymentRequestDto.MerchantOrderId}");
    }
}

