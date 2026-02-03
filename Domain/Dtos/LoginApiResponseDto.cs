using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Dtos
{
    public class LoginApiResponseDto
    {
        public string? AccessToken { get; set; }
        public int UserId { get; set; }
        public int? TwoFactorEnableMethod { get; set; }
        public string? FullName { get; set; }
        public int[]? UserRoles { get; set; }
        public bool isReopenOffer { get; set; }
        public bool isShowExchangeRates { get; set; }
        public string[] ShowingExchangeRateNumbers { get; set; }
        public bool isAssignTabFuncToEnter { get; set; }
        public string FirstPageUrl { get; set; }
        public bool isDarkMode { get; set; }
        public int? EmailParameterId { get; set; }
    }
}
