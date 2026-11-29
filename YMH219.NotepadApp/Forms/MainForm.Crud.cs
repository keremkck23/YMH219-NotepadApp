using YMH219.NotepadApp.Models;

namespace YMH219.NotepadApp.Forms;

public partial class MainForm
{
    partial void BaglaCrudOlaylari()
    {
        _mnuYeniNot.Click += (_, _) => YeniNotHazirla();
        _btnYeni.Click += (_, _) => YeniNotHazirla();

        _mnuKaydet.Click += (_, _) => AktifNotuKaydet();
        _btnKaydet.Click += (_, _) => AktifNotuKaydet();
        _btnHizliKaydet.Click += (_, _) => AktifNotuKaydet();

        _mnuNotSil.Click += (_, _) => SeciliNotuSil();
        _btnSil.Click += (_, _) => SeciliNotuSil();

        _lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;

        _txtBaslik.TextChanged += (_, _) => DegisiklikIsaretle();
        _cmbNotKategori.SelectedIndexChanged += (_, _) => DegisiklikIsaretle();
        _rtbIcerik.TextChanged += (_, _) =>
        {
            DegisiklikIsaretle();
            IstatistikleriGuncelle();
        };

        _mnuCikis.Click += (_, _) => Close();
        FormClosing += MainForm_FormClosing;
    }

    private void DegisiklikIsaretle()
    {
        if (_yukleniyor)
        {
            return;
        }

        _degisiklikVar = true;
        _btnHizliKaydet.Text = "Kaydet *";
    }

    private void YeniNotHazirla()
    {
        if (!KaydedilmemisDegisiklikleriOnayla())
        {
            return;
        }

        _yukleniyor = true;
        try
        {
            _aktifNot = null;
            _lstNotlar.ClearSelected();
            _txtBaslik.Clear();
            _rtbIcerik.Clear();
            _rtbIcerik.Font = new Font("Segoe UI", 11F);
            _cmbNotKategori.SelectedItem = NotKategorileri.Genel;
            _lblOlusturma.Text = "Oluşturma: (Yeni not)";
            _lblDuzenleme.Text = "Düzenleme: —";
            _degisiklikVar = false;
            _btnHizliKaydet.Text = "Kaydet";
            IstatistikleriGuncelle();
            DurumGuncelle("Yeni not oluşturuluyor...");
            _txtBaslik.Focus();
        }
        finally
        {
            _yukleniyor = false;
        }
    }

