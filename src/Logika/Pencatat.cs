namespace Logika;

public class Pencatat : IDisposable
{
    private readonly IPenyimpanan _penyimpanan;
    private readonly string _kunci;
    private readonly List<string> _catatan;
    private bool _tertutup;

    public Pencatat(IPenyimpanan penyimpanan, string kunci)
    {
        if (penyimpanan == null)
            throw new ArgumentNullException(nameof(penyimpanan));

        if (string.IsNullOrWhiteSpace(kunci))
            throw new ArgumentException("Kunci catatan tidak boleh kosong.", nameof(kunci));

        _penyimpanan = penyimpanan;
        _kunci = kunci;
        _catatan = new List<string>();

        string? catatanLama = penyimpanan.Muat(kunci);
        if (catatanLama != null)
            _catatan.Add(catatanLama);
    }

    public void Catat(string pesan)
    {
        if (_tertutup)
            throw new ObjectDisposedException(nameof(Pencatat));

        _catatan.Add(pesan);
    }

    public void Dispose()
    {
        if (_tertutup)
            return;

        _penyimpanan.Simpan(_kunci, string.Join(Environment.NewLine, _catatan));
        _tertutup = true;
    }
}