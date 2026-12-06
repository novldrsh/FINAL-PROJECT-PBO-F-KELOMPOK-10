using Aplikasi.Komponen;
using Logika;

namespace Aplikasi.Layar;

/// <summary>
/// Layar beranda bergaya dashboard sesuai revisi desain Figma:
/// bilah sapaan + avatar klik-ubah-profil di atas, progres terakhir & ringkasan level (40% kiri),
/// serta kategori motif & alur belajar 4 langkah berurutan (60% kanan).
/// </summary>
public class LayarAwal : UserControl
{
    private const string KunciNama = "namaPanggilan";
    private const string KunciAvatar = "avatar";
    private const string KunciLevelTerbuka = "levelTerbuka";
    private const string KunciMateriSelesai = "materiSelesai";

    private static readonly (string Kode, string Nama, string Sub)[] DaftarAvatar =
    [
        ("flora", "Flora", "Bunga & Daun"),
        ("fauna", "Fauna", "Burung & Hewan"),
        ("geometris", "Geometris", "Pola & Garis"),
        ("pelukis", "Pelukis", "Nusantara"),
    ];

    private static readonly (int Nomor, string NamaPendek, string JudulPenuh, string Ringkasan)[] DaftarLevel =
    [
        (1, "Pengulangan", "Pengulangan Motif", "Menyusun motif berulang secara teratur pada petak."),
        (2, "Simetri", "Simetri Motif", "Menyusun motif seimbang kiri-kanan atau atas-bawah."),
        (3, "Keseimbangan", "Keseimbangan Motif", "Memadukan variasi motif tetap serasi di seluruh bidang."),
    ];

    private readonly IPenyimpanan _penyimpanan;
    private readonly Action<int> _saatMulaiLevel;
    private readonly Action _saatBukaLatihan;
    private readonly Action<string> _saatPilihKategori;
    private readonly Action<string> _saatPilihLangkah;

    private readonly Label _labelSapaan;
    private readonly TombolAvatar _tombolAvatar;
    private readonly ToolTip _toolTip = new();

    private string _namaPanggilan;
    private string _avatarTerpilih;

    public LayarAwal(
        IPenyimpanan penyimpanan,
        Action<int> saatMulaiLevel,
        Action saatBukaLatihan,
        Action<string>? saatPilihKategori = null,
        Action<string>? saatPilihLangkah = null)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        ArgumentNullException.ThrowIfNull(saatMulaiLevel);
        ArgumentNullException.ThrowIfNull(saatBukaLatihan);

        _penyimpanan = penyimpanan;
        _saatMulaiLevel = saatMulaiLevel;
        _saatBukaLatihan = saatBukaLatihan;
        _saatPilihKategori = saatPilihKategori ?? (_ => { });
        _saatPilihLangkah = saatPilihLangkah ?? (_ => { });

        _namaPanggilan = (_penyimpanan.Muat(KunciNama) ?? string.Empty).Trim();
        _avatarTerpilih = _penyimpanan.Muat(KunciAvatar) ?? DaftarAvatar[0].Kode;

        DoubleBuffered = true;
        BackColor = TemaAplikasi.BgCanvas;
        Font = new Font("Segoe UI", 14F);
        Padding = new Padding(28, 20, 28, 20);

        int levelTerbuka = Math.Clamp(MuatAngka(KunciLevelTerbuka, 1), 1, DaftarLevel.Length);
        int[] bintangPerLevel = DaftarLevel
            .Select(l => Math.Clamp(MuatAngka($"bintangLevel{l.Nomor}", 0), 0, 3))
            .ToArray();
        int totalBintang = bintangPerLevel.Sum();

