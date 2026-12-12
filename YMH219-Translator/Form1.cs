using System.Text;

namespace YMH219_Translator;

public partial class Form1 : Form
{
    private readonly CeviriServisi _servis = new();

    private ComboBox _kaynakKutu = null!;
    private ComboBox _hedefKutu = null!;
    private Button _degistirDugme = null!;
    private TextBox _girisKutu = null!;
    private TextBox _sonucKutu = null!;
    private Label _sayacEtiket = null!;
    private Button _cevirDugme = null!;
    private StatusStrip _durumCubugu = null!;
    private ToolStripStatusLabel _durumEtiket = null!;
    private ToolStripProgressBar _ilerleme = null!;

    public Form1()
    {
        InitializeComponent();
        BuildUi();
    }

    private void BuildUi()
    {
        Text = "Çok Dilli Çeviri Uygulaması";
        Font = new Font("Segoe UI", 11F);
        ClientSize = new Size(900, 650);
        MinimumSize = new Size(700, 550);
        StartPosition = FormStartPosition.CenterScreen;

        // --- Dil seçimi satırı ---
        _kaynakKutu = DilKutusuYap();
        _hedefKutu = DilKutusuYap();
        _kaynakKutu.SelectedIndex = 1;   // İngilizce
        _hedefKutu.SelectedIndex = 0;    // Türkçe

        _degistirDugme = new Button
        {
            Text = "↔ Değiştir",
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = new Padding(10, 3, 10, 3)
        };

        var diller = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 5,
            RowCount = 1
        };
        diller.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        diller.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        diller.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        diller.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        diller.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        diller.Controls.Add(EtiketYap("Kaynak dil:"), 0, 0);
        diller.Controls.Add(_kaynakKutu, 1, 0);
        diller.Controls.Add(_degistirDugme, 2, 0);
        diller.Controls.Add(EtiketYap("Hedef dil:"), 3, 0);
        diller.Controls.Add(_hedefKutu, 4, 0);

        // --- Metin kutuları ---
        _girisKutu = new TextBox
        {
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill
        };

