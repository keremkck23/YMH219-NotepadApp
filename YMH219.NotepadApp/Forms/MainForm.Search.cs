using YMH219.NotepadApp.Models;

namespace YMH219.NotepadApp.Forms;

public partial class MainForm
{
    partial void BaglaAramaOlaylari()
    {
        _txtArama.TextChanged += (_, _) => ListeyiYenile(_aktifNot?.Id);
        _cmbKategoriFiltre.SelectedIndexChanged += (_, _) => ListeyiYenile(_aktifNot?.Id);

        _mnuNotSabitle.Click += (_, _) => AktifNotuSabitle();
        _btnSabitle.Click += (_, _) => AktifNotuSabitle();

        _lstNotlar.DrawItem += LstNotlar_DrawItem;
    }

    partial void ListeyiYenile(Guid? secilecekNotId)
    {
        string? aranan = _txtArama.Text;
        string? kategori = _cmbKategoriFiltre.SelectedItem?.ToString();
        var filtrelenmis = _yonetici.AraVeFiltrele(aranan, kategori);

        _yukleniyor = true;
        try
        {
            _lstNotlar.BeginUpdate();
            _lstNotlar.Items.Clear();
            foreach (var not in filtrelenmis)
            {
                _lstNotlar.Items.Add(not);
            }
            _lstNotlar.EndUpdate();

            _lblListeSayisi.Text = filtrelenmis.Count == _yonetici.Notlar.Count
                ? $"{filtrelenmis.Count} not listeleniyor"
                : $"{filtrelenmis.Count} / {_yonetici.Notlar.Count} not eşleşti";

            if (secilecekNotId.HasValue)
            {
                for (int i = 0; i < _lstNotlar.Items.Count; i++)
                {
                    if (_lstNotlar.Items[i] is Not n && n.Id == secilecekNotId.Value)
                    {
                        _lstNotlar.SelectedIndex = i;
                        NotuEditoreYukle(n);
                        return;
                    }
                }
            }

            if (_lstNotlar.Items.Count > 0 && _lstNotlar.SelectedIndex < 0)
            {
                _lstNotlar.SelectedIndex = 0;
                if (_lstNotlar.SelectedItem is Not ilk)
                {
                    NotuEditoreYukle(ilk);
                }
            }
        }
        finally
        {
            _yukleniyor = false;
        }
    }

    private void AktifNotuSabitle()
    {
        if (_aktifNot is null)
        {
            MessageBox.Show(
                "Sabitlemek için önce bir not seçin veya kaydedin.",
                "Not Seçilmedi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        try
        {
            Guid id = _aktifNot.Id;
            _yonetici.SabitlemeDegistir(id);
            string durum = _aktifNot.Sabitlendi ? "sabitlendi" : "sabitlemesi kaldırıldı";
            ListeyiYenile(id);
            DurumGuncelle($"\"{_aktifNot.OzetBaslik}\" {durum}.");
        }
        catch (NotDepoException ex)
        {
            MessageBox.Show(
                $"Sabitleme durumu kaydedilemedi:\n{ex.Message}",
                "Kaydetme Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void LstNotlar_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= _lstNotlar.Items.Count)
        {
            return;
        }

        if (_lstNotlar.Items[e.Index] is not Not not)
        {
            return;
        }

        bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        Color arkaPlan = secili ? Color.FromArgb(219, 234, 254) : Color.White;
        Color baslikRengi = secili ? Color.FromArgb(30, 58, 138) : Color.FromArgb(15, 23, 42);
        Color altBilgiRengi = Color.FromArgb(100, 116, 139);

        using var bgBrush = new SolidBrush(arkaPlan);
        e.Graphics.FillRectangle(bgBrush, e.Bounds);

        using var ayiriciKalem = new Pen(Color.FromArgb(226, 232, 240));
        e.Graphics.DrawLine(ayiriciKalem, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

        if (secili)
        {
            using var vurgulayici = new SolidBrush(Color.FromArgb(37, 99, 235));
            e.Graphics.FillRectangle(vurgulayici, e.Bounds.Left, e.Bounds.Top, 4, e.Bounds.Height);
        }

        string baslikMetni = (not.Sabitlendi ? "★ " : string.Empty) + not.OzetBaslik;
        using var baslikFont = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        using var altFont = new Font("Segoe UI", 8F, FontStyle.Regular);
        using var baslikBrush = new SolidBrush(baslikRengi);
        using var altBrush = new SolidBrush(altBilgiRengi);

        var baslikAlani = new Rectangle(e.Bounds.Left + 10, e.Bounds.Top + 6, e.Bounds.Width - 20, 22);
        TextRenderer.DrawText(
            e.Graphics,
            baslikMetni,
            baslikFont,
            baslikAlani,
            baslikRengi,
            TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);

        // Kategori rozeti
        Color rozetArkaPlan = KategoriRengiGetir(not.Kategori);
        string kategoriEtiketi = not.Kategori;
        Size etiketBoyutu = TextRenderer.MeasureText(kategoriEtiketi, altFont);
        var rozetAlani = new Rectangle(e.Bounds.Left + 10, e.Bounds.Top + 31, etiketBoyutu.Width + 10, 19);

        using var rozetBrush = new SolidBrush(rozetArkaPlan);
        e.Graphics.FillRectangle(rozetBrush, rozetAlani);
        TextRenderer.DrawText(
            e.Graphics,
            kategoriEtiketi,
            altFont,
            rozetAlani,
            Color.FromArgb(30, 41, 59),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        string tarihMetni = not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm");
        var tarihAlani = new Rectangle(rozetAlani.Right + 8, e.Bounds.Top + 32, e.Bounds.Right - rozetAlani.Right - 14, 18);
        TextRenderer.DrawText(
            e.Graphics,
            tarihMetni,
            altFont,
            tarihAlani,
            altBilgiRengi,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
    }

    private static Color KategoriRengiGetir(string kategori) => kategori switch
    {
        NotKategorileri.Ders => Color.FromArgb(224, 231, 255),
        NotKategorileri.Is => Color.FromArgb(220, 252, 231),
        NotKategorileri.Kisisel => Color.FromArgb(254, 243, 199),
        NotKategorileri.Onemli => Color.FromArgb(254, 226, 226),
        _ => Color.FromArgb(241, 245, 249)
    };
}
