using UretimBildirim.Core.Models;

namespace UretimBildirim.Core.Services;

public sealed class BildirimDuzenleyici
{
    public IReadOnlyList<OperasyonKaydi> Duzenle(
        IEnumerable<OperasyonKaydi> kayitlar,
        IEnumerable<StandartDurus> standartDuruslar)
    {
        ArgumentNullException.ThrowIfNull(kayitlar);
        ArgumentNullException.ThrowIfNull(standartDuruslar);

        var duruslar = standartDuruslar.OrderBy(d => d.Baslangic).ToList();
        var sonuc = new List<OperasyonKaydi>();

        foreach (var kayit in kayitlar.OrderBy(k => k.Baslangic).ThenBy(k => k.KayitNo))
        {
            if (kayit.Bitis <= kayit.Baslangic)
                throw new ArgumentException($"Kayıt {kayit.KayitNo}: bitiş, başlangıçtan sonra olmalı.");

            if (kayit.Statu != Statu.URETIM)
            {
                sonuc.Add(kayit);
                continue;
            }

            sonuc.AddRange(Bol(kayit, duruslar));
        }

        return sonuc;
    }

    private static IEnumerable<OperasyonKaydi> Bol(OperasyonKaydi kayit, List<StandartDurus> duruslar)
    {
        var imlec = kayit.Baslangic;

        foreach (var (molaBas, molaBit, neden) in KayittakiMolalar(kayit, duruslar))
        {
            var bas = Max(molaBas, imlec);
            var bit = Min(molaBit, kayit.Bitis);
            if (bas >= bit) continue;

            if (bas > imlec)
                yield return kayit with { Baslangic = imlec, Bitis = bas };

            yield return new OperasyonKaydi(kayit.KayitNo, bas, bit, Statu.DURUS, neden);
            imlec = bit;
        }

        if (imlec < kayit.Bitis)
            yield return kayit with { Baslangic = imlec, Bitis = kayit.Bitis };
    }

    private static IEnumerable<(DateTime Bas, DateTime Bit, string Neden)> KayittakiMolalar(
        OperasyonKaydi kayit, List<StandartDurus> duruslar)
    {
        for (var gun = kayit.Baslangic.Date.AddDays(-1); gun <= kayit.Bitis.Date; gun = gun.AddDays(1))
        {
            foreach (var d in duruslar)
            {
                var bas = gun + d.Baslangic.ToTimeSpan();
                var bit = gun + d.Bitis.ToTimeSpan();
                if (bit <= bas) bit = bit.AddDays(1);

                if (bit > kayit.Baslangic && bas < kayit.Bitis)
                    yield return (bas, bit, d.DurusNedeni);
            }
        }
    }

    private static DateTime Max(DateTime a, DateTime b) => a > b ? a : b;
    private static DateTime Min(DateTime a, DateTime b) => a < b ? a : b;
}
