namespace Application.Features.CrmFeature.LoginCrm;

public sealed class LoginCrmCommmandResponse
{
    public string? AccessToken { get; set; }
    public string? MainToken { get; set; }
    public int UserId { get; set; }
    public int? TwoFactorEnableMethod { get; set; }
    public string? HostUrl { get; set; }
    public string? FullName { get; set; }
    public int MemberNumber { get; set; }
    public int? EmailParameterId { get; set; }
    public int MemberId { get; set; }
    public string? FirmName { get; set; }
    public bool isReopenOffer { get; set; }
    public bool isShowExchangeRates { get; set; }
    public string[]? ShowingExchangeRateNumbers { get; set; }
    public bool isAssignTabFuncToEnter { get; set; }
    public string? FirstPageUrl { get; set; }
    public bool isDarkMode { get; set; }
    public int[]? UserRoles { get; set; }
}

