using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Enums;

public enum IntegrationPrograms
{
    [Description("Program Yok")]
    ProgramYok,

    [Description("Mikro Yazılım")]
    Mikro,

    [Description("Logo Yazılım")]
    Logo,

    [Description("DIA Yazılım")]
    Dia
}
