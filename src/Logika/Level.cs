namespace Logika;

// kumpulan tantangan dalam satu level, menghitung dan menyimpan skor
public class Level
{
    private const string AwalanSkor = "skor-";
    private const string AwalanTuntas = "tuntas-";
    private const string NilaiTuntas = "ya";
    private const int PoinSusunan = 10;
    private const int PoinTebakan = 10;

    private readonly IPenyimpanan _penyimpanan;
    private readonly List<Tantangan> _daftarTantangan;
    private readonly HashSet<Tantangan> _susunanDihitung;
    private readonly HashSet<Tantangan> _tebakanDihitung;
    private bool _selesaiDiSesiIni;

    public string Nama { get; private set; }

    public int Skor { get; private set; }

    public int SkorTerbaik { get; private set; }

    public bool Tuntas { get; private set; }

    // Memberi tahu tampilan setiap kali skor level bertambah.
    public event EventHandler? SkorBerubah;

    // Memberi tahu tampilan saat seluruh tantangan pada level ini tuntas.
    public event EventHandler? LevelSelesai;

    public static bool Terbuka(string? namaLevelSebelumnya, IPenyimpanan penyimpanan)
    {
        if (penyimpanan == null)
            throw new ArgumentNullException(nameof(penyimpanan));

        if (string.IsNullOrWhiteSpace(namaLevelSebelumnya))
            return true;

        return penyimpanan.Muat(AwalanTuntas + namaLevelSebelumnya) == NilaiTuntas;
    }

    public Level(string nama, IPenyimpanan penyimpanan)
    {
        if (string.IsNullOrWhiteSpace(nama))
            throw new ArgumentException("Nama level tidak boleh kosong.", nameof(nama));

        if (penyimpanan == null)
            throw new ArgumentNullException(nameof(penyimpanan));

        Nama = nama;
        _penyimpanan = penyimpanan;
        _daftarTantangan = new List<Tantangan>();
        _susunanDihitung = new HashSet<Tantangan>();
        _tebakanDihitung = new HashSet<Tantangan>();

        string? skorLama = penyimpanan.Muat(AwalanSkor + nama);
        if (int.TryParse(skorLama, out int skor))
            SkorTerbaik = skor;

        Tuntas = penyimpanan.Muat(AwalanTuntas + nama) == NilaiTuntas;
    }

    public IReadOnlyList<Tantangan> DaftarTantangan
    {
        get { return _daftarTantangan; }
    }

    public void Tambah(Tantangan tantangan)
    {
        if (tantangan == null)
            throw new ArgumentNullException(nameof(tantangan));

        // setiap jawaban yang diperiksa di tantangan ini akan masuk ke CatatHasil
        tantangan.JawabanDiperiksa += CatatHasil;
        _daftarTantangan.Add(tantangan);
    }

    // dijalankan setiap kali Tantangan memicu JawabanDiperiksa
    private void CatatHasil(object? pengirim, HasilPeriksa hasil)
    {
        if (!hasil.Berhasil)
            return;

        Tantangan? tantangan = pengirim as Tantangan;
        if (tantangan == null)
            return;

        int skorSebelum = Skor;

        // poin susunan hanya dihitung sekali per tantangan
        if (tantangan.SusunanBenar && !_susunanDihitung.Contains(tantangan))
        {
            _susunanDihitung.Add(tantangan);
            Skor += PoinSusunan;
        }

        // poin tebakan juga hanya dihitung sekali per tantangan
        if (tantangan.TebakanBenar && !_tebakanDihitung.Contains(tantangan))
        {
            _tebakanDihitung.Add(tantangan);
            Skor += PoinTebakan;
        }

        SimpanSkor();
        if (Skor != skorSebelum)
            SkorBerubah?.Invoke(this, EventArgs.Empty);

        PeriksaTuntas();
    }

    private void SimpanSkor()
    {
        // skor hanya disimpan kalau lebih tinggi dari skor terbaik
        if (Skor <= SkorTerbaik)
            return;

        SkorTerbaik = Skor;
        _penyimpanan.Simpan(AwalanSkor + Nama, SkorTerbaik.ToString());
    }

    private void PeriksaTuntas()
    {
        if (_selesaiDiSesiIni || _daftarTantangan.Count == 0)
            return;

        foreach (Tantangan tantangan in _daftarTantangan)
        {
            if (!tantangan.Tuntas)
                return;
        }

        _selesaiDiSesiIni = true;
        if (!Tuntas)
        {
            Tuntas = true;
            _penyimpanan.Simpan(AwalanTuntas + Nama, NilaiTuntas);
        }

        LevelSelesai?.Invoke(this, EventArgs.Empty);
    }
}