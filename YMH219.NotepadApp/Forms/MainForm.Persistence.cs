using YMH219.NotepadApp.Models;

namespace YMH219.NotepadApp.Forms;

public partial class MainForm
{
    partial void BaglaDepoOlaylari()
    {
        _mnuOtomatikKaydet.CheckedChanged += (_, _) =>
        {
            OtomatikKaydetAyarla(_mnuOtomatikKaydet.Checked);
        };

        _btnOtomatikKaydet.CheckedChanged += (_, _) =>
        {
            OtomatikKaydetAyarla(_btnOtomatikKaydet.Checked);
        };

        _mnuYenidenYukle.Click += (_, _) => NotlariDosyadanYukle(ilkAcilis: false);
        _mnuJsonAc.Click += (_, _) => JsonDosyasiAc();
        _mnuJsonFarkliKaydet.Click += (_, _) => JsonFarkliKaydet();
    }

    partial void BaslangicVerileriniYukle()
    {
        NotlariDosyadanYukle(ilkAcilis: true);
    }

    private void OtomatikKaydetAyarla(bool aktif)
    {
        _yonetici.OtomatikKaydet = aktif;

        if (_mnuOtomatikKaydet.Checked != aktif)
        {
            _mnuOtomatikKaydet.Checked = aktif;
        }

        if (_btnOtomatikKaydet.Checked != aktif)
        {
            _btnOtomatikKaydet.Checked = aktif;
        }

        _btnOtomatikKaydet.Text = aktif ? "⚡ Oto-Kaydet: Açık" : "⚡ Oto-Kaydet: Kapalı";
        DurumGuncelle(aktif ? "Otomatik kaydetme etkinleştirildi." : "Otomatik kaydetme kapatıldı.");
    }

    private void NotlariDosyadanYukle(bool ilkAcilis)
    {
        try
        {
            bool dosyaVardi = File.Exists(_yonetici.DosyaYolu);
            int sayi = _yonetici.Yukle();

            if (ilkAcilis && !dosyaVardi && sayi == 0)
            {
                _yonetici.VarsayilanOrnekNotlariEkle();
                sayi = _yonetici.Notlar.Count;
                DurumGuncelle($"İlk açılış: {sayi} örnek not oluşturuldu ve JSON dosyasına kaydedildi.");
            }
            else if (!dosyaVardi)
            {
                DurumGuncelle("Veri dosyası henüz oluşturulmamış; boş liste ile başlandı.");
            }
            else
            {
                DurumGuncelle($"{sayi} not JSON dosyasından başarıyla yüklendi.");
            }

            ListeyiYenile();
            if (_yonetici.Notlar.Count == 0)
            {
                YeniNotHazirla();
            }
        }
        catch (NotDosyasiBozukException ex)
        {
            string yedekBilgi = string.IsNullOrWhiteSpace(ex.YedekDosyaYolu)
                ? string.Empty
                : $"\n\nBozuk dosya şu konuma yedeklendi:\n{ex.YedekDosyaYolu}";

            MessageBox.Show(
                $"{ex.Message}{yedekBilgi}\n\nUygulama boş not listesi ile devam edecektir.",
                "Bozuk JSON Dosyası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            ListeyiYenile();
            YeniNotHazirla();
            DurumGuncelle("Bozuk JSON dosyası yedeklendi; temiz liste ile devam ediliyor.");
        }
        catch (NotDosyasiErisimException ex)
        {
            MessageBox.Show(
                $"Not dosyasına erişilemedi:\n{ex.Message}",
                "Dosya Erişim Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            DurumGuncelle("Dosya yüklenemedi.");
        }
    }

    private void JsonDosyasiAc()
    {
        if (!KaydedilmemisDegisiklikleriOnayla())
        {
            return;
        }

        using var dialog = new OpenFileDialog
        {
            Title = "JSON Not Dosyası Aç",
            Filter = "JSON Dosyaları (*.json)|*.json|Tüm Dosyalar (*.*)|*.*",
            CheckFileExists = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _yonetici.DosyaYolu = dialog.FileName;
        NotlariDosyadanYukle(ilkAcilis: false);
    }

    private void JsonFarkliKaydet()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Notları JSON Olarak Farklı Kaydet",
            Filter = "JSON Dosyaları (*.json)|*.json",
            FileName = "notlar.json"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _yonetici.DosyaYolu = dialog.FileName;
            _yonetici.Kaydet();
            DurumGuncelle($"Tüm notlar \"{Path.GetFileName(dialog.FileName)}\" dosyasına kaydedildi.");
        }
        catch (NotDepoException ex)
        {
            MessageBox.Show(
                $"JSON dosyası kaydedilemedi:\n{ex.Message}",
                "Kaydetme Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
