using Aplikasi.Komponen;
using Logika;

namespace Aplikasi.Layar;

/// <summary>
/// Layar hasil akhir Latihan Soal (Jalur B) beserta daftar gulir pembahasan lengkap 10 soal (P2).
/// </summary>
public class LayarKuisSelesai : UserControl
{
    public LayarKuisSelesai(
        Kuis kuis,
        IPenyimpanan penyimpanan,
        Action saatUlangi,
        Action<int> saatLevelBerikutnya,
        Action saatBeranda)
    {
        ArgumentNullException.ThrowIfNull(kuis);
        ArgumentNullException.ThrowIfNull(penyimpanan);
        ArgumentNullException.ThrowIfNull(saatUlangi);
        ArgumentNullException.ThrowIfNull(saatLevelBerikutnya);
        ArgumentNullException.ThrowIfNull(saatBeranda);

        DoubleBuffered = true;
        BackColor = TemaAplikasi.BgCanvas;
        Font = new Font("Segoe UI", 14F);
        Padding = new Padding(28, 18, 28, 18);

        // Hitung jumlah bintang berdasarkan ambang skor 50, 80, dan 100.
        int bintang = kuis.Skor >= 100 ? 3 : kuis.Skor >= 80 ? 2 : kuis.Skor >= 50 ? 1 : 0;
        bool berikutnyaTerbuka = kuis.Nomor < 3 && BankSoal.Terbuka(kuis.Nomor + 1, penyimpanan);

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));

        // Baris 0: Kartu Ringkasan Atas
        tata.Controls.Add(BuatRingkasanAtas(kuis, bintang, berikutnyaTerbuka), 0, 0);

        // Baris 1: Daftar Gulir Pembahasan Semua 10 Soal
        tata.Controls.Add(BuatDaftarPembahasan(kuis.HasilAkhir), 0, 1);

        // Baris 2: Tombol Aksi Bawah
        var barBawah = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var tombolBar = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
        };

        var btnUlangi = new TombolPil
        {
            Text = "Ulangi",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Size = new Size(134, 46),
            Margin = new Padding(0, 6, 12, 0),
            WarnaLatar = TemaAplikasi.BgSurface,
            WarnaHover = TemaAplikasi.BgSubtle,
            WarnaTeks = TemaAplikasi.TextPrimary,
            WarnaTepi = TemaAplikasi.BorderStrong,
            LebarTepi = 1F,
        };
        btnUlangi.Click += (_, _) => saatUlangi();
        tombolBar.Controls.Add(btnUlangi);

        if (kuis.Nomor < 3)
        {
            var btnBerikutnya = new TombolPil
            {
                Text = berikutnyaTerbuka ? "Level Berikutnya" : "Level Berikutnya (Terkunci)",
                Enabled = berikutnyaTerbuka,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Size = new Size(berikutnyaTerbuka ? 210 : 284, 46),
                Margin = new Padding(0, 6, 12, 0),
                WarnaLatar = TemaAplikasi.TrackBPrimary,
                WarnaHover = TemaAplikasi.TrackBPrimaryHover,
                WarnaTeks = TemaAplikasi.AccentOnPrimary,
            };
            btnBerikutnya.Click += (_, _) => saatLevelBerikutnya(kuis.Nomor + 1);
            tombolBar.Controls.Add(btnBerikutnya);
        }

        var btnBeranda = new TombolPil
        {
            Text = "Beranda",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Size = new Size(140, 46),
            Margin = new Padding(0, 6, 0, 0),
            WarnaLatar = TemaAplikasi.BgSurface,
            WarnaHover = TemaAplikasi.BgSubtle,
            WarnaTeks = TemaAplikasi.TextPrimary,
            WarnaTepi = TemaAplikasi.BorderStrong,
            LebarTepi = 1F,
        };
        btnBeranda.Click += (_, _) => saatBeranda();
        tombolBar.Controls.Add(btnBeranda);

        barBawah.Controls.Add(tombolBar);
        barBawah.Resize += (_, _) => tombolBar.Location = new Point(Math.Max(0, (barBawah.Width - tombolBar.Width) / 2), 4);
        tata.Controls.Add(barBawah, 0, 2);

        Controls.Add(tata);
    }

    private static PanelBulat BuatRingkasanAtas(Kuis kuis, int bintang, bool berikutnyaTerbuka)
    {
        var kartu = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 16,
            WarnaIsi = TemaAplikasi.BgSurface,
            WarnaTepi = TemaAplikasi.TrackBBorder,
            LebarTepi = 1.5F,
            Padding = new Padding(22, 12, 22, 12),
            Margin = new Padding(0, 0, 0, 12),
        };

        string teksBintang = new string('\u2605', bintang) + new string('\u2606', 3 - bintang);
        var labelBintang = new Label
        {
            Text = teksBintang,
            Font = new Font("Segoe UI", 26F, FontStyle.Bold),
            ForeColor = TemaAplikasi.StatusStar,
            AutoSize = true,
            Location = new Point(22, 16),
            BackColor = Color.Transparent,
        };

        var labelJudul = new Label
        {
            Text = $"Latihan Level {kuis.Nomor} Selesai!",
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            AutoSize = true,
            Location = new Point(148, 12),
            BackColor = Color.Transparent,
        };

        string catatanBuka = kuis.Nomor < 3
            ? (berikutnyaTerbuka
                ? $"Latihan Level {kuis.Nomor + 1} sekarang terbuka"
                : $"Dapatkan nilai 100 untuk membuka Level {kuis.Nomor + 1}")
            : "Semua level latihan telah terbuka!";

        var labelSub = new Label
        {
            Text = catatanBuka,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = berikutnyaTerbuka ? TemaAplikasi.TrackBPrimary : TemaAplikasi.TextSecondary,
            AutoSize = true,
            Location = new Point(148, 48),
            BackColor = Color.Transparent,
        };

        var kanan = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
        };

        var pilSkor = new PanelBulat
        {
            RadiusSudut = 12,
            WarnaIsi = TemaAplikasi.TrackBTint,
            WarnaTepi = TemaAplikasi.TrackBBorder,
            Size = new Size(184, 44),
            Margin = new Padding(0, 16, 14, 0),
        };
        pilSkor.Controls.Add(new Label
        {
            Text = $"Skor: {kuis.Skor} / 100",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TrackBPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
        });

        var labelHitungan = new Label
        {
            Text = $"{kuis.JumlahBenar} Benar \u00B7 {kuis.JumlahSalah} Salah",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextSecondary,
            AutoSize = true,
            Margin = new Padding(0, 24, 0, 0),
            BackColor = Color.Transparent,
        };

        kanan.Controls.Add(pilSkor);
        kanan.Controls.Add(labelHitungan);

        kartu.Controls.Add(labelBintang);
        kartu.Controls.Add(labelJudul);
        kartu.Controls.Add(labelSub);
        kartu.Controls.Add(kanan);
        kartu.Resize += (_, _) =>
        {
            kanan.Location = new Point(Math.Max(520, kartu.ClientSize.Width - kanan.Width - 22), 4);
        };

        return kartu;
    }

    private static PanelBulat BuatDaftarPembahasan(IReadOnlyList<HasilSoal> hasilAkhir)
    {
        var wadah = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 16,
            WarnaIsi = TemaAplikasi.BgSurface,
            WarnaTepi = TemaAplikasi.BorderHairline,
            Padding = new Padding(18, 14, 18, 14),
            Margin = new Padding(0, 0, 0, 10),
        };

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        tata.Controls.Add(new Label
        {
            Text = $"Pembahasan Jawaban ({hasilAkhir.Count} Soal)",
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 0);

        var daftarGulir = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 6, 0, 0),
        };

        for (int i = 0; i < hasilAkhir.Count; i++)
        {
            daftarGulir.Controls.Add(BuatKartuReview(i + 1, hasilAkhir[i]));
        }

        // Sesuaikan lebar semua kartu review saat lebar layar berubah agar teks membungkus rapi.
        daftarGulir.Resize += (_, _) =>
        {
            int lebar = Math.Max(480, daftarGulir.ClientSize.Width - 24);
            foreach (Control c in daftarGulir.Controls)
            {
                c.MinimumSize = new Size(lebar, 0);
                c.MaximumSize = new Size(lebar, 0);
                c.Width = lebar;
            }
        };

        tata.Controls.Add(daftarGulir, 0, 1);
        wadah.Controls.Add(tata);
        return wadah;
    }

    private static PanelBulat BuatKartuReview(int nomor, HasilSoal hasil)
    {
        var kartu = new PanelBulat
        {
            RadiusSudut = 12,
            WarnaIsi = TemaAplikasi.BgCanvas,
            WarnaTepi = TemaAplikasi.BorderHairline,
            MinimumSize = new Size(900, 0),
            MaximumSize = new Size(900, 0),
            Padding = new Padding(16, 12, 16, 12),
            Margin = new Padding(0, 0, 0, 10),
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
        };

        var kolom = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            BackColor = Color.Transparent,
        };

        string status = hasil.Benar ? "\u2713 Benar" : "\u2715 Salah";
        var labelJudul = new Label
        {
            Text = $"{nomor}. [{status}]  {hasil.Soal.Pertanyaan}",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = hasil.Benar ? TemaAplikasi.StatusDoneText : TemaAplikasi.StatusErrorText,
            AutoSize = true,
            MaximumSize = new Size(990, 0),
            Margin = new Padding(0, 0, 0, 4),
            BackColor = Color.Transparent,
        };

        string jawabanSiswa = hasil.JawabanSiswa.Count == 0 ? "-" : string.Join(", ", hasil.JawabanSiswa);
        string kunci = string.Join(", ", hasil.KunciJawaban);
        var labelKunci = new Label
        {
            Text = $"Jawabanmu: {jawabanSiswa}   |   Kunci: {kunci}",
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextSecondary,
            AutoSize = true,
            MaximumSize = new Size(990, 0),
            Margin = new Padding(0, 0, 0, 6),
            BackColor = Color.Transparent,
        };

        var labelBahasan = new Label
        {
            Text = $"Pembahasan: {hasil.Pembahasan}",
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextPrimary,
            AutoSize = true,
            MaximumSize = new Size(990, 0),
            Padding = new Padding(10, 6, 10, 6),
            BackColor = hasil.Benar ? TemaAplikasi.BgSurface : TemaAplikasi.StatusErrorBg,
        };

        kolom.Controls.Add(labelJudul);
        kolom.Controls.Add(labelKunci);
        kolom.Controls.Add(labelBahasan);
        kartu.Controls.Add(kolom);

        kartu.Resize += (_, _) =>
        {
            int maks = Math.Max(400, kartu.ClientSize.Width - 40);
            labelJudul.MaximumSize = new Size(maks, 0);
            labelKunci.MaximumSize = new Size(maks, 0);
            labelBahasan.MaximumSize = new Size(maks, 0);
        };

        return kartu;
    }
}
