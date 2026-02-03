using System.ComponentModel;

namespace Domain.Enums;

public enum StoredProcedures
{
    [Description("Tüm Dasboard Datası")]
    sp_GetAllDasboardStats = 0,

    [Description("Teklif İstatistikleri")]
    sp_GetOfferStatistics = 1,

    [Description("Stok İstatistikleri")]
    sp_GetStockStatistic = 2,

    [Description("Firma İlgili Eşitlemesi")]
    sp_SyncContactPersons =3,

    [Description("Firma Adresleri Eşitlemesi")]
    sp_SyncFirmAdress = 4,

    [Description("Firma Eşitlemesi")]
    sp_SyncFirms = 5,

    [Description("Verilen Sipariş Eşitlemesi")]
    sp_SyncPlacedOrder = 6,

    [Description("Alınan Sipariş Eşitlemesi")]
    sp_SyncReceivedOrder = 7,
}
