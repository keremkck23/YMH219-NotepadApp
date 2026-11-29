using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using YMH219.NotepadApp.Models;

namespace YMH219.NotepadApp.Services;

/// <summary>
/// Not listesini System.Text.Json ve System.IO (StreamReader/StreamWriter, File) kullanarak
/// JSON biçiminde kalıcı olarak kaydeder ve geri yükler.
/// </summary>
public class JsonNotDeposu : INotDeposu
{
    private static readonly JsonSerializerOptions JsonSecenekleri = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public string DosyaYolu { get; set; }

    public JsonNotDeposu(string dosyaYolu)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu))
        {
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(dosyaYolu));
        }

        DosyaYolu = dosyaYolu;
    }

    public bool DosyaMevcutMu() => File.Exists(DosyaYolu);

    public List<Not> Yukle()
    {
        if (!File.Exists(DosyaYolu))
        {
            return [];
        }

        string jsonIcerik;
        try
        {
            using var reader = new StreamReader(DosyaYolu, Encoding.UTF8);
            jsonIcerik = reader.ReadToEnd();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new NotDosyasiErisimException(
                $"Not dosyası okunamadı: {ex.Message}",
                DosyaYolu,
                ex);
        }

        if (string.IsNullOrWhiteSpace(jsonIcerik))
        {
            return [];
        }

        try
        {
            var notlar = JsonSerializer.Deserialize<List<Not>>(jsonIcerik, JsonSecenekleri);
            return notlar ?? [];
        }
        catch (JsonException ex)
        {
            string? yedekYolu = BozukDosyayiYedekle();
            throw new NotDosyasiBozukException(
                "Kayıtlı JSON not dosyası bozuk veya geçersiz biçimde. Mevcut dosya yedeklendi.",
                DosyaYolu,
                yedekYolu,
                ex);
        }
    }

    public void Kaydet(List<Not> notlar)
    {
        ArgumentNullException.ThrowIfNull(notlar);

        try
        {
            string? klasor = Path.GetDirectoryName(DosyaYolu);
            if (!string.IsNullOrWhiteSpace(klasor) && !Directory.Exists(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            string jsonIcerik = JsonSerializer.Serialize(notlar, JsonSecenekleri);

            // Güvenli yazma: önce geçici dosyaya StreamWriter ile yaz, sonra hedefle değiştir.
            string geciciYol = DosyaYolu + ".tmp";
            using (var writer = new StreamWriter(geciciYol, append: false, Encoding.UTF8))
            {
                writer.Write(jsonIcerik);
            }

            File.Move(geciciYol, DosyaYolu, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            throw new NotDosyasiErisimException(
                $"Notlar dosyaya kaydedilemedi: {ex.Message}",
                DosyaYolu,
                ex);
        }
    }

    private string? BozukDosyayiYedekle()
    {
        try
        {
            string klasor = Path.GetDirectoryName(DosyaYolu) ?? AppContext.BaseDirectory;
            string dosyaAdi = Path.GetFileNameWithoutExtension(DosyaYolu);
            string uzanti = Path.GetExtension(DosyaYolu);
            string zamanDamgasi = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string yedekYolu = Path.Combine(klasor, $"{dosyaAdi}.corrupt.{zamanDamgasi}{uzanti}");

            File.Copy(DosyaYolu, yedekYolu, overwrite: true);
            return yedekYolu;
        }
        catch
        {
            return null;
        }
    }
}
