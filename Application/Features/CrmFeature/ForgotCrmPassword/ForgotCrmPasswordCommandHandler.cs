using System.Text;
using Application.ResultPattern;
using Domain.Entities;
using Domain.Repositories;
using Entities.Abstract;
using MediatR;
using Newtonsoft.Json;

namespace Application.Features.CrmFeature.ForgotCrmPassword;

public class ForgotCrmPasswordCommandHandler(IMemberDal memberDal) : IRequestHandler<ForgotCrmPasswordCommand, Result>
{
    public async Task<Result> Handle(ForgotCrmPasswordCommand request, CancellationToken cancellationToken)
    {
        Member currentMember = await memberDal.FindAsync(x => x.MemberNumber == request.MemberNumber, cancellationToken);
        if (currentMember == null) return Result.Failure("Bu üye numarasına kayıtlı kullanıcı yok");
        var HostUrl = string.Join("", currentMember.MemberHost, currentMember.MemberPort);
        using (var client = new HttpClient())
        {
            var postDto = new
            {
                request.Email,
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

                return Result.Failure(realMessage);
            }

            var result = JsonConvert.DeserializeObject<ResultDto>(responseContent);

            if (result == null || !result.Success)
            {
                var message = result?.Message ?? "Bilinmeyen bir hata oluştu.";
                return Result.Failure(message);
            }
            return Result.Succeed(result.Message);
        }
    }

}

