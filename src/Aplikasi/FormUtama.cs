using Aplikasi.Services;
using Logika;

namespace Aplikasi;

/// <summary>
/// Jendela utama aplikasi Susun Ragam Hias yang berperan sebagai shell navigasi antarlayar.
/// </summary>
public class FormUtama : Form
{
    private readonly Panel _panelKonten;
    private readonly IPenyimpanan _penyimpanan;

    public IPenyimpanan Penyimpanan => _penyimpanan;

    public FormUtama()
    {
        _penyimpanan = new PenyimpananBerkas("SusunRagamHias");

        Text = "Susun Ragam Hias";
        ClientSize = new Size(1200, 680);
        MinimumSize = new Size(1024, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 14F);
        BackColor = Color.FromArgb(248, 246, 240);

        _panelKonten = new Panel
        {
            Dock = DockStyle.Fill,
        };
        Controls.Add(_panelKonten);

        TampilkanLayar(BuatLayarPlaceholder());
    }

    /// <summary>
    /// Mengganti layar aktif di dalam panel konten utama dan membersihkan layar sebelumnya.
    /// </summary>
    public void TampilkanLayar(UserControl layar)
    {
        ArgumentNullException.ThrowIfNull(layar);

        SuspendLayout();
        _panelKonten.SuspendLayout();
        try
        {
            while (_panelKonten.Controls.Count > 0)
            {
                var lama = _panelKonten.Controls[0];
                _panelKonten.Controls.RemoveAt(0);
                lama.Dispose();
            }

            layar.Dock = DockStyle.Fill;
            _panelKonten.Controls.Add(layar);
        }
        finally
        {
            _panelKonten.ResumeLayout(true);
            ResumeLayout(true);
        }
    }

    private static UserControl BuatLayarPlaceholder()
    {
        var layar = new UserControl
        {
            BackColor = Color.FromArgb(248, 246, 240),
        };

        var labelJudul = new Label
        {
            Text = "Susun Ragam Hias",
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            ForeColor = Color.FromArgb(45, 55, 72),
            AutoSize = true,
            Location = new Point(48, 48),
        };

        var labelInfo = new Label
        {
            Text = "Shell navigasi siap digunakan. Layar awal sedang disiapkan.",
            Font = new Font("Segoe UI", 14F),
            ForeColor = Color.FromArgb(74, 85, 104),
            AutoSize = true,
            Location = new Point(48, 108),
        };

        layar.Controls.Add(labelJudul);
        layar.Controls.Add(labelInfo);
        return layar;
    }
//xt = $"Nilai tersimpan: {_penghitung.Nilai}";
//xt = $"Nilai tersimpan: {_penghitung.Nilai}";
//xt = $"Nilai tersimpan: {_penghitung.Nilai}";
}
