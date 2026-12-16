using UretimBildirim.Core.Models;

namespace UretimBildirim.Core.Data;

public static class OrnekVeri
{
    private static readonly DateTime Gun = new(2020, 5, 23);

    public static List<OperasyonKaydi> OperasyonKayitlari() =>
    [
        new(1, Gun.AddHours(7.5),  Gun.AddHours(8.5),   Statu.URETIM),
        new(2, Gun.AddHours(8.5),  Gun.AddHours(12),    Statu.URETIM),
        new(3, Gun.AddHours(12),   Gun.AddHours(13),    Statu.URETIM),
        new(4, Gun.AddHours(13),   Gun.AddHours(13.75), Statu.DURUS, "ARIZA"),
        new(5, Gun.AddHours(13.75), Gun.AddHours(17.5), Statu.URETIM),
    ];

    public static List<StandartDurus> StandartDuruslar() =>
    [
        new(new TimeOnly(10, 0),  new TimeOnly(10, 15), "Çay Molası"),
        new(new TimeOnly(12, 0),  new TimeOnly(12, 30), "Yemek Molası"),
        new(new TimeOnly(15, 0),  new TimeOnly(15, 15), "Çay Molası"),
    ];
}
