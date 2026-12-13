using Aplikasi.Komponen;
using Logika;

namespace Aplikasi.Layar;

/// <summary>
/// Layar beranda aplikasi Susun Ragam Hias (sesuai Variasi 1 pada desain Figma):
/// bilah sapaan + Cara Bermain + avatar bulat di atas, 3 kartu sejajar
/// (Materi Dasar biru, Susun Ragam Hias terakota, Latihan Soal hijau), serta catatan auto-save.
/// </summary>
public class LayarAwal : UserControl
{
    private readonly IPenyimpanan _penyimpanan;
    private readonly Action _saatBukaMateri;
    private readonly Action _saatBukaSusun;
    private readonly Action _saatBukaLatihan;

    private readonly Label _labelSapaan;
    private readonly TombolAvatar _tombolAvatar;
    private readonly ToolTip _toolTip = new();

    public LayarAwal(
        IPenyimpanan penyimpanan,
        Action saatBukaMateri,
        Action saatBukaSusun,
        Action saatBukaLatihan)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        ArgumentNullException.ThrowIfNull(saatBukaMateri);
        ArgumentNullException.ThrowIfNull(saatBukaSusun);
        ArgumentNullException.ThrowIfNull(saatBukaLatihan);

        _penyimpanan = penyimpanan;
        _saatBukaMateri = saatBukaMateri;
        _saatBukaSusun = saatBukaSusun;
        _saatBukaLatihan = saatBukaLatihan;

        DoubleBuffered = true;
        BackColor = TemaAplikasi.BgCanvas;
        Font = new Font("Segoe UI", 14F);
        Padding = new Padding(28, 20, 28, 20);

