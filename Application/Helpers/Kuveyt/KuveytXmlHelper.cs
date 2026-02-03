using System.Xml;
using Application.ResultPattern;
using Domain.Dtos;

namespace Application.Helpers.Kuveyt
{
    public static class KuveytXmlHelper
    {
        public static DataResult<ThreeDXmlResponseDto> ConvertThreeDResponse(string xmlDocument)
        {
            var doc = new XmlDocument();
            doc.LoadXml(xmlDocument);
            var response = new ThreeDXmlResponseDto()
            {
                Amount = doc.SelectSingleNode("//Amount")?.InnerText,
                Md = doc.SelectSingleNode("//MD")?.InnerText,
                MerchantOrderId = doc.SelectSingleNode("//MerchantOrderId")?.InnerText,
                ResponseCode = doc.SelectSingleNode("//ResponseCode")?.InnerText
            };
            if (response.ResponseCode == "00")
                return DataResult<ThreeDXmlResponseDto>.Succeed(response);
            return DataResult<ThreeDXmlResponseDto>.Failure(response);
        }

        public static DataResult<ProvisionXmlResponseDto> ConvertProvisionResponse(string xmlDocument)
        {
            var doc = new XmlDocument();
            doc.LoadXml(xmlDocument);
            var response = new ProvisionXmlResponseDto()
            {
                RrnNumber = doc.SelectSingleNode("//RRN")?.InnerText,
                StanNumber = doc.SelectSingleNode("//Stan")?.InnerText,
                ProvisionNumber = doc.SelectSingleNode("//ProvisionNumber")?.InnerText,
                ResponseCode = doc.SelectSingleNode("//ResponseCode")?.InnerText,
     
            };
            if (response.ResponseCode == "00")
                return DataResult<ProvisionXmlResponseDto>.Succeed(response);
            return DataResult<ProvisionXmlResponseDto>.Failure(response);
        }
    }
}
