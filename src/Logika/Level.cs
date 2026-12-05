namespace Logika;

public class Level
{
    private const string AwalanKunci = "skor-";

    private readonly IPenyimpanan _penyimpanan;
    private readonly List<Tantangan> _daftarTantangan;
    private readonly HashSet<Tantangan> _selesai;

    public string Nama { get; private set; }

    public int JumlahBenar { get; private set; }

    public int SkorTerbaik { get; private set; }

    public Level(string nama, IPenyimpanan penyimpanan)
    {
        if (string.IsNullOrWhiteSpace(nama))
            throw new ArgumentException("Nama level tidak boleh kosong.", nameof(nama));

        if (penyimpanan == null)
            throw new ArgumentNullException(nameof(penyimpanan));

        Nama = nama;
        _penyimpanan = penyimpanan;
        _daftarTantangan = new List<Tantangan>();
        _selesai = new HashSet<Tantangan>();

        string? skorLama = penyimpanan.Muat(AwalanKunci + nama);
        if (int.TryParse(skorLama, out int skor))
            SkorTerbaik = skor;
    }

    public IReadOnlyList<Tantangan> DaftarTantangan
    {
        get { return _daftarTantangan; }
    }

    public void Tambah(Tantangan tantangan)
    {
        if (tantangan == null)
            throw new ArgumentNullException(nameof(tantangan));

        tantangan.JawabanDiperiksa += CatatHasil;
        _daftarTantangan.Add(tantangan);
    }

    private void CatatHasil(object? pengirim, HasilPeriksa hasil)
    {
        if (!hasil.Berhasil)
            return;

        Tantangan? tantangan = pengirim as Tantangan;
        if (tantangan == null)
            return;

        if (_selesai.Contains(tantangan))
            return;

        _selesai.Add(tantangan);
        JumlahBenar++;

        if (JumlahBenar > SkorTerbaik)
        {
            SkorTerbaik = JumlahBenar;
            _penyimpanan.Simpan(AwalanKunci + Nama, SkorTerbaik.ToString());
        }
    }
}