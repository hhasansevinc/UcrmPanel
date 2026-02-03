using Application.ResultPattern;
using Application.Services;
using Domain.Dtos;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Features.SmsFeature.SendSms;

public class SendSmsCommandHandler(ISmsService smsService, IMemberDal memberDal) : IRequestHandler<SendSmsCommand, Result>
{
    public async Task<Result> Handle(SendSmsCommand request, CancellationToken cancellationToken)
    {
        Member member = await memberDal.FindAsync(x => x.MemberNumber == request.MemberNumber, cancellationToken);
        SmsRequestDto requestDto = new()
        {
            Message = request.Message,
            PhoneNumber = member.PhoneNumber,
        };
        bool IsSendSms = await smsService.SendSms(requestDto);
        if (IsSendSms) return Result.Succeed();
        return Result.Failure();
    }
}
