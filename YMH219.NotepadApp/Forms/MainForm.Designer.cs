using YMH219.NotepadApp.Models;

namespace YMH219.NotepadApp.Forms;

public partial class MainForm
{
    private MenuStrip _menuStrip = null!;
    private ToolStripMenuItem _mnuDosya = null!;
    private ToolStripMenuItem _mnuYeniNot = null!;
    private ToolStripMenuItem _mnuKaydet = null!;
    private ToolStripMenuItem _mnuJsonAc = null!;
    private ToolStripMenuItem _mnuJsonFarkliKaydet = null!;
    private ToolStripMenuItem _mnuYenidenYukle = null!;
    private ToolStripMenuItem _mnuDisaAktarTxt = null!;
    private ToolStripMenuItem _mnuIceAktarTxt = null!;
    private ToolStripMenuItem _mnuOtomatikKaydet = null!;
    private ToolStripMenuItem _mnuCikis = null!;

    private ToolStripMenuItem _mnuNot = null!;
    private ToolStripMenuItem _mnuNotSabitle = null!;
    private ToolStripMenuItem _mnuNotSil = null!;

    private ToolStripMenuItem _mnuBicim = null!;
    private ToolStripMenuItem _mnuKalin = null!;
    private ToolStripMenuItem _mnuItalik = null!;
    private ToolStripMenuItem _mnuAltiCizili = null!;
    private ToolStripMenuItem _mnuYaziRengi = null!;
    private ToolStripMenuItem _mnuBicimiTemizle = null!;

    private ToolStripMenuItem _mnuYardim = null!;
    private ToolStripMenuItem _mnuHakkinda = null!;

    private ToolStrip _anaToolStrip = null!;
    private ToolStripButton _btnYeni = null!;
    private ToolStripButton _btnKaydet = null!;
    private ToolStripButton _btnSil = null!;
    private ToolStripButton _btnSabitle = null!;
    private ToolStripButton _btnDisaAktar = null!;
    private ToolStripButton _btnIceAktar = null!;
    private ToolStripButton _btnOtomatikKaydet = null!;

    private SplitContainer _splitContainer = null!;

    // Sol panel: arama, kategori filtresi ve not listesi
    private TextBox _txtArama = null!;
    private ComboBox _cmbKategoriFiltre = null!;
    private Label _lblListeSayisi = null!;
    private ListBox _lstNotlar = null!;

    // Sağ panel: başlık, kategori, biçimlendirme ve RichTextBox
    private TextBox _txtBaslik = null!;
    private ComboBox _cmbNotKategori = null!;
    private Button _btnHizliKaydet = null!;
    private ToolStrip _bicimToolStrip = null!;
    private ToolStripButton _btnKalin = null!;
    private ToolStripButton _btnItalik = null!;
    private ToolStripButton _btnAltiCizili = null!;
    private ToolStripComboBox _cmbYaziBoyutu = null!;
    private ToolStripButton _btnYaziRengi = null!;
    private ToolStripButton _btnBicimiTemizle = null!;
    private RichTextBox _rtbIcerik = null!;

    // Alt bilgi çubuğu ve metadata
    private Label _lblOlusturma = null!;
    private Label _lblDuzenleme = null!;
    private Label _lblIstatistik = null!;
    private StatusStrip _statusStrip = null!;
    private ToolStripStatusLabel _lblDurum = null!;
    private ToolStripStatusLabel _lblDosyaBilgisi = null!;

    private void InitializeComponent()
    {
        SuspendLayout();

        Text = "YMH219 — Not Defteri (File I/O + JSON Serileştirme)";
        Size = new Size(1140, 720);
        MinimumSize = new Size(880, 560);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

        OlusturMenuStrip();
        OlusturAnaToolStrip();
        OlusturStatusStrip();
        OlusturIcerikAlani();

        Controls.Add(_splitContainer);
        Controls.Add(_anaToolStrip);
        Controls.Add(_menuStrip);
        Controls.Add(_statusStrip);
        MainMenuStrip = _menuStrip;

        ResumeLayout(false);
        PerformLayout();
    }

