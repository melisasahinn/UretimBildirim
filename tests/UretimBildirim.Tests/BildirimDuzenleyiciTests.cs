using UretimBildirim.Core.Data;
using UretimBildirim.Core.Models;
using UretimBildirim.Core.Services;

namespace UretimBildirim.Tests;

public class BildirimDuzenleyiciTests
{
    private static readonly DateTime G = new(2020, 5, 23);
    private readonly BildirimDuzenleyici _sut = new();

    // Kültürden bağımsız (ondalık ayırıcı hep nokta) özet satırı
    private static string Ozet(OperasyonKaydi k) => string.Create(
        System.Globalization.CultureInfo.InvariantCulture,
        $"{k.KayitNo} {k.Baslangic:dd.MM HH:mm}-{k.Bitis:HH:mm} {k.ToplamSureSaat:0.00} {k.Statu} {k.DurusNedeni}").TrimEnd();

    [Fact]
    public void Excel_Tablo3_ile_birebir_ayni()
    {
        var sonuc = _sut.Duzenle(OrnekVeri.OperasyonKayitlari(), OrnekVeri.StandartDuruslar());

        // Excel'deki Tablo 3 (beklenen çıktı)
        string[] beklenen =
        [
            "1 23.05 07:30-08:30 1.00 URETIM",
            "2 23.05 08:30-10:00 1.50 URETIM",
            "2 23.05 10:00-10:15 0.25 DURUS Çay Molası",
            "2 23.05 10:15-12:00 1.75 URETIM",
            "3 23.05 12:00-12:30 0.50 DURUS Yemek Molası",
            "3 23.05 12:30-13:00 0.50 URETIM",
            "4 23.05 13:00-13:45 0.75 DURUS ARIZA",
            "5 23.05 13:45-15:00 1.25 URETIM",
            "5 23.05 15:00-15:15 0.25 DURUS Çay Molası",
            "5 23.05 15:15-17:30 2.25 URETIM",
        ];

        Assert.Equal(beklenen, sonuc.Select(Ozet).ToArray());
    }

    [Fact]
    public void Toplam_sure_korunur()
    {
        var girdi = OrnekVeri.OperasyonKayitlari();
        var sonuc = _sut.Duzenle(girdi, OrnekVeri.StandartDuruslar());

        Assert.Equal(girdi.Sum(k => k.ToplamSureSaat), sonuc.Sum(k => k.ToplamSureSaat));
    }

    [Fact]
    public void Ariza_gibi_durus_kayitlarina_dokunulmaz()
    {
        var ariza = new OperasyonKaydi(1, G.AddHours(9.5), G.AddHours(10.5), Statu.DURUS, "ARIZA");
        var sonuc = _sut.Duzenle([ariza], OrnekVeri.StandartDuruslar());

        Assert.Equal([ariza], sonuc);
    }

    [Fact]
    public void Molaya_kismen_denk_gelen_kayitta_sadece_kesisen_kisim_durus_olur()
    {
        // 10:05'te başlayan iş: çay molasının sadece 10:05-10:15 kısmı bu kayda düşer.
        var kayit = new OperasyonKaydi(7, G.AddHours(10).AddMinutes(5), G.AddHours(11), Statu.URETIM);
        var sonuc = _sut.Duzenle([kayit], OrnekVeri.StandartDuruslar());

        Assert.Equal(
            ["7 23.05 10:05-10:15 0.17 DURUS Çay Molası", "7 23.05 10:15-11:00 0.75 URETIM"],
            sonuc.Select(Ozet).ToArray());
    }

    [Fact]
    public void Molanin_tamamen_icinde_kalan_kayit_tamamen_durus_olur()
    {
        var kayit = new OperasyonKaydi(8, G.AddHours(12).AddMinutes(10), G.AddHours(12).AddMinutes(20), Statu.URETIM);
        var sonuc = _sut.Duzenle([kayit], OrnekVeri.StandartDuruslar());

        Assert.Equal(["8 23.05 12:10-12:20 0.17 DURUS Yemek Molası"], sonuc.Select(Ozet).ToArray());
    }

    [Fact]
    public void Molaya_denk_gelmeyen_kayit_degismez()
    {
        var kayit = new OperasyonKaydi(9, G.AddHours(16), G.AddHours(17), Statu.URETIM);
        Assert.Equal([kayit], _sut.Duzenle([kayit], OrnekVeri.StandartDuruslar()));
    }

    [Fact]
    public void Birden_fazla_gune_yayilan_kayitta_molalar_her_gun_uygulanir()
    {
        var kayit = new OperasyonKaydi(1, G.AddHours(14), G.AddDays(1).AddHours(10.5), Statu.URETIM);
        var sonuc = _sut.Duzenle([kayit], OrnekVeri.StandartDuruslar());

        Assert.Equal(
            [
                "1 23.05 14:00-15:00 1.00 URETIM",
                "1 23.05 15:00-15:15 0.25 DURUS Çay Molası",
                "1 23.05 15:15-10:00 18.75 URETIM",
                "1 24.05 10:00-10:15 0.25 DURUS Çay Molası",
                "1 24.05 10:15-10:30 0.25 URETIM",
            ],
            sonuc.Select(Ozet).ToArray());
    }

    [Fact]
    public void Gece_yarisini_asan_mola_desteklenir()
    {
        var gece = new StandartDurus(new TimeOnly(23, 45), new TimeOnly(0, 15), "Gece Molası");
        var kayit = new OperasyonKaydi(1, G.AddHours(22), G.AddDays(1).AddHours(2), Statu.URETIM);
        var sonuc = _sut.Duzenle([kayit], [gece]);

        Assert.Equal(
            [
                "1 23.05 22:00-23:45 1.75 URETIM",
                "1 23.05 23:45-00:15 0.50 DURUS Gece Molası",
                "1 24.05 00:15-02:00 1.75 URETIM",
            ],
            sonuc.Select(Ozet).ToArray());
    }

    [Fact]
    public void Gecersiz_zaman_araligi_hata_verir()
    {
        var hatali = new OperasyonKaydi(1, G.AddHours(10), G.AddHours(9), Statu.URETIM);
        Assert.Throws<ArgumentException>(() => _sut.Duzenle([hatali], []));
    }
}
