using System.Globalization;
using YMH219.NotepadApp.Models;

namespace YMH219.NotepadApp.Services;

/// <summary>
/// Not koleksiyonu (List&lt;Not&gt;) üzerinde ekleme, düzenleme, silme, arama, filtreleme
/// ve otomatik kaydetme işlemlerini yöneten iş mantığı sınıfı.
/// </summary>
public class NotYoneticisi
{
    private static readonly CultureInfo TurkceKultur = new("tr-TR");

    private readonly INotDeposu _depo;
    private readonly List<Not> _notlar = [];

    public bool OtomatikKaydet { get; set; } = true;

    public string DosyaYolu
    {
        get => _depo.DosyaYolu;
        set => _depo.DosyaYolu = value;
    }

    public IReadOnlyList<Not> Notlar => _notlar.AsReadOnly();

    public NotYoneticisi(INotDeposu depo)
    {
        _depo = depo ?? throw new ArgumentNullException(nameof(depo));
    }

    public int Yukle()
    {
        var yuklenenler = _depo.Yukle();
        _notlar.Clear();
        _notlar.AddRange(yuklenenler);
        return _notlar.Count;
    }

    public void Kaydet()
    {
        _depo.Kaydet(_notlar);
    }

    public Not NotEkle(string baslik, string icerik, string kategori = NotKategorileri.Genel, string? rtfIcerik = null)
    {
        if (string.IsNullOrWhiteSpace(baslik))
        {
            throw new ArgumentException("Not başlığı boş olamaz.", nameof(baslik));
        }

        var yeniNot = new Not(baslik, icerik, kategori, rtfIcerik);
        _notlar.Add(yeniNot);

        if (OtomatikKaydet)
        {
            Kaydet();
        }

        return yeniNot;
    }

    public Not NotEkle(Not not)
    {
        ArgumentNullException.ThrowIfNull(not);
        if (string.IsNullOrWhiteSpace(not.Baslik))
        {
            not.Baslik = "Yeni Not";
        }

        _notlar.Add(not);
        if (OtomatikKaydet)
        {
            Kaydet();
        }

        return not;
    }

    public bool NotGuncelle(Guid id, string baslik, string icerik, string kategori, string? rtfIcerik = null)
    {
        if (string.IsNullOrWhiteSpace(baslik))
        {
            throw new ArgumentException("Not başlığı boş olamaz.", nameof(baslik));
        }

        var mevcut = _notlar.FirstOrDefault(n => n.Id == id);
        if (mevcut is null)
        {
            return false;
        }

        mevcut.Guncelle(baslik, icerik, kategori, rtfIcerik);

        if (OtomatikKaydet)
        {
            Kaydet();
        }

        return true;
    }

    public bool SabitlemeDegistir(Guid id)
    {
        var mevcut = _notlar.FirstOrDefault(n => n.Id == id);
        if (mevcut is null)
        {
            return false;
        }

        mevcut.Sabitlendi = !mevcut.Sabitlendi;
        mevcut.DuzenlemeTarihi = DateTime.Now;

        if (OtomatikKaydet)
        {
            Kaydet();
        }

        return true;
    }

    public bool NotSil(Guid id)
    {
        int silinen = _notlar.RemoveAll(n => n.Id == id);
        if (silinen == 0)
        {
            return false;
        }

        if (OtomatikKaydet)
        {
            Kaydet();
        }

        return true;
    }

    public Not? NotGetir(Guid id) => _notlar.FirstOrDefault(n => n.Id == id);

    public List<Not> AraVeFiltrele(string? aramaMetni = null, string? kategori = null)
    {
        IEnumerable<Not> sorgu = _notlar;

        if (!string.IsNullOrWhiteSpace(kategori) &&
            !string.Equals(kategori, NotKategorileri.Tumu, StringComparison.OrdinalIgnoreCase))
        {
            sorgu = sorgu.Where(n => string.Equals(n.Kategori, kategori, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(aramaMetni))
        {
            string aranan = aramaMetni.Trim();
            sorgu = sorgu.Where(n =>
                TurkceKultur.CompareInfo.IndexOf(n.Baslik, aranan, CompareOptions.IgnoreCase) >= 0 ||
                TurkceKultur.CompareInfo.IndexOf(n.Icerik, aranan, CompareOptions.IgnoreCase) >= 0);
        }

        return sorgu
            .OrderByDescending(n => n.Sabitlendi)
            .ThenByDescending(n => n.DuzenlemeTarihi)
            .ToList();
    }

    /// <summary>
    /// Uygulama ilk kez açıldığında kullanıcının arayüzü deneyimleyebilmesi için örnek notlar ekler.
    /// </summary>
    public void VarsayilanOrnekNotlariEkle()
    {
        if (_notlar.Count > 0)
        {
            return;
        }

        bool oncekiOtomatik = OtomatikKaydet;
        OtomatikKaydet = false;

        try
        {
            var hosGeldiniz = new Not(
                "YMH219 Not Defterine Hoş Geldiniz",
                "Bu uygulama C# / .NET Windows Forms ile geliştirilmiştir.\n\n" +
                "Temel Özellikler:\n" +
                "• Not ekleme, düzenleme, sabitleme ve silme\n" +
                "• System.Text.Json ile otomatik JSON serileştirme ve geri yükleme\n" +
                "• StreamWriter / StreamReader ile düz metin (.txt) dışa ve içe aktarma\n" +
                "• Başlık ve içerikte anlık arama ve kategori filtreleme\n" +
                "• Zengin metin (kalın, italik, altı çizili, yazı tipi boyutu ve renk) desteği",
                NotKategorileri.Onemli)
            {
                Sabitlendi = true,
                OlusturmaTarihi = DateTime.Now.AddDays(-2),
                DuzenlemeTarihi = DateTime.Now.AddHours(-3)
            };

            var dersNotu = new Not(
                "Nesne Tabanlı Programlama — File I/O ve Serileştirme",
                "YMH 219 Hafta Özeti:\n" +
                "1. System.IO.File, StreamReader ve StreamWriter sınıfları UTF-8 kodlamasıyla kullanılmalıdır.\n" +
                "2. System.Text.Json.JsonSerializer ile nesne koleksiyonları (List<Not>) diske yazılır.\n" +
                "3. Bozuk veya eksik dosya senaryolarında try-catch blokları ile kullanıcı bilgilendirilmelidir.",
                NotKategorileri.Ders)
            {
                OlusturmaTarihi = DateTime.Now.AddDays(-1),
                DuzenlemeTarihi = DateTime.Now.AddHours(-1)
            };

            var teslimListesi = new Not(
                "Proje Teslim Kontrol Listesi",
                "- Not sınıfı ve List<Not> koleksiyonu oluşturuldu\n" +
                "- JSON kaydetme/yükleme ve bozuk dosya yedekleme eklendi\n" +
                "- .txt dışa aktarma (SaveFileDialog + StreamWriter) tamamlandı\n" +
                "- Birim testleri (xUnit) yazıldı ve doğrulandı\n" +
                "- README.md ve ekran görüntüleri GitHub deposuna yüklendi",
                NotKategorileri.Is)
            {
                OlusturmaTarihi = DateTime.Now.AddHours(-5),
                DuzenlemeTarihi = DateTime.Now.AddMinutes(-20)
            };

            _notlar.AddRange([hosGeldiniz, dersNotu, teslimListesi]);
            Kaydet();
        }
        finally
        {
            OtomatikKaydet = oncekiOtomatik;
        }
    }
}