    private void OlusturMenuStrip()
    {
        _menuStrip = new MenuStrip
        {
            BackColor = Color.White,
            Padding = new Padding(6, 3, 6, 3)
        };

        _mnuDosya = new ToolStripMenuItem("&Dosya");
        _mnuYeniNot = new ToolStripMenuItem("&Yeni Not", null, null, Keys.Control | Keys.N);
        _mnuKaydet = new ToolStripMenuItem("&Kaydet", null, null, Keys.Control | Keys.S);
        _mnuJsonAc = new ToolStripMenuItem("JSON Dosyası &Aç...");
        _mnuJsonFarkliKaydet = new ToolStripMenuItem("JSON &Farklı Kaydet...");
        _mnuYenidenYukle = new ToolStripMenuItem("Dosyadan Yeniden &Yükle", null, null, Keys.F5);
        _mnuDisaAktarTxt = new ToolStripMenuItem("Düz Metin (.txt) &Dışa Aktar...", null, null, Keys.Control | Keys.E);
        _mnuIceAktarTxt = new ToolStripMenuItem("Düz Metin (.txt) &İçe Aktar...");
        _mnuOtomatikKaydet = new ToolStripMenuItem("&Otomatik Kaydet")
        {
            CheckOnClick = true,
            Checked = true
        };
        _mnuCikis = new ToolStripMenuItem("Çı&kış", null, null, Keys.Alt | Keys.F4);

        _mnuDosya.DropDownItems.AddRange(
        [
            _mnuYeniNot,
            _mnuKaydet,
            new ToolStripSeparator(),
            _mnuJsonAc,
            _mnuJsonFarkliKaydet,
            _mnuYenidenYukle,
            new ToolStripSeparator(),
            _mnuDisaAktarTxt,
            _mnuIceAktarTxt,
            new ToolStripSeparator(),
            _mnuOtomatikKaydet,
            new ToolStripSeparator(),
            _mnuCikis
        ]);

        _mnuNot = new ToolStripMenuItem("&Not");
        _mnuNotSabitle = new ToolStripMenuItem("Sabitle / Sabitlemeyi Kaldır", null, null, Keys.Control | Keys.P);
        _mnuNotSil = new ToolStripMenuItem("Seçili Notu &Sil", null, null, Keys.Control | Keys.Delete);
        _mnuNot.DropDownItems.AddRange([_mnuNotSabitle, _mnuNotSil]);

        _mnuBicim = new ToolStripMenuItem("&Biçim");
        _mnuKalin = new ToolStripMenuItem("&Kalın", null, null, Keys.Control | Keys.B);
        _mnuItalik = new ToolStripMenuItem("&İtalik", null, null, Keys.Control | Keys.I);
        _mnuAltiCizili = new ToolStripMenuItem("&Altı Çizili", null, null, Keys.Control | Keys.U);
        _mnuYaziRengi = new ToolStripMenuItem("Yazı &Rengi...");
        _mnuBicimiTemizle = new ToolStripMenuItem("Biçimlendirmeyi &Temizle");
        _mnuBicim.DropDownItems.AddRange(
        [
            _mnuKalin,
            _mnuItalik,
            _mnuAltiCizili,
            new ToolStripSeparator(),
            _mnuYaziRengi,
            _mnuBicimiTemizle
        ]);

        _mnuYardim = new ToolStripMenuItem("&Yardım");
        _mnuHakkinda = new ToolStripMenuItem("&Hakkında");
        _mnuYardim.DropDownItems.Add(_mnuHakkinda);

        _menuStrip.Items.AddRange([_mnuDosya, _mnuNot, _mnuBicim, _mnuYardim]);
    }

