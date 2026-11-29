using System.Text;
using YMH219.NotepadApp.Models;

namespace YMH219.NotepadApp.Services;

/// <summary>
/// Tek bir notu düz metin (.txt) dosyası olarak dışa aktarma ve .txt dosyasından içe aktarma servisi.
/// System.IO StreamWriter ve StreamReader sınıflarını kullanır.
/// </summary>
public class MetinAktarimServisi
{
    public void DisaAktarTxt(Not not, string dosyaYolu)
    {
        ArgumentNullException.ThrowIfNull(not);
        if (string.IsNullOrWhiteSpace(dosyaYolu))
        {
            throw new ArgumentException("Hedef dosya yolu boş olamaz.", nameof(dosyaYolu));
        }

        try
        {
            string? klasor = Path.GetDirectoryName(dosyaYolu);
            if (!string.IsNullOrWhiteSpace(klasor) && !Directory.Exists(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            using var writer = new StreamWriter(dosyaYolu, append: false, Encoding.UTF8);
            writer.WriteLine($"Başlık          : {not.OzetBaslik}");
            writer.WriteLine($"Kategori        : {not.Kategori}");
            writer.WriteLine($"Oluşturma Tarihi: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}");
            writer.WriteLine($"Düzenleme Tarihi: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm:ss}");
            writer.WriteLine(new string('-', 56));
            writer.WriteLine();
            writer.Write(not.Icerik);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new NotDosyasiErisimException(
                $"Not düz metin olarak dışa aktarılamadı: {ex.Message}",
                dosyaYolu,
                ex);
        }
    }

    public Not IceAktarTxt(string dosyaYolu, string kategori = NotKategorileri.Genel)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu))
        {
            throw new ArgumentException("Kaynak dosya yolu boş olamaz.", nameof(dosyaYolu));
        }

        if (!File.Exists(dosyaYolu))
        {
            throw new FileNotFoundException("İçe aktarılacak metin dosyası bulunamadı.", dosyaYolu);
        }

        try
        {
            using var reader = new StreamReader(dosyaYolu, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
            string icerik = reader.ReadToEnd();
            string baslik = Path.GetFileNameWithoutExtension(dosyaYolu);

            return new Not(baslik, icerik, kategori);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new NotDosyasiErisimException(
                $"Metin dosyası okunamadı: {ex.Message}",
                dosyaYolu,
                ex);
        }
    }
}
