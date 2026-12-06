using Aplikasi.Layar;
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

        TampilkanLayar(BuatLayarAwal());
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

    private LayarAwal BuatLayarAwal()
    {
        return new LayarAwal(
            _penyimpanan,
            saatMulaiLevel: level => MessageBox.Show(
                this,
                $"Level {level} dipilih. Layar Kenali Motif dan Layar Menyusun akan dihubungkan pada PR berikutnya.",
                "Susun Ragam Hias",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information),
            saatBukaLatihan: () => MessageBox.Show(
                this,
                "Layar Latihan Soal akan dihubungkan pada PR berikutnya.",
                "Susun Ragam Hias",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information),
            saatPilihKategori: kategori => MessageBox.Show(
                this,
                $"Kategori motif \"{kategori}\" dipilih. Layar Kenali Motif akan dihubungkan pada PR berikutnya.",
                "Susun Ragam Hias",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information),
            saatPilihLangkah: langkah => MessageBox.Show(
                this,
                $"Langkah \"{langkah}\" dipilih. Layar tujuan akan dihubungkan pada PR berikutnya.",
                "Susun Ragam Hias",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information));
    }
}