    private void OlusturAnaToolStrip()
    {
        _anaToolStrip = new ToolStrip
        {
            GripStyle = ToolStripGripStyle.Hidden,
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(8, 4, 8, 4),
            RenderMode = ToolStripRenderMode.System
        };

        _btnYeni = new ToolStripButton("＋ Yeni Not") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        _btnKaydet = new ToolStripButton("💾 Kaydet") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        _btnSil = new ToolStripButton("🗑 Sil") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        _btnSabitle = new ToolStripButton("★ Sabitle") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        _btnDisaAktar = new ToolStripButton("📤 .txt Dışa Aktar") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        _btnIceAktar = new ToolStripButton("📥 .txt İçe Aktar") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        _btnOtomatikKaydet = new ToolStripButton("⚡ Oto-Kaydet: Açık")
        {
            DisplayStyle = ToolStripItemDisplayStyle.Text,
            CheckOnClick = true,
            Checked = true,
            Alignment = ToolStripItemAlignment.Right
        };

        _anaToolStrip.Items.AddRange(
        [
            _btnYeni,
            _btnKaydet,
            _btnSil,
            new ToolStripSeparator(),
            _btnSabitle,
            new ToolStripSeparator(),
            _btnDisaAktar,
            _btnIceAktar,
            _btnOtomatikKaydet
        ]);
    }

    private void OlusturStatusStrip()
    {
        _statusStrip = new StatusStrip
        {
            BackColor = Color.FromArgb(241, 245, 249),
            SizingGrip = true
        };

        _lblDurum = new ToolStripStatusLabel("Hazır")
        {
            Spring = true,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(30, 41, 59)
        };

        _lblDosyaBilgisi = new ToolStripStatusLabel("Veri dosyası: notlar.json")
        {
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = Color.FromArgb(71, 85, 105)
        };

        _statusStrip.Items.AddRange([_lblDurum, _lblDosyaBilgisi]);
    }

