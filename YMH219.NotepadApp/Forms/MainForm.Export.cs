using YMH219.NotepadApp.Models;

namespace YMH219.NotepadApp.Forms;

public partial class MainForm
{
    partial void BaglaAktarimOlaylari()
    {
        _mnuDisaAktarTxt.Click += (_, _) => SeciliNotuTxtDisaAktar();
        _btnDisaAktar.Click += (_, _) => SeciliNotuTxtDisaAktar();

        _mnuIceAktarTxt.Click += (_, _) => TxtDosyasindanIceAktar();
        _btnIceAktar.Click += (_, _) => TxtDosyasindanIceAktar();

        _mnuHakkinda.Click += (_, _) => HakkindaPenceresiniGoster();
    }

    private void SeciliNotuTxtDisaAktar()
    {
        if (_aktifNot is null && string.IsNullOrWhiteSpace(_txtBaslik.Text))
        {
            MessageBox.Show(
                "Dışa aktarmak için önce bir not seçin veya oluşturun.",
                "Not Seçilmedi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (_degisiklikVar && !AktifNotuKaydet())
        {
            return;
        }

        if (_aktifNot is null)
        {
            return;
        }

        string guvenliDosyaAdi = GecersizDosyaKarakterleriniTemizle(_aktifNot.OzetBaslik) + ".txt";

        using var dialog = new SaveFileDialog
        {
            Title = "Notu Düz Metin (.txt) Olarak Dışa Aktar",
            Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*",
            FileName = guvenliDosyaAdi
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _aktarimServisi.DisaAktarTxt(_aktifNot, dialog.FileName);
            DurumGuncelle($"\"{_aktifNot.OzetBaslik}\" düz metin olarak dışa aktarıldı.");
            MessageBox.Show(
                $"Not başarıyla dışa aktarıldı:\n{dialog.FileName}",
                "Dışa Aktarma Tamamlandı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (NotDepoException ex)
        {
            MessageBox.Show(
                $"Dışa aktarma başarısız oldu:\n{ex.Message}",
                "Dışa Aktarma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void TxtDosyasindanIceAktar()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Düz Metin (.txt) Dosyasından Not İçe Aktar",
            Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*",
            CheckFileExists = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            string seciliKategori = _cmbNotKategori.SelectedItem?.ToString() ?? NotKategorileri.Genel;
            var aktarilanNot = _aktarimServisi.IceAktarTxt(dialog.FileName, seciliKategori);
            _yonetici.NotEkle(aktarilanNot);
            ListeyiYenile(aktarilanNot.Id);
            DurumGuncelle($"\"{aktarilanNot.OzetBaslik}\" .txt dosyasından içe aktarıldı.");
        }
        catch (Exception ex) when (ex is FileNotFoundException or NotDepoException)
        {
            MessageBox.Show(
                $"Metin dosyası içe aktarılamadı:\n{ex.Message}",
                "İçe Aktarma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void HakkindaPenceresiniGoster()
    {
        MessageBox.Show(
            "YMH 219 — Nesne Tabanlı Programlama\n" +
            "Not Defteri Uygulaması (File I/O + JSON Serileştirme)\n\n" +
            "• C# / .NET 10 Windows Forms\n" +
            "• System.Text.Json ile otomatik kalıcılık\n" +
            "• System.IO (StreamReader / StreamWriter) ile .txt dışa ve içe aktarma\n" +
            "• Arama, kategori filtreleme, sabitleme ve zengin metin biçimlendirme",
            "Hakkında — YMH219 Not Defteri",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private static string GecersizDosyaKarakterleriniTemizle(string ad)
    {
        char[] gecersizler = Path.GetInvalidFileNameChars();
        string temiz = new(ad.Select(c => gecersizler.Contains(c) ? '_' : c).ToArray());
        return string.IsNullOrWhiteSpace(temiz) ? "not" : temiz;
    }
}