        _sonucKutu = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = SystemColors.Window,
            Dock = DockStyle.Fill
        };

        // --- Sayaç ve Çevir düğmesi ---
        _sayacEtiket = new Label
        {
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            ForeColor = SystemColors.GrayText
        };

        _cevirDugme = new Button
        {
            Text = "Çevir",
            AutoSize = true,
            MinimumSize = new Size(140, 44),
            Anchor = AnchorStyles.Right,
            Margin = new Padding(3, 6, 3, 6)
        };

        var alt = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 1
        };
        alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        alt.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        alt.Controls.Add(_sayacEtiket, 0, 0);
        alt.Controls.Add(_cevirDugme, 1, 0);

        var girisEtiket = EtiketYap("Çevrilecek metin:");
        girisEtiket.Margin = new Padding(3, 12, 3, 4);
        var sonucEtiket = EtiketYap("Çeviri:");
        sonucEtiket.Margin = new Padding(3, 4, 3, 4);

        // --- Ana yerleşim ---
        var kok = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 1,
            RowCount = 6
        };
        kok.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        kok.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kok.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kok.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        kok.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kok.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kok.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        kok.Controls.Add(diller, 0, 0);
        kok.Controls.Add(girisEtiket, 0, 1);
        kok.Controls.Add(_girisKutu, 0, 2);
        kok.Controls.Add(alt, 0, 3);
        kok.Controls.Add(sonucEtiket, 0, 4);
        kok.Controls.Add(_sonucKutu, 0, 5);

        // --- Durum çubuğu ---
        _durumEtiket = new ToolStripStatusLabel("Hazır")
        {
            Spring = true,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _ilerleme = new ToolStripProgressBar
        {
            Style = ProgressBarStyle.Marquee,
            MarqueeAnimationSpeed = 30,
            Width = 140,
            Visible = false
        };
        _durumCubugu = new StatusStrip { Dock = DockStyle.Bottom };
        _durumCubugu.Items.Add(_durumEtiket);
        _durumCubugu.Items.Add(_ilerleme);

        Controls.Add(kok);
        Controls.Add(_durumCubugu);

        // --- Olaylar ---
        _cevirDugme.Click += CevirDugme_Click;
        _degistirDugme.Click += DegistirDugme_Click;
        _girisKutu.TextChanged += (_, _) => SayaciGuncelle();
        _girisKutu.KeyDown += (_, e) =>
        {
            // Ctrl+Enter ile de çevrilsin
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                _cevirDugme.PerformClick();
            }
        };
        FormClosed += (_, _) => _servis.Dispose();

        SayaciGuncelle();
    }

    private static Label EtiketYap(string metin) => new()
    {
        Text = metin,
        AutoSize = true,
        Anchor = AnchorStyles.Left
    };

    private static ComboBox DilKutusuYap()
    {
        var kutu = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Anchor = AnchorStyles.Left | AnchorStyles.Right
        };
        foreach (Dil dil in Dil.Hepsi)
            kutu.Items.Add(dil);
        return kutu;
    }

    private async void CevirDugme_Click(object? sender, EventArgs e)
    {
        if (_kaynakKutu.SelectedItem is not Dil kaynak || _hedefKutu.SelectedItem is not Dil hedef)
        {
            DurumGoster("Lütfen kaynak ve hedef dili seçin.", hata: true);
            return;
        }

        MesgulModu(true);
        _sonucKutu.Clear();
        DurumGoster("Çeviriliyor...");

        try
        {
            // await: istek giderken pencere donmaz, çeviri gelince buradan devam edilir
            CeviriSonucu sonuc = await _servis.CevirAsync(_girisKutu.Text, kaynak.Kod, hedef.Kod);
            _sonucKutu.Text = sonuc.CevrilenMetin;
            DurumGoster($"Çeviri tamamlandı. Eşleşme: {sonuc.Eslesme:P0}");
        }
        catch (CeviriHatasi ex)
        {
            DurumGoster(ex.Message, hata: true);
            MessageBox.Show(this, ex.Message, "Çeviri yapılamadı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            string mesaj = "Beklenmeyen bir hata oluştu: " + ex.Message;
            DurumGoster(mesaj, hata: true);
            MessageBox.Show(this, mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            MesgulModu(false);
        }
    }

    private void DegistirDugme_Click(object? sender, EventArgs e)
    {
        int eskiKaynak = _kaynakKutu.SelectedIndex;
        _kaynakKutu.SelectedIndex = _hedefKutu.SelectedIndex;
        _hedefKutu.SelectedIndex = eskiKaynak;

        // Çeviri varsa, ters yönde çevirmek için giriş kutusuna taşı
        if (!string.IsNullOrWhiteSpace(_sonucKutu.Text))
        {
            _girisKutu.Text = _sonucKutu.Text;
            _sonucKutu.Clear();
        }
    }

    private void MesgulModu(bool mesgul)
    {
        _cevirDugme.Enabled = !mesgul;
        _degistirDugme.Enabled = !mesgul;
        _kaynakKutu.Enabled = !mesgul;
        _hedefKutu.Enabled = !mesgul;
        _girisKutu.ReadOnly = mesgul;
        _ilerleme.Visible = mesgul;
        _cevirDugme.Text = mesgul ? "Çevriliyor..." : "Çevir";
    }

    private void DurumGoster(string mesaj, bool hata = false)
    {
        _durumEtiket.Text = mesaj;
        _durumEtiket.ForeColor = hata ? Color.Firebrick : SystemColors.ControlText;
    }

    private void SayaciGuncelle()
    {
        int bayt = Encoding.UTF8.GetByteCount(_girisKutu.Text);
        _sayacEtiket.Text = $"{bayt} / {CeviriServisi.MaksimumBayt} bayt";
        _sayacEtiket.ForeColor = bayt > CeviriServisi.MaksimumBayt
            ? Color.Firebrick
            : SystemColors.GrayText;
    }
}