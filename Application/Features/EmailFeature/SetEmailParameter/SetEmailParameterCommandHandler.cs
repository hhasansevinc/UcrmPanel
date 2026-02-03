using Application.ResultPattern;
using Application.Services;
using Domain.Abstract;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Features.EmailFeature.SetEmailParameter;

public class SetEmailParameterCommandHandler(IMailParameterDal mailParameterDal, IUnitOfWork unitOfWork, ICurrentUserService currentUserService) : IRequestHandler<SetEmailParameterCommand, Result>
{
    public async Task<Result> Handle(SetEmailParameterCommand request, CancellationToken cancellationToken)
    {
        if(request.Id > 0)
        {
            var existingParameter = await mailParameterDal.FindAsync(x => x.Id == request.Id && x.DistributorId == currentUserService.DistributorId, cancellationToken);
            if (existingParameter == null)
            {
                return Result.Failure("Belirtilen ID'ye sahip bir mail bilgisi bulunamadı.");
            }
            existingParameter.ParameterName = request.ParameterName;
            existingParameter.Smtp = request.Smtp;
            existingParameter.Port = request.Port;
            existingParameter.Ssl = request.Ssl;
            existingParameter.Email = request.Email;
            existingParameter.Password = request.Password;
            existingParameter.MailUserName = request.MailUserName;
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Succeed("E-posta bilgileri başarıyla güncellendi.");
        }
        bool isExists = await mailParameterDal.AnyAsync(x => x.DistributorId == currentUserService.DistributorId, cancellationToken);
        if(isExists)
        {
            return Result.Failure("Bayinize ait bir e-posta bilgileri mevcut. Güncelleme yapabilirsiniz.");
        }

        var mailParameter = new MailParameter
        {
            ParameterName = request.ParameterName,
            Smtp = request.Smtp,
            Port = request.Port,
            Ssl = request.Ssl,
            Email = request.Email,
            Password = request.Password,
            MailUserName = request.MailUserName
        };
        await mailParameterDal.AddAsync(mailParameter, cancellationToken);
        return Result.Succeed();
    }
}
