using Domain.Dtos;

namespace Application.Services
{
    public interface IEmailService
    {
        bool SendEmailAsync(EmailRequestDto emailRequestDto);
        Task<bool> SendSystemEmailAsync(EmailRequestByDefaultSettingDto emailRequestDto);
        Task<bool> SendOrderCompletedMailToDistributor(int DistributorId, string OrderName);
        Task<bool> SendPaymentCompletedMailToAccount(string MailBody, string TargetMail);
    }
}
