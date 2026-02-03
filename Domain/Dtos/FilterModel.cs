using Domain.Enums;

namespace Domain.Dtos;

public class FilterModel
{
    public string PropertyName { get; set; } = string.Empty;
    public FilterOperation Operation { get; set; }
    public string Value { get; set; } = string.Empty;
}