    private void OlusturIcerikAlani()
    {
        _splitContainer = new SplitContainer
        {
            Size = new Size(1120, 600),
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            Panel1MinSize = 260,
            Panel2MinSize = 480,
            SplitterDistance = 330,
            BackColor = Color.FromArgb(226, 232, 240),
            SplitterWidth = 5
        };

        // --- SOL PANEL ---
        var solPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12)
        };

        var lblSolBaslik = new Label
        {
            Text = "NOTLARIM",
            Dock = DockStyle.Top,
            Height = 24,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85)
        };

        _txtArama = new TextBox
        {
            Dock = DockStyle.Top,
            PlaceholderText = "Başlık veya içerikte ara...",
            Font = new Font("Segoe UI", 9.5F),
            BorderStyle = BorderStyle.FixedSingle
        };

        var filtreSatiri = new Panel
        {
            Dock = DockStyle.Top,
            Height = 36,
            Padding = new Padding(0, 6, 0, 4)
        };

        var lblFiltre = new Label
        {
            Text = "Kategori:",
            Dock = DockStyle.Left,
            Width = 66,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(71, 85, 105)
        };

        _cmbKategoriFiltre = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cmbKategoriFiltre.Items.AddRange(NotKategorileri.FiltreSecenekleri);
        _cmbKategoriFiltre.SelectedIndex = 0;

        filtreSatiri.Controls.Add(_cmbKategoriFiltre);
        filtreSatiri.Controls.Add(lblFiltre);

        _lblListeSayisi = new Label
        {
            Text = "0 not listeleniyor",
            Dock = DockStyle.Top,
            Height = 22,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(100, 116, 139),
            TextAlign = ContentAlignment.MiddleLeft
        };

        _lstNotlar = new ListBox
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.FixedSingle,
            DrawMode = DrawMode.OwnerDrawFixed,
            ItemHeight = 58,
            IntegralHeight = false,
            BackColor = Color.FromArgb(248, 250, 252)
        };

        solPanel.Controls.Add(_lstNotlar);
        solPanel.Controls.Add(_lblListeSayisi);
        solPanel.Controls.Add(filtreSatiri);
        solPanel.Controls.Add(_txtArama);
        solPanel.Controls.Add(lblSolBaslik);
        _splitContainer.Panel1.Controls.Add(solPanel);

        // --- SAĞ PANEL ---
        var sagPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16, 12, 16, 10)
        };

        var ustBaslikPaneli = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 42,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(0, 0, 0, 6)
        };
        ustBaslikPaneli.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        ustBaslikPaneli.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135F));
        ustBaslikPaneli.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));

        _txtBaslik = new TextBox
        {
            Dock = DockStyle.Fill,
            PlaceholderText = "Not başlığını girin...",
            Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold),
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 0, 8, 0)
        };

        _cmbNotKategori = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5F),
            Margin = new Padding(0, 4, 8, 0)
        };
        _cmbNotKategori.Items.AddRange(NotKategorileri.Varsayilanlar);
        _cmbNotKategori.SelectedIndex = 0;

        _btnHizliKaydet = new Button
        {
            Text = "Kaydet",
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 2, 0, 2)
        };
        _btnHizliKaydet.FlatAppearance.BorderSize = 0;

        ustBaslikPaneli.Controls.Add(_txtBaslik, 0, 0);
        ustBaslikPaneli.Controls.Add(_cmbNotKategori, 1, 0);
        ustBaslikPaneli.Controls.Add(_btnHizliKaydet, 2, 0);

        _bicimToolStrip = new ToolStrip
        {
            Dock = DockStyle.Top,
            GripStyle = ToolStripGripStyle.Hidden,
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(4, 2, 4, 2),
            RenderMode = ToolStripRenderMode.System
        };

        _btnKalin = new ToolStripButton("K")
        {
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ToolTipText = "Kalın (Ctrl+B)",
            CheckOnClick = true
        };
        _btnItalik = new ToolStripButton("T")
        {
            Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
            ToolTipText = "İtalik (Ctrl+I)",
            CheckOnClick = true
        };
        _btnAltiCizili = new ToolStripButton("A")
        {
            Font = new Font("Segoe UI", 9.5F, FontStyle.Underline),
            ToolTipText = "Altı Çizili (Ctrl+U)",
            CheckOnClick = true
        };
        _cmbYaziBoyutu = new ToolStripComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 65,
            ToolTipText = "Yazı Tipi Boyutu"
        };
        _cmbYaziBoyutu.Items.AddRange(["9", "10", "11", "12", "14", "16", "18", "20", "24"]);
        _cmbYaziBoyutu.SelectedItem = "11";

        _btnYaziRengi = new ToolStripButton("🎨 Renk")
        {
            ToolTipText = "Seçili metin rengini değiştir"
        };
        _btnBicimiTemizle = new ToolStripButton("Biçimi Temizle")
        {
            ToolTipText = "Seçili metindeki biçimlendirmeyi sıfırla"
        };

        _bicimToolStrip.Items.AddRange(
        [
            _btnKalin,
            _btnItalik,
            _btnAltiCizili,
            new ToolStripSeparator(),
            new ToolStripLabel("Boyut:"),
            _cmbYaziBoyutu,
            new ToolStripSeparator(),
            _btnYaziRengi,
            _btnBicimiTemizle
        ]);

        var metaPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 28,
            Padding = new Padding(2, 6, 2, 0),
            BackColor = Color.White
        };

        _lblOlusturma = new Label
        {
            Text = "Oluşturma: —",
            Dock = DockStyle.Left,
            AutoSize = true,
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI", 8.5F),
            Padding = new Padding(0, 0, 16, 0)
        };

        _lblDuzenleme = new Label
        {
            Text = "Düzenleme: —",
            Dock = DockStyle.Left,
            AutoSize = true,
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI", 8.5F)
        };

        _lblIstatistik = new Label
        {
            Text = "0 kelime · 0 karakter",
            Dock = DockStyle.Right,
            AutoSize = true,
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI", 8.5F)
        };

        metaPanel.Controls.Add(_lblDuzenleme);
        metaPanel.Controls.Add(_lblOlusturma);
        metaPanel.Controls.Add(_lblIstatistik);

        _rtbIcerik = new RichTextBox
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 11F),
            AcceptsTab = true,
            DetectUrls = true,
            HideSelection = false,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(15, 23, 42)
        };

        sagPanel.Controls.Add(_rtbIcerik);
        sagPanel.Controls.Add(_bicimToolStrip);
        sagPanel.Controls.Add(ustBaslikPaneli);
        sagPanel.Controls.Add(metaPanel);
        _splitContainer.Panel2.Controls.Add(sagPanel);
    }
}
