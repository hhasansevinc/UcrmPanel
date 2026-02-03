using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Dtos;

namespace Application.Services
{
    public interface ISmsService
    {
        Task<int> GetRemainingCreditCount();
        Task<bool> SendSms(SmsRequestDto smsRequestDto);
    }
}
