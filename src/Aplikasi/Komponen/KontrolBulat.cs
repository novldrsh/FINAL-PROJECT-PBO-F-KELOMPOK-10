using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Aplikasi.Komponen;

/// <summary>
/// Panel bersudut membulat dengan garis tepi halus 1px dan dukungan klik opsional.
/// </summary>
public class PanelBulat : Panel
{
    private bool _sedangHover;

    public int RadiusSudut { get; set; } = 16;
    public Color WarnaIsi { get; set; } = TemaAplikasi.BgSurface;
    public Color? WarnaHover { get; set; }
    public Color WarnaTepi { get; set; } = TemaAplikasi.BorderHairline;
    public float LebarTepi { get; set; } = 1F;

    public PanelBulat()
    {
        // Aktifkan double buffering dan latar transparan agar sudut membulat tampil halus tanpa kedip.
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        if (WarnaHover.HasValue)
        {
            _sedangHover = true;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_sedangHover)
        {
            _sedangHover = false;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
        using var path = TemaAplikasi.BuatJalurBulat(rect, RadiusSudut);
        using var fill = new SolidBrush(_sedangHover && WarnaHover.HasValue ? WarnaHover.Value : WarnaIsi);
        e.Graphics.FillPath(fill, path);

        if (LebarTepi > 0F)
        {
            using var pen = new Pen(WarnaTepi, LebarTepi);
            e.Graphics.DrawPath(pen, path);
        }
    }
}

/// <summary>
/// Tombol berbentuk pil atau bulat dengan anti-aliasing dan efek hover.
/// </summary>
public class TombolPil : Control
{
    private bool _sedangHover;

    public int RadiusSudut { get; set; } = 999;
    public Color WarnaLatar { get; set; } = TemaAplikasi.AccentPrimary;
    public Color WarnaHover { get; set; } = TemaAplikasi.AccentPrimaryHover;
    public Color WarnaTeks { get; set; } = TemaAplikasi.AccentOnPrimary;
    public Color WarnaTepi { get; set; } = Color.Transparent;
    public float LebarTepi { get; set; } = 0F;

    public TombolPil()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        BackColor = Color.Transparent;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _sedangHover = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _sedangHover = false;
        Invalidate();
    }

    // Izinkan tombol keyboard Enter dan Space memicu klik agar mudah diakses tanpa mouse.
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode is Keys.Enter or Keys.Space)
        {
            OnClick(EventArgs.Empty);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        var rect = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
        using var path = TemaAplikasi.BuatJalurBulat(rect, RadiusSudut);

        Color bg = !Enabled
            ? TemaAplikasi.BgMuted
            : (_sedangHover ? WarnaHover : WarnaLatar);
        Color fg = !Enabled ? TemaAplikasi.TextMuted : WarnaTeks;

        using var fill = new SolidBrush(bg);
        e.Graphics.FillPath(fill, path);

        if (LebarTepi > 0F && WarnaTepi != Color.Transparent)
        {
            using var pen = new Pen(WarnaTepi, LebarTepi);
            e.Graphics.DrawPath(pen, path);
        }

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            ClientRectangle,
            fg,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

/// <summary>
/// Bilah progres berbentuk pil membulat.
/// </summary>
public class BilahProgres : Control
{
    private float _rasio;

    public float Rasio
    {
        get => _rasio;
        set
        {
            _rasio = Math.Clamp(value, 0F, 1F);
            Invalidate();
        }
    }

    public Color WarnaTrack { get; set; } = TemaAplikasi.AccentTrack;
    public Color WarnaIsi { get; set; } = TemaAplikasi.AccentPrimary;

    public BilahProgres()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        Height = 10;
        BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var trackRect = new RectangleF(0, 0, Width - 1, Height - 1);
        using var trackPath = TemaAplikasi.BuatJalurBulat(trackRect, Height / 2F);
        using var trackBrush = new SolidBrush(WarnaTrack);
        e.Graphics.FillPath(trackBrush, trackPath);

        float fillWidth = Math.Max(0F, (Width - 1) * _rasio);
        if (fillWidth >= Height * 0.5F)
        {
            var fillRect = new RectangleF(0, 0, fillWidth, Height - 1);
            using var fillPath = TemaAplikasi.BuatJalurBulat(fillRect, Height / 2F);
            using var fillBrush = new SolidBrush(WarnaIsi);
            e.Graphics.FillPath(fillBrush, fillPath);
        }
    }
}

/// <summary>
/// Tombol avatar bulat di bilah atas dengan emblem motif dan lencana sunting kecil.
/// </summary>
public class TombolAvatar : Control
{
    private bool _sedangHover;
    private string _kodeAvatar = "flora";

    public string KodeAvatar
    {
        get => _kodeAvatar;
        set
        {
            _kodeAvatar = value;
            Invalidate();
        }
    }

