using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Xml.Linq;
using Application.ResultPattern;
using Application.Services;
using Domain.Dtos;
using Infrastructure.Configurations;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class PaymentService(HttpClient httpClient, IOptions<KuveytPaymentConfig> kuveytPaymentConfig) : IPaymentService
{
    public async Task<DataResult<MarkupString>> MakePayment(PaymentRequestDto dto)
    {
        var xml = new XElement("KuveytTurkVPosMessage",
            new XAttribute(XNamespace.Xmlns + "xsd", "http://www.w3.org/2001/XMLSchema"),
            new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),

            new XElement("APIVersion", kuveytPaymentConfig.Value.APIVersion),
            new XElement("OkUrl", kuveytPaymentConfig.Value.OkUrl),
            new XElement("FailUrl", kuveytPaymentConfig.Value.FailUrl),
            new XElement("SubMerchantId", 0),
            new XElement("HashData", dto.HashData),
            new XElement("MerchantId", kuveytPaymentConfig.Value.MerchantId),
            new XElement("CustomerId", kuveytPaymentConfig.Value.CustomerId),

            new XElement("DeviceData",
                new XElement("DeviceChannel", "02"),
                new XElement("ClientIP", dto.ClientIp)
            ),

            new XElement("CardHolderData",
                new XElement("BillAddrCity", dto.AddrCity),
                new XElement("BillAddrCountry", "052"),
                new XElement("BillAddrLine1", dto.AddrLine1),
                new XElement("BillAddrPostCode", dto.PostCode),
                new XElement("BillAddrState", "40"),
                new XElement("Email", dto.Email),
                new XElement("MobilePhone",
                    new XElement("Cc", "90"),
                    new XElement("Subscriber", dto.PhoneNumber)
                )
            ),

            new XElement("UserName", kuveytPaymentConfig.Value.UserName),
            new XElement("CardNumber", dto.CardNumber),
            new XElement("CardExpireDateYear", dto.CardExpireYear),
            new XElement("CardExpireDateMonth", dto.CardExpireMonth),
            new XElement("CardCVV2", dto.Cvv),
            new XElement("CardHolderName", dto.CardHolderName),
            new XElement("InstallmentCount", dto.InstallmentCount),
            new XElement("CardType", "TROY"),
            new XElement("BatchID", 0),
            new XElement("TransactionType", "Sale"),
            new XElement("Amount", dto.Amount),
            new XElement("DisplayAmount", dto.Amount),
            new XElement("CurrencyCode", kuveytPaymentConfig.Value.CurrencyCode),
            new XElement("MerchantOrderId", dto.MerchantOrderId),
            new XElement("TransactionSecurity", kuveytPaymentConfig.Value.TransactionSecurity),
            new XElement("TransactionSide", "Sale")
        );

        string xmlString = xml.ToString(SaveOptions.DisableFormatting);
        var requestContent = new StringContent(xmlString, Encoding.UTF8, "application/xml");
        using var requestMessage = new HttpRequestMessage(HttpMethod.Post, kuveytPaymentConfig.Value.ApiPayUrl)
        {
            Content = requestContent
        };

        try
        {
            var response = await httpClient.SendAsync(requestMessage);
            response.EnsureSuccessStatusCode();

            var responseString = await response.Content.ReadAsStringAsync();
            return DataResult<MarkupString>.Succeed((MarkupString)responseString);
        }
        catch (Exception ex)
        {
            return DataResult<MarkupString>.Failure(ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<Result> MakeProvisionComplete(ProvisionRequestDto dto)
    {
        var xml = new XElement("KuveytTurkVPosMessage",
            new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
            new XAttribute(XNamespace.Xmlns + "xsd", "http://www.w3.org/2001/XMLSchema"),

            new XElement("APIVersion", "TDV2.0.0"),
                new XElement("HashData", dto.HashData),
            new XElement("MerchantId", kuveytPaymentConfig.Value.MerchantId),
            new XElement("CustomerId", kuveytPaymentConfig.Value.CustomerId),
            new XElement("UserName", kuveytPaymentConfig.Value.UserName),
            new XElement("TransactionType", kuveytPaymentConfig.Value.TransactionType),
            new XElement("InstallmentCount", "0"),
            new XElement("Amount", dto.Amount),
            new XElement("MerchantOrderId", dto.MerchantOrderId),
            new XElement("TransactionSecurity", "3"),

            new XElement("KuveytTurkVPosAdditionalData",
                new XElement("AdditionalData",
                    new XElement("Key", "MD"),
                    new XElement("Data", dto.MdKey)
                )
            )
        );
        string xmlString = xml.ToString(SaveOptions.DisableFormatting);
        var requestContent = new StringContent(xmlString, Encoding.UTF8, "application/xml");
        using var requestMessage = new HttpRequestMessage(HttpMethod.Post, kuveytPaymentConfig.Value.ApiAppRovalUrl)
        {
            Content = requestContent
        };
        try
        {
            var response = await httpClient.SendAsync(requestMessage);
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();
            return Result.Succeed(responseString,HttpStatusCode.OK);
        }
        catch (Exception ex)
        {
            return Result.Failure(ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public Task<Result> SendCompletedMailAsync()
    {

        throw new NotImplementedException();
    }
}
