namespace YMH219.NotepadApp.Forms;

public partial class MainForm
{
    private bool _bicimSenkronizeEdiliyor;

    partial void BaglaBicimOlaylari()
    {
        _btnKalin.Click += (_, _) => YaziStiliDegistir(FontStyle.Bold);
        _mnuKalin.Click += (_, _) => YaziStiliDegistir(FontStyle.Bold);

        _btnItalik.Click += (_, _) => YaziStiliDegistir(FontStyle.Italic);
        _mnuItalik.Click += (_, _) => YaziStiliDegistir(FontStyle.Italic);

        _btnAltiCizili.Click += (_, _) => YaziStiliDegistir(FontStyle.Underline);
        _mnuAltiCizili.Click += (_, _) => YaziStiliDegistir(FontStyle.Underline);

        _cmbYaziBoyutu.SelectedIndexChanged += (_, _) => YaziBoyutuDegistir();

        _btnYaziRengi.Click += (_, _) => YaziRengiSec();
        _mnuYaziRengi.Click += (_, _) => YaziRengiSec();

        _btnBicimiTemizle.Click += (_, _) => BicimlendirmeyiTemizle();
        _mnuBicimiTemizle.Click += (_, _) => BicimlendirmeyiTemizle();

        _rtbIcerik.SelectionChanged += (_, _) => BicimAracCubugunuGuncelle();
    }

    private void YaziStiliDegistir(FontStyle stil)
    {
        var mevcutFont = _rtbIcerik.SelectionFont ?? _rtbIcerik.Font;
        FontStyle yeniStil = mevcutFont.Style.HasFlag(stil)
            ? mevcutFont.Style & ~stil
            : mevcutFont.Style | stil;

        _rtbIcerik.SelectionFont = new Font(mevcutFont.FontFamily, mevcutFont.Size, yeniStil);
        DegisiklikIsaretle();
        BicimAracCubugunuGuncelle();
        _rtbIcerik.Focus();
    }

    private void YaziBoyutuDegistir()
    {
        if (_bicimSenkronizeEdiliyor)
        {
            return;
        }

        if (!float.TryParse(_cmbYaziBoyutu.SelectedItem?.ToString(), out float yeniBoyut))
        {
            return;
        }

        var mevcutFont = _rtbIcerik.SelectionFont ?? _rtbIcerik.Font;
        _rtbIcerik.SelectionFont = new Font(mevcutFont.FontFamily, yeniBoyut, mevcutFont.Style);
        DegisiklikIsaretle();
        _rtbIcerik.Focus();
    }

    private void YaziRengiSec()
    {
        using var colorDialog = new ColorDialog
        {
            Color = _rtbIcerik.SelectionColor,
            FullOpen = true
        };

        if (colorDialog.ShowDialog(this) == DialogResult.OK)
        {
            _rtbIcerik.SelectionColor = colorDialog.Color;
            DegisiklikIsaretle();
        }
    }

    private void BicimlendirmeyiTemizle()
    {
        _rtbIcerik.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Regular);
        _rtbIcerik.SelectionColor = Color.FromArgb(15, 23, 42);
        DegisiklikIsaretle();
        BicimAracCubugunuGuncelle();
    }

    private void BicimAracCubugunuGuncelle()
    {
        _bicimSenkronizeEdiliyor = true;
        try
        {
            var font = _rtbIcerik.SelectionFont;
            if (font is null)
            {
                _btnKalin.Checked = false;
                _btnItalik.Checked = false;
                _btnAltiCizili.Checked = false;
                return;
            }

            _btnKalin.Checked = font.Bold;
            _btnItalik.Checked = font.Italic;
            _btnAltiCizili.Checked = font.Underline;

            string boyutStr = Math.Round(font.Size).ToString();
            if (_cmbYaziBoyutu.Items.Contains(boyutStr))
            {
                _cmbYaziBoyutu.SelectedItem = boyutStr;
            }
        }
        finally
        {
            _bicimSenkronizeEdiliyor = false;
        }
    }
}
