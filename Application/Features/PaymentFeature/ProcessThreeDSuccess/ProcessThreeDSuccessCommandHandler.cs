using Application.Helpers.Html;
using Application.Helpers.Kuveyt;
using Application.ResultPattern;
using Application.Services;
using Domain.Abstract;
using Domain.Dtos;
using Domain.Dtos.HtmlModelDtos;
using Domain.Dtos.LicenceDtos;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using MediatR;

namespace Application.Features.PaymentFeature.ProcessThreeDSuccess;

public class ProcessThreeDSuccessCommandHandler(ILoggerService loggerService, IInvoiceInfoDal ınvoiceInfoDal, IEmailService emailService,IMemberDal memberDal, ILicencePriceDal licencePriceDal, KuveytHashHelper hashHelper, ILicenceDal licenceDal, IPaymentService paymentService, ILicenceSaleDal licenceSaleDal, ILicenceKeyDal licenceKeyDal, IBasketDal basketDal, IBasketItemDal basketItemDal, IUnitOfWork unitOfWork) : IRequestHandler<ProcessThreeDSuccessCommand, Result>
{
    public async Task<Result> Handle(ProcessThreeDSuccessCommand request, CancellationToken cancellationToken)
    {
        var threeDXmlResponse = KuveytXmlHelper.ConvertThreeDResponse(request.XmlContent);

        if (!threeDXmlResponse.Success) throw new Exception("3D ödeme işlemi başarısız");
        var threeDXmlResponseData = threeDXmlResponse.Data;
        var hashData = hashHelper.GenerateHashDataForProvision(threeDXmlResponseData.MerchantOrderId, threeDXmlResponseData.Amount);

        ProvisionRequestDto provisionRequestDto = new()
        {
            HashData = hashData,
            MdKey = threeDXmlResponseData.Md,
            MerchantOrderId = threeDXmlResponseData.MerchantOrderId,
            Amount = threeDXmlResponseData.Amount,
        };
        var ProvisionResult = await paymentService.MakeProvisionComplete(provisionRequestDto);

        var ProvisionXmlResponse = KuveytXmlHelper.ConvertProvisionResponse(ProvisionResult.Message);

        if (!ProvisionXmlResponse.Success) throw new Exception("Provizon işlemi başarısız");
        LicenceSale licenceSale = await licenceSaleDal.FindAsync(x => x.MerchantOrderId == threeDXmlResponseData.MerchantOrderId);
        licenceSale.LicenceSaleStep = LicenceSaleSteps.Successful;
        List<LicenceKey> licenceKeys = await licenceKeyDal.GetWhere(x => x.SaleId == licenceSale.Id);

        List<Licence> licenceInfos = await licenceDal.GetAllAsync();
        foreach (var key in licenceKeys)
        {
            key.ActivationDate = DateTime.Now;
            key.IsActivated = true;
            var licence = licenceInfos.FirstOrDefault(x => x.Id == key.LicenceId);
            if (licence == null)
            {
                loggerService.LogError($"Licence NOT FOUND for LicenceId = {key.LicenceId}, MemberId = {key.MemberId}, CrmUserId = {key.CrmUserId}");
                throw new Exception($"Licence not found for LicenceId = {key.LicenceId}");
            }
            int PeriodeDay = licence.PeriodeDay;
            DateTime AddedOldExpri = await licenceDal.GetMemberLicenceEndDate(key.MemberId, key.CrmUserId);
            key.ExpireDeadline = AddedOldExpri.AddDays(PeriodeDay);
        }
        licenceKeyDal.UpdateRange(licenceKeys);
        await unitOfWork.SaveChangesAsync();
        int MemberId = licenceKeys.First().MemberId;
        Basket memberBasket = await basketDal.FindAsync(x => x.MemberId == MemberId && x.Status == true);
        memberBasket.Status = false;
        List<BasketItem> memberBasketItems = await basketItemDal.GetWhere(x => x.BasketId == memberBasket.Id);
        memberBasketItems.ForEach(x => x.Status = false);
        basketItemDal.UpdateRange(memberBasketItems);
        await unitOfWork.SaveChangesAsync();

        // Buradan sonrası Muhasebeye Bilgi vermek için gerekli işlemler.
        Member member = await memberDal.FindAsync(x => x.Id == MemberId);
        InvoiceInfo invoiceInfo = await ınvoiceInfoDal.FindAsync(x=>x.Id == licenceSale.InvoiceId);
        List<PaymentReceiptItemDto> items = new List<PaymentReceiptItemDto>();
        foreach (var bi in memberBasketItems)
        {
            var licence = await licenceDal.FindAsync(x=>x.Id == bi.LicenceId);
            var price = await licencePriceDal.GetLicencePriceByDate(bi.LicenceId, DateTime.Now);
            items.Add(new PaymentReceiptItemDto
            {
               StockCode = licence.Code,
               Description = licence.Description,
               UnitPrice = price.MemberPrice,
               Quantity = bi.LicenceQuantity,
            });
        }
        var props = new[] { "StockCode", "Description", "UnitPrice", "Quantity", "TotalPrice" };
        var formatters = new Dictionary<string, Func<object, string>>
        {
            { "UnitPrice", val => $"{((decimal)val):N2} TL" },
            { "TotalPrice", val => $"{((decimal)val):N2} TL" },
        };
        string template = File.ReadAllText("wwwroot/templates/payment-receipt.html");
        string rowsHtml = ReplaceHtmlHelper.GenerateTableRows(items, props, formatters);
        var replacements = new Dictionary<string, string>
        {
            { "transaction_date", $"{licenceSale.SaleDate}" },
            { "transaction_id", $"{licenceSale.MerchantOrderId}" },
            { "company_name", $"{member.FirmName}" },
            { "tax_number", $"{invoiceInfo.TaxNumber}" },
            { "tax_office", $"{invoiceInfo.TaxOffice}" },
            { "table_rows", rowsHtml },
            { "Total_Amount", threeDXmlResponseData.Amount },
        };
        string finalHtml = ReplaceHtmlHelper.ReplacePlaceholders(template, replacements);

        var result = await emailService.SendPaymentCompletedMailToAccount(finalHtml, "myontar@anitotomasyon.com.tr");
        return Result.Succeed();
    }
}
