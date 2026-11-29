using YMH219.NotepadApp.Models;
using YMH219.NotepadApp.Services;

namespace YMH219.NotepadApp.Tests;

public class NotYoneticisiTests : IDisposable
{
    private readonly string _geciciKlasor;
    private readonly string _veriYolu;

    public NotYoneticisiTests()
    {
        _geciciKlasor = Path.Combine(Path.GetTempPath(), "YMH219_ManagerTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_geciciKlasor);
        _veriYolu = Path.Combine(_geciciKlasor, "notlar.json");
    }

    public void Dispose()
    {
        if (Directory.Exists(_geciciKlasor))
        {
            Directory.Delete(_geciciKlasor, recursive: true);
        }
    }

    [Fact]
    public void NotEkleGuncelleSil_VeYenidenBaslatmaKaliciligi()
    {
        var yonetici1 = new NotYoneticisi(new JsonNotDeposu(_veriYolu)) { OtomatikKaydet = true };
        var eklenen = yonetici1.NotEkle("Alışveriş", "Süt, yumurta, ekmek", NotKategorileri.Kisisel);

        Assert.Single(yonetici1.Notlar);

        DateTime ilkDuzenleme = eklenen.DuzenlemeTarihi;
        Thread.Sleep(15);
        bool guncellendi = yonetici1.NotGuncelle(eklenen.Id, "Market Listesi", "Süt, peynir", NotKategorileri.Kisisel);

        Assert.True(guncellendi);
        Assert.True(eklenen.DuzenlemeTarihi >= ilkDuzenleme);

        // Uygulama kapatılıp yeniden açılmış gibi yeni yönetici ile yükle
        var yonetici2 = new NotYoneticisi(new JsonNotDeposu(_veriYolu));
        int yuklenenSayi = yonetici2.Yukle();

        Assert.Equal(1, yuklenenSayi);
        Assert.Equal("Market Listesi", yonetici2.Notlar[0].Baslik);
        Assert.Equal("Süt, peynir", yonetici2.Notlar[0].Icerik);

        bool silindi = yonetici2.NotSil(eklenen.Id);
        Assert.True(silindi);
        Assert.Empty(yonetici2.Notlar);
    }

    [Fact]
    public void AraVeFiltrele_BaslikIcerikKategoriVeSabitlemeSiralama()
    {
        var yonetici = new NotYoneticisi(new JsonNotDeposu(_veriYolu)) { OtomatikKaydet = false };
        var n1 = yonetici.NotEkle("C# Koleksiyonlar", "List ve Dictionary kullanımı", NotKategorileri.Ders);
        var n2 = yonetici.NotEkle("Toplantı Notu", "Proje teslim planı ve C# sunumu", NotKategorileri.Is);
        var n3 = yonetici.NotEkle("Hafta Sonu", "Kitap okuma listesi", NotKategorileri.Kisisel);

        yonetici.SabitlemeDegistir(n3.Id);

        var tumu = yonetici.AraVeFiltrele();
        Assert.Equal(n3.Id, tumu[0].Id); // Sabitlenen en üstte

        var aranan = yonetici.AraVeFiltrele(aramaMetni: "c#");
        Assert.Equal(2, aranan.Count);

        var kategoriFiltreli = yonetici.AraVeFiltrele(aramaMetni: "c#", kategori: NotKategorileri.Ders);
        Assert.Single(kategoriFiltreli);
        Assert.Equal(n1.Id, kategoriFiltreli[0].Id);
        Assert.NotEqual(n2.Id, kategoriFiltreli[0].Id);
    }

    [Fact]
    public void NotEkle_BosBaslik_ArgumentExceptionFirlatir()
    {
        var yonetici = new NotYoneticisi(new JsonNotDeposu(_veriYolu));

        Assert.Throws<ArgumentException>(() => yonetici.NotEkle("   ", "İçerik"));
    }
}
