using System.Drawing.Drawing2D;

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

    // Status & bintang
    public static readonly Color StatusStar = ColorTranslator.FromHtml("#D97706");
    public static readonly Color StatusDoneBg = ColorTranslator.FromHtml("#E8F3EB");
    public static readonly Color StatusDoneText = ColorTranslator.FromHtml("#2C633F");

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
}
