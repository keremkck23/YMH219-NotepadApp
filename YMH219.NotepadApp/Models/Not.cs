using System.Text.Json.Serialization;

namespace YMH219.NotepadApp.Models;

/// <summary>
/// Tek bir not kaydını temsil eden temel veri modeli.
/// </summary>
public class Not
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Baslik { get; set; } = string.Empty;

    public string Icerik { get; set; } = string.Empty;

    /// <summary>
    /// RichTextBox biçimlendirme verisi (RTF). Boş ise düz metin olarak yüklenir.
    /// </summary>
    public string? RtfIcerik { get; set; }

    public string Kategori { get; set; } = NotKategorileri.Genel;

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

    public bool Sabitlendi { get; set; }

    public Not()
    {
    }

    public Not(string baslik, string icerik, string kategori = NotKategorileri.Genel, string? rtfIcerik = null)
    {
        Id = Guid.NewGuid();
        Baslik = baslik.Trim();
        Icerik = icerik;
        RtfIcerik = rtfIcerik;
        Kategori = string.IsNullOrWhiteSpace(kategori) ? NotKategorileri.Genel : kategori.Trim();
        var simdi = DateTime.Now;
        OlusturmaTarihi = simdi;
        DuzenlemeTarihi = simdi;
    }

    public void Guncelle(string baslik, string icerik, string kategori, string? rtfIcerik = null)
    {
        Baslik = baslik.Trim();
        Icerik = icerik;
        RtfIcerik = rtfIcerik;
        Kategori = string.IsNullOrWhiteSpace(kategori) ? NotKategorileri.Genel : kategori.Trim();
        DuzenlemeTarihi = DateTime.Now;
    }

    [JsonIgnore]
    public string OzetBaslik => string.IsNullOrWhiteSpace(Baslik) ? "(Başlıksız Not)" : Baslik;

    public override string ToString()
    {
        string sabitleme = Sabitlendi ? "★ " : string.Empty;
        return $"{sabitleme}{OzetBaslik}  [{Kategori}]  ({DuzenlemeTarihi:dd.MM.yyyy HH:mm})";
    }
}
