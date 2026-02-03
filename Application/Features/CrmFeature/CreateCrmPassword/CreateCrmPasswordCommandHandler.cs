using Application.Features.CrmFeature.LoginCrm;
using Application.ResultPattern;
using Application.Services;
using Domain.Dtos;
using Domain.Entities;
using Domain.Repositories;
using Entities.Abstract;
using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace Application.Features.CrmFeature.ChangeCrmPassword;

public class CreateCrmPasswordCommandHandler(IMemberDal memberDal, IJwtProvider jwtProvider) : IRequestHandler<CreateCrmPasswordCommand, DataResult<object>>
{
    public async Task<DataResult<object>> Handle(CreateCrmPasswordCommand request, CancellationToken cancellationToken)
    {
        Member member = await memberDal.FindAsync(x => x.MemberNumber == request.MemberNumber);
        if (member == null) return DataResult<object>.Failure("Üye Numarası Hatalı");

        var HostUrl = string.Join("", member.MemberHost, member.MemberPort);

        using (var client = new HttpClient())
        {
            var postDto = new
            {
                Email = request.Email,
                Password = request.Password,
                PasswordConfirm = request.PasswordConfirm,
                PassCreationCode = request.PassCreationCode,
            };
            var postData = JsonConvert.SerializeObject(postDto);
            StringContent stringContent = new StringContent(postData, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PostAsync($"{HostUrl}/Auth/CreatePassword", stringContent);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                // Hata durumunda JSON'u dinamik nesne olarak al
                var errorData = JsonConvert.DeserializeObject<object>(responseContent);
                return DataResult<object>.Failure(errorData , "API hatası");
            }

            var result = JsonConvert.DeserializeObject<ResultDto<LoginApiResponseDto>>(responseContent);

            if (result == null || !result.Success)
            {
                var message = result?.Message ?? "Bilinmeyen bir hata oluştu.";
                var errorData = JsonConvert.DeserializeObject<object>(responseContent);
                return DataResult<object>.Failure(errorData, message);
            }

            var crmData = result.Data;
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
                MemberId = member.Id
            };

            return DataResult<object>.Succeed(loginResponseDto);
        }
    }

}

