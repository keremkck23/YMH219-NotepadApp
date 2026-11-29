using System.Drawing.Imaging;
using YMH219.NotepadApp.Models;
using YMH219.NotepadApp.Services;

namespace YMH219.NotepadApp.Forms;

public partial class MainForm : Form
{
    private readonly NotYoneticisi _yonetici;
    private readonly MetinAktarimServisi _aktarimServisi;
    private readonly string? _screenshotDir;

    private Not? _aktifNot;
    private bool _yukleniyor;
    private bool _degisiklikVar;

    public MainForm(string veriDosyaYolu, string? screenshotDir = null)
    {
        var depo = new JsonNotDeposu(veriDosyaYolu);
        _yonetici = new NotYoneticisi(depo);
        _aktarimServisi = new MetinAktarimServisi();
        _screenshotDir = screenshotDir;

        InitializeComponent();

        BaglaCrudOlaylari();
        BaglaAramaOlaylari();
        BaglaBicimOlaylari();
        BaglaDepoOlaylari();
        BaglaAktarimOlaylari();

        Shown += MainForm_Shown;
    }

    partial void BaglaCrudOlaylari();
    partial void BaglaAramaOlaylari();
    partial void BaglaBicimOlaylari();
    partial void BaglaDepoOlaylari();
    partial void BaglaAktarimOlaylari();
    partial void BaslangicVerileriniYukle();
    partial void ListeyiYenile(Guid? secilecekNotId = null);

    private void MainForm_Shown(object? sender, EventArgs e)
    {
        BaslangicVerileriniYukle();

        if (!string.IsNullOrWhiteSpace(_screenshotDir))
        {
            EkranGoruntuleriniYakala(_screenshotDir);
        }
    }

    private void DurumGuncelle(string mesaj)
    {
        _lblDurum.Text = mesaj;
        _lblDosyaBilgisi.Text = $"JSON: {Path.GetFileName(_yonetici.DosyaYolu)} ({_yonetici.Notlar.Count} not)";
    }

    private void IstatistikleriGuncelle()
    {
        string metin = _rtbIcerik.Text;
        int karakter = metin.Length;
        int kelime = string.IsNullOrWhiteSpace(metin)
            ? 0
            : metin.Split([' ', '\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries).Length;

        _lblIstatistik.Text = $"{kelime} kelime · {karakter} karakter";
    }

    private void EkranGoruntuleriniYakala(string hedefKlasor)
    {
        try
        {
            Directory.CreateDirectory(hedefKlasor);

            // 1. Ekran görüntüsü: Ana ekran (ilk not seçili)
            Refresh();
            Application.DoEvents();
            using (var bmp1 = new Bitmap(Width, Height))
            {
                DrawToBitmap(bmp1, new Rectangle(0, 0, Width, Height));
                bmp1.Save(Path.Combine(hedefKlasor, "main-editor.png"), ImageFormat.Png);
            }

            // 2. Ekran görüntüsü: Arama ve kategori filtresi uygulanmış durum
            _txtArama.Text = "File I/O";
            _cmbKategoriFiltre.SelectedItem = NotKategorileri.Ders;
            Refresh();
            Application.DoEvents();

            using (var bmp2 = new Bitmap(Width, Height))
            {
                DrawToBitmap(bmp2, new Rectangle(0, 0, Width, Height));
                bmp2.Save(Path.Combine(hedefKlasor, "search-and-filter.png"), ImageFormat.Png);
            }
        }
        finally
        {
            Close();
        }
    }
}
