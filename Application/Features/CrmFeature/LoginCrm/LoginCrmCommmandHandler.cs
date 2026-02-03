using System.Text;
using Application.ResultPattern;
using Application.Services;
using Domain.Dtos;
using Domain.Entities;
using Domain.Repositories;
using Entities.Abstract;
using MediatR;
using Newtonsoft.Json;

namespace Application.Features.CrmFeature.LoginCrm;

public class LoginCrmCommmandHandler(IMemberDal memberDal, IJwtProvider jwtProvider) : IRequestHandler<LoginCrmCommmand, DataResult<LoginCrmCommmandResponse>>
{
    public async Task<DataResult<LoginCrmCommmandResponse>> Handle(LoginCrmCommmand request, CancellationToken cancellationToken)
    {
        Member member = await memberDal.FindAsync(x => x.MemberNumber == request.MemberNumber);
        if (member == null) return DataResult<LoginCrmCommmandResponse>.Failure("Üye Numarası Hatalı");
        var HostUrl = string.Join("", member.MemberHost, member.MemberPort);
     
        using (var client = new HttpClient())
        {
            var postDto = new
            {
                request.Email,
                request.Password,
            };
            var postData = JsonConvert.SerializeObject(postDto);
            StringContent stringContent = new StringContent(postData, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PostAsync($"{HostUrl}/Auth/Login", stringContent);
            var responseContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                // CRM'den gelen hatayı parse et
                var crmError = JsonConvert.DeserializeObject<ResultDto<object>>(responseContent);
                var realMessage = crmError?.Message ?? "Bilinmeyen bir hata oluştu.";

                return DataResult<LoginCrmCommmandResponse>.Failure(realMessage);
            }

            var result = JsonConvert.DeserializeObject<ResultDto<LoginApiResponseDto>>(responseContent);

            if (result == null || !result.Success)
            {
                var message = result?.Message ?? "Bilinmeyen bir hata oluştu.";
                return DataResult<LoginCrmCommmandResponse>.Failure(message);
            }
          
            // Success olduğunda DTO'dan verileri al:
            LoginApiResponseDto crmData = result.Data;
            var MainToken = await jwtProvider.CreateMemberTokenAsync(member, crmData.UserId);
            LoginCrmCommmandResponse loginResponseDto = new()
            {
                MainToken = MainToken,
                AccessToken = crmData.AccessToken,
                UserId = crmData.UserId,
                FirstPageUrl = crmData.FirstPageUrl,
                isAssignTabFuncToEnter = crmData.isAssignTabFuncToEnter,
                isDarkMode = crmData.isDarkMode,
                isReopenOffer = crmData.isReopenOffer,
                isShowExchangeRates = crmData.isShowExchangeRates,
                ShowingExchangeRateNumbers = crmData.ShowingExchangeRateNumbers,
                HostUrl = HostUrl,
                FirmName = member.FirmName,
                FullName = crmData.FullName,
                MemberNumber = member.MemberNumber,
                TwoFactorEnableMethod = crmData.TwoFactorEnableMethod,
                UserRoles = crmData.UserRoles,
                MemberId = member.Id,
                EmailParameterId = crmData.EmailParameterId
            };
            return DataResult<LoginCrmCommmandResponse>.Succeed(loginResponseDto);
        }

    }
}

