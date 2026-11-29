using YMH219.NotepadApp.Models;
using YMH219.NotepadApp.Services;

namespace YMH219.NotepadApp.Tests;

public class JsonNotDeposuTests : IDisposable
{
    private readonly string _geciciKlasor;

    public JsonNotDeposuTests()
    {
        _geciciKlasor = Path.Combine(Path.GetTempPath(), "YMH219_NotepadTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_geciciKlasor);
    }

    public void Dispose()
    {
        if (Directory.Exists(_geciciKlasor))
        {
            Directory.Delete(_geciciKlasor, recursive: true);
        }
    }

    [Fact]
    public void Yukle_DosyaYoksa_BosListeDoner()
    {
        string dosya = Path.Combine(_geciciKlasor, "olmayan.json");
        var depo = new JsonNotDeposu(dosya);

        var sonuc = depo.Yukle();

        Assert.NotNull(sonuc);
        Assert.Empty(sonuc);
        Assert.False(depo.DosyaMevcutMu());
    }

    [Fact]
    public void KaydetVeYukle_TurkceKarakterlerVeTarihlerKorunur()
    {
        string dosya = Path.Combine(_geciciKlasor, "notlar.json");
        var depo = new JsonNotDeposu(dosya);

        var orijinal = new Not(
            "Şifreleme ve Öğrenci Notları",
            "Çalışma içeriği: ğüşıöç ĞÜŞİÖÇ",
            NotKategorileri.Ders)
        {
            Sabitlendi = true
        };

        depo.Kaydet([orijinal]);

        Assert.True(File.Exists(dosya));
        string hamJson = File.ReadAllText(dosya);
        Assert.Contains("Şifreleme ve Öğrenci Notları", hamJson);

        var yuklenenler = depo.Yukle();
        Assert.Single(yuklenenler);
        Assert.Equal(orijinal.Id, yuklenenler[0].Id);
        Assert.Equal(orijinal.Baslik, yuklenenler[0].Baslik);
        Assert.Equal(orijinal.Icerik, yuklenenler[0].Icerik);
        Assert.Equal(orijinal.Kategori, yuklenenler[0].Kategori);
        Assert.True(yuklenenler[0].Sabitlendi);
        Assert.Equal(orijinal.OlusturmaTarihi, yuklenenler[0].OlusturmaTarihi);
    }

    [Fact]
    public void Yukle_BozukJsonDosyasi_IstisnaFirlatirVeYedekOlusturur()
    {
        string dosya = Path.Combine(_geciciKlasor, "bozuk.json");
        File.WriteAllText(dosya, "{ bu gecerli bir json degil !!!");
        var depo = new JsonNotDeposu(dosya);

        var hata = Assert.Throws<NotDosyasiBozukException>(() => depo.Yukle());

        Assert.Equal(dosya, hata.DosyaYolu);
        Assert.False(string.IsNullOrWhiteSpace(hata.YedekDosyaYolu));
        Assert.True(File.Exists(hata.YedekDosyaYolu));
    }

    [Fact]
    public void MetinAktarimServisi_DisaAktarVeIceAktar_Basarili()
    {
        var servis = new MetinAktarimServisi();
        var not = new Not("Final Hazırlık", "Konular:\n1. File I/O\n2. JSON Serileştirme", NotKategorileri.Ders);
        string txtYolu = Path.Combine(_geciciKlasor, "final_hazirlik.txt");

        servis.DisaAktarTxt(not, txtYolu);

        Assert.True(File.Exists(txtYolu));
        string icerik = File.ReadAllText(txtYolu);
        Assert.Contains("Final Hazırlık", icerik);
        Assert.Contains("JSON Serileştirme", icerik);

        var iceAktarilan = servis.IceAktarTxt(txtYolu, NotKategorileri.Genel);
        Assert.Equal("final_hazirlik", iceAktarilan.Baslik);
        Assert.Contains("File I/O", iceAktarilan.Icerik);
    }

    [Fact]
    public void MetinAktarimServisi_OlmayanDosya_FileNotFoundFirlatir()
    {
        var servis = new MetinAktarimServisi();
        string olmayan = Path.Combine(_geciciKlasor, "yok.txt");

        Assert.Throws<FileNotFoundException>(() => servis.IceAktarTxt(olmayan));
    }
}
