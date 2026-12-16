namespace UretimBildirim.Core.Models;

public sealed record OperasyonKaydi(
    int KayitNo,
    DateTime Baslangic,
    DateTime Bitis,
    Statu Statu,
    string? DurusNedeni = null)
{
    public decimal ToplamSureSaat => Math.Round((decimal)(Bitis - Baslangic).TotalHours, 2);
}
