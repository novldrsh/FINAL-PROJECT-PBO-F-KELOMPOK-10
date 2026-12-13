using Aplikasi.Komponen;
using Logika;

namespace Aplikasi.Layar;

/// <summary>
/// Layar materi awal yang memperkenalkan 3 jenis motif (Flora, Fauna, Geometris)
/// dan 3 kaidah penyusunan (Pengulangan, Simetri, Keseimbangan) beserta diagram visual.
/// </summary>
public class LayarMateri : UserControl
{
    private readonly IPenyimpanan _penyimpanan;
    private readonly Action _saatKembali;

    public LayarMateri(IPenyimpanan penyimpanan, Action saatKembali)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        ArgumentNullException.ThrowIfNull(saatKembali);

        _penyimpanan = penyimpanan;
        _saatKembali = saatKembali;

        DoubleBuffered = true;
        BackColor = TemaAplikasi.BgCanvas;
        Font = new Font("Segoe UI", 14F);
        Padding = new Padding(28, 20, 28, 20);

        bool sudahDibaca = MateriRagamHias.SudahDibaca(_penyimpanan);

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));

        // Baris 0: Top Bar
        tata.Controls.Add(BuatTopBar(sudahDibaca), 0, 0);

        // Baris 1: 2 Panel Sejajar (3 Jenis Motif | 3 Kaidah Penyusunan)
        var duaKolom = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 8, 0, 12),
        };
        duaKolom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        duaKolom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        duaKolom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        duaKolom.Controls.Add(BuatPanelMotif(), 0, 0);
        duaKolom.Controls.Add(BuatPanelKaidah(), 1, 0);
        tata.Controls.Add(duaKolom, 0, 1);

        // Baris 2: Tombol Selesai
        var barBawah = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var tombolSelesai = new TombolPil
        {
            Text = "Tandai Selesai & Kembali",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Size = new Size(284, 48),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            WarnaLatar = TemaAplikasi.AccentPrimary,
            WarnaHover = TemaAplikasi.AccentPrimaryHover,
            WarnaTeks = TemaAplikasi.AccentOnPrimary,
        };
        tombolSelesai.Click += (_, _) =>
        {
            // Simpan tanda materi sudah dibaca ke IPenyimpanan sebelum kembali ke beranda.
            MateriRagamHias.TandaiSelesai(_penyimpanan);
            _saatKembali();
        };
        barBawah.Controls.Add(tombolSelesai);
        barBawah.Resize += (_, _) =>
        {
            tombolSelesai.Location = new Point(Math.Max(0, barBawah.ClientSize.Width - tombolSelesai.Width), 6);
        };
        tata.Controls.Add(barBawah, 0, 2);

        Controls.Add(tata);
    }

    private Panel BuatTopBar(bool sudahDibaca)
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
            Text = "Materi Dasar Ragam Hias",
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            AutoSize = true,
            Location = new Point(150, 8),
        };

        var statusBadge = new PanelBulat
        {
            RadiusSudut = 999,
            WarnaIsi = sudahDibaca ? TemaAplikasi.StatusDoneBg : TemaAplikasi.BgSubtle,
            WarnaTepi = sudahDibaca ? TemaAplikasi.TrackBBorder : TemaAplikasi.BorderHairline,
            Size = new Size(210, 40),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
        };
        statusBadge.Controls.Add(new Label
        {
            Text = sudahDibaca ? "\u2713 Sudah Dibaca" : "Belum Ditandai",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = sudahDibaca ? TemaAplikasi.StatusDoneText : TemaAplikasi.TextSecondary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
        });

        bar.Controls.Add(tombolKembali);
        bar.Controls.Add(judul);
        bar.Controls.Add(statusBadge);
        bar.Resize += (_, _) =>
        {
            statusBadge.Location = new Point(Math.Max(0, bar.ClientSize.Width - statusBadge.Width), 7);
        };

        return bar;
    }

    private static PanelBulat BuatPanelMotif()
    {
        var panel = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 16,
            WarnaIsi = TemaAplikasi.BgSurface,
            WarnaTepi = TemaAplikasi.BorderHairline,
            Padding = new Padding(16, 14, 16, 14),
            Margin = new Padding(0, 0, 10, 0),
        };

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));

        tata.Controls.Add(new Label
        {
            Text = "3 Jenis Motif",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 0);

        // Ambil daftar jenis motif dari MateriRagamHias agar teks selaras dengan proyek Logika.
        for (int i = 0; i < MateriRagamHias.DaftarMotif.Count; i++)
        {
            var item = MateriRagamHias.DaftarMotif[i];
            var (bg, tepi, aksen, asetMotif) = item.Kode switch
            {
                "flora" => (TemaAplikasi.MotifFloraBg, TemaAplikasi.MotifFloraBorder, TemaAplikasi.MotifFloraAccent, "bunga"),
                "fauna" => (TemaAplikasi.MotifFaunaBg, TemaAplikasi.MotifFaunaBorder, TemaAplikasi.MotifFaunaAccent, "kupu-kupu"),
                _ => (TemaAplikasi.MotifGeoBg, TemaAplikasi.MotifGeoBorder, TemaAplikasi.MotifGeoAccent, "belah-ketupat"),
            };

            var kartu = new PanelBulat
            {
                Dock = DockStyle.Fill,
                RadiusSudut = 14,
                WarnaIsi = bg,
                WarnaTepi = tepi,
                Padding = new Padding(12, 8, 12, 8),
                Margin = new Padding(0, 6, 0, 0),
            };

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var ikonWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            var ikon = new LingkaranIkon
            {
                Size = new Size(50, 50),
                KodeMotif = item.Kode,
                NamaAsetMotif = asetMotif,
                WarnaLatar = TemaAplikasi.BgSurface,
                WarnaTepi = aksen,
                WarnaSimbol = aksen,
            };
            ikonWrap.Controls.Add(ikon);
            ikonWrap.Resize += (_, _) =>
            {
                ikon.Location = new Point(2, Math.Max(0, (ikonWrap.Height - ikon.Height) / 2));
            };

            var teksBox = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent,
            };
            teksBox.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            teksBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            teksBox.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            teksBox.Controls.Add(new Label
            {
                Text = item.Jenis,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = TemaAplikasi.TextPrimary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
            }, 0, 0);

            teksBox.Controls.Add(new Label
            {
                Text = $"{item.Keterangan} {item.Contoh}",
                Font = new Font("Segoe UI", 14F),
                ForeColor = TemaAplikasi.TextSecondary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
            }, 0, 1);

            grid.Controls.Add(ikonWrap, 0, 0);
            grid.Controls.Add(teksBox, 1, 0);
            kartu.Controls.Add(grid);
            tata.Controls.Add(kartu, 0, i + 1);
        }

        panel.Controls.Add(tata);
        return panel;
    }

    private static PanelBulat BuatPanelKaidah()
    {
        var panel = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 16,
            WarnaIsi = TemaAplikasi.BgSurface,
            WarnaTepi = TemaAplikasi.BorderHairline,
            Padding = new Padding(20, 18, 20, 18),
            Margin = new Padding(10, 0, 0, 0),
        };

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));

        tata.Controls.Add(new Label
        {
            Text = "3 Kaidah Penyusunan",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 0);

        // Ambil daftar kaidah dari MateriRagamHias lalu pasangkan dengan diagram petak mini.
        for (int i = 0; i < MateriRagamHias.DaftarKaidah.Count; i++)
        {
            var item = MateriRagamHias.DaftarKaidah[i];
            var kartu = new PanelBulat
            {
                Dock = DockStyle.Fill,
                RadiusSudut = 14,
                WarnaIsi = TemaAplikasi.BgSubtle,
                WarnaTepi = TemaAplikasi.BorderHairline,
                Padding = new Padding(14, 12, 14, 12),
                Margin = new Padding(0, 8, 0, 0),
            };

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var diagram = new DiagramKaidahMini
            {
                KodeKaidah = item.Kode,
                Aktif = true,
                DuaBaris = false,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 12, 12, 12),
            };

            var teksBox = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent,
            };
            teksBox.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            teksBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            teksBox.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            teksBox.Controls.Add(new Label
            {
                Text = item.Nama,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = TemaAplikasi.TextPrimary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
            }, 0, 0);

            teksBox.Controls.Add(new Label
            {
                Text = item.Penjelasan,
                Font = new Font("Segoe UI", 14F),
                ForeColor = TemaAplikasi.TextSecondary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
            }, 0, 1);

            grid.Controls.Add(diagram, 0, 0);
            grid.Controls.Add(teksBox, 1, 0);
            kartu.Controls.Add(grid);
            tata.Controls.Add(kartu, 0, i + 1);
        }

        panel.Controls.Add(tata);
        return panel;
    }
}
