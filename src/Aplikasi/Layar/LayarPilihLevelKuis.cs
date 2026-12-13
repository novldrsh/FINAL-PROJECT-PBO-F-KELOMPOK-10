using Aplikasi.Komponen;
using Logika;

namespace Aplikasi.Layar;

/// <summary>
/// Layar pemilihan level Jalur B (Latihan Soal) bertema Hijau Flora (#356343).
/// </summary>
public class LayarPilihLevelKuis : UserControl
{
    private readonly IPenyimpanan _penyimpanan;
    private readonly Action _saatKembali;
    private readonly Action<int> _saatMulaiKuis;
    private readonly TombolAvatar _tombolAvatar;

    public LayarPilihLevelKuis(
        IPenyimpanan penyimpanan,
        Action saatKembali,
        Action<int> saatMulaiKuis)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        ArgumentNullException.ThrowIfNull(saatKembali);
        ArgumentNullException.ThrowIfNull(saatMulaiKuis);

        _penyimpanan = penyimpanan;
        _saatKembali = saatKembali;
        _saatMulaiKuis = saatMulaiKuis;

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
            Text = "Pilih level. Selesaikan level sebelumnya dengan nilai sempurna untuk membuka level berikutnya.",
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

        for (int n = 1; n <= 3; n++)
        {
            // Ambil status buka, skor terbaik, dan jumlah bintang dari penyimpanan lokal.
            bool terbuka = BankSoal.Terbuka(n, _penyimpanan);
            var kuis = BankSoal.BuatLevel(n, _penyimpanan);
            int bintang = int.TryParse(_penyimpanan.Muat($"bintangLevel{n}"), out int b) ? Math.Clamp(b, 0, 3) : 0;

            var margin = n == 1
                ? new Padding(0, 0, 12, 0)
                : n == 2
                    ? new Padding(10, 0, 10, 0)
                    : new Padding(12, 0, 0, 0);

            grid.Controls.Add(BuatKartuKuis(n, kuis.SkorTerbaik, bintang, terbuka, margin), n - 1, 0);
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
            Text = "Latihan Soal",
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

    private PanelBulat BuatKartuKuis(int nomor, int skorTerbaik, int bintang, bool terbuka, Padding margin)
    {
        var kartu = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 16,
            WarnaIsi = terbuka ? TemaAplikasi.BgSurface : TemaAplikasi.BgSubtle,
            WarnaTepi = terbuka ? TemaAplikasi.TrackBBorder : TemaAplikasi.BorderHairline,
            LebarTepi = terbuka ? 1.5F : 1F,
            Padding = new Padding(22, 22, 22, 22),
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
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

        tata.Controls.Add(new Label
        {
            Text = $"LEVEL {nomor}",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = terbuka ? TemaAplikasi.TrackBPrimary : TemaAplikasi.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
        }, 0, 0);

        tata.Controls.Add(new Label
        {
            Text = $"Level {nomor}",
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            ForeColor = terbuka ? TemaAplikasi.TextPrimary : TemaAplikasi.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 1);

        tata.Controls.Add(new Label
        {
            Text = "5 Pilihan Ganda, 2 Pilih Gambar, 3 Menjodohkan",
            Font = new Font("Segoe UI", 14F),
            ForeColor = terbuka ? TemaAplikasi.TextSecondary : TemaAplikasi.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
        }, 0, 2);

        // Kotak bintang & info
        var kotakStat = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 12,
            WarnaIsi = terbuka ? TemaAplikasi.TrackBTint : TemaAplikasi.BgMuted,
            WarnaTepi = terbuka ? TemaAplikasi.TrackBBorder : TemaAplikasi.BorderHairline,
            Padding = new Padding(16, 14, 16, 14),
            Margin = new Padding(0, 8, 0, 16),
        };
        var statTata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
        };
        statTata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        statTata.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        statTata.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

        string teksBintang = new string('\u2605', bintang) + new string('\u2606', 3 - bintang);
        statTata.Controls.Add(new Label
        {
            Text = teksBintang,
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = terbuka ? TemaAplikasi.StatusStar : TemaAplikasi.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            BackColor = Color.Transparent,
        }, 0, 0);
        statTata.Controls.Add(new Label
        {
            Text = "10 Soal \u00B7 Penilaian Otomatis",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = terbuka ? TemaAplikasi.TrackBPrimary : TemaAplikasi.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            BackColor = Color.Transparent,
        }, 0, 1);
        kotakStat.Controls.Add(statTata);
        tata.Controls.Add(kotakStat, 0, 3);

        string teksStatus = terbuka
            ? $"Skor terbaik: {skorTerbaik} / 100"
            : $"Terkunci \u00B7 Selesaikan Level {nomor - 1} dulu.";
        tata.Controls.Add(new Label
        {
            Text = teksStatus,
            Font = new Font("Segoe UI", 14F, terbuka ? FontStyle.Bold : FontStyle.Regular),
            ForeColor = terbuka ? TemaAplikasi.TextPrimary : TemaAplikasi.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            Padding = new Padding(0, 0, 0, 6),
        }, 0, 4);

        int nomorDipilih = nomor;
        var tombol = new TombolPil
        {
            Text = terbuka ? "Mulai" : "Terkunci",
            Enabled = terbuka,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 0),
            WarnaLatar = TemaAplikasi.TrackBPrimary,
            WarnaHover = TemaAplikasi.TrackBPrimaryHover,
            WarnaTeks = TemaAplikasi.AccentOnPrimary,
            WarnaTepi = terbuka ? Color.Transparent : TemaAplikasi.BorderHairline,
            LebarTepi = terbuka ? 0F : 1F,
        };
        tombol.Click += (_, _) => _saatMulaiKuis(nomorDipilih);
        tata.Controls.Add(tombol, 0, 5);

        kartu.Controls.Add(tata);
        return kartu;
    }
}
