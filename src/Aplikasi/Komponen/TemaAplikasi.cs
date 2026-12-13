using System.Collections.Concurrent;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Aplikasi.Komponen;

/// <summary>
/// Palet warna dan helper grafis yang diselaraskan dengan token Figma Susun Ragam Hias.
/// </summary>
public static class TemaAplikasi
{
    // Permukaan & latar
    public static readonly Color BgCanvas = ColorTranslator.FromHtml("#F8F6F0");
    public static readonly Color BgSurface = ColorTranslator.FromHtml("#FFFFFF");
    public static readonly Color BgSubtle = ColorTranslator.FromHtml("#F2EFE7");
    public static readonly Color BgMuted = ColorTranslator.FromHtml("#EAE5DA");

    // Garis tepi
    public static readonly Color BorderHairline = ColorTranslator.FromHtml("#E2DDD2");
    public static readonly Color BorderStrong = ColorTranslator.FromHtml("#C9C1B2");

    // Teks
    public static readonly Color TextPrimary = ColorTranslator.FromHtml("#1F242D");
    public static readonly Color TextSecondary = ColorTranslator.FromHtml("#57534E");
    public static readonly Color TextMuted = ColorTranslator.FromHtml("#78716C");

    // Aksen utama (Terakota Nusantara)
    public static readonly Color AccentPrimary = ColorTranslator.FromHtml("#B45309");
    public static readonly Color AccentPrimaryHover = ColorTranslator.FromHtml("#9A4407");
    public static readonly Color AccentTint = ColorTranslator.FromHtml("#FBF3E8");
    public static readonly Color AccentBorder = ColorTranslator.FromHtml("#E4C5A2");
    public static readonly Color AccentTrack = ColorTranslator.FromHtml("#EAD5BC");
    public static readonly Color AccentOnPrimary = ColorTranslator.FromHtml("#FFFFFF");

    // Aksen Jalur B (Latihan Soal - Hijau Flora)
    public static readonly Color TrackBPrimary = ColorTranslator.FromHtml("#356343");
    public static readonly Color TrackBPrimaryHover = ColorTranslator.FromHtml("#284D33");
    public static readonly Color TrackBTint = ColorTranslator.FromHtml("#ECF3EC");
    public static readonly Color TrackBBorder = ColorTranslator.FromHtml("#D3E3D4");

    // Aksen Materi Dasar (Biru Tenang)
    public static readonly Color MateriBg = ColorTranslator.FromHtml("#ECEFF7");
    public static readonly Color MateriBorder = ColorTranslator.FromHtml("#D3DAEC");
    public static readonly Color MateriPrimary = ColorTranslator.FromHtml("#3B4B85");
    public static readonly Color MateriPrimaryHover = ColorTranslator.FromHtml("#2E3B6B");

    // Status & bintang
    public static readonly Color StatusStar = ColorTranslator.FromHtml("#D97706");
    public static readonly Color StatusDoneBg = ColorTranslator.FromHtml("#E8F3EB");
    public static readonly Color StatusDoneText = ColorTranslator.FromHtml("#2C633F");
    public static readonly Color StatusErrorBg = ColorTranslator.FromHtml("#FDECEC");
    public static readonly Color StatusErrorBorder = ColorTranslator.FromHtml("#F5C2C2");
    public static readonly Color StatusErrorText = ColorTranslator.FromHtml("#B91C1C");

    // Petak papan susun terisi
    public static readonly Color CellPlacedBg = ColorTranslator.FromHtml("#FCE59B");
    public static readonly Color CellPlacedBorder = ColorTranslator.FromHtml("#D9A83A");

    // Kategori Motif
    public static readonly Color MotifFloraBg = ColorTranslator.FromHtml("#ECF3EC");
    public static readonly Color MotifFloraBorder = ColorTranslator.FromHtml("#D3E3D4");
    public static readonly Color MotifFloraAccent = ColorTranslator.FromHtml("#356343");

    public static readonly Color MotifFaunaBg = ColorTranslator.FromHtml("#FBF2DF");
    public static readonly Color MotifFaunaBorder = ColorTranslator.FromHtml("#ECD9B2");
    public static readonly Color MotifFaunaAccent = ColorTranslator.FromHtml("#9A5B13");

