using UretimBildirim.Core.Data;
using UretimBildirim.Core.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSingleton<BildirimDuzenleyici>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.MapGet("/api/tablo3", (BildirimDuzenleyici duzenleyici) =>
    duzenleyici.Duzenle(OrnekVeri.OperasyonKayitlari(), OrnekVeri.StandartDuruslar())
        .Select(k => new
        {
            k.KayitNo,
            k.Baslangic,
            k.Bitis,
            k.ToplamSureSaat,
            Statu = k.Statu.ToString(),
            k.DurusNedeni
        }));

app.Run();