        var tataLetakUtama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
        };
        tataLetakUtama.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tataLetakUtama.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        tataLetakUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Baris 0: Bilah Atas (Sapaan + Bintang + Cara Bermain + Avatar bulat)
        (_labelSapaan, _tombolAvatar, var topBar) = BuatTopBar(totalBintang);
        tataLetakUtama.Controls.Add(topBar, 0, 0);

        // Baris 1: Konten Dashboard 2 Kolom (40% Kiri, 60% Kanan)
        var konten = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
        };
        konten.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        konten.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        konten.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        konten.Controls.Add(BuatKolomKiri(levelTerbuka, bintangPerLevel), 0, 0);
        konten.Controls.Add(BuatKolomKanan(levelTerbuka), 1, 0);

        tataLetakUtama.Controls.Add(konten, 0, 1);
        Controls.Add(tataLetakUtama);
    }

    private (Label, TombolAvatar, Panel) BuatTopBar(int totalBintang)
    {
        var bar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 12),
        };

        var labelSapaan = new Label
        {
            Text = FormatSapaan(_namaPanggilan),
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            AutoSize = true,
            Location = new Point(0, 0),
        };

        var labelSubjudul = new Label
        {
            Text = "Siap belajar ragam hias hari ini?",
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextSecondary,
            AutoSize = true,
            Location = new Point(1, 36),
        };

        var panelAksi = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
        };

        // Pil Total Bintang
        var pilBintang = new PanelBulat
        {
            RadiusSudut = 999,
            WarnaIsi = TemaAplikasi.BgSurface,
            WarnaTepi = TemaAplikasi.BorderHairline,
            Size = new Size(184, 44),
            Margin = new Padding(0, 4, 12, 0),
        };
        var teksBintang = new Label
        {
            Text = $"\u2605  {totalBintang} / 9 Bintang",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
        };
        pilBintang.Controls.Add(teksBintang);

        // Tombol Pil Cara Bermain
        var tombolCara = new TombolPil
        {
            Text = "Cara Bermain",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Size = new Size(168, 44),
            Margin = new Padding(0, 4, 12, 0),
            WarnaLatar = TemaAplikasi.BgSurface,
            WarnaHover = TemaAplikasi.BgSubtle,
            WarnaTeks = TemaAplikasi.TextPrimary,
            WarnaTepi = TemaAplikasi.BorderHairline,
            LebarTepi = 1F,
        };
        tombolCara.Click += (_, _) => TampilkanCaraBermain();

        // Tombol Avatar Bulat (klik untuk ubah profil)
        var tombolAvatar = new TombolAvatar
        {
            KodeAvatar = _avatarTerpilih,
            Size = new Size(48, 48),
            Margin = new Padding(0, 2, 0, 0),
        };
        tombolAvatar.Click += (_, _) => TampilkanUbahProfil();
        _toolTip.SetToolTip(tombolAvatar, "Klik untuk ubah nama panggilan dan avatar");

        panelAksi.Controls.Add(pilBintang);
        panelAksi.Controls.Add(tombolCara);
        panelAksi.Controls.Add(tombolAvatar);

        bar.Controls.Add(labelSapaan);
        bar.Controls.Add(labelSubjudul);
        bar.Controls.Add(panelAksi);

        bar.Resize += (_, _) =>
        {
            panelAksi.Location = new Point(Math.Max(0, bar.ClientSize.Width - panelAksi.Width), 4);
        };

        return (labelSapaan, tombolAvatar, bar);
    }

    private Control BuatKolomKiri(int levelTerbuka, int[] bintangPerLevel)
    {
        var kolom = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 20, 0),
        };
        kolom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        kolom.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
        kolom.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));

        var infoAktif = DaftarLevel[levelTerbuka - 1];
        int bintangAktif = bintangPerLevel[levelTerbuka - 1];

        kolom.Controls.Add(BuatKartuLanjutkan(infoAktif.Nomor, infoAktif.JudulPenuh, infoAktif.Ringkasan, bintangAktif), 0, 0);
        kolom.Controls.Add(BuatKartuRingkasanLevel(levelTerbuka, bintangPerLevel), 0, 1);

        return kolom;
    }

    private PanelBulat BuatKartuLanjutkan(int nomorLevel, string judul, string ringkasan, int bintang)
    {
        var kartu = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 16,
            WarnaIsi = TemaAplikasi.AccentTint,
            WarnaTepi = TemaAplikasi.AccentBorder,
            Padding = new Padding(22, 18, 22, 18),
            Margin = new Padding(0, 0, 0, 14),
        };

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));

        // Baris 0: Badge PROGRES TERAKHIR + Level X
        var barisAtas = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var badge = new PanelBulat
        {
            RadiusSudut = 999,
            WarnaIsi = TemaAplikasi.BgSurface,
            WarnaTepi = TemaAplikasi.AccentBorder,
            Size = new Size(224, 30),
            Location = new Point(0, 2),
        };
        badge.Controls.Add(new Label
        {
            Text = "PROGRES TERAKHIR",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.AccentPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
        });
        var labelLevel = new Label
        {
            Text = $"Level {nomorLevel}",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.AccentPrimary,
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
        };
        barisAtas.Controls.Add(badge);
        barisAtas.Controls.Add(labelLevel);
        barisAtas.Resize += (_, _) => labelLevel.Location = new Point(barisAtas.Width - labelLevel.Width, 2);

        // Baris 1: Judul level aktif
        var labelJudul = new Label
        {
            Text = judul,
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        };

        // Baris 2: Ringkasan
        var labelRingkasan = new Label
        {
            Text = ringkasan,
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextSecondary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
        };

        // Baris 3: Label kemajuan + bilah progres
        var panelProgres = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var labelKiri = new Label
        {
            Text = "Kemajuan level",
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextSecondary,
            AutoSize = true,
            Location = new Point(0, 0),
        };
        var labelKanan = new Label
        {
            Text = $"{bintang} / 3 Bintang",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.AccentPrimary,
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
        };
        var bilah = new BilahProgres
        {
            Rasio = bintang / 3F,
            Height = 10,
            Dock = DockStyle.Bottom,
        };
        panelProgres.Controls.Add(labelKiri);
        panelProgres.Controls.Add(labelKanan);
        panelProgres.Controls.Add(bilah);
        panelProgres.Resize += (_, _) => labelKanan.Location = new Point(panelProgres.Width - labelKanan.Width, 0);

        // Baris 4: Tombol utama tunggal (Primary CTA)
        var tombolLanjut = new TombolPil
        {
            Text = $"Lanjutkan Level {nomorLevel}",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 6, 0, 0),
            WarnaLatar = TemaAplikasi.AccentPrimary,
            WarnaHover = TemaAplikasi.AccentPrimaryHover,
            WarnaTeks = TemaAplikasi.AccentOnPrimary,
        };
        tombolLanjut.Click += (_, _) => _saatMulaiLevel(nomorLevel);

        tata.Controls.Add(barisAtas, 0, 0);
        tata.Controls.Add(labelJudul, 0, 1);
        tata.Controls.Add(labelRingkasan, 0, 2);
        tata.Controls.Add(panelProgres, 0, 3);
        tata.Controls.Add(tombolLanjut, 0, 4);

        kartu.Controls.Add(tata);
        return kartu;
    }

    private PanelBulat BuatKartuRingkasanLevel(int levelTerbuka, int[] bintangPerLevel)
    {
        var kartu = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 16,
            WarnaIsi = TemaAplikasi.BgSurface,
            WarnaTepi = TemaAplikasi.BorderHairline,
            Padding = new Padding(22, 18, 22, 16),
            Margin = new Padding(0),
        };

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));

        // Header
        var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var labelJudul = new Label
        {
            Text = "Ringkasan Level",
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            AutoSize = true,
            Location = new Point(0, 2),
        };
        var labelTerbuka = new Label
        {
            Text = $"{levelTerbuka} / {DaftarLevel.Length} Terbuka",
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextMuted,
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
        };
        header.Controls.Add(labelJudul);
        header.Controls.Add(labelTerbuka);
        header.Resize += (_, _) => labelTerbuka.Location = new Point(header.Width - labelTerbuka.Width, 3);
        tata.Controls.Add(header, 0, 0);

        // 3 baris level dengan pembatas 1px halus (tanpa kotak-dalam-kotak)
        for (int i = 0; i < DaftarLevel.Length; i++)
        {
            var level = DaftarLevel[i];
            bool terbuka = level.Nomor <= levelTerbuka;
            int bintang = bintangPerLevel[i];

            var baris = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Cursor = terbuka ? Cursors.Hand : Cursors.Default,
            };

            if (i < DaftarLevel.Length - 1)
            {
                baris.Paint += (s, e) =>
                {
                    if (s is Panel p)
                    {
                        using var pen = new Pen(TemaAplikasi.BorderHairline, 1F);
                        e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
                    }
                };
            }

            var labelNama = new Label
            {
                Text = $"Level {level.Nomor} \u00B7 {level.NamaPendek}",
                Font = new Font("Segoe UI", 14F, terbuka ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = terbuka ? TemaAplikasi.TextPrimary : TemaAplikasi.TextMuted,
                AutoSize = true,
                Cursor = terbuka ? Cursors.Hand : Cursors.Default,
            };

            string teksKanan = terbuka
                ? new string('\u2605', bintang) + new string('\u2606', 3 - bintang)
                : "Terkunci";

            var labelStatus = new Label
            {
                Text = teksKanan,
                Font = new Font("Segoe UI", 14F, terbuka ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = terbuka ? TemaAplikasi.StatusStar : TemaAplikasi.TextMuted,
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = terbuka ? Cursors.Hand : Cursors.Default,
            };

            baris.Controls.Add(labelNama);
            baris.Controls.Add(labelStatus);
            baris.Resize += (_, _) =>
            {
                int yMid = Math.Max(0, (baris.Height - labelNama.Height) / 2);
                labelNama.Location = new Point(0, yMid);
                labelStatus.Location = new Point(baris.Width - labelStatus.Width, yMid);
            };

            if (terbuka)
            {
                int nomorTerpilih = level.Nomor;
                EventHandler buka = (_, _) => _saatMulaiLevel(nomorTerpilih);
                baris.Click += buka;
                labelNama.Click += buka;
                labelStatus.Click += buka;
            }

            tata.Controls.Add(baris, 0, i + 1);
        }

        // Catatan simpan otomatis
        var labelAutoSave = new Label
        {
            Text = "Progres tersimpan otomatis di perangkat.",
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
        };
        tata.Controls.Add(labelAutoSave, 0, 4);

        kartu.Controls.Add(tata);
        return kartu;
    }

    private Control BuatKolomKanan(int levelTerbuka)
    {
        var kolom = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
        };
        kolom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        kolom.RowStyles.Add(new RowStyle(SizeType.Absolute, 126F));
        kolom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        kolom.Controls.Add(BuatBagianKategoriMotif(), 0, 0);
        kolom.Controls.Add(BuatBagianAlurBelajar(levelTerbuka), 0, 1);

        return kolom;
    }

    private Control BuatBagianKategoriMotif()
    {
        var bagian = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 14),
        };
        bagian.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        bagian.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        bagian.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        bagian.Controls.Add(BuatHeaderBagian("Kategori Motif", "3 Jenis Ragam Hias"), 0, 0);

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        grid.Controls.Add(
            BuatKartuKategori("flora", "Flora", "Bunga & Daun", TemaAplikasi.MotifFloraBg, TemaAplikasi.MotifFloraBorder, TemaAplikasi.MotifFloraAccent, new Padding(0, 0, 10, 0)),
            0, 0);
        grid.Controls.Add(
            BuatKartuKategori("fauna", "Fauna", "Burung & Hewan", TemaAplikasi.MotifFaunaBg, TemaAplikasi.MotifFaunaBorder, TemaAplikasi.MotifFaunaAccent, new Padding(5, 0, 5, 0)),
            1, 0);
        grid.Controls.Add(
            BuatKartuKategori("geometris", "Geometris", "Pola & Garis", TemaAplikasi.MotifGeoBg, TemaAplikasi.MotifGeoBorder, TemaAplikasi.MotifGeoAccent, new Padding(10, 0, 0, 0)),
            2, 0);

        bagian.Controls.Add(grid, 0, 1);
        return bagian;
    }

    private PanelBulat BuatKartuKategori(
        string kode,
        string judul,
        string subjudul,
        Color warnaBg,
        Color warnaBorder,
        Color warnaAksen,
        Padding margin)
    {
        var kartu = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 14,
            WarnaIsi = warnaBg,
            WarnaHover = ControlPaint.Dark(warnaBg, 0.03F),
            WarnaTepi = warnaBorder,
            Margin = margin,
            Cursor = Cursors.Hand,
        };

        var ikon = new LingkaranIkon
        {
            Size = new Size(40, 40),
            WarnaLatar = warnaAksen,
            WarnaSimbol = Color.White,
            KodeMotif = kode,
            Cursor = Cursors.Hand,
        };

        var labelJudul = new Label
        {
            Text = judul,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            AutoSize = true,
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand,
        };

        var labelSub = new Label
        {
            Text = subjudul,
            Font = new Font("Segoe UI", 14F),
            ForeColor = warnaAksen,
            AutoSize = true,
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand,
        };

        kartu.Controls.Add(ikon);
        kartu.Controls.Add(labelJudul);
        kartu.Controls.Add(labelSub);

        kartu.Resize += (_, _) =>
        {
            ikon.Location = new Point(12, Math.Max(0, (kartu.Height - ikon.Height) / 2));
            int xTeks = ikon.Right + 10;
            int totalH = labelJudul.Height + labelSub.Height - 2;
            int yTeks = Math.Max(6, (kartu.Height - totalH) / 2);
            labelJudul.Location = new Point(xTeks, yTeks);
            labelSub.Location = new Point(xTeks, yTeks + labelJudul.Height - 2);
        };

        EventHandler klik = (_, _) => _saatPilihKategori(kode);
        kartu.Click += klik;
        ikon.Click += klik;
        labelJudul.Click += klik;
        labelSub.Click += klik;

        return kartu;
    }

    private Control BuatBagianAlurBelajar(int levelTerbuka)
    {
        var bagian = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
        };
        bagian.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        bagian.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        bagian.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        bagian.Controls.Add(BuatHeaderBagian("Alur Belajar", "Ikuti langkah berurutan"), 0, 0);

        var daftar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
        };
        daftar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (int i = 0; i < 4; i++)
        {
            daftar.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        }

        bool materiSelesai = string.Equals(_penyimpanan.Muat(KunciMateriSelesai), "true", StringComparison.OrdinalIgnoreCase);

        daftar.Controls.Add(
            BuatKartuLangkah(
                simbol: materiSelesai ? "\u2713" : "1",
                judul: "Materi Ragam Hias",
                deskripsi: "Pelajari jenis motif dan 3 kaidah penyusunan.",
                teksStatus: materiSelesai ? "Selesai" : "Buka",
                gaya: materiSelesai ? GayaLangkah.Selesai : GayaLangkah.Normal,
                aksi: () => _saatPilihLangkah("materi"),
                marginBawah: 10),
            0, 0);

        daftar.Controls.Add(
            BuatKartuLangkah(
                simbol: "2",
                judul: "Kenali Motif \u00B7 Kartu Kilat",
                deskripsi: "Latih tebak motif flora, fauna, dan geometris.",
                teksStatus: "Aktif",
                gaya: GayaLangkah.Aktif,
                aksi: () => _saatPilihLangkah("kenali"),
                marginBawah: 10),
            0, 1);

        daftar.Controls.Add(
            BuatKartuLangkah(
                simbol: "3",
                judul: "Susun & Putar Motif",
                deskripsi: "Susun dan putar potongan motif pada petak.",
                teksStatus: "Buka",
                gaya: GayaLangkah.Normal,
                aksi: () => _saatMulaiLevel(levelTerbuka),
                marginBawah: 10),
            0, 2);

        daftar.Controls.Add(
            BuatKartuLangkah(
                simbol: "4",
                judul: "Latihan Soal \u00B7 Kuis",
                deskripsi: "Uji pemahaman lewat kuis dan menjodohkan.",
                teksStatus: "Buka",
                gaya: GayaLangkah.Normal,
                aksi: _saatBukaLatihan,
                marginBawah: 0),
            0, 3);

        bagian.Controls.Add(daftar, 0, 1);
        return bagian;
    }

    private enum GayaLangkah
    {
        Normal,
        Aktif,
        Selesai,
    }

    private static PanelBulat BuatKartuLangkah(
        string simbol,
        string judul,
        string deskripsi,
        string teksStatus,
        GayaLangkah gaya,
        Action aksi,
        int marginBawah)
    {
        Color warnaTepi = gaya == GayaLangkah.Aktif ? TemaAplikasi.AccentBorder : TemaAplikasi.BorderHairline;
        Color warnaLatarNomor = gaya switch
        {
            GayaLangkah.Selesai => TemaAplikasi.StatusDoneBg,
            GayaLangkah.Aktif => TemaAplikasi.AccentTint,
            _ => TemaAplikasi.BgSubtle,
        };
        Color warnaTeksNomor = gaya switch
        {
            GayaLangkah.Selesai => TemaAplikasi.StatusDoneText,
            GayaLangkah.Aktif => TemaAplikasi.AccentPrimary,
            _ => TemaAplikasi.TextPrimary,
        };

        var kartu = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 14,
            WarnaIsi = TemaAplikasi.BgSurface,
            WarnaHover = TemaAplikasi.BgCanvas,
            WarnaTepi = warnaTepi,
            LebarTepi = gaya == GayaLangkah.Aktif ? 1.5F : 1F,
            Margin = new Padding(0, 0, 0, marginBawah),
            Cursor = Cursors.Hand,
        };

        var lencanaNomor = new LingkaranIkon
        {
            Size = new Size(40, 40),
            Text = simbol,
            WarnaLatar = warnaLatarNomor,
            WarnaSimbol = warnaTeksNomor,
            Cursor = Cursors.Hand,
        };

        var labelJudul = new Label
        {
            Text = judul,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            AutoSize = true,
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand,
        };

        var labelDeskripsi = new Label
        {
            Text = deskripsi,
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextSecondary,
            AutoSize = true,
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand,
        };

        var pilStatus = new PanelBulat
        {
            RadiusSudut = 999,
            Size = new Size(96, 34),
            WarnaIsi = warnaLatarNomor,
            WarnaTepi = Color.Transparent,
            LebarTepi = 0F,
            Cursor = Cursors.Hand,
        };
        var labelPil = new Label
        {
            Text = teksStatus,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = warnaTeksNomor,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand,
        };
        pilStatus.Controls.Add(labelPil);

        var tombolPutar = new LingkaranIkon
        {
            Size = new Size(38, 38),
            GambarPanahPutar = true,
            WarnaLatar = gaya == GayaLangkah.Aktif ? TemaAplikasi.AccentTint : TemaAplikasi.BgSubtle,
            WarnaTepi = gaya == GayaLangkah.Aktif ? TemaAplikasi.AccentPrimary : TemaAplikasi.BorderStrong,
            WarnaSimbol = gaya == GayaLangkah.Aktif ? TemaAplikasi.AccentPrimary : TemaAplikasi.TextPrimary,
            Cursor = Cursors.Hand,
        };

        kartu.Controls.Add(lencanaNomor);
        kartu.Controls.Add(labelJudul);
        kartu.Controls.Add(labelDeskripsi);
        kartu.Controls.Add(pilStatus);
        kartu.Controls.Add(tombolPutar);

        kartu.Resize += (_, _) =>
        {
            lencanaNomor.Location = new Point(16, Math.Max(0, (kartu.Height - lencanaNomor.Height) / 2));

            tombolPutar.Location = new Point(kartu.Width - tombolPutar.Width - 16, Math.Max(0, (kartu.Height - tombolPutar.Height) / 2));
            pilStatus.Location = new Point(tombolPutar.Left - pilStatus.Width - 10, Math.Max(0, (kartu.Height - pilStatus.Height) / 2));

            int xTeks = lencanaNomor.Right + 14;
            int totalH = labelJudul.Height + labelDeskripsi.Height;
            int yTeks = Math.Max(6, (kartu.Height - totalH) / 2);
            labelJudul.Location = new Point(xTeks, yTeks);
            labelDeskripsi.Location = new Point(xTeks, yTeks + labelJudul.Height);
        };

        EventHandler klik = (_, _) => aksi();
        kartu.Click += klik;
        lencanaNomor.Click += klik;
        labelJudul.Click += klik;
        labelDeskripsi.Click += klik;
        pilStatus.Click += klik;
        labelPil.Click += klik;
        tombolPutar.Click += klik;

        return kartu;
    }

    private static Panel BuatHeaderBagian(string judul, string kanan)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var labelKiri = new Label
        {
            Text = judul,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            AutoSize = true,
            Location = new Point(0, 0),
        };
        var labelKanan = new Label
        {
            Text = kanan,
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextMuted,
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
        };
        panel.Controls.Add(labelKiri);
        panel.Controls.Add(labelKanan);
        panel.Resize += (_, _) => labelKanan.Location = new Point(panel.Width - labelKanan.Width, 2);
        return panel;
    }

    private void TampilkanUbahProfil()
    {
        string kandidatAvatar = _avatarTerpilih;

        using var dialog = new Form
        {
            Text = "Ubah Profil Pemain",
            ClientSize = new Size(540, 460),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            Font = new Font("Segoe UI", 14F),
            BackColor = TemaAplikasi.BgCanvas,
        };

        var labelJudul = new Label
        {
            Text = "Profil Pemain",
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            AutoSize = true,
            Location = new Point(28, 20),
        };

        var labelNama = new Label
        {
            Text = "Nama Panggilan",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextSecondary,
            AutoSize = true,
            Location = new Point(28, 70),
        };

        var inputNama = new TextBox
        {
            Text = _namaPanggilan,
            PlaceholderText = "Tulis nama panggilanmu...",
            Font = new Font("Segoe UI", 14F),
            Location = new Point(28, 102),
            Width = 484,
            MaxLength = 24,
        };

        var labelAvatar = new Label
        {
            Text = "Pilih Avatar",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextSecondary,
            AutoSize = true,
            Location = new Point(28, 154),
        };

        var kartuAvatar = new List<(string Kode, PanelBulat Kartu)>();

        void PerbaruiSorotan()
        {
            foreach (var (kode, kartu) in kartuAvatar)
            {
                bool aktif = string.Equals(kode, kandidatAvatar, StringComparison.Ordinal);
                kartu.WarnaIsi = aktif ? TemaAplikasi.AccentTint : TemaAplikasi.BgSurface;
                kartu.WarnaTepi = aktif ? TemaAplikasi.AccentPrimary : TemaAplikasi.BorderHairline;
                kartu.LebarTepi = aktif ? 2F : 1F;
                kartu.Invalidate();
            }
        }

        for (int i = 0; i < DaftarAvatar.Length; i++)
        {
            var (kode, nama, sub) = DaftarAvatar[i];
            int kol = i % 2;
            int bar = i / 2;

            var kartu = new PanelBulat
            {
                RadiusSudut = 12,
                Size = new Size(234, 78),
                Location = new Point(28 + kol * 250, 190 + bar * 92),
                Cursor = Cursors.Hand,
            };

            var ikon = new LingkaranIkon
            {
                Size = new Size(40, 40),
                Location = new Point(12, 19),
                WarnaLatar = TemaAplikasi.AccentTint,
                WarnaTepi = TemaAplikasi.AccentBorder,
                WarnaSimbol = TemaAplikasi.AccentPrimary,
                KodeMotif = kode,
                Cursor = Cursors.Hand,
            };

            var lblNama = new Label
            {
                Text = nama,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = TemaAplikasi.TextPrimary,
                AutoSize = true,
                Location = new Point(62, 12),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
            };

            var lblSub = new Label
            {
                Text = sub,
                Font = new Font("Segoe UI", 14F),
                ForeColor = TemaAplikasi.TextMuted,
                AutoSize = true,
                Location = new Point(62, 38),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
            };

            kartu.Controls.Add(ikon);
            kartu.Controls.Add(lblNama);
            kartu.Controls.Add(lblSub);

            EventHandler pilih = (_, _) =>
            {
                kandidatAvatar = kode;
                PerbaruiSorotan();
            };
            kartu.Click += pilih;
            ikon.Click += pilih;
            lblNama.Click += pilih;
            lblSub.Click += pilih;

            kartuAvatar.Add((kode, kartu));
            dialog.Controls.Add(kartu);
        }

        PerbaruiSorotan();

        var tombolBatal = new TombolPil
        {
            Text = "Batal",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Size = new Size(130, 46),
            Location = new Point(216, 392),
            WarnaLatar = TemaAplikasi.BgSurface,
            WarnaHover = TemaAplikasi.BgSubtle,
            WarnaTeks = TemaAplikasi.TextPrimary,
            WarnaTepi = TemaAplikasi.BorderHairline,
            LebarTepi = 1F,
        };
        tombolBatal.Click += (_, _) => dialog.DialogResult = DialogResult.Cancel;

        var tombolSimpan = new TombolPil
        {
            Text = "Simpan Profil",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Size = new Size(156, 46),
            Location = new Point(356, 392),
            WarnaLatar = TemaAplikasi.AccentPrimary,
            WarnaHover = TemaAplikasi.AccentPrimaryHover,
            WarnaTeks = TemaAplikasi.AccentOnPrimary,
        };
        tombolSimpan.Click += (_, _) =>
        {
            _namaPanggilan = inputNama.Text.Trim();
            _avatarTerpilih = kandidatAvatar;
            _penyimpanan.Simpan(KunciNama, _namaPanggilan);
            _penyimpanan.Simpan(KunciAvatar, _avatarTerpilih);

            _labelSapaan.Text = FormatSapaan(_namaPanggilan);
            _tombolAvatar.KodeAvatar = _avatarTerpilih;
            dialog.DialogResult = DialogResult.OK;
        };

        dialog.Controls.Add(labelJudul);
        dialog.Controls.Add(labelNama);
        dialog.Controls.Add(inputNama);
        dialog.Controls.Add(labelAvatar);
        dialog.Controls.Add(tombolBatal);
        dialog.Controls.Add(tombolSimpan);
        dialog.ShowDialog(this);
    }

    private void TampilkanCaraBermain()
    {
        using var dialog = new Form
        {
            Text = "Cara Bermain \u2014 Susun Ragam Hias",
            ClientSize = new Size(760, 520),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            Font = new Font("Segoe UI", 14F),
            BackColor = TemaAplikasi.BgCanvas,
        };

        var labelJudul = new Label
        {
            Text = "Cara Bermain",
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            AutoSize = true,
            Location = new Point(28, 22),
        };

        var isiPanduan = new Label
        {
            Text =
                "1. Klik ikon avatar di kanan atas untuk mengatur nama panggilan dan avatar.\n\n" +
                "2. Pelajari materi serta kenali motif (Flora, Fauna, Geometris) dan kaidahnya.\n\n" +
                "3. Di layar menyusun: klik motif yang dipilih, lalu klik petak pada bidang susunan.\n" +
                "   Gunakan tombol Putar untuk mengubah arah motif (tanpa drag & drop).\n\n" +
                "4. Tebak lebih dulu apakah susunanmu sudah sesuai kaidah, lalu tekan Periksa\n" +
                "   untuk melihat hasil dan bagian yang masih meleset.\n\n" +
                "5. Kerjakan Latihan Soal untuk menguji pemahaman dan mengumpulkan bintang.",
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextPrimary,
            Location = new Point(28, 74),
            Size = new Size(704, 360),
        };

        var tombolTutup = new TombolPil
        {
            Text = "Mengerti, Tutup",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Size = new Size(200, 48),
            Location = new Point(532, 448),
            WarnaLatar = TemaAplikasi.AccentPrimary,
            WarnaHover = TemaAplikasi.AccentPrimaryHover,
            WarnaTeks = TemaAplikasi.AccentOnPrimary,
        };
        tombolTutup.Click += (_, _) => dialog.Close();

        dialog.Controls.Add(labelJudul);
        dialog.Controls.Add(isiPanduan);
        dialog.Controls.Add(tombolTutup);
        dialog.ShowDialog(this);
    }

    private int MuatAngka(string kunci, int nilaiBawaan)
    {
        string? mentah = _penyimpanan.Muat(kunci);
        return int.TryParse(mentah, out int hasil) ? hasil : nilaiBawaan;
    }

    private static string FormatSapaan(string nama) =>
        string.IsNullOrWhiteSpace(nama) ? "Halo, Pelajar!" : $"Halo, {nama}!";
}
