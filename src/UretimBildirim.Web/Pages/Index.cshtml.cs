using Microsoft.AspNetCore.Mvc.RazorPages;
using UretimBildirim.Core.Data;
using UretimBildirim.Core.Models;
using UretimBildirim.Core.Services;

namespace UretimBildirim.Web.Pages;

public class IndexModel(BildirimDuzenleyici duzenleyici) : PageModel
{
    public List<OperasyonKaydi> Kayitlar { get; } = OrnekVeri.OperasyonKayitlari();
    public List<StandartDurus> StandartDuruslar { get; } = OrnekVeri.StandartDuruslar();

    public IReadOnlyList<OperasyonKaydi>? Sonuc { get; private set; }

    public void OnGet() { }

    public void OnPost() => Sonuc = duzenleyici.Duzenle(Kayitlar, StandartDuruslar);
}
