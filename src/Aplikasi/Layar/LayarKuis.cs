using Aplikasi.Komponen;
using Logika;

namespace Aplikasi.Layar;

/// <summary>
/// Layar pengerjaan kuis Jalur B yang mendukung Pilihan Tunggal, Seleksi Gambar (PNG),
/// dan Menjodohkan (SatuKeSatu, SatuKeBanyak, BanyakKeBanyak) dengan bilah 10 nomor soal.
/// </summary>
public class LayarKuis : UserControl
{
    private readonly Kuis _kuis;
    private readonly Action _saatKembaliPilihLevel;
    private readonly Action<Kuis> _saatKuisSelesai;

    private readonly Panel _panelTopBar;
    private readonly Label _labelProgresAtas;
    private readonly TombolPil[] _pilNomor = new TombolPil[10];
    private readonly PanelBulat _kontainerSoal;
    private readonly TombolPil _tombolSebelumnya;
    private readonly Label _labelStatusBawah;
    private readonly TombolPil _tombolBerikutnya;

    private readonly Font _fontOpsiReguler = new("Segoe UI", 14F, FontStyle.Regular);
    private readonly Font _fontOpsiTebal = new("Segoe UI", 14F, FontStyle.Bold);
    private readonly List<Image> _gambarAktif = [];
    private Label? _labelPertanyaanAktif;
    private string? _kiriTerpilih;

    public LayarKuis(
        int nomorLevel,
        IPenyimpanan penyimpanan,
        Action saatKembaliPilihLevel,
        Action<Kuis> saatKuisSelesai)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        ArgumentNullException.ThrowIfNull(saatKembaliPilihLevel);
        ArgumentNullException.ThrowIfNull(saatKuisSelesai);

        // Muat paket 10 soal kuis dari BankSoal lalu langganan event LevelSelesai.
        _kuis = BankSoal.BuatLevel(nomorLevel, penyimpanan);
        _saatKembaliPilihLevel = saatKembaliPilihLevel;
        _saatKuisSelesai = saatKuisSelesai;