    public TombolAvatar()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
        Size = new Size(48, 48);
        Cursor = Cursors.Hand;
        BackColor = Color.Transparent;
        AccessibleName = "Ubah Profil";
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _sedangHover = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _sedangHover = false;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var lingkaran = new RectangleF(2F, 2F, Width - 6F, Height - 6F);
        using var bg = new SolidBrush(_sedangHover ? TemaAplikasi.AccentTint : TemaAplikasi.BgSurface);
        using var border = new Pen(TemaAplikasi.AccentPrimary, 2F);
        e.Graphics.FillEllipse(bg, lingkaran);
        e.Graphics.DrawEllipse(border, lingkaran);

        TemaAplikasi.GambarIkonMotif(e.Graphics, _kodeAvatar, lingkaran, TemaAplikasi.AccentPrimary);

        // Lencana kecil di kanan bawah menandakan bisa diklik untuk ubah profil
        var badge = new RectangleF(Width - 17F, Height - 17F, 15F, 15F);
        using var badgeBg = new SolidBrush(TemaAplikasi.AccentPrimary);
        using var badgeBorder = new Pen(TemaAplikasi.BgCanvas, 1.5F);
        e.Graphics.FillEllipse(badgeBg, badge);
        e.Graphics.DrawEllipse(badgeBorder, badge);

        using var pensil = new Pen(Color.White, 1.4F);
        e.Graphics.DrawLine(pensil, badge.X + 4.5F, badge.Y + 10.5F, badge.X + 10.5F, badge.Y + 4.5F);
    }
}

/// <summary>
/// Lencana lingkaran untuk ikon motif, nomor langkah alur belajar, atau tombol putar.
/// </summary>
public class LingkaranIkon : Control
{
    public Color WarnaLatar { get; set; } = TemaAplikasi.BgSubtle;
    public Color WarnaTepi { get; set; } = Color.Transparent;
    public Color WarnaSimbol { get; set; } = TemaAplikasi.TextPrimary;
    public string? KodeMotif { get; set; }
    public string? NamaAsetMotif { get; set; }
    public bool GambarPanahPutar { get; set; }

    public LingkaranIkon()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = new Font("Segoe UI", 14F, FontStyle.Bold);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        var rect = new RectangleF(1F, 1F, Width - 2.5F, Height - 2.5F);
        using var bg = new SolidBrush(WarnaLatar);
        e.Graphics.FillEllipse(bg, rect);

        if (WarnaTepi != Color.Transparent)
        {
            using var pen = new Pen(WarnaTepi, 1.2F);
            e.Graphics.DrawEllipse(pen, rect);
        }

        // Pakai aset PNG jika tersedia, atau gambar ikon vektor dan teks sebagai cadangan.
        if (!string.IsNullOrEmpty(NamaAsetMotif) &&
            TemaAplikasi.GambarAsetMotif(e.Graphics, NamaAsetMotif, rect, rasioSkala: 0.70F))
        {
            return;
        }

        if (!string.IsNullOrEmpty(KodeMotif))
        {
            TemaAplikasi.GambarIkonMotif(e.Graphics, KodeMotif, rect, WarnaSimbol);
        }
        else if (GambarPanahPutar)
        {
            float cx = Width / 2F + 1F;
            float cy = Height / 2F;
            var pts = new[]
            {
                new PointF(cx - 4F, cy - 5.5F),
                new PointF(cx + 5.5F, cy),
                new PointF(cx - 4F, cy + 5.5F),
            };
            using var brush = new SolidBrush(WarnaSimbol);
            e.Graphics.FillPolygon(brush, pts);
        }
        else if (!string.IsNullOrEmpty(Text))
        {
            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                ClientRectangle,
                WarnaSimbol,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}

public enum JenisIkonKotak
{
    Buku,
    Grid,
    Centang,
    Bintang,
}

/// <summary>
/// Lencana persegi bersudut membulat (48x48) berisi ikon vektor putih sesuai desain Figma.
/// </summary>
public class KotakIkon : Control
{
    public Color WarnaLatar { get; set; } = TemaAplikasi.AccentPrimary;
    public Color WarnaIkon { get; set; } = TemaAplikasi.AccentOnPrimary;
    public int RadiusSudut { get; set; } = 12;
    public JenisIkonKotak Jenis { get; set; } = JenisIkonKotak.Grid;

    public KotakIkon()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        Size = new Size(48, 48);
        BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
        using var path = TemaAplikasi.BuatJalurBulat(rect, RadiusSudut);
        using var bg = new SolidBrush(WarnaLatar);
        e.Graphics.FillPath(bg, path);

        switch (Jenis)
        {
            case JenisIkonKotak.Buku:
                TemaAplikasi.GambarIkonBuku(e.Graphics, rect, WarnaIkon);
                break;
            case JenisIkonKotak.Centang:
                TemaAplikasi.GambarIkonCentang(e.Graphics, rect, WarnaIkon);
                break;
            case JenisIkonKotak.Bintang:
                TemaAplikasi.GambarIkonBintang(e.Graphics, rect, WarnaIkon);
                break;
            default:
                TemaAplikasi.GambarIkonGrid(e.Graphics, rect, WarnaIkon);
                break;
        }
    }
}

