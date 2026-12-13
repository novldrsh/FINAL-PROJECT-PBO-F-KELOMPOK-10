using System.Drawing.Drawing2D;
using Aplikasi.Komponen;
using Logika;

namespace Aplikasi.Layar;

/// <summary>
/// Layar permainan utama Jalur A: menyusun motif pada papan 4x6 sesuai kaidah,
/// memeriksa susunan, lalu menebak jenis motif (Flora, Fauna, atau Geometris).
/// </summary>
public class LayarSusun : UserControl
{
    private readonly IPenyimpanan _penyimpanan;
    private readonly Action _saatKembaliPilihLevel;
    private readonly Action<int, int, int> _saatLevelSelesai;

    private readonly Level _level;
    private readonly InfoLevelSusun _info;

    private int _indeksSoal;
    private Potongan _potonganAktif;
    private string? _tebakanDipilih;

    private readonly Label _labelBadgeSoal;
    private readonly Label _labelSkor;
    private readonly Label _labelLangkah;
    private readonly Label _labelInstruksi;
    private readonly PapanSusunKontrol _papan;
    private readonly FlowLayoutPanel _daftarPalet;
    private readonly TombolPil _tombolPutar;
    private readonly PanelBulat _bannerUmpanBalik;
    private readonly Label _labelUmpanBalik;
    private readonly List<(string Jenis, TombolPil Tombol)> _tombolTebak = [];
    private readonly TombolPil _tombolLanjut;

    private PaketTantangan PaketAktif => _info.Paket[_indeksSoal];
    private Tantangan TantanganAktif => PaketAktif.Tantangan;

    public LayarSusun(
        int nomorLevel,
        IPenyimpanan penyimpanan,
        Action saatKembaliPilihLevel,
        Action<int, int, int> saatLevelSelesai)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        ArgumentNullException.ThrowIfNull(saatKembaliPilihLevel);
        ArgumentNullException.ThrowIfNull(saatLevelSelesai);

        _penyimpanan = penyimpanan;
        _saatKembaliPilihLevel = saatKembaliPilihLevel;
        _saatLevelSelesai = saatLevelSelesai;

        // Buat sesi level dari BankTantangan lalu langganan event skor dan selesai (pola Observer).
        (_level, _info) = BankTantangan.BuatSesi(nomorLevel, _penyimpanan);
        _level.SkorBerubah += SaatSkorBerubah;
        _level.LevelSelesai += SaatLevelSelesai;

        _potonganAktif = new Potongan(PaketAktif.PilihanMotif[0], 0);

