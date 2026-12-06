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