    private bool AktifNotuKaydet()
    {
        string baslik = _txtBaslik.Text.Trim();
        if (string.IsNullOrWhiteSpace(baslik))
        {
            MessageBox.Show(
                "Lütfen not için bir başlık girin.",
                "Eksik Başlık",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            _txtBaslik.Focus();
            return false;
        }

        string kategori = _cmbNotKategori.SelectedItem?.ToString() ?? NotKategorileri.Genel;
        string duzMetin = _rtbIcerik.Text;
        string rtfMetin = _rtbIcerik.Rtf ?? string.Empty;

        try
        {
            Guid kaydedilenId;
            if (_aktifNot is null)
            {
                var yeniNot = _yonetici.NotEkle(baslik, duzMetin, kategori, rtfMetin);
                _aktifNot = yeniNot;
                kaydedilenId = yeniNot.Id;
                DurumGuncelle($"\"{yeniNot.Baslik}\" eklendi ve kaydedildi.");
            }
            else
            {
                _yonetici.NotGuncelle(_aktifNot.Id, baslik, duzMetin, kategori, rtfMetin);
                kaydedilenId = _aktifNot.Id;
                DurumGuncelle($"\"{_aktifNot.Baslik}\" güncellendi.");
            }

            if (!_yonetici.OtomatikKaydet)
            {
                _yonetici.Kaydet();
            }

            _degisiklikVar = false;
            _btnHizliKaydet.Text = "Kaydet";
            ListeyiYenile(kaydedilenId);
            return true;
        }
        catch (NotDepoException ex)
        {
            MessageBox.Show(
                $"Not dosyaya yazılırken hata oluştu:\n{ex.Message}",
                "Kaydetme Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return false;
        }
    }

    private void SeciliNotuSil()
    {
        if (_aktifNot is null)
        {
            MessageBox.Show(
                "Silmek için önce listeden bir not seçin.",
                "Not Seçilmedi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        var onay = MessageBox.Show(
            $"\"{_aktifNot.OzetBaslik}\" başlıklı notu silmek istediğinize emin misiniz?",
            "Not Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            string silinenBaslik = _aktifNot.OzetBaslik;
            _yonetici.NotSil(_aktifNot.Id);
            _aktifNot = null;
            _degisiklikVar = false;
            ListeyiYenile();
            if (_lstNotlar.Items.Count == 0)
            {
                YeniNotHazirla();
            }
            DurumGuncelle($"\"{silinenBaslik}\" silindi.");
        }
        catch (NotDepoException ex)
        {
            MessageBox.Show(
                $"Not silindikten sonra dosya güncellenemedi:\n{ex.Message}",
                "Dosya Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void LstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_yukleniyor)
        {
            return;
        }

        if (_lstNotlar.SelectedItem is not Not secilen)
        {
            return;
        }

        if (_aktifNot is not null && secilen.Id == _aktifNot.Id)
        {
            return;
        }

        if (!KaydedilmemisDegisiklikleriOnayla())
        {
            _yukleniyor = true;
            _lstNotlar.SelectedItem = _aktifNot;
            _yukleniyor = false;
            return;
        }

        NotuEditoreYukle(secilen);
    }

    private void NotuEditoreYukle(Not not)
    {
        _yukleniyor = true;
        try
        {
            _aktifNot = not;
            _txtBaslik.Text = not.Baslik;
            _cmbNotKategori.SelectedItem = NotKategorileri.Varsayilanlar.Contains(not.Kategori)
                ? not.Kategori
                : NotKategorileri.Genel;

            if (!string.IsNullOrWhiteSpace(not.RtfIcerik) && not.RtfIcerik.StartsWith(@"{\rtf", StringComparison.Ordinal))
            {
                try
                {
                    _rtbIcerik.Rtf = not.RtfIcerik;
                }
                catch
                {
                    _rtbIcerik.Text = not.Icerik;
                }
            }
            else
            {
                _rtbIcerik.Clear();
                _rtbIcerik.Font = new Font("Segoe UI", 11F);
                _rtbIcerik.Text = not.Icerik;
            }

            _lblOlusturma.Text = $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}";
            _lblDuzenleme.Text = $"Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            _degisiklikVar = false;
            _btnHizliKaydet.Text = "Kaydet";
            IstatistikleriGuncelle();
        }
        finally
        {
            _yukleniyor = false;
        }
    }

    private bool KaydedilmemisDegisiklikleriOnayla()
    {
        if (!_degisiklikVar)
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(_txtBaslik.Text) && string.IsNullOrWhiteSpace(_rtbIcerik.Text))
        {
            _degisiklikVar = false;
            return true;
        }

        var karar = MessageBox.Show(
            "Kaydedilmemiş değişiklikler var. Önce kaydetmek ister misiniz?",
            "Kaydedilmemiş Değişiklikler",
            MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Question);

        if (karar == DialogResult.Cancel)
        {
            return false;
        }

        if (karar == DialogResult.Yes)
        {
            return AktifNotuKaydet();
        }

        _degisiklikVar = false;
        return true;
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(_screenshotDir))
        {
            return;
        }

        if (!KaydedilmemisDegisiklikleriOnayla())
        {
            e.Cancel = true;
            return;
        }

        try
        {
            _yonetici.Kaydet();
        }
        catch (NotDepoException ex)
        {
            var cevap = MessageBox.Show(
                $"Çıkış sırasında notlar kaydedilemedi:\n{ex.Message}\n\nYine de kapatmak istiyor musunuz?",
                "Kaydetme Hatası",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Error);

            if (cevap == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