        DoubleBuffered = true;
        BackColor = TemaAplikasi.BgCanvas;
        Font = new Font("Segoe UI", 14F);
        Padding = new Padding(28, 16, 28, 16);

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));

        // Baris 0: Top Bar
        (_labelBadgeSoal, _labelSkor, _labelLangkah, var topBar) = BuatTopBar();
        tata.Controls.Add(topBar, 0, 0);

        // Baris 1: Workspace 60% Papan | 40% Palet
        var workspace = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 8, 0, 8),
        };
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        (_labelInstruksi, _papan, var kartuPapan) = BuatKartuPapan();
        (_daftarPalet, _tombolPutar, var kartuPalet) = BuatKartuPalet();
        workspace.Controls.Add(kartuPapan, 0, 0);
        workspace.Controls.Add(kartuPalet, 1, 0);
        tata.Controls.Add(workspace, 0, 1);

        // Baris 2: Banner Umpan Balik
        (_bannerUmpanBalik, _labelUmpanBalik) = BuatBannerUmpanBalik();
        tata.Controls.Add(_bannerUmpanBalik, 0, 2);

        // Baris 3: Tahap 2 Tebak Jenis Motif
        (_tombolLanjut, var barTebak) = BuatBarTebakJenis();
        tata.Controls.Add(barTebak, 0, 3);

        Controls.Add(tata);
        MuatSoalAktif();
    }

    protected override void Dispose(bool disposing)
    {
        // Lepas langganan event dari Level agar layar yang sudah ditutup tidak dipanggil lagi.
        if (disposing)
        {
            _level.SkorBerubah -= SaatSkorBerubah;
            _level.LevelSelesai -= SaatLevelSelesai;
        }

        base.Dispose(disposing);
    }

    private (Label, Label, Label, Panel) BuatTopBar()
    {
        var bar = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

        var tombolKembali = new TombolPil
        {
            Text = "\u2039 Pilih Level",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Size = new Size(148, 42),
            Location = new Point(0, 4),
            WarnaLatar = TemaAplikasi.BgSurface,
            WarnaHover = TemaAplikasi.BgSubtle,
            WarnaTeks = TemaAplikasi.TextPrimary,
            WarnaTepi = TemaAplikasi.BorderStrong,
            LebarTepi = 1F,
        };
        tombolKembali.Click += (_, _) => _saatKembaliPilihLevel();

        var badgePanel = new PanelBulat
        {
            RadiusSudut = 999,
            WarnaIsi = TemaAplikasi.AccentTint,
            WarnaTepi = TemaAplikasi.AccentBorder,
            Size = new Size(396, 42),
            Location = new Point(160, 4),
        };
        var labelBadge = new Label
        {
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.AccentPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
        };
        badgePanel.Controls.Add(labelBadge);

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
            RadiusSudut = 999,
            WarnaIsi = TemaAplikasi.BgSurface,
            WarnaTepi = TemaAplikasi.BorderHairline,
            Size = new Size(134, 42),
            Margin = new Padding(0, 4, 10, 0),
        };
        var labelSkor = new Label
        {
            Text = "Skor: 0",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
        };
        pilSkor.Controls.Add(labelSkor);

        var pilLangkah = new PanelBulat
        {
            RadiusSudut = 999,
            WarnaIsi = TemaAplikasi.BgSurface,
            WarnaTepi = TemaAplikasi.BorderHairline,
            Size = new Size(156, 42),
            Margin = new Padding(0, 4, 0, 0),
        };
        var labelLangkah = new Label
        {
            Text = "Langkah: 0",
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextSecondary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
        };
        pilLangkah.Controls.Add(labelLangkah);

        kanan.Controls.Add(pilSkor);
        kanan.Controls.Add(pilLangkah);

        bar.Controls.Add(tombolKembali);
        bar.Controls.Add(badgePanel);
        bar.Controls.Add(kanan);
        bar.Resize += (_, _) =>
        {
            kanan.Location = new Point(Math.Max(510, bar.ClientSize.Width - kanan.Width), 0);
        };

        return (labelBadge, labelSkor, labelLangkah, bar);
    }

    private (Label, PapanSusunKontrol, PanelBulat) BuatKartuPapan()
    {
        var kartu = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 16,
            WarnaIsi = TemaAplikasi.BgSurface,
            WarnaTepi = TemaAplikasi.BorderHairline,
            Padding = new Padding(20, 14, 20, 14),
            Margin = new Padding(0, 0, 10, 0),
        };

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var labelInstruksi = new Label
        {
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        };

        var papan = new PapanSusunKontrol
        {
            Dock = DockStyle.Fill,
            TampilkanGarisTengah = _info.Nomor is 2 or 3,
        };
        papan.PetakDiklik += SaatPetakDiklik;

        tata.Controls.Add(labelInstruksi, 0, 0);
        tata.Controls.Add(papan, 0, 1);
        kartu.Controls.Add(tata);
        return (labelInstruksi, papan, kartu);
    }

    private (FlowLayoutPanel, TombolPil, PanelBulat) BuatKartuPalet()
    {
        var kartu = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 16,
            WarnaIsi = TemaAplikasi.BgSurface,
            WarnaTepi = TemaAplikasi.BorderHairline,
            Padding = new Padding(18, 14, 18, 14),
            Margin = new Padding(10, 0, 0, 0),
        };

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));

        tata.Controls.Add(new Label
        {
            Text = "Pilihan Motif",
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 0);

        tata.Controls.Add(new Label
        {
            Text = "Klik motif, lalu klik kotak di papan.",
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextSecondary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
        }, 0, 1);

        var daftarPalet = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 6, 0, 6),
        };
        daftarPalet.Resize += (_, _) =>
        {
            int w = Math.Max(180, daftarPalet.ClientSize.Width - 6);
            foreach (Control c in daftarPalet.Controls)
                c.Width = w;
        };

        var tombolPutar = new TombolPil
        {
            Text = "Putar 90\u00B0 (0\u00B0)",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 4),
            WarnaLatar = TemaAplikasi.BgSurface,
            WarnaHover = TemaAplikasi.BgSubtle,
            WarnaTeks = TemaAplikasi.TextPrimary,
            WarnaTepi = TemaAplikasi.BorderStrong,
            LebarTepi = 1F,
        };
        tombolPutar.Click += (_, _) =>
        {
            _potonganAktif.Putar();
            PerbaruiTeksPutar();
            BangunDaftarPalet();
        };

        var tombolCek = new TombolPil
        {
            Text = "Cek Jawaban",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 0),
            WarnaLatar = TemaAplikasi.AccentPrimary,
            WarnaHover = TemaAplikasi.AccentPrimaryHover,
            WarnaTeks = TemaAplikasi.AccentOnPrimary,
        };
        tombolCek.Click += (_, _) =>
        {
            // Minta Tantangan memeriksa susunan lewat IKaidah lalu tampilkan pesan hasilnya.
            var hasil = TantanganAktif.Periksa();
            TampilkanUmpanBalik(hasil.Berhasil, hasil.Pesan);
            PerbaruiStatusTebakan();
        };

        tata.Controls.Add(daftarPalet, 0, 2);
        tata.Controls.Add(tombolPutar, 0, 3);
        tata.Controls.Add(tombolCek, 0, 4);
        kartu.Controls.Add(tata);
        return (daftarPalet, tombolPutar, kartu);
    }

    private static (PanelBulat, Label) BuatBannerUmpanBalik()
    {
        var banner = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 12,
            WarnaIsi = TemaAplikasi.BgSubtle,
            WarnaTepi = TemaAplikasi.BorderHairline,
            Padding = new Padding(16, 4, 16, 4),
            Margin = new Padding(0, 2, 0, 6),
        };
        var label = new Label
        {
            Text = "Pilih motif di kanan, lalu klik petak di papan. Klik petak terisi untuk mengangkatnya.",
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextSecondary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };
        banner.Controls.Add(label);
        return (banner, label);
    }

    private (TombolPil, PanelBulat) BuatBarTebakJenis()
    {
        var bar = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 14,
            WarnaIsi = TemaAplikasi.BgSurface,
            WarnaTepi = TemaAplikasi.BorderHairline,
            Padding = new Padding(16, 8, 16, 8),
        };

        var kiri = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Location = new Point(16, 10),
        };

        kiri.Controls.Add(new Label
        {
            Text = "Termasuk jenis apakah motif ini?",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            AutoSize = true,
            Margin = new Padding(0, 8, 12, 0),
            BackColor = Color.Transparent,
        });

        string[] labelPilihan = ["A. Flora", "B. Fauna", "C. Geometris"];
        for (int i = 0; i < Tantangan.PilihanJenis.Count; i++)
        {
            string jenis = Tantangan.PilihanJenis[i];
            var (bg, tepi, teks) = jenis switch
            {
                "Flora" => (TemaAplikasi.MotifFloraBg, TemaAplikasi.MotifFloraBorder, TemaAplikasi.MotifFloraAccent),
                "Fauna" => (TemaAplikasi.MotifFaunaBg, TemaAplikasi.MotifFaunaBorder, TemaAplikasi.MotifFaunaAccent),
                _ => (TemaAplikasi.MotifGeoBg, TemaAplikasi.MotifGeoBorder, TemaAplikasi.MotifGeoAccent),
            };

            var tombol = new TombolPil
            {
                Text = labelPilihan[i],
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Size = new Size(146, 40),
                Margin = new Padding(0, 2, 10, 0),
                WarnaLatar = bg,
                WarnaHover = bg,
                WarnaTeks = teks,
                WarnaTepi = tepi,
                LebarTepi = 1F,
            };
            tombol.Click += (_, _) => SaatTebakJenis(jenis);
            _tombolTebak.Add((jenis, tombol));
            kiri.Controls.Add(tombol);
        }

        var tombolLanjut = new TombolPil
        {
            Text = "Lanjut \u203A",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Size = new Size(146, 42),
            Enabled = false,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            WarnaLatar = TemaAplikasi.AccentPrimary,
            WarnaHover = TemaAplikasi.AccentPrimaryHover,
            WarnaTeks = TemaAplikasi.AccentOnPrimary,
        };
        tombolLanjut.Click += (_, _) => SaatKlikLanjut();

        bar.Controls.Add(kiri);
        bar.Controls.Add(tombolLanjut);
        bar.Resize += (_, _) =>
        {
            tombolLanjut.Location = new Point(Math.Max(0, bar.ClientSize.Width - tombolLanjut.Width - 16), 11);
        };

        return (tombolLanjut, bar);
    }

    private void MuatSoalAktif()
    {
        // Reset pilihan motif aktif dan sambungkan papan ke Susunan milik soal yang sedang dibuka.
        _tebakanDipilih = null;
        _potonganAktif = new Potongan(PaketAktif.PilihanMotif[0], 0);

        _labelBadgeSoal.Text = $"Level {_info.Nomor} \u00B7 {_info.Judul} \u2014 Soal {_indeksSoal + 1}/{_info.Paket.Count}";
        _labelSkor.Text = $"Skor: {_level.Skor}";
        _labelLangkah.Text = $"Langkah: {TantanganAktif.JumlahLangkah}";
        _labelInstruksi.Text = PaketAktif.Instruksi;

        _papan.SusunanAktif = TantanganAktif.BidangSusunan;
        _papan.Invalidate();

        PerbaruiTeksPutar();
        BangunDaftarPalet();
        TampilkanUmpanBalik(null, "Pilih motif di kanan, lalu klik kotak di papan. Klik kotak terisi untuk mengangkatnya.");
        PerbaruiStatusTebakan();
    }

    private void BangunDaftarPalet()
    {
        _daftarPalet.SuspendLayout();
        try
        {
            while (_daftarPalet.Controls.Count > 0)
            {
                var lama = _daftarPalet.Controls[0];
                _daftarPalet.Controls.RemoveAt(0);
                lama.Dispose();
            }

            int lebar = Math.Max(180, _daftarPalet.ClientSize.Width - 6);

            foreach (var motif in PaketAktif.PilihanMotif)
            {
                bool terpilih = motif.Nama == _potonganAktif.MotifDipakai.Nama;
                var kartu = new PanelBulat
                {
                    RadiusSudut = 12,
                    Size = new Size(lebar, 56),
                    Margin = new Padding(0, 0, 0, 8),
                    WarnaIsi = terpilih ? TemaAplikasi.AccentTint : TemaAplikasi.BgCanvas,
                    WarnaTepi = terpilih ? TemaAplikasi.AccentPrimary : TemaAplikasi.BorderHairline,
                    LebarTepi = terpilih ? 2F : 1F,
                    Cursor = Cursors.Hand,
                };

                var pratinjau = new PratinjauMotifKontrol
                {
                    Size = new Size(40, 40),
                    Location = new Point(10, 8),
                    MotifTampil = motif,
                    RotasiTampil = terpilih ? _potonganAktif.Rotasi : 0,
                    Terpilih = terpilih,
                    Cursor = Cursors.Hand,
                };

                var label = new Label
                {
                    Text = $"{motif.Nama} ({motif.JumlahPetak} petak)",
                    Font = new Font("Segoe UI", 14F, terpilih ? FontStyle.Bold : FontStyle.Regular),
                    ForeColor = TemaAplikasi.TextPrimary,
                    AutoSize = true,
                    Location = new Point(60, 14),
                    BackColor = Color.Transparent,
                    Cursor = Cursors.Hand,
                };

                EventHandler pilih = (_, _) =>
                {
                    _potonganAktif = new Potongan(motif, 0);
                    PerbaruiTeksPutar();
                    BangunDaftarPalet();
                };
                kartu.Click += pilih;
                pratinjau.Click += pilih;
                label.Click += pilih;

                kartu.Controls.Add(pratinjau);
                kartu.Controls.Add(label);
                _daftarPalet.Controls.Add(kartu);
            }
        }
        finally
        {
            _daftarPalet.ResumeLayout(true);
        }
    }

    private void SaatPetakDiklik(int baris, int kolom)
    {
        // Jika petak sudah terisi, angkat motif lama. Jika kosong, taruh salinan potongan aktif.
        var isiLama = TantanganAktif.BidangSusunan.AmbilPetak(baris, kolom);
        if (isiLama != null)
        {
            TantanganAktif.BidangSusunan.Angkat(baris, kolom);
            _papan.Invalidate();
            TampilkanUmpanBalik(null, $"Motif {isiLama.MotifDipakai.Nama} diangkat dari papan.");
            return;
        }

        // Buat instance Potongan baru agar putaran di palet tidak mengubah potongan yang sudah ditaruh.
        var potonganBaru = new Potongan(_potonganAktif.MotifDipakai, _potonganAktif.Rotasi);
        var hasil = TantanganAktif.Taruh(potonganBaru, baris, kolom);
        _labelLangkah.Text = $"Langkah: {TantanganAktif.JumlahLangkah}";
        _papan.Invalidate();
        TampilkanUmpanBalik(hasil.Berhasil ? null : false, hasil.Pesan);
    }

    private void SaatTebakJenis(string jenis)
    {
        _tebakanDipilih = jenis;
        var hasil = TantanganAktif.TebakJenis(jenis);
        TampilkanUmpanBalik(hasil.Berhasil, hasil.Pesan);
        PerbaruiStatusTebakan();
    }

    private void SaatKlikLanjut()
    {
        if (!TantanganAktif.Tuntas)
            return;

        if (_indeksSoal + 1 < _info.Paket.Count)
        {
            _indeksSoal++;
            MuatSoalAktif();
        }
        else
        {
            _saatLevelSelesai(_info.Nomor, _level.Skor, _info.Paket.Count);
        }
    }

    private void SaatSkorBerubah(object? sender, EventArgs e)
    {
        _labelSkor.Text = $"Skor: {_level.Skor}";
    }

    private void SaatLevelSelesai(object? sender, EventArgs e)
    {
        _tombolLanjut.Text = "Selesai \u203A";
        _tombolLanjut.Enabled = true;
    }

    private void PerbaruiTeksPutar()
    {
        _tombolPutar.Text = $"Putar 90\u00B0 ({_potonganAktif.Rotasi}\u00B0)";
    }

    private void PerbaruiStatusTebakan()
    {
        // Tahap tebak jenis motif baru dibuka setelah susunan papan dinyatakan benar.
        bool bisaTebak = TantanganAktif.SusunanBenar;
        foreach (var (jenis, tombol) in _tombolTebak)
        {
            tombol.Enabled = bisaTebak;
            bool aktif = bisaTebak && string.Equals(jenis, _tebakanDipilih, StringComparison.Ordinal);
            var (bg, tepi, aksen) = jenis switch
            {
                "Flora" => (TemaAplikasi.MotifFloraBg, TemaAplikasi.MotifFloraBorder, TemaAplikasi.MotifFloraAccent),
                "Fauna" => (TemaAplikasi.MotifFaunaBg, TemaAplikasi.MotifFaunaBorder, TemaAplikasi.MotifFaunaAccent),
                _ => (TemaAplikasi.MotifGeoBg, TemaAplikasi.MotifGeoBorder, TemaAplikasi.MotifGeoAccent),
            };
            tombol.WarnaLatar = aktif ? aksen : bg;
            tombol.WarnaHover = aktif ? aksen : bg;
            tombol.WarnaTeks = aktif ? TemaAplikasi.AccentOnPrimary : aksen;
            tombol.WarnaTepi = aktif ? aksen : tepi;
            tombol.Invalidate();
        }

        _tombolLanjut.Enabled = TantanganAktif.Tuntas;
        _tombolLanjut.Text = _indeksSoal + 1 >= _info.Paket.Count ? "Selesai \u203A" : "Lanjut \u203A";
    }

    private void TampilkanUmpanBalik(bool? berhasil, string pesan)
    {
        if (berhasil == true)
        {
            _bannerUmpanBalik.WarnaIsi = TemaAplikasi.StatusDoneBg;
            _bannerUmpanBalik.WarnaTepi = TemaAplikasi.TrackBBorder;
            _labelUmpanBalik.ForeColor = TemaAplikasi.StatusDoneText;
            _labelUmpanBalik.Text = $"\u2713  {pesan}";
        }
        else if (berhasil == false)
        {
            _bannerUmpanBalik.WarnaIsi = TemaAplikasi.StatusErrorBg;
            _bannerUmpanBalik.WarnaTepi = TemaAplikasi.StatusErrorBorder;
            _labelUmpanBalik.ForeColor = TemaAplikasi.StatusErrorText;
            _labelUmpanBalik.Text = pesan;
        }
        else
        {
            _bannerUmpanBalik.WarnaIsi = TemaAplikasi.BgSubtle;
            _bannerUmpanBalik.WarnaTepi = TemaAplikasi.BorderHairline;
            _labelUmpanBalik.ForeColor = TemaAplikasi.TextSecondary;
            _labelUmpanBalik.Text = pesan;
        }

        _bannerUmpanBalik.Invalidate();
    }

    private sealed class PratinjauMotifKontrol : Control
    {
        public Motif? MotifTampil { get; set; }
        public int RotasiTampil { get; set; }
        public bool Terpilih { get; set; }

        public PratinjauMotifKontrol()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
            using var path = TemaAplikasi.BuatJalurBulat(rect, 8F);
            using var fill = new SolidBrush(Terpilih ? TemaAplikasi.CellPlacedBg : TemaAplikasi.BgSubtle);
            using var pen = new Pen(Terpilih ? TemaAplikasi.CellPlacedBorder : TemaAplikasi.BorderHairline, 1F);
            e.Graphics.FillPath(fill, path);
            e.Graphics.DrawPath(pen, path);

            if (MotifTampil != null)
            {
                TemaAplikasi.GambarMotifTerputar(e.Graphics, MotifTampil.Nama, MotifTampil.Jenis, RotasiTampil, rect, TemaAplikasi.TextPrimary);
            }
        }
    }

    // Kontrol papan gambar kustom yang menggambar grid 4x6 dan memetakan klik ke baris dan kolom.
    private sealed class PapanSusunKontrol : Control
    {
        public Susunan? SusunanAktif { get; set; }
        public bool TampilkanGarisTengah { get; set; }
        public event Action<int, int>? PetakDiklik;

        private (int Baris, int Kolom)? _hover;

        public PapanSusunKontrol()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        // Menghitung ukuran sel dan posisi awal agar papan tetap terpusat saat ukuran jendela berubah.
        private (float StartX, float StartY, float LebarSel, float TinggiSel, float Celah) HitungGeometri()
        {
            int baris = SusunanAktif?.JumlahBaris ?? 4;
            int kolom = SusunanAktif?.JumlahKolom ?? 6;
            float celah = 8F;

            float maksW = (Width - 16F - celah * (kolom - 1)) / kolom;
            float maksH = (Height - 16F - celah * (baris - 1)) / baris;
            float ukuran = Math.Clamp(Math.Min(maksW, maksH), 36F, 82F);
            float lebarSel = Math.Min(maksW, ukuran * 1.12F);
            float tinggiSel = ukuran;

            float totalW = lebarSel * kolom + celah * (kolom - 1);
            float totalH = tinggiSel * baris + celah * (baris - 1);
            return ((Width - totalW) / 2F, (Height - totalH) / 2F, lebarSel, tinggiSel, celah);
        }

        // Mengubah koordinat piksel klik mouse menjadi indeks baris dan kolom petak papan.
        private (int Baris, int Kolom)? HitTest(Point pt)
        {
            if (SusunanAktif == null) return null;
            var (sx, sy, w, h, gap) = HitungGeometri();
            for (int r = 0; r < SusunanAktif.JumlahBaris; r++)
            {
                for (int c = 0; c < SusunanAktif.JumlahKolom; c++)
                {
                    var rect = new RectangleF(sx + c * (w + gap), sy + r * (h + gap), w, h);
                    if (rect.Contains(pt))
                        return (r, c);
                }
            }

            return null;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            var baru = HitTest(e.Location);
            if (baru != _hover)
            {
                _hover = baru;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hover.HasValue)
            {
                _hover = null;
                Invalidate();
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            var target = HitTest(e.Location);
            if (target.HasValue)
                PetakDiklik?.Invoke(target.Value.Baris, target.Value.Kolom);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (SusunanAktif == null) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var (sx, sy, w, h, gap) = HitungGeometri();

            for (int r = 0; r < SusunanAktif.JumlahBaris; r++)
            {
                for (int c = 0; c < SusunanAktif.JumlahKolom; c++)
                {
                    var rect = new RectangleF(sx + c * (w + gap), sy + r * (h + gap), w, h);
                    var pot = SusunanAktif.AmbilPetak(r, c);
                    bool terisi = pot != null;
                    bool sedangHover = _hover.HasValue && _hover.Value.Baris == r && _hover.Value.Kolom == c;

                    Color bg = terisi
                        ? TemaAplikasi.CellPlacedBg
                        : (sedangHover ? TemaAplikasi.BgSubtle : TemaAplikasi.BgCanvas);
                    Color tepi = terisi
                        ? TemaAplikasi.CellPlacedBorder
                        : (sedangHover ? TemaAplikasi.AccentPrimary : TemaAplikasi.BorderHairline);

                    using var path = TemaAplikasi.BuatJalurBulat(rect, 10F);
                    using var fill = new SolidBrush(bg);
                    using var pen = new Pen(tepi, terisi || sedangHover ? 1.6F : 1F);
                    e.Graphics.FillPath(fill, path);
                    e.Graphics.DrawPath(pen, path);

                    if (pot != null)
                    {
                        TemaAplikasi.GambarMotifTerputar(
                            e.Graphics,
                            pot.MotifDipakai.Nama,
                            pot.MotifDipakai.Jenis,
                            pot.Rotasi,
                            rect,
                            TemaAplikasi.TextPrimary);
                    }
                }
            }

            // Garis sumbu cermin/keseimbangan di tengah papan untuk Level 2 & 3
            if (TampilkanGarisTengah)
            {
                float midX = sx + (SusunanAktif.JumlahKolom / 2) * (w + gap) - gap / 2F;
                float totalH = h * SusunanAktif.JumlahBaris + gap * (SusunanAktif.JumlahBaris - 1);
                using var axisPen = new Pen(TemaAplikasi.AccentPrimary, 2F) { DashStyle = DashStyle.Dash };
                e.Graphics.DrawLine(axisPen, midX, sy - 6F, midX, sy + totalH + 6F);
            }
        }
    }
}