    public static readonly Color MotifGeoBg = ColorTranslator.FromHtml("#ECEFF7");
    public static readonly Color MotifGeoBorder = ColorTranslator.FromHtml("#D3DAEC");
    public static readonly Color MotifGeoAccent = ColorTranslator.FromHtml("#3B4B85");

    // Cache gambar PNG motif Susun di memori agar OnPaint tidak membaca disk berulang
    private static readonly ConcurrentDictionary<string, Bitmap?> CacheGambarMotif = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Memuat dan meng-cache <see cref="Bitmap"/> dari Assets/Susun tanpa mengunci berkas di disk.
    /// Mengembalikan null bila berkas tidak ditemukan atau gagal dibaca.
    /// </summary>
    public static Bitmap? MuatGambarMotif(string namaMotif)
    {
        if (string.IsNullOrWhiteSpace(namaMotif))
            return null;

        string namaBerkas = namaMotif.Trim().ToLowerInvariant().Replace(' ', '-') + ".png";
        return CacheGambarMotif.GetOrAdd(namaBerkas, static kunci =>
        {
            string jalurAset = Path.Combine(AppContext.BaseDirectory, "Assets", "Susun", kunci);
            if (!File.Exists(jalurAset))
                return null;

            try
            {
                // Salin ke Bitmap baru di memori agar berkas PNG di disk tidak terkunci saat FileStream ditutup.
                using var fs = File.OpenRead(jalurAset);
                using var sumber = Image.FromStream(fs);
                return new Bitmap(sumber);
            }
            catch (Exception ex) when (
                ex is IOException ||
                ex is UnauthorizedAccessException ||
                ex is ArgumentException ||
                ex is System.Runtime.InteropServices.ExternalException)
            {
                System.Diagnostics.Debug.WriteLine($"Gagal memuat aset motif '{jalurAset}': {ex.Message}");
                return null;
            }
        });
    }

