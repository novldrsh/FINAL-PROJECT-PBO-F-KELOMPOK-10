using Logika;

namespace Aplikasi.Komponen;

/// <summary>
/// Dialog modal bersama (Ubah Profil Pemain dan Cara Bermain) agar dapat dipanggil konsisten
/// dari Beranda maupun layar pemilihan level.
/// </summary>
public static class DialogAplikasi
{
    public const string KunciNama = "namaPanggilan";
    public const string KunciAvatar = "avatar";

    private static readonly (string Kode, string Nama, string Sub)[] DaftarAvatar =
    [
        ("flora", "Flora", "Bunga & Daun"),
        ("fauna", "Fauna", "Burung & Hewan"),
        ("geometris", "Geometris", "Pola & Garis"),
        ("pelukis", "Pelukis", "Nusantara"),
    ];

    public static string MuatNamaPanggilan(IPenyimpanan penyimpanan) =>
        (penyimpanan.Muat(KunciNama) ?? string.Empty).Trim();

    public static string MuatAvatar(IPenyimpanan penyimpanan) =>
        penyimpanan.Muat(KunciAvatar) ?? DaftarAvatar[0].Kode;

    public static string FormatSapaan(string nama) =>
        string.IsNullOrWhiteSpace(nama) ? "Halo, Pelajar!" : $"Halo, {nama}!";

    // Membuka dialog modal profil lalu menyimpan nama panggilan dan avatar ke IPenyimpanan.
    public static void TampilkanUbahProfil(
        IWin32Window pemilik,
        IPenyimpanan penyimpanan,
        Action<string, string>? saatDisimpan = null)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);

        string namaLama = MuatNamaPanggilan(penyimpanan);
        string kandidatAvatar = MuatAvatar(penyimpanan);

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
            Text = "Ubah Profil Pemain",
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
            Location = new Point(28, 68),
        };

        var inputNama = new TextBox
        {
            Text = namaLama,
            PlaceholderText = "Tulis nama panggilanmu...",
            Font = new Font("Segoe UI", 14F),
            Location = new Point(28, 100),
            Width = 484,
            MaxLength = 24,
        };

        var labelAvatar = new Label
        {
            Text = "Pilih Avatar",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextSecondary,
            AutoSize = true,
            Location = new Point(28, 152),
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
                Location = new Point(28 + kol * 250, 188 + bar * 92),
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
            WarnaTepi = TemaAplikasi.BorderStrong,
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
            string namaBaru = inputNama.Text.Trim();
            penyimpanan.Simpan(KunciNama, namaBaru);
            penyimpanan.Simpan(KunciAvatar, kandidatAvatar);
            // Jalankan callback agar bilah atas layar pemanggil langsung berubah tanpa muat ulang layar.
            saatDisimpan?.Invoke(namaBaru, kandidatAvatar);
            dialog.DialogResult = DialogResult.OK;
        };

        dialog.Controls.Add(labelJudul);
        dialog.Controls.Add(labelNama);
        dialog.Controls.Add(inputNama);
        dialog.Controls.Add(labelAvatar);
        dialog.Controls.Add(tombolBatal);
        dialog.Controls.Add(tombolSimpan);
        dialog.ShowDialog(pemilik);
    }

    // Membuka dialog modal berisi lima langkah ringkas cara memakai aplikasi.
    public static void TampilkanCaraBermain(IWin32Window pemilik)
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
            Text = "Cara Bermain \u2014 Susun Ragam Hias",
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            ForeColor = TemaAplikasi.TextPrimary,
            AutoSize = true,
            Location = new Point(28, 22),
        };

        string[] langkah =
        [
            "Baca Materi Dasar terlebih dahulu untuk mengenal 3 jenis motif (Flora, Fauna, Geometris) dan 3 kaidah penyusunan.",
            "Pilih jalur belajar dari Beranda: Susun Ragam Hias (papan pola) atau Latihan Soal (kuis 10 soal per level).",
            "Di layar Susun Ragam Hias: klik motif di palet kanan, tekan Putar bila perlu, lalu klik petak di papan (klik petak terisi untuk mengangkat).",
            "Tekan Cek Jawaban. Jika pola sudah sesuai kaidah, lanjutkan tahap 2 dengan menebak jenis motifnya (Flora, Fauna, atau Geometris).",
            "Selesaikan semua soal pada level aktif untuk mengumpulkan bintang dan membuka level berikutnya secara otomatis.",
        ];

        var daftarPanel = new FlowLayoutPanel
        {
            Location = new Point(28, 72),
            Size = new Size(704, 360),
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.Transparent,
        };

        for (int i = 0; i < langkah.Length; i++)
        {
            var baris = new PanelBulat
            {
                RadiusSudut = 10,
                WarnaIsi = TemaAplikasi.BgSurface,
                WarnaTepi = TemaAplikasi.BorderHairline,
                Size = new Size(674, 78),
                Margin = new Padding(0, 0, 0, 8),
            };

            var nomor = new LingkaranIkon
            {
                Text = (i + 1).ToString(),
                Size = new Size(32, 32),
                Location = new Point(12, 23),
                WarnaLatar = TemaAplikasi.AccentPrimary,
                WarnaSimbol = TemaAplikasi.AccentOnPrimary,
            };

            var teks = new Label
            {
                Text = langkah[i],
                Font = new Font("Segoe UI", 14F),
                ForeColor = TemaAplikasi.TextPrimary,
                Location = new Point(54, 6),
                Size = new Size(608, 66),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
            };

            baris.Controls.Add(nomor);
            baris.Controls.Add(teks);
            daftarPanel.Controls.Add(baris);
        }

        var tombolTutup = new TombolPil
        {
            Text = "Mengerti, Tutup",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Size = new Size(200, 48),
            Location = new Point(532, 450),
            WarnaLatar = TemaAplikasi.AccentPrimary,
            WarnaHover = TemaAplikasi.AccentPrimaryHover,
            WarnaTeks = TemaAplikasi.AccentOnPrimary,
        };
        tombolTutup.Click += (_, _) => dialog.Close();

        dialog.Controls.Add(labelJudul);
        dialog.Controls.Add(daftarPanel);
        dialog.Controls.Add(tombolTutup);
        dialog.ShowDialog(pemilik);
    }
}
