using Aplikasi.Komponen;
using Logika;

namespace Aplikasi.Layar;

/// <summary>
/// Layar pemilihan level Jalur A (Susun Ragam Hias) dengan 3 kartu sejajar.
/// </summary>
public class LayarPilihLevelSusun : UserControl
{
    private readonly IPenyimpanan _penyimpanan;
    private readonly Action _saatKembali;
    private readonly Action<int> _saatMulaiLevel;
    private readonly TombolAvatar _tombolAvatar;

    public LayarPilihLevelSusun(
        IPenyimpanan penyimpanan,
        Action saatKembali,
        Action<int> saatMulaiLevel)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        ArgumentNullException.ThrowIfNull(saatKembali);
        ArgumentNullException.ThrowIfNull(saatMulaiLevel);

        _penyimpanan = penyimpanan;
        _saatKembali = saatKembali;
        _saatMulaiLevel = saatMulaiLevel;

        DoubleBuffered = true;
        BackColor = TemaAplikasi.BgCanvas;
        Font = new Font("Segoe UI", 14F);
        Padding = new Padding(28, 20, 28, 20);

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        (_tombolAvatar, var topBar) = BuatTopBar();
        tata.Controls.Add(topBar, 0, 0);

        tata.Controls.Add(new Label
        {
            Text = "Pilih level. Level berikutnya terbuka setelah level sebelumnya tuntas.",
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextSecondary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 1);

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 8, 0, 0),
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        string[] kodeDiagram = ["pengulangan", "simetri", "keseimbangan"];
        for (int n = 1; n <= BankTantangan.JumlahLevel; n++)
        {
            // Muat info soal, skor tersimpan, dan status buka untuk setiap kartu level.
            var info = BankTantangan.BuatInfo(n, _penyimpanan);
            var level = new Level(info.KunciLevel, _penyimpanan);
            bool terbuka = BankTantangan.Terbuka(n, _penyimpanan);

            var margin = n == 1
                ? new Padding(0, 0, 12, 0)
                : n == 2
                    ? new Padding(10, 0, 10, 0)
                    : new Padding(12, 0, 0, 0);

            grid.Controls.Add(BuatKartuLevel(info, level, terbuka, kodeDiagram[n - 1], margin), n - 1, 0);
        }

        tata.Controls.Add(grid, 0, 2);
        Controls.Add(tata);
    }

    private (TombolAvatar, Panel) BuatTopBar()
    {
        var bar = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

        var tombolKembali = new TombolPil
        {
            Text = "\u2039 Beranda",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Size = new Size(134, 42),
            Location = new Point(0, 6),
            WarnaLatar = TemaAplikasi.BgSurface,
            WarnaHover = TemaAplikasi.BgSubtle,
            WarnaTeks = TemaAplikasi.TextPrimary,
            WarnaTepi = TemaAplikasi.BorderStrong,
            LebarTepi = 1F,
        };
        tombolKembali.Click += (_, _) => _saatKembali();

        var judul = new Label
        {
            Text = "Susun Ragam Hias",
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            AutoSize = true,
            Location = new Point(150, 8),
        };

        var avatar = new TombolAvatar
        {
            KodeAvatar = DialogAplikasi.MuatAvatar(_penyimpanan),
            Size = new Size(48, 48),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
        };
        avatar.Click += (_, _) => DialogAplikasi.TampilkanUbahProfil(
            this,
            _penyimpanan,
            (_, avatarBaru) => _tombolAvatar.KodeAvatar = avatarBaru);

        bar.Controls.Add(tombolKembali);
        bar.Controls.Add(judul);
        bar.Controls.Add(avatar);
        bar.Resize += (_, _) =>
        {
            avatar.Location = new Point(Math.Max(0, bar.ClientSize.Width - avatar.Width), 2);
        };

        return (avatar, bar);
    }

    private PanelBulat BuatKartuLevel(
        InfoLevelSusun info,
        Level level,
        bool terbuka,
        string kodeDiagram,
        Padding margin)
    {
        var kartu = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 16,
            WarnaIsi = terbuka ? TemaAplikasi.BgSurface : TemaAplikasi.BgSubtle,
            WarnaTepi = terbuka ? TemaAplikasi.AccentBorder : TemaAplikasi.BorderHairline,
            LebarTepi = terbuka ? 1.5F : 1F,
            Padding = new Padding(22, 20, 22, 20),
            Margin = margin,
        };

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

        tata.Controls.Add(new Label
        {
            Text = $"LEVEL {info.Nomor}",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = terbuka ? TemaAplikasi.AccentPrimary : TemaAplikasi.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
        }, 0, 0);

        tata.Controls.Add(new Label
        {
            Text = info.Judul,
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            ForeColor = terbuka ? TemaAplikasi.TextPrimary : TemaAplikasi.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 1);

        tata.Controls.Add(new Label
        {
            Text = info.Ringkasan,
            Font = new Font("Segoe UI", 14F),
            ForeColor = terbuka ? TemaAplikasi.TextSecondary : TemaAplikasi.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
        }, 0, 2);

        var diagram = new DiagramKaidahMini
        {
            KodeKaidah = kodeDiagram,
            Aktif = terbuka,
            DuaBaris = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 8, 0, 12),
        };
        tata.Controls.Add(diagram, 0, 3);

        string teksStatus = terbuka
            ? (level.Tuntas ? $"Tuntas \u00B7 Skor terbaik: {level.SkorTerbaik}" : $"Skor terbaik: {level.SkorTerbaik}")
            : $"Terkunci \u00B7 Selesaikan Level {info.Nomor - 1} dulu.";

        tata.Controls.Add(new Label
        {
            Text = teksStatus,
            Font = new Font("Segoe UI", 14F, terbuka ? FontStyle.Bold : FontStyle.Regular),
            ForeColor = terbuka ? TemaAplikasi.TextPrimary : TemaAplikasi.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            Padding = new Padding(0, 0, 0, 6),
        }, 0, 4);

        // Nonaktifkan tombol Mulai saat level sebelumnya belum dituntaskan.
        int nomorDipilih = info.Nomor;
        var tombol = new TombolPil
        {
            Text = terbuka ? "Mulai" : "Terkunci",
            Enabled = terbuka,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 0),
            WarnaLatar = TemaAplikasi.AccentPrimary,
            WarnaHover = TemaAplikasi.AccentPrimaryHover,
            WarnaTeks = TemaAplikasi.AccentOnPrimary,
            WarnaTepi = terbuka ? Color.Transparent : TemaAplikasi.BorderHairline,
            LebarTepi = terbuka ? 0F : 1F,
        };
        tombol.Click += (_, _) => _saatMulaiLevel(nomorDipilih);
        tata.Controls.Add(tombol, 0, 5);

        kartu.Controls.Add(tata);
        return kartu;
    }
}