    /// <summary>
    /// Menggambar aset PNG motif dari cache di tengah area yang diberikan.
    /// Mengembalikan true jika aset berhasil digambar, false jika perlu fallback vektor.
    /// </summary>
    public static bool GambarAsetMotif(
        Graphics g,
        string namaMotif,
        RectangleF area,
        float rasioSkala = 0.74F,
        bool redup = false)
    {
        if (area.Width <= 0F || area.Height <= 0F)
            return false;

        Bitmap? gambar = MuatGambarMotif(namaMotif);
        if (gambar == null || gambar.Width <= 0 || gambar.Height <= 0)
            return false;

        float skala = Math.Min(area.Width / gambar.Width, area.Height / gambar.Height) * rasioSkala;
        float lebar = gambar.Width * skala;
        float tinggi = gambar.Height * skala;
        float x = area.X + (area.Width - lebar) / 2F;
        float y = area.Y + (area.Height - tinggi) / 2F;

        var modeLama = g.InterpolationMode;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        try
        {
            if (redup)
            {
                // Ubah ke skala abu-abu dengan transparansi 55% untuk kartu atau diagram level terkunci.
                using var attrs = new ImageAttributes();
                var matriks = new ColorMatrix(new[]
                {
                    new[] { 0.30F, 0.30F, 0.30F, 0F, 0F },
                    new[] { 0.59F, 0.59F, 0.59F, 0F, 0F },
                    new[] { 0.11F, 0.11F, 0.11F, 0F, 0F },
                    new[] { 0F, 0F, 0F, 0.55F, 0F },
                    new[] { 0F, 0F, 0F, 0F, 1F },
                });
                attrs.SetColorMatrix(matriks, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                var tujuan = Rectangle.Round(new RectangleF(x, y, lebar, tinggi));
                g.DrawImage(gambar, tujuan, 0, 0, gambar.Width, gambar.Height, GraphicsUnit.Pixel, attrs);
            }
            else
            {
                g.DrawImage(gambar, new RectangleF(x, y, lebar, tinggi));
            }
        }
        finally
        {
            g.InterpolationMode = modeLama;
        }

        return true;
    }

    /// <summary>
    /// Membuat <see cref="GraphicsPath"/> persegi panjang bersudut membulat.
    /// </summary>
    public static GraphicsPath BuatJalurBulat(RectangleF area, float radius)
    {
        var path = new GraphicsPath();
        float r = Math.Min(radius, Math.Min(area.Width, area.Height) / 2F);
        if (r <= 0.5F)
        {
            path.AddRectangle(area);
            return path;
        }

        float d = r * 2F;
        path.AddArc(area.X, area.Y, d, d, 180, 90);
        path.AddArc(area.Right - d, area.Y, d, d, 270, 90);
        path.AddArc(area.Right - d, area.Bottom - d, d, d, 0, 90);
        path.AddArc(area.X, area.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    /// <summary>
    /// Menggambar ikon motif sederhana (flora, fauna, geometris, pelukis) di dalam area lingkaran.
    /// </summary>
    public static void GambarIkonMotif(Graphics g, string kode, RectangleF area, Color warna)
    {
        float cx = area.X + area.Width / 2F;
        float cy = area.Y + area.Height / 2F;
        float r = Math.Min(area.Width, area.Height) * 0.28F;

        using var brush = new SolidBrush(warna);
        using var pen = new Pen(warna, 1.8F);

        switch (kode)
        {
            case "flora":
            {
                // 4 kelopak bunga + titik tengah
                float d = r * 0.85F;
                float off = r * 0.65F;
                g.FillEllipse(brush, cx - d / 2F, cy - off - d / 2F, d, d);
                g.FillEllipse(brush, cx - d / 2F, cy + off - d / 2F, d, d);
                g.FillEllipse(brush, cx - off - d / 2F, cy - d / 2F, d, d);
                g.FillEllipse(brush, cx + off - d / 2F, cy - d / 2F, d, d);
                g.FillEllipse(brush, cx - d * 0.35F, cy - d * 0.35F, d * 0.7F, d * 0.7F);
                break;
            }
            case "fauna":
            {
                // Bintang 4 sudut bergaya ornamen sayap
                var pts = new[]
                {
                    new PointF(cx, cy - r * 1.25F),
                    new PointF(cx + r * 0.42F, cy - r * 0.42F),
                    new PointF(cx + r * 1.25F, cy),
                    new PointF(cx + r * 0.42F, cy + r * 0.42F),
                    new PointF(cx, cy + r * 1.25F),
                    new PointF(cx - r * 0.42F, cy + r * 0.42F),
                    new PointF(cx - r * 1.25F, cy),
                    new PointF(cx - r * 0.42F, cy - r * 0.42F),
                };
                g.FillPolygon(brush, pts);
                break;
            }
            case "geometris":
            {
                // Belah ketupat ganda
                var luar = new[]
                {
                    new PointF(cx, cy - r * 1.2F),
                    new PointF(cx + r * 1.2F, cy),
                    new PointF(cx, cy + r * 1.2F),
                    new PointF(cx - r * 1.2F, cy),
                };
                g.DrawPolygon(pen, luar);
                float d = r * 0.75F;
                g.FillEllipse(brush, cx - d / 2F, cy - d / 2F, d, d);
                break;
            }
            default:
            {
                // Pelukis Nusantara: titik-titik palet melingkar
                float d = r * 0.65F;
                float off = r * 0.75F;
                g.FillEllipse(brush, cx - off - d / 2F, cy - off * 0.5F - d / 2F, d, d);
                g.FillEllipse(brush, cx + off - d / 2F, cy - off * 0.5F - d / 2F, d, d);
                g.FillEllipse(brush, cx - d / 2F, cy - off - d / 2F, d, d);
                g.FillEllipse(brush, cx - d / 2F, cy + off * 0.7F - d / 2F, d, d);
                break;
            }
        }
    }

    /// <summary>
    /// Menggambar ikon buku terbuka putih di dalam lencana persegi membulat.
    /// </summary>
    public static void GambarIkonBuku(Graphics g, RectangleF area, Color warna)
    {
        float cx = area.X + area.Width / 2F;
        float cy = area.Y + area.Height / 2F;
        float w = area.Width * 0.24F;
        float h = area.Height * 0.17F;

        using var pen = new Pen(warna, 2.2F) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        using var linePen = new Pen(warna, 1.5F) { StartCap = LineCap.Round, EndCap = LineCap.Round };

        // Halaman kiri & kanan buku terbuka
        var kiri = new[]
        {
            new PointF(cx, cy - h * 0.65F),
            new PointF(cx - w * 0.5F, cy - h),
            new PointF(cx - w, cy - h * 0.85F),
            new PointF(cx - w, cy + h * 0.85F),
            new PointF(cx - w * 0.5F, cy + h * 0.75F),
            new PointF(cx, cy + h),
        };
        var kanan = new[]
        {
            new PointF(cx, cy - h * 0.65F),
            new PointF(cx + w * 0.5F, cy - h),
            new PointF(cx + w, cy - h * 0.85F),
            new PointF(cx + w, cy + h * 0.85F),
            new PointF(cx + w * 0.5F, cy + h * 0.75F),
            new PointF(cx, cy + h),
        };
        g.DrawPolygon(pen, kiri);
        g.DrawPolygon(pen, kanan);

        // Garis tipis isi halaman
        g.DrawLine(linePen, cx - w * 0.72F, cy - h * 0.25F, cx - w * 0.28F, cy - h * 0.25F);
        g.DrawLine(linePen, cx - w * 0.72F, cy + h * 0.2F, cx - w * 0.28F, cy + h * 0.2F);
        g.DrawLine(linePen, cx + w * 0.28F, cy - h * 0.25F, cx + w * 0.72F, cy - h * 0.25F);
        g.DrawLine(linePen, cx + w * 0.28F, cy + h * 0.2F, cx + w * 0.72F, cy + h * 0.2F);
    }

    /// <summary>
    /// Menggambar ikon 4 kotak susunan untuk Jalur Susun Ragam Hias.
    /// </summary>
    public static void GambarIkonGrid(Graphics g, RectangleF area, Color warna)
    {
        float sq = area.Width * 0.21F;
        float gap = area.Width * 0.08F;
        float startX = area.X + (area.Width - (sq * 2 + gap)) / 2F;
        float startY = area.Y + (area.Height - (sq * 2 + gap)) / 2F;

        using var brush = new SolidBrush(warna);
        for (int r = 0; r < 2; r++)
        {
            for (int c = 0; c < 2; c++)
            {
                using var path = BuatJalurBulat(
                    new RectangleF(startX + c * (sq + gap), startY + r * (sq + gap), sq, sq),
                    2.5F);
                g.FillPath(brush, path);
            }
        }
    }

    /// <summary>
    /// Menggambar ikon centang halus untuk Jalur Latihan Soal.
    /// </summary>
    public static void GambarIkonCentang(Graphics g, RectangleF area, Color warna)
    {
        float cx = area.X + area.Width / 2F;
        float cy = area.Y + area.Height / 2F;
        float u = area.Width * 0.22F;

        using var pen = new Pen(warna, 3.0F) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        g.DrawLines(pen, new[]
        {
            new PointF(cx - u, cy + u * 0.05F),
            new PointF(cx - u * 0.2F, cy + u * 0.85F),
            new PointF(cx + u * 1.1F, cy - u * 0.75F),
        });
    }

    /// <summary>
    /// Menggambar ikon bintang 5 sudut untuk layar selesai.
    /// </summary>
    public static void GambarIkonBintang(Graphics g, RectangleF area, Color warna)
    {
        float cx = area.X + area.Width / 2F;
        float cy = area.Y + area.Height / 2F;
        float rLuar = Math.Min(area.Width, area.Height) * 0.32F;
        float rDalam = rLuar * 0.45F;

        var pts = new PointF[10];
        for (int i = 0; i < 10; i++)
        {
            double sudut = -Math.PI / 2.0 + i * Math.PI / 5.0;
            float r = i % 2 == 0 ? rLuar : rDalam;
            pts[i] = new PointF(cx + (float)(Math.Cos(sudut) * r), cy + (float)(Math.Sin(sudut) * r));
        }

        using var brush = new SolidBrush(warna);
        g.FillPolygon(brush, pts);
    }

    /// <summary>
    /// Menggambar bentuk motif dengan rotasi (0/90/180/270 derajat) dan tanda arah atas
    /// agar siswa dapat melihat hasil putaran potongan motif di papan susun.
    /// </summary>
    public static void GambarMotifTerputar(Graphics g, string namaMotif, string jenisMotif, int rotasi, RectangleF area, Color warna)
    {
        // Simpan state transformasi Graphics agar rotasi tidak memengaruhi gambar kontrol lain.
        var state = g.Save();
        try
        {
            float cx = area.X + area.Width / 2F;
            float cy = area.Y + area.Height / 2F;
            g.TranslateTransform(cx, cy);
            g.RotateTransform(rotasi);

            float r = Math.Min(area.Width, area.Height) * 0.30F;
            using var brush = new SolidBrush(warna);
            using var pen = new Pen(warna, 2.0F) { StartCap = LineCap.Round, EndCap = LineCap.Round };

            string kunciNama = namaMotif.ToLowerInvariant();

            // Gunakan aset PNG motif dari cache memori jika tersedia.
            var areaTerpusat = new RectangleF(-area.Width / 2F, -area.Height / 2F, area.Width, area.Height);
            if (GambarAsetMotif(g, namaMotif, areaTerpusat, rasioSkala: 0.72F))
            {
                // Penanda arah agar rotasi tetap terlihat.
                g.FillEllipse(brush, -2.5F, -r * 1.42F, 5F, 5F);
                return;
            }

            // Fallback: mekanisme gambar bawaan.
            if (kunciNama.Contains("daun") || kunciNama.Contains("sulur"))
            {
                // Bentuk daun miring dengan tulang daun
                var daun = new[]
                {
                    new PointF(0, -r * 1.1F),
                    new PointF(r * 0.85F, 0),
                    new PointF(0, r * 1.1F),
                    new PointF(-r * 0.85F, 0),
                };
                g.FillClosedCurve(brush, daun, FillMode.Winding, 0.55F);
                using var tulang = new Pen(CellPlacedBg, 1.8F);
                g.DrawLine(tulang, 0, -r * 0.7F, 0, r * 0.85F);
            }
            else if (kunciNama.Contains("kuncup") || kunciNama.Contains("segitiga"))
            {
                var tri = new[]
                {
                    new PointF(0, -r * 1.15F),
                    new PointF(r * 1.05F, r * 0.85F),
                    new PointF(-r * 1.05F, r * 0.85F),
                };
                g.FillPolygon(brush, tri);
            }
            else if (kunciNama.Contains("lingkaran"))
            {
                g.DrawEllipse(pen, -r, -r, r * 2F, r * 2F);
                g.FillEllipse(brush, -r * 0.45F, -r * 0.45F, r * 0.9F, r * 0.9F);
                // Penanda arah rotasi di sisi atas
                g.FillEllipse(brush, -r * 0.22F, -r * 1.25F, r * 0.44F, r * 0.44F);
            }
            else if (kunciNama.Contains("persegi"))
            {
                g.DrawRectangle(pen, -r * 0.9F, -r * 0.9F, r * 1.8F, r * 1.8F);
                g.FillRectangle(brush, -r * 0.45F, -r * 0.45F, r * 0.9F, r * 0.9F);
                g.FillEllipse(brush, -r * 0.2F, -r * 1.25F, r * 0.4F, r * 0.4F);
            }
            else if (kunciNama.Contains("ikan"))
            {
                var badan = new[]
                {
                    new PointF(r * 1.15F, 0),
                    new PointF(0, -r * 0.75F),
                    new PointF(-r * 0.8F, 0),
                    new PointF(0, r * 0.75F),
                };
                var ekor = new[]
                {
                    new PointF(-r * 0.65F, 0),
                    new PointF(-r * 1.25F, -r * 0.65F),
                    new PointF(-r * 1.25F, r * 0.65F),
                };
                g.FillPolygon(brush, badan);
                g.FillPolygon(brush, ekor);
            }
            else
            {
                // Default per jenis motif + titik penanda arah atas agar rotasi terlihat
                string kode = jenisMotif.ToLowerInvariant();
                GambarIkonMotif(g, kode, new RectangleF(-area.Width / 2F, -area.Height / 2F, area.Width, area.Height), warna);
                g.FillEllipse(brush, -2.5F, -r * 1.32F, 5F, 5F);
            }
        }
        finally
        {
            g.Restore(state);
        }
    }
}
