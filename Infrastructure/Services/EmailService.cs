using Application.Services;
using Domain.Dtos;
using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Configurations;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace Infrastructure.Services;

public class EmailService(IOptions<EmailConfigDto> emailConfig, IDistributorDal distributorDal, ILoggerService loggerService) : IEmailService
{
    public bool SendEmailAsync(EmailRequestDto emailRequestDto)
    {
        try
        {
            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(emailRequestDto.SenderMailAdress, emailRequestDto.SenderMailUserName);
                string[] setToEmails = emailRequestDto.TargetMailAdress.Split(",");
                foreach (var item in setToEmails)
                {
                    mail.To.Add(item);
                }
                if (emailRequestDto.CcMails != null)
                {
                    foreach (var item in emailRequestDto.CcMails)
                    {
                        mail.CC.Add(new MailAddress(item));
                    }
                }
            
                if (emailRequestDto.BccMails != null)
                {
                    foreach (var item in emailRequestDto.BccMails)
                    {
                        mail.Bcc.Add(new MailAddress(item));
                    }
                }
              

                if (emailRequestDto.AttachmentFile != null)
                {
                    var pdfStream = new MemoryStream(emailRequestDto.AttachmentFile);
                    pdfStream.Position = 0;
                    var pdfAttachment = new Attachment(pdfStream, $"{Guid.NewGuid()}.pdf", "application/pdf");
                    mail.Attachments.Add(pdfAttachment);
                }

                mail.Subject = emailRequestDto.Subject;
                mail.Body = emailRequestDto.MailBody + emailRequestDto.MailSignature;
                mail.IsBodyHtml = true;

                using (SmtpClient smtpClient = new SmtpClient(emailRequestDto.Smtp, emailRequestDto.Port))
                {
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = new NetworkCredential(emailRequestDto.SenderMailAdress, emailRequestDto.SenderPassword);
                    smtpClient.EnableSsl = emailRequestDto.Ssl;
                    smtpClient.Port = emailRequestDto.Port;
                    smtpClient.Send(mail);
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            loggerService.LogError($"Email sending failed: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> SendSystemEmailAsync(EmailRequestByDefaultSettingDto emailRequestDto)
    {
        try
        {
            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(emailConfig.Value.Email, emailConfig.Value.MailUserName);
                mail.To.Add(emailRequestDto.TargetMailAdress);

                foreach (var item in emailRequestDto.CcMails)
                {
                    mail.CC.Add(new MailAddress(item));
                }

                foreach (var item in emailRequestDto.BccMails)
                {
                    mail.Bcc.Add(new MailAddress(item));
                }

                if (emailRequestDto.AttachmentFile != null)
                {
                    var pdfStream = new MemoryStream(emailRequestDto.AttachmentFile);
                    pdfStream.Position = 0;
                    var pdfAttachment = new Attachment(pdfStream, $"{Guid.NewGuid()}.pdf", "application/pdf");
                    mail.Attachments.Add(pdfAttachment);
                }

                mail.Subject = emailRequestDto.Subject;
                mail.Body = emailRequestDto.MailBody + emailRequestDto.MailSignature;
                mail.IsBodyHtml = true;

                using (SmtpClient smtpClient = new SmtpClient(emailConfig.Value.Smtp, emailConfig.Value.Port))
                {
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = new NetworkCredential(emailConfig.Value.Email, emailConfig.Value.MailUserName);
                    smtpClient.EnableSsl = emailConfig.Value.Ssl;

                    await smtpClient.SendMailAsync(mail);
                }
            }

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<bool> SendOrderCompletedMailToDistributor(int DistributorId, string OrderName)
    {
        var distibutor = await distributorDal.FindAsync(x => x.Id == DistributorId);
        EmailRequestDto emailRequestDto = new EmailRequestDto
        {
            SenderMailAdress = emailConfig.Value.Email,
            SenderPassword = emailConfig.Value.Password,
            SenderMailUserName = emailConfig.Value.MailUserName,
            TargetMailAdress = distibutor.Email,
            Subject = "UCRM Lisans Siparişi",
            MailBody = $"Merhaba {distibutor.Name},<br><br>Lisans Siparişiniz başarıyla tamamlandı. Sipariş Adı: {OrderName}.<br><br>Teşekkürler,<br>UCRM Ekibi",
        };
        return SendEmailAsync(emailRequestDto);
    }

    public async Task<bool> SendPaymentCompletedMailToAccount(string MailBody, string TargetMail)
    {
        EmailRequestDto emailRequestDto = new EmailRequestDto
        {
            SenderMailAdress = emailConfig.Value.Email,
            SenderPassword = emailConfig.Value.Password,
            SenderMailUserName = emailConfig.Value.MailUserName,
            TargetMailAdress = TargetMail,
            Subject = "UCRM Dekont Paylaşımı",
            MailBody = MailBody,
            MailSignature = "<br><br>Teşekkürler,<br>UCRM Ekibi",
        };
        return SendEmailAsync(emailRequestDto);
    }
}
