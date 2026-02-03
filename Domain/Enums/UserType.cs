using System.ComponentModel;

namespace Domain.Enums
{
    public enum UserType
    {
        [Description("H10Y8")]
        Admin = 1,
        [Description("Y8H10")]
        Distributor = 2,
    }
}