/// <summary>
/// Diagram petak mini untuk menggambarkan kaidah Pengulangan, Simetri, dan Keseimbangan.
/// </summary>
public class DiagramKaidahMini : Control
{
    public string KodeKaidah { get; set; } = "pengulangan";
    public bool Aktif { get; set; } = true;
    public bool DuaBaris { get; set; }

    public DiagramKaidahMini()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var kotakLuar = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
        using var pathLuar = TemaAplikasi.BuatJalurBulat(kotakLuar, 12F);
        using var bgLuar = new SolidBrush(Aktif ? TemaAplikasi.BgCanvas : TemaAplikasi.BgMuted);
        using var tepiLuar = new Pen(TemaAplikasi.BorderHairline, 1F);
        e.Graphics.FillPath(bgLuar, pathLuar);
        e.Graphics.DrawPath(tepiLuar, pathLuar);

        int jmlBaris = DuaBaris ? 2 : 1;
        int jmlKolom = 4;
        bool adaSumbu = KodeKaidah is "simetri" or "keseimbangan";
        float sumbuGap = adaSumbu ? 12F : 0F;
        float celah = 6F;

        float ukuran = Math.Min(
            (Width - 24F - celah * (jmlKolom - 1) - sumbuGap) / jmlKolom,
            (Height - 16F - celah * (jmlBaris - 1)) / jmlBaris);
        ukuran = Math.Clamp(ukuran, 24F, 44F);

        float totalW = ukuran * jmlKolom + celah * (jmlKolom - 1) + sumbuGap;
        float totalH = ukuran * jmlBaris + celah * (jmlBaris - 1);
        float startX = (Width - totalW) / 2F;
        float startY = (Height - totalH) / 2F;

        // Peta contoh susunan mini untuk tiap kaidah agar siswa langsung melihat pola aturannya.
        string[,] pola = KodeKaidah switch
        {
            "simetri" => new[,]
            {
                { "flora", "geometris", "geometris", "flora" },
                { "fauna", "flora", "flora", "fauna" },
            },
            "keseimbangan" => new[,]
            {
                { "geometris", "", "flora", "flora" },
                { "flora", "flora", "", "geometris" },
            },
            _ => new[,]
            {
                { "flora", "geometris", "flora", "geometris" },
                { "geometris", "flora", "geometris", "flora" },
            },
        };

        if (adaSumbu)
        {
            float sx = startX + ukuran * 2 + celah + sumbuGap / 2F;
            using var sumbuPen = new Pen(Aktif ? TemaAplikasi.AccentPrimary : TemaAplikasi.BorderStrong, 2F);
            e.Graphics.DrawLine(sumbuPen, sx, startY - 2F, sx, startY + totalH + 2F);
        }

        for (int r = 0; r < jmlBaris; r++)
        {
            for (int c = 0; c < jmlKolom; c++)
            {
                float extraX = adaSumbu && c >= 2 ? sumbuGap : 0F;
                float x = startX + c * (ukuran + celah) + extraX;
                float y = startY + r * (ukuran + celah);
                var sel = new RectangleF(x, y, ukuran, ukuran);
                string isi = pola[r, c];

                Color bgSel = string.IsNullOrEmpty(isi)
                    ? TemaAplikasi.BgSurface
                    : (Aktif ? TemaAplikasi.CellPlacedBg : TemaAplikasi.BgSubtle);
                Color tepiSel = string.IsNullOrEmpty(isi)
                    ? TemaAplikasi.BorderHairline
                    : (Aktif ? TemaAplikasi.CellPlacedBorder : TemaAplikasi.BorderHairline);

                using var pSel = TemaAplikasi.BuatJalurBulat(sel, 6F);
                using var bSel = new SolidBrush(bgSel);
                using var penSel = new Pen(tepiSel, 1F);
                e.Graphics.FillPath(bSel, pSel);
                e.Graphics.DrawPath(penSel, pSel);

                if (!string.IsNullOrEmpty(isi))
                {
                    string namaAset = isi switch
                    {
                        "flora" => "bunga",
                        "fauna" => "burung",
                        "geometris" => "belah-ketupat",
                        _ => isi,
                    };

                    if (!TemaAplikasi.GambarAsetMotif(e.Graphics, namaAset, sel, rasioSkala: 0.74F, redup: !Aktif))
                    {
                        TemaAplikasi.GambarIkonMotif(
                            e.Graphics,
                            isi,
                            sel,
                            Aktif ? TemaAplikasi.TextPrimary : TemaAplikasi.TextMuted);
                    }
                }
            }
        }
    }
}
