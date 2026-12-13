using Aplikasi.Komponen;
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
        // Satu instance penyimpanan dipakai bersama oleh seluruh layar lewat dependency injection.
        _penyimpanan = new PenyimpananBerkas("SusunRagamHias");

        Text = "Susun Ragam Hias";
        ClientSize = new Size(1200, 680);
        MinimumSize = new Size(1024, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 14F);
        BackColor = TemaAplikasi.BgCanvas;

        _panelKonten = new Panel
        {
            Dock = DockStyle.Fill,
        };
        Controls.Add(_panelKonten);

        BukaBeranda();
    }

    /// <summary>
    /// Mengganti layar aktif di dalam panel konten utama dan membersihkan layar sebelumnya.
    /// </summary>
    public void TampilkanLayar(UserControl layar)
    {
        ArgumentNullException.ThrowIfNull(layar);

        // Tahan layout sementara agar pergantian UserControl tidak berkedip.
        SuspendLayout();
        _panelKonten.SuspendLayout();
        try
        {
            // Buang layar lama beserta resource GDI miliknya sebelum memasang layar baru.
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

    // Layar memanggil callback ini untuk berpindah halaman tanpa mengenal FormUtama secara langsung.
    private void BukaBeranda()
    {
        TampilkanLayar(new LayarAwal(
            _penyimpanan,
            saatBukaMateri: BukaMateri,
            saatBukaSusun: BukaPilihLevelSusun,
            saatBukaLatihan: BukaPilihLevelKuis));
    }

    private void BukaMateri()
    {
        TampilkanLayar(new LayarMateri(_penyimpanan, saatKembali: BukaBeranda));
    }

    private void BukaPilihLevelSusun()
    {
        TampilkanLayar(new LayarPilihLevelSusun(
            _penyimpanan,
            saatKembali: BukaBeranda,
            saatMulaiLevel: BukaSusun));
    }

    private void BukaSusun(int nomorLevel)
    {
        TampilkanLayar(new LayarSusun(
            nomorLevel,
            _penyimpanan,
            saatKembaliPilihLevel: BukaPilihLevelSusun,
            saatLevelSelesai: (nomor, skor, jumlahSoal) =>
                BukaLevelSusunSelesai(nomor, skor, jumlahSoal)));
    }

    private void BukaLevelSusunSelesai(int nomorLevel, int skorTotal, int jumlahSoal)
    {
        TampilkanLayar(new LayarLevelSusunSelesai(
            nomorLevel,
            skorTotal,
            jumlahSoal,
            _penyimpanan,
            saatUlangi: () => BukaSusun(nomorLevel),
            saatLevelBerikutnya: BukaSusun,
            saatBeranda: BukaBeranda));
    }

    private void BukaPilihLevelKuis()
    {
        TampilkanLayar(new LayarPilihLevelKuis(
            _penyimpanan,
            saatKembali: BukaBeranda,
            saatMulaiKuis: BukaKuis));
    }

    private void BukaKuis(int nomorLevel)
    {
        TampilkanLayar(new LayarKuis(
            nomorLevel,
            _penyimpanan,
            saatKembaliPilihLevel: BukaPilihLevelKuis,
            saatKuisSelesai: BukaKuisSelesai));
    }

    private void BukaKuisSelesai(Kuis kuis)
    {
        TampilkanLayar(new LayarKuisSelesai(
            kuis,
            _penyimpanan,
            saatUlangi: () => BukaKuis(kuis.Nomor),
            saatLevelBerikutnya: BukaKuis,
            saatBeranda: BukaBeranda));
    }
}
