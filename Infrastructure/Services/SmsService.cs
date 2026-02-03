using System.Text;
using Application.Services;
using Domain.Abstract;
using Domain.Dtos;
using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Configurations;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services
{
    public class SmsService(IOptions<SmsConfigDto> smsConfig, ISmsLogDal smsLogDal, IUnitOfWork unitOfWork) : ISmsService
    {
        public async Task<int> GetRemainingCreditCount()
        {
            using (HttpClient client = new())
            {
                var url = $"{smsConfig.Value.CreditUrl}?username={smsConfig.Value.UserName}&password={smsConfig.Value.Password}";
                HttpResponseMessage response = await client.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();
                var parts = content.Split(' ');
                if (parts.Length == 2 && parts[0] == "00" && int.TryParse(parts[1], out int credit))
                {
                    return credit;
                }
                return 0;
            }
        }

        public async Task<bool> SendSms(SmsRequestDto smsRequestDto)
        {
            string digitsOnlyPhone;
            digitsOnlyPhone = new string(smsRequestDto.PhoneNumber.Where(char.IsDigit).ToArray());
            if (digitsOnlyPhone.StartsWith("0"))
                digitsOnlyPhone = "9" + digitsOnlyPhone;
            StringBuilder xmlBuilder = new StringBuilder();

            xmlBuilder.AppendLine("<sms>");
            xmlBuilder.AppendLine($"<username>{smsConfig.Value.UserName}</username>");
            xmlBuilder.AppendLine($"<password>{smsConfig.Value.Password}</password>");
            xmlBuilder.AppendLine($"<header>{smsConfig.Value.Header}</header>");
            xmlBuilder.AppendLine($"<validity>{smsConfig.Value.Validity}</validity>");
            xmlBuilder.AppendLine($"<sendDateTime>{DateTime.Now:yyyy.MM.dd.HH.mm.ss}</sendDateTime>");
            xmlBuilder.AppendLine(" <message>");
            xmlBuilder.AppendLine(" <gsm>");
            xmlBuilder.AppendLine($" <no>{digitsOnlyPhone}</no>");
            xmlBuilder.AppendLine(" </gsm>");
            xmlBuilder.AppendLine($" <msg><![CDATA[{smsRequestDto.Message}]]></msg>");
            xmlBuilder.AppendLine(" </message>");
            xmlBuilder.AppendLine("</sms>");

            using (HttpClient client = new())
            {
                var stringbuild = xmlBuilder.ToString();
                StringContent content = new StringContent(stringbuild, Encoding.UTF8, "application/xml");
                HttpResponseMessage response = await client.PostAsync($"{smsConfig.Value.PostUrl}", content);
                string responseBody = await response.Content.ReadAsStringAsync();
                var parts = responseBody.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                SmsLog log = new SmsLog()
                {
                    MessageContent = smsRequestDto.Message,
                    PhoneNumber = smsRequestDto.PhoneNumber,
                    ResponseCode = parts.Length > 0 ? parts[0] : string.Empty,
                    ResponseNumber = parts.Length > 1 ? parts[1] : string.Empty,
                    SendDate = DateTime.Now,
                };
                await smsLogDal.AddAsync(log);
                await unitOfWork.SaveChangesAsync();    

                if (response.IsSuccessStatusCode)
                    return true;
                return false;
            }
        }
    }
}
