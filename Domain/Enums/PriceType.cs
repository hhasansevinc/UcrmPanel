using System.ComponentModel.DataAnnotations;

namespace Domain.Enums;

public enum PriceType
{
    [Display(Name = "Müşteri Fiyatı")]
    Customer = 0,
    [Display(Name = "Bayi Fiyatı")]
    Distributor = 1
}