        _kuis.LevelSelesai += SaatKuisSelesai;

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
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));

        // Baris 0: Top Bar
        (_labelProgresAtas, _panelTopBar) = BuatTopBar();
        tata.Controls.Add(_panelTopBar, 0, 0);

        // Baris 1: 10 Pil Nomor Soal
        tata.Controls.Add(BuatBarNomor(), 0, 1);

        // Baris 2: Kontainer Soal Tengah
        _kontainerSoal = new PanelBulat
        {
            Dock = DockStyle.Fill,
            RadiusSudut = 16,
            WarnaIsi = TemaAplikasi.BgSurface,
            WarnaTepi = TemaAplikasi.BorderHairline,
            Padding = new Padding(24, 18, 24, 18),
            Margin = new Padding(0, 6, 0, 10),
        };
        _kontainerSoal.Resize += (_, _) =>
        {
            if (_labelPertanyaanAktif is { IsDisposed: false })
                _labelPertanyaanAktif.MaximumSize = new Size(Math.Max(500, _kontainerSoal.ClientSize.Width - 60), 0);
        };
        tata.Controls.Add(_kontainerSoal, 0, 2);

        // Baris 3: Footer Navigasi
        (_tombolSebelumnya, _labelStatusBawah, _tombolBerikutnya, var footer) = BuatFooter();
        tata.Controls.Add(footer, 0, 3);

        Controls.Add(tata);
        RenderSoalAktif();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _kuis.LevelSelesai -= SaatKuisSelesai;

        // Dispose kontrol anak terlebih dahulu sebelum membebaskan Bitmap dan Font bersama
        base.Dispose(disposing);

        if (disposing)
        {
            BersihkanGambarAktif();
            _fontOpsiReguler.Dispose();
            _fontOpsiTebal.Dispose();
        }
    }

    private (Label, Panel) BuatTopBar()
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

        var badge = new PanelBulat
        {
            RadiusSudut = 999,
            WarnaIsi = TemaAplikasi.TrackBTint,
            WarnaTepi = TemaAplikasi.TrackBBorder,
            Size = new Size(192, 40),
            Location = new Point(160, 5),
        };
        badge.Controls.Add(new Label
        {
            Text = $"Latihan \u00B7 Level {_kuis.Nomor}",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TrackBPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
        });

        var labelProgres = new Label
        {
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextSecondary,
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
        };

        bar.Controls.Add(tombolKembali);
        bar.Controls.Add(badge);
        bar.Controls.Add(labelProgres);
        bar.Resize += (_, _) =>
        {
            labelProgres.Location = new Point(Math.Max(360, bar.ClientSize.Width - labelProgres.Width), 10);
        };

        return (labelProgres, bar);
    }

    private TableLayoutPanel BuatBarNomor()
    {
        var bar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 10,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 4, 0, 4),
        };
        bar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        for (int i = 0; i < 10; i++)
        {
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            int indeks = i;
            var pil = new TombolPil
            {
                Text = (i + 1).ToString(),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Margin = new Padding(i == 0 ? 0 : 4, 2, i == 9 ? 0 : 4, 2),
                LebarTepi = 1F,
            };
            pil.Click += (_, _) =>
            {
                if (indeks != _kuis.Indeks && _kuis.PindahKe(indeks))
                {
                    _kiriTerpilih = null;
                    RenderSoalAktif();
                }
            };
            _pilNomor[i] = pil;
            bar.Controls.Add(pil, i, 0);
        }

        return bar;
    }

    private (TombolPil, Label, TombolPil, Panel) BuatFooter()
    {
        var bar = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

        var btnPrev = new TombolPil
        {
            Text = "\u2039 Sebelumnya",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Size = new Size(168, 44),
            Location = new Point(0, 4),
            WarnaLatar = TemaAplikasi.BgSurface,
            WarnaHover = TemaAplikasi.BgSubtle,
            WarnaTeks = TemaAplikasi.TextPrimary,
            WarnaTepi = TemaAplikasi.BorderStrong,
            LebarTepi = 1F,
        };
        btnPrev.Click += (_, _) =>
        {
            if (_kuis.Sebelumnya())
            {
                _kiriTerpilih = null;
                RenderSoalAktif();
            }
        };

        var labelStatus = new Label
        {
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextSecondary,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
        };

        var btnNext = new TombolPil
        {
            Text = "Berikutnya \u203A",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Size = new Size(214, 44),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            WarnaLatar = TemaAplikasi.TrackBPrimary,
            WarnaHover = TemaAplikasi.TrackBPrimaryHover,
            WarnaTeks = TemaAplikasi.AccentOnPrimary,
        };
        btnNext.Click += (_, _) => SaatKlikBerikutnyaAtauSelesai();

        bar.Controls.Add(btnPrev);
        bar.Controls.Add(labelStatus);
        bar.Controls.Add(btnNext);
        bar.Resize += (_, _) =>
        {
            btnNext.Location = new Point(Math.Max(180, bar.ClientSize.Width - btnNext.Width), 4);
            int kiri = btnPrev.Right + 12;
            int lebarTengah = Math.Max(100, btnNext.Left - kiri - 12);
            labelStatus.Bounds = new Rectangle(kiri, 6, lebarTengah, 38);
        };

        return (btnPrev, labelStatus, btnNext, bar);
    }

    private void SaatKlikBerikutnyaAtauSelesai()
    {
        bool diSoalTerakhir = _kuis.Indeks == _kuis.DaftarSoal.Count - 1;
        if (!diSoalTerakhir)
        {
            if (_kuis.Berikutnya())
            {
                _kiriTerpilih = null;
                RenderSoalAktif();
            }
            return;
        }

        if (!_kuis.BisaSelesai)
        {
            // Kumpulkan nomor soal yang belum lengkap untuk ditampilkan ke siswa sebelum menilai.
            var belum = new List<int>();
            for (int i = 0; i < _kuis.DaftarSoal.Count; i++)
            {
                if (!_kuis.SudahDijawab(_kuis.DaftarSoal[i].Id))
                    belum.Add(i + 1);
            }

            MessageBox.Show(
                this,
                $"Masih ada soal yang belum dijawab lengkap: nomor {string.Join(", ", belum)}.\nLengkapi dulu sebelum menilai.",
                "Latihan Soal",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        _kuis.Selesaikan();
    }

    private void SaatKuisSelesai(object? sender, EventArgs e)
    {
        _saatKuisSelesai(_kuis);
    }

    private void RenderSoalAktif()
    {
        PerbaruiHeaderDanBarNomor();

        // Tahan layout selama kontrol soal lama dibuang dan soal baru dibangun agar layar tidak berkedip.
        _kontainerSoal.SuspendLayout();
        try
        {
            _labelPertanyaanAktif = null;
            while (_kontainerSoal.Controls.Count > 0)
            {
                var lama = _kontainerSoal.Controls[0];
                _kontainerSoal.Controls.RemoveAt(0);
                lama.Dispose();
            }

            // Bebaskan Bitmap setelah PictureBox yang memakainya sudah di-dispose
            BersihkanGambarAktif();

            var soal = _kuis.SoalAktif;
            var tata = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
            };
            tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tata.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Header tipe soal + petunjuk
            var hdr = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
            };
            string namaJenis = soal.Jenis switch
            {
                JenisSoal.PilihanTunggal => "Pilihan Tunggal",
                JenisSoal.SeleksiGambar => "Seleksi Gambar",
                _ => "Menjodohkan",
            };
            var pilJenis = new PanelBulat
            {
                RadiusSudut = 999,
                WarnaIsi = TemaAplikasi.TrackBTint,
                WarnaTepi = TemaAplikasi.TrackBBorder,
                Size = new Size(178, 32),
                Margin = new Padding(0, 2, 12, 0),
            };
            pilJenis.Controls.Add(new Label
            {
                Text = namaJenis,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = TemaAplikasi.TrackBPrimary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
            });
            hdr.Controls.Add(pilJenis);
            hdr.Controls.Add(new Label
            {
                Text = soal.Petunjuk,
                Font = new Font("Segoe UI", 14F),
                ForeColor = TemaAplikasi.TextSecondary,
                AutoSize = true,
                Margin = new Padding(0, 4, 0, 0),
                BackColor = Color.Transparent,
            });
            tata.Controls.Add(hdr, 0, 0);

            // Teks pertanyaan (auto-wrap)
            _labelPertanyaanAktif = new Label
            {
                Text = soal.Pertanyaan,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = TemaAplikasi.TextPrimary,
                AutoSize = true,
                Dock = DockStyle.Fill,
                MaximumSize = new Size(Math.Max(500, _kontainerSoal.ClientSize.Width - 60), 0),
                Margin = new Padding(0, 4, 0, 12),
                BackColor = Color.Transparent,
            };
            tata.Controls.Add(_labelPertanyaanAktif, 0, 1);

            // Bangun area jawaban sesuai turunan Soal yang aktif (polimorfisme data soal ke UI).
            Control isi = soal switch
            {
                SoalPilihanTunggal pg => BuatAreaPilihanTunggal(pg),
                SoalSeleksiGambar sg => BuatAreaSeleksiGambar(sg),
                SoalMenjodohkan mj => BuatAreaMenjodohkan(mj),
                _ => new Label { Text = "Tipe soal tidak dikenali.", Dock = DockStyle.Fill },
            };
            tata.Controls.Add(isi, 0, 2);

            _kontainerSoal.Controls.Add(tata);
        }
        finally
        {
            _kontainerSoal.ResumeLayout(true);
        }
    }

    private Control BuatAreaPilihanTunggal(SoalPilihanTunggal soal)
    {
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Color.Transparent,
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        var daftarOpsi = new List<(string Id, PanelBulat Kartu, LingkaranIkon Lencana, Label Label)>(soal.Opsi.Count);

        void PerbaruiSorotan()
        {
            string? terpilih = _kuis.AmbilJawaban(soal.Id).FirstOrDefault();
            foreach (var (id, kartu, lencana, label) in daftarOpsi)
            {
                bool aktif = string.Equals(terpilih, id, StringComparison.Ordinal);
                kartu.WarnaIsi = aktif ? TemaAplikasi.TrackBTint : TemaAplikasi.BgCanvas;
                kartu.WarnaHover = aktif ? TemaAplikasi.TrackBTint : TemaAplikasi.BgSubtle;
                kartu.WarnaTepi = aktif ? TemaAplikasi.TrackBPrimary : TemaAplikasi.BorderHairline;
                kartu.LebarTepi = aktif ? 2F : 1F;

                lencana.WarnaLatar = aktif ? TemaAplikasi.TrackBPrimary : TemaAplikasi.BgSurface;
                lencana.WarnaTepi = aktif ? TemaAplikasi.TrackBPrimary : TemaAplikasi.BorderStrong;
                lencana.WarnaSimbol = aktif ? TemaAplikasi.AccentOnPrimary : TemaAplikasi.TextPrimary;

                label.Font = aktif ? _fontOpsiTebal : _fontOpsiReguler;

                kartu.Invalidate();
                lencana.Invalidate();
            }

            PerbaruiHeaderDanBarNomor();
        }

        for (int i = 0; i < soal.Opsi.Count; i++)
        {
            var opsi = soal.Opsi[i];
            var kartu = new PanelBulat
            {
                Dock = DockStyle.Fill,
                RadiusSudut = 14,
                Padding = new Padding(16, 12, 16, 12),
                Margin = new Padding(i % 2 == 0 ? 0 : 8, i < 2 ? 0 : 8, i % 2 == 0 ? 8 : 0, i < 2 ? 8 : 0),
                Cursor = Cursors.Hand,
            };

            var baris = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
            };
            baris.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48F));
            baris.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            baris.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var kodeWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            var lencana = new LingkaranIkon
            {
                Text = opsi.Id,
                Size = new Size(36, 36),
                Cursor = Cursors.Hand,
            };
            kodeWrap.Controls.Add(lencana);
            kodeWrap.Resize += (_, _) => lencana.Location = new Point(2, Math.Max(0, (kodeWrap.Height - lencana.Height) / 2));

            var labelTeks = new Label
            {
                Text = opsi.Teks,
                Font = _fontOpsiReguler,
                ForeColor = TemaAplikasi.TextPrimary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
            };

            string opsiId = opsi.Id;
            EventHandler klik = (_, _) =>
            {
                _kuis.SimpanJawaban(new[] { opsiId });
                PerbaruiSorotan();
            };
            kartu.Click += klik;
            baris.Click += klik;
            kodeWrap.Click += klik;
            lencana.Click += klik;
            labelTeks.Click += klik;

            baris.Controls.Add(kodeWrap, 0, 0);
            baris.Controls.Add(labelTeks, 1, 0);
            kartu.Controls.Add(baris);
            grid.Controls.Add(kartu, i % 2, i / 2);

            daftarOpsi.Add((opsi.Id, kartu, lencana, labelTeks));
        }

        PerbaruiSorotan();
        return grid;
    }

    private Control BuatAreaSeleksiGambar(SoalSeleksiGambar soal)
    {
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 2,
            BackColor = Color.Transparent,
        };
        for (int c = 0; c < 3; c++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        for (int r = 0; r < 2; r++) grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        var daftarKartu = new List<(string Id, PanelBulat Kartu, Label Label, LingkaranIkon Centang)>(soal.Gambar.Count);

        void PerbaruiSorotan()
        {
            var dipilih = new HashSet<string>(_kuis.AmbilJawaban(soal.Id), StringComparer.Ordinal);
            foreach (var (id, kartu, label, centang) in daftarKartu)
            {
                bool aktif = dipilih.Contains(id);
                kartu.WarnaIsi = aktif ? TemaAplikasi.TrackBTint : TemaAplikasi.BgCanvas;
                kartu.WarnaTepi = aktif ? TemaAplikasi.TrackBPrimary : TemaAplikasi.BorderHairline;
                kartu.LebarTepi = aktif ? 2F : 1F;

                label.Font = aktif ? _fontOpsiTebal : _fontOpsiReguler;

                centang.Text = aktif ? "\u2713" : string.Empty;
                centang.WarnaLatar = aktif ? TemaAplikasi.TrackBPrimary : TemaAplikasi.BgSurface;
                centang.WarnaTepi = aktif ? TemaAplikasi.TrackBPrimary : TemaAplikasi.BorderStrong;

                kartu.Invalidate();
                centang.Invalidate();
            }

            PerbaruiHeaderDanBarNomor();
        }

        for (int i = 0; i < soal.Gambar.Count; i++)
        {
            var item = soal.Gambar[i];

            var kartu = new PanelBulat
            {
                Dock = DockStyle.Fill,
                RadiusSudut = 14,
                Padding = new Padding(10, 8, 10, 8),
                Margin = new Padding(i % 3 == 0 ? 0 : 6, i < 3 ? 0 : 6, i % 3 == 2 ? 0 : 6, i < 3 ? 6 : 0),
                Cursor = Cursors.Hand,
            };

            var tata = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent,
            };
            tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var atas = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            var lbl = new Label
            {
                Text = $"{item.Id}. {item.Deskripsi}",
                Font = _fontOpsiReguler,
                ForeColor = TemaAplikasi.TextPrimary,
                AutoSize = true,
                Location = new Point(2, 2),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
            };
            var centang = new LingkaranIkon
            {
                Size = new Size(28, 28),
                WarnaSimbol = TemaAplikasi.AccentOnPrimary,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand,
            };
            atas.Controls.Add(lbl);
            atas.Controls.Add(centang);
            atas.Resize += (_, _) => centang.Location = new Point(Math.Max(0, atas.Width - centang.Width), 2);

            Control kotakGambar = BuatPratinjauGambar(item);
            kotakGambar.Cursor = Cursors.Hand;

            string itemId = item.Id;
            EventHandler toggle = (_, _) =>
            {
                // Tambah atau hapus ID gambar dari himpunan pilihan karena soal ini mendukung lebih dari satu jawaban.
                var baru = new HashSet<string>(_kuis.AmbilJawaban(soal.Id), StringComparer.Ordinal);
                if (!baru.Add(itemId))
                    baru.Remove(itemId);

                _kuis.SimpanJawaban(baru);
                PerbaruiSorotan();
            };

            kartu.Click += toggle;
            tata.Click += toggle;
            atas.Click += toggle;
            lbl.Click += toggle;
            centang.Click += toggle;
            kotakGambar.Click += toggle;

            tata.Controls.Add(atas, 0, 0);
            tata.Controls.Add(kotakGambar, 0, 1);
            kartu.Controls.Add(tata);
            grid.Controls.Add(kartu, i % 3, i / 3);

            daftarKartu.Add((item.Id, kartu, lbl, centang));
        }

        PerbaruiSorotan();
        return grid;
    }

    private Control BuatPratinjauGambar(ItemGambar item)
    {
        string jalur = Path.Combine(AppContext.BaseDirectory, item.LokasiAset);
        if (File.Exists(jalur))
        {
            try
            {
                // Salin ke Bitmap di memori dan catat di _gambarAktif agar bisa dibebaskan saat pindah soal.
                using var fs = File.OpenRead(jalur);
                using var imgAsli = Image.FromStream(fs);
                var salinan = new Bitmap(imgAsli);
                _gambarAktif.Add(salinan);

                return new PictureBox
                {
                    Dock = DockStyle.Fill,
                    Image = salinan,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = TemaAplikasi.BgSurface,
                    Margin = new Padding(0, 4, 0, 0),
                };
            }
            catch (Exception kesalahan) when (kesalahan is IOException or UnauthorizedAccessException or ArgumentException)
            {
                System.Diagnostics.Debug.WriteLine($"Gagal memuat gambar '{jalur}': {kesalahan.Message}");
            }
        }

        return new Label
        {
            Text = item.Deskripsi,
            Font = new Font("Segoe UI", 14F),
            ForeColor = TemaAplikasi.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = TemaAplikasi.BgSubtle,
        };
    }

    private Control BuatAreaMenjodohkan(SoalMenjodohkan soal)
    {
        if (_kiriTerpilih == null || !soal.Kiri.Any(k => k.Id == _kiriTerpilih))
            _kiriTerpilih = soal.Kiri[0].Id;

        var tata = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
        };
        tata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tata.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));

        var duaKolom = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
        };
        duaKolom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        duaKolom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        duaKolom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var panelKiri = BuatKolomGulir("Daftar Kiri (klik untuk memilih)");
        var panelKanan = BuatKolomGulir("Pilihan Kanan (klik untuk memasangkan)");

        var barChip = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoScroll = true,
            BackColor = TemaAplikasi.BgSubtle,
            Padding = new Padding(10, 6, 10, 6),
            Margin = new Padding(0, 8, 0, 0),
        };

        var daftarKiri = new List<(string Id, string TeksDasar, PanelBulat Kartu, Label Label)>(soal.Kiri.Count);
        var daftarKanan = new List<(string Id, string TeksDasar, PanelBulat Kartu, Label Label)>(soal.Kanan.Count);
        string? jejakChipTerakhir = null;

        void PerbaruiTampilanMenjodohkan()
        {
            var pasanganAktif = AmbilDaftarPasangan(soal.Id);

            foreach (var (id, teksDasar, kartu, lbl) in daftarKiri)
            {
                bool aktif = string.Equals(id, _kiriTerpilih, StringComparison.Ordinal);
                var pasanganItem = pasanganAktif.Where(p => p.Kiri == id).Select(p => p.Kanan).ToList();
                string badge = pasanganItem.Count > 0 ? $"\u2194 {string.Join(", ", pasanganItem)}" : string.Empty;
                TerapkanStatusKartuJodoh(kartu, lbl, teksDasar, badge, aktif, pasanganItem.Count > 0);
            }

            foreach (var (id, teksDasar, kartu, lbl) in daftarKanan)
            {
                var pasanganKeKanan = pasanganAktif.Where(p => p.Kanan == id).Select(p => p.Kiri).ToList();
                bool terhubungDenganAktif = pasanganAktif.Any(p => p.Kiri == _kiriTerpilih && p.Kanan == id);
                string badge = pasanganKeKanan.Count > 0 ? string.Join(", ", pasanganKeKanan) : string.Empty;
                TerapkanStatusKartuJodoh(kartu, lbl, teksDasar, badge, terhubungDenganAktif, pasanganKeKanan.Count > 0);
            }

            string jejakBaru = string.Join("|", pasanganAktif.Select(p => $"{p.Kiri}:{p.Kanan}"));
            // Bangun ulang daftar tombol chip hanya ketika daftar pasangan berubah agar tidak berkedip.
            if (!string.Equals(jejakChipTerakhir, jejakBaru, StringComparison.Ordinal))
            {
                jejakChipTerakhir = jejakBaru;
                barChip.SuspendLayout();
                try
                {
                    while (barChip.Controls.Count > 0)
                    {
                        var lama = barChip.Controls[0];
                        barChip.Controls.RemoveAt(0);
                        lama.Dispose();
                    }

                    barChip.Controls.Add(new Label
                    {
                        Text = pasanganAktif.Count == 0
                            ? "Klik item kiri lalu klik pasangannya di kanan."
                            : "Pasangan aktif (klik untuk lepas):",
                        Font = _fontOpsiReguler,
                        ForeColor = TemaAplikasi.TextSecondary,
                        AutoSize = true,
                        Margin = new Padding(0, 4, 10, 0),
                        BackColor = Color.Transparent,
                    });

                    foreach (var p in pasanganAktif)
                    {
                        string kode = $"{p.Kiri}:{p.Kanan}";
                        var chip = new TombolPil
                        {
                            Text = $"{p.Kiri} \u2194 {p.Kanan} \u00D7",
                            Font = _fontOpsiTebal,
                            Size = new Size(106, 32),
                            Margin = new Padding(0, 2, 8, 0),
                            WarnaLatar = TemaAplikasi.TrackBTint,
                            WarnaHover = TemaAplikasi.StatusErrorBg,
                            WarnaTeks = TemaAplikasi.TrackBPrimary,
                            WarnaTepi = TemaAplikasi.TrackBBorder,
                            LebarTepi = 1F,
                        };
                        chip.Click += (_, _) =>
                        {
                            var sisa = _kuis.AmbilJawaban(soal.Id).Where(x => x != kode).ToArray();
                            _kuis.SimpanJawaban(sisa);
                            PerbaruiTampilanMenjodohkan();
                        };
                        barChip.Controls.Add(chip);
                    }
                }
                finally
                {
                    barChip.ResumeLayout(true);
                }
            }

            PerbaruiHeaderDanBarNomor();
        }

        foreach (var kiri in soal.Kiri)
        {
            string kiriId = kiri.Id;
            string teksDasar = $"{kiri.Id}. {kiri.Teks}";
            var (kartu, lbl) = BuatKartuItemJodoh(teksDasar, () =>
            {
                _kiriTerpilih = kiriId;
                PerbaruiTampilanMenjodohkan();
            });
            daftarKiri.Add((kiriId, teksDasar, kartu, lbl));
            panelKiri.Controls.Add(kartu);
        }

        foreach (var kanan in soal.Kanan)
        {
            string kananId = kanan.Id;
            string teksDasar = $"{kanan.Id}. {kanan.Teks}";
            var (kartu, lbl) = BuatKartuItemJodoh(teksDasar, () =>
            {
                SaatPasangkan(soal, _kiriTerpilih!, kananId);
                PerbaruiTampilanMenjodohkan();
            });
            daftarKanan.Add((kananId, teksDasar, kartu, lbl));
            panelKanan.Controls.Add(kartu);
        }

        duaKolom.Controls.Add(panelKiri, 0, 0);
        duaKolom.Controls.Add(panelKanan, 1, 0);
        tata.Controls.Add(duaKolom, 0, 0);
        tata.Controls.Add(barChip, 0, 1);

        PerbaruiTampilanMenjodohkan();
        return tata;
    }

    private List<(string Kiri, string Kanan)> AmbilDaftarPasangan(string soalId) =>
        _kuis.AmbilJawaban(soalId)
            .Select(k => k.Split(':'))
            .Where(p => p.Length == 2)
            .Select(p => (Kiri: p[0], Kanan: p[1]))
            .ToList();

    private void SaatPasangkan(SoalMenjodohkan soal, string kiriId, string kananId)
    {
        var daftar = AmbilDaftarPasangan(soal.Id);

        // Klik pasangan yang sudah terhubung akan melepas pasangan tersebut.
        bool sudahAda = daftar.Any(p => p.Kiri == kiriId && p.Kanan == kananId);
        if (sudahAda)
        {
            daftar.RemoveAll(p => p.Kiri == kiriId && p.Kanan == kananId);
        }
        else
        {
            // Terapkan batasan jumlah pasangan sesuai ModePasangan soal (1:1, 1:N, atau N:N).
            if (soal.Mode == ModePasangan.SatuKeSatu)
            {
                daftar.RemoveAll(p => p.Kiri == kiriId || p.Kanan == kananId);
            }
            else if (soal.Mode == ModePasangan.SatuKeBanyak)
            {
                daftar.RemoveAll(p => p.Kanan == kananId);
            }
            else if (soal.MaksimumPerKiri is int maks)
            {
                var milikKiri = daftar.Where(p => p.Kiri == kiriId).ToList();
                if (milikKiri.Count >= maks)
                    daftar.Remove(milikKiri[0]);
            }

            daftar.Add((kiriId, kananId));
        }

        _kuis.SimpanJawaban(daftar.Select(p => $"{p.Kiri}:{p.Kanan}"));
    }

    private void TerapkanStatusKartuJodoh(
        PanelBulat kartu,
        Label lbl,
        string teksDasar,
        string badge,
        bool aktif,
        bool sudahTerpasang)
    {
        string tampilan = string.IsNullOrEmpty(badge) ? teksDasar : $"{teksDasar}   [{badge.Trim()}]";
        if (!string.Equals(lbl.Text, tampilan, StringComparison.Ordinal))
            lbl.Text = tampilan;

        lbl.Font = aktif ? _fontOpsiTebal : _fontOpsiReguler;
        kartu.WarnaIsi = aktif ? TemaAplikasi.TrackBTint : (sudahTerpasang ? TemaAplikasi.BgSurface : TemaAplikasi.BgCanvas);
        kartu.WarnaTepi = aktif ? TemaAplikasi.TrackBPrimary : (sudahTerpasang ? TemaAplikasi.TrackBBorder : TemaAplikasi.BorderHairline);
        kartu.LebarTepi = aktif ? 2F : 1F;
        kartu.Invalidate();
    }

    private static FlowLayoutPanel BuatKolomGulir(string judul)
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 8, 0),
        };
        panel.Controls.Add(new Label
        {
            Text = judul,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextSecondary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8),
        });
        panel.Resize += (_, _) =>
        {
            int w = Math.Max(200, panel.ClientSize.Width - 22);
            foreach (Control c in panel.Controls)
            {
                if (c is PanelBulat kartu)
                {
                    kartu.MinimumSize = new Size(w, 52);
                    kartu.MaximumSize = new Size(w, 0);
                    kartu.Width = w;
                    foreach (Control child in kartu.Controls)
                    {
                        if (child is Label lbl)
                            lbl.MaximumSize = new Size(Math.Max(160, w - 28), 0);
                    }
                }
            }
        };
        return panel;
    }

    private (PanelBulat, Label) BuatKartuItemJodoh(string teksDasar, Action aksi)
    {
        const int lebarAwal = 460;
        var kartu = new PanelBulat
        {
            RadiusSudut = 12,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(lebarAwal, 52),
            MaximumSize = new Size(lebarAwal, 0),
            Padding = new Padding(14, 10, 14, 10),
            Margin = new Padding(0, 0, 0, 8),
            Cursor = Cursors.Hand,
        };

        var lbl = new Label
        {
            Text = teksDasar,
            Font = _fontOpsiReguler,
            ForeColor = TemaAplikasi.TextPrimary,
            AutoSize = true,
            MaximumSize = new Size(lebarAwal - 28, 0),
            Location = new Point(14, 10),
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand,
        };

        EventHandler klik = (_, _) => aksi();
        kartu.Click += klik;
        lbl.Click += klik;

        kartu.Controls.Add(lbl);
        return (kartu, lbl);
    }

    private void PerbaruiHeaderDanBarNomor()
    {
        _labelProgresAtas.Text = $"Soal {_kuis.Indeks + 1} dari {_kuis.DaftarSoal.Count} \u00B7 Terjawab {_kuis.JumlahDijawab}/{_kuis.DaftarSoal.Count}";
        _labelProgresAtas.Location = new Point(Math.Max(360, _panelTopBar.ClientSize.Width - _labelProgresAtas.Width), 10);

        for (int i = 0; i < _pilNomor.Length; i++)
        {
            bool aktif = i == _kuis.Indeks;
            bool terjawab = _kuis.SudahDijawab(_kuis.DaftarSoal[i].Id);
            var pil = _pilNomor[i];

            pil.WarnaLatar = aktif
                ? TemaAplikasi.TrackBPrimary
                : (terjawab ? TemaAplikasi.TrackBTint : TemaAplikasi.BgSurface);
            pil.WarnaHover = aktif
                ? TemaAplikasi.TrackBPrimaryHover
                : TemaAplikasi.BgSubtle;
            pil.WarnaTeks = aktif
                ? TemaAplikasi.AccentOnPrimary
                : (terjawab ? TemaAplikasi.TrackBPrimary : TemaAplikasi.TextMuted);
            pil.WarnaTepi = aktif
                ? TemaAplikasi.TrackBPrimary
                : (terjawab ? TemaAplikasi.TrackBBorder : TemaAplikasi.BorderHairline);
            pil.Invalidate();
        }

        _tombolSebelumnya.Enabled = _kuis.Indeks > 0;
        bool terakhir = _kuis.Indeks == _kuis.DaftarSoal.Count - 1;
        _tombolBerikutnya.Text = terakhir ? "Selesaikan & Nilai" : "Berikutnya \u203A";
        _labelStatusBawah.Text = _kuis.BisaSelesai
            ? "Semua 10 soal telah terjawab. Siap dinilai!"
            : $"{_kuis.JumlahDijawab} dari {_kuis.DaftarSoal.Count} soal terjawab lengkap";
    }

    private void BersihkanGambarAktif()
    {
        foreach (var img in _gambarAktif)
            img.Dispose();

        _gambarAktif.Clear();
    }
}