        // Muat ringkasan progres dari IPenyimpanan untuk ditampilkan di tiap kartu beranda.
        bool materiSelesai = MateriRagamHias.SudahDibaca(_penyimpanan);
        int levelSusunTerbuka = BankTantangan.HitungLevelTerbuka(_penyimpanan);
        int totalBintang = HitungTotalBintangKuis();

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));

        // Baris 0: Top Bar
        (_labelSapaan, _tombolAvatar, var topBar) = BuatTopBar();
        tata.Controls.Add(topBar, 0, 0);

        // Baris 1: Judul Bagian Terpusat
        var labelTanya = new Label
        {
            Text = "Mau belajar apa hari ini?",
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
        };
        tata.Controls.Add(labelTanya, 0, 1);

        // Baris 2: 3 Kartu Seimbang (Materi Dasar | Susun Ragam Hias | Latihan Soal)
        var gridKartu = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 8, 0, 10),
        };
        gridKartu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        gridKartu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
        gridKartu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        gridKartu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        gridKartu.Controls.Add(BuatKartuUtama(
            judul: "Materi Dasar",
            deskripsi: "Pelajari 3 jenis motif dan 3 kaidah penyusunan sebelum mulai.",
            status: materiSelesai ? "\u2713 Sudah dibaca \u00B7 3 motif & 3 kaidah" : "Belum dibaca \u00B7 3 motif & 3 kaidah",
            teksTombol: "Buka Materi",
            warnaIsi: TemaAplikasi.MateriBg,
            warnaTepi: TemaAplikasi.MateriBorder,
            warnaAksen: TemaAplikasi.MateriPrimary,
            warnaHover: TemaAplikasi.MateriPrimaryHover,
            jenisIkon: JenisIkonKotak.Buku,
            margin: new Padding(0, 0, 12, 0),
            aksi: _saatBukaMateri), 0, 0);

        gridKartu.Controls.Add(BuatKartuUtama(
            judul: "Susun Ragam Hias",
            deskripsi: "Susun motif di papan sesuai kaidah, lalu tebak jenis motifnya.",
            status: $"Level {levelSusunTerbuka} dari 3 terbuka",
            teksTombol: "Main",
            warnaIsi: TemaAplikasi.AccentTint,
            warnaTepi: TemaAplikasi.AccentBorder,
            warnaAksen: TemaAplikasi.AccentPrimary,
            warnaHover: TemaAplikasi.AccentPrimaryHover,
            jenisIkon: JenisIkonKotak.Grid,
            margin: new Padding(10, 0, 10, 0),
            aksi: _saatBukaSusun), 1, 0);

        gridKartu.Controls.Add(BuatKartuUtama(
            judul: "Latihan Soal",
            deskripsi: "Kuis persiapan ujian: pilihan ganda, seleksi gambar, dan menjodohkan.",
            status: $"\u2605 {totalBintang} / 9 bintang",
            teksTombol: "Mulai Latihan",
            warnaIsi: TemaAplikasi.TrackBTint,
            warnaTepi: TemaAplikasi.TrackBBorder,
            warnaAksen: TemaAplikasi.TrackBPrimary,
            warnaHover: TemaAplikasi.TrackBPrimaryHover,
            jenisIkon: JenisIkonKotak.Centang,
            margin: new Padding(12, 0, 0, 0),
            aksi: _saatBukaLatihan), 2, 0);

        tata.Controls.Add(gridKartu, 0, 2);

        // Baris 3: Footer
        var footer = new Label
        {
            Text = "Progres tersimpan otomatis di perangkat.",
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            BackColor = Color.Transparent,
        };
        tata.Controls.Add(footer, 0, 3);

        Controls.Add(tata);
    }

    // Bebaskan ToolTip milik layar ini saat FormUtama membuang LayarAwal.
    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _toolTip.Dispose();

        base.Dispose(disposing);
    }

    private (Label, TombolAvatar, Panel) BuatTopBar()
    {
        string nama = DialogAplikasi.MuatNamaPanggilan(_penyimpanan);
        string avatar = DialogAplikasi.MuatAvatar(_penyimpanan);

        var bar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
        };

        var labelSapaan = new Label
        {
            Text = DialogAplikasi.FormatSapaan(nama),
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            AutoSize = true,
            Location = new Point(0, 0),
        };

        var labelSub = new Label
        {
            Text = "Siap belajar ragam hias hari ini?",
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextSecondary,
            AutoSize = true,
            Location = new Point(1, 38),
        };

        var aksiKanan = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
        };

        var tombolCara = new TombolPil
        {
            Text = "Cara Bermain",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Size = new Size(164, 44),
            Margin = new Padding(0, 4, 12, 0),
            WarnaLatar = TemaAplikasi.BgSurface,
            WarnaHover = TemaAplikasi.BgSubtle,
            WarnaTeks = TemaAplikasi.TextPrimary,
            WarnaTepi = TemaAplikasi.BorderStrong,
            LebarTepi = 1F,
        };
        tombolCara.Click += (_, _) => DialogAplikasi.TampilkanCaraBermain(this);

        var tombolAvatar = new TombolAvatar
        {
            KodeAvatar = avatar,
            Size = new Size(48, 48),
            Margin = new Padding(0, 2, 0, 0),
        };
        tombolAvatar.Click += (_, _) => DialogAplikasi.TampilkanUbahProfil(
            this,
            _penyimpanan,
            (namaBaru, avatarBaru) =>
            {
                // Perbarui label sapaan dan ikon avatar langsung tanpa memuat ulang beranda.
                _labelSapaan.Text = DialogAplikasi.FormatSapaan(namaBaru);
                _tombolAvatar.KodeAvatar = avatarBaru;
            });
        _toolTip.SetToolTip(tombolAvatar, "Klik untuk ubah nama panggilan dan avatar");

        aksiKanan.Controls.Add(tombolCara);
        aksiKanan.Controls.Add(tombolAvatar);

        bar.Controls.Add(labelSapaan);
        bar.Controls.Add(labelSub);
        bar.Controls.Add(aksiKanan);

        bar.Resize += (_, _) =>
        {
            aksiKanan.Location = new Point(Math.Max(0, bar.ClientSize.Width - aksiKanan.Width), 6);
        };

        return (labelSapaan, tombolAvatar, bar);
    }

    private static PanelBulat BuatKartuUtama(
        string judul,
        string deskripsi,
        string status,
        string teksTombol,
        Color warnaIsi,
        Color warnaTepi,
        Color warnaAksen,
        Color warnaHover,
        JenisIkonKotak jenisIkon,
        Padding margin,
        Action aksi)
    {
        var kartu = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 16,
            WarnaIsi = warnaIsi,
            WarnaTepi = warnaTepi,
            Padding = new Padding(24, 24, 24, 24),
            Margin = margin,
        };

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

        var ikon = new KotakIkon
        {
            Size = new Size(48, 48),
            WarnaLatar = warnaAksen,
            WarnaIkon = TemaAplikasi.AccentOnPrimary,
            Jenis = jenisIkon,
            Margin = new Padding(0, 0, 0, 8),
        };

        var labelJudul = new Label
        {
            Text = judul,
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };

        var labelDeskripsi = new Label
        {
            Text = deskripsi,
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextSecondary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 6, 0, 0),
        };

        var labelStatus = new Label
        {
            Text = status,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = warnaAksen,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 0, 6),
        };

        var tombol = new TombolPil
        {
            Text = teksTombol,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 0),
            WarnaLatar = warnaAksen,
            WarnaHover = warnaHover,
            WarnaTeks = TemaAplikasi.AccentOnPrimary,
        };
        tombol.Click += (_, _) => aksi();

        tata.Controls.Add(ikon, 0, 0);
        tata.Controls.Add(labelJudul, 0, 1);
        tata.Controls.Add(labelDeskripsi, 0, 2);
        tata.Controls.Add(labelStatus, 0, 3);
        tata.Controls.Add(tombol, 0, 4);

        kartu.Controls.Add(tata);
        return kartu;
    }

    // Membaca perolehan bintang dari level 1 sampai 3 untuk ringkasan kartu Latihan Soal.
    private int HitungTotalBintangKuis()
    {
        int total = 0;
        for (int n = 1; n <= 3; n++)
        {
            if (int.TryParse(_penyimpanan.Muat($"bintangLevel{n}"), out int b))
                total += Math.Clamp(b, 0, 3);
        }

        return total;
    }
}
