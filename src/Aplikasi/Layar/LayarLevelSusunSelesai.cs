using Aplikasi.Komponen;
using Logika;

namespace Aplikasi.Layar;

/// <summary>
/// Layar perayaan saat satu level pada Jalur A (Susun Ragam Hias) tuntas dikerjakan.
/// </summary>
public class LayarLevelSusunSelesai : UserControl
{
    public LayarLevelSusunSelesai(
        int nomorLevel,
        int skorTotal,
        int jumlahSoal,
        IPenyimpanan penyimpanan,
        Action saatUlangi,
        Action<int> saatLevelBerikutnya,
        Action saatBeranda)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        ArgumentNullException.ThrowIfNull(saatUlangi);
        ArgumentNullException.ThrowIfNull(saatLevelBerikutnya);
        ArgumentNullException.ThrowIfNull(saatBeranda);

        DoubleBuffered = true;
        BackColor = TemaAplikasi.BgCanvas;
        Font = new Font("Segoe UI", 14F);
        Padding = new Padding(28, 20, 28, 20);

        bool adaBerikutnya = nomorLevel < BankTantangan.JumlahLevel;
        string infoBerikutnya = adaBerikutnya
            ? $"Level {nomorLevel + 1} \u00B7 {BankTantangan.BuatInfo(nomorLevel + 1, penyimpanan).Judul} sekarang terbuka"
            : "Semua level Susun Ragam Hias sudah tuntas!";

        var kartu = new PanelBulat
        {
            RadiusSudut = 20,
            WarnaIsi = TemaAplikasi.BgSurface,
            WarnaTepi = TemaAplikasi.BorderHairline,
            Size = new Size(660, 440),
            Padding = new Padding(36, 32, 36, 32),
        };

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Ikon bintang terakota
        var ikonWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var ikon = new KotakIkon
        {
            Size = new Size(72, 72),
            RadiusSudut = 20,
            WarnaLatar = TemaAplikasi.AccentPrimary,
            WarnaIkon = TemaAplikasi.AccentOnPrimary,
            Jenis = JenisIkonKotak.Bintang,
        };
        ikonWrap.Controls.Add(ikon);
        ikonWrap.Resize += (_, _) => ikon.Location = new Point((ikonWrap.Width - ikon.Width) / 2, 4);
        tata.Controls.Add(ikonWrap, 0, 0);

        tata.Controls.Add(new Label
        {
            Text = $"Level {nomorLevel} Selesai!",
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
        }, 0, 1);

        tata.Controls.Add(new Label
        {
            Text = "Kamu berhasil menyusun dan menebak semua motif.",
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextSecondary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
        }, 0, 2);

        // Ringkasan skor
        var skorWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var pilSkor = new PanelBulat
        {
            RadiusSudut = 12,
            WarnaIsi = TemaAplikasi.BgSubtle,
            WarnaTepi = TemaAplikasi.BorderHairline,
            Size = new Size(370, 48),
        };
        pilSkor.Controls.Add(new Label
        {
            Text = $"Skor Total: {skorTotal}  \u00B7  {jumlahSoal}/{jumlahSoal} Soal Tuntas",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
        });
        skorWrap.Controls.Add(pilSkor);
        skorWrap.Resize += (_, _) => pilSkor.Location = new Point((skorWrap.Width - pilSkor.Width) / 2, 6);
        tata.Controls.Add(skorWrap, 0, 3);

        tata.Controls.Add(new Label
        {
            Text = infoBerikutnya,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.AccentPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
        }, 0, 4);

        // 3 Tombol Aksi
        var aksiWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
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
            Margin = new Padding(0, 8, 12, 0),
            WarnaLatar = TemaAplikasi.BgSurface,
            WarnaHover = TemaAplikasi.BgSubtle,
            WarnaTeks = TemaAplikasi.TextPrimary,
            WarnaTepi = TemaAplikasi.BorderStrong,
            LebarTepi = 1F,
        };
        btnUlangi.Click += (_, _) => saatUlangi();
        tombolBar.Controls.Add(btnUlangi);

        // Tampilkan tombol Level Berikutnya hanya jika masih ada level setelah level ini.
        if (adaBerikutnya)
        {
            var btnLanjut = new TombolPil
            {
                Text = "Level Berikutnya",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Size = new Size(204, 46),
                Margin = new Padding(0, 8, 12, 0),
                WarnaLatar = TemaAplikasi.AccentPrimary,
                WarnaHover = TemaAplikasi.AccentPrimaryHover,
                WarnaTeks = TemaAplikasi.AccentOnPrimary,
            };
            btnLanjut.Click += (_, _) => saatLevelBerikutnya(nomorLevel + 1);
            tombolBar.Controls.Add(btnLanjut);
        }

        var btnBeranda = new TombolPil
        {
            Text = "Beranda",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Size = new Size(140, 46),
            Margin = new Padding(0, 8, 0, 0),
            WarnaLatar = adaBerikutnya ? TemaAplikasi.BgSurface : TemaAplikasi.AccentPrimary,
            WarnaHover = adaBerikutnya ? TemaAplikasi.BgSubtle : TemaAplikasi.AccentPrimaryHover,
            WarnaTeks = adaBerikutnya ? TemaAplikasi.TextPrimary : TemaAplikasi.AccentOnPrimary,
            WarnaTepi = adaBerikutnya ? TemaAplikasi.BorderStrong : Color.Transparent,
            LebarTepi = adaBerikutnya ? 1F : 0F,
        };
        btnBeranda.Click += (_, _) => saatBeranda();
        tombolBar.Controls.Add(btnBeranda);

        aksiWrap.Controls.Add(tombolBar);
        aksiWrap.Resize += (_, _) => tombolBar.Location = new Point(Math.Max(0, (aksiWrap.Width - tombolBar.Width) / 2), 6);
        tata.Controls.Add(aksiWrap, 0, 5);

        kartu.Controls.Add(tata);
        Controls.Add(kartu);

        // Jaga posisi kartu ringkasan tetap di tengah saat ukuran jendela berubah.
        Resize += (_, _) =>
        {
            kartu.Location = new Point(
                Math.Max(20, (ClientSize.Width - kartu.Width) / 2),
                Math.Max(20, (ClientSize.Height - kartu.Height) / 2));
        };
    }
}
