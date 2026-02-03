using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Helpers.Kuveyt
{
    public static class MerchantHelper
    {
        private static int _seq = 0;
        private static readonly object _lock = new object();
        public static string CreateMerchantOrderId(int MemberNumber)
        {
            DateTime timestamp = DateTime.Now;
            string FirstTimeArg = timestamp.ToString("yyyyMMdd");
            string SecondTimeArg = timestamp.ToString("HHmmssfff");
            int seq;
            lock (_lock)
            {
                _seq = (_seq + 1) % 1000; 
                seq = _seq;
            }
            string paddedSeq = seq.ToString("D3"); // 3 haneli sabit sayı: 001, 002, ...
            string merchantOrderId = $"{FirstTimeArg}{MemberNumber}{SecondTimeArg}{paddedSeq}";
            return merchantOrderId;
        }
    }
}
