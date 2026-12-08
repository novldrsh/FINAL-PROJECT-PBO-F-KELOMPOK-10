namespace Logika;

// Hasil ini baru dibuat ketika seluruh level selesai.
public sealed record HasilSoal(
    Soal Soal,
    IReadOnlyList<string> JawabanSiswa,
    IReadOnlyList<string> KunciJawaban,
    bool Benar)
{
    public string Pembahasan => Soal.Penjelasan;
    public int Poin => Benar ? Kuis.PoinBenar : 0;
}

public sealed class Kuis
{
    internal const int PoinBenar = 10;
    private const int JumlahPG = 5;
    private const int JumlahSG = 2;
    private const int JumlahMJ = 3;
    private const int JumlahSoal = JumlahPG + JumlahSG + JumlahMJ;
    private const int SkorMaksimum = JumlahSoal * PoinBenar;
    private const int LevelAwal = 1;
    private const int LevelAkhir = 3;
    private const int BintangMaksimum = 3;
    private const int AmbangDuaBintang = 80;
    private const int AmbangSatuBintang = 50;

    private readonly IPenyimpanan _penyimpanan;
    private readonly IReadOnlyList<Soal> _daftarSoal;
    private readonly Dictionary<string, IReadOnlyList<string>> _jawaban = new(StringComparer.Ordinal);
    private int _indeks;

    public int Nomor { get; }
    public string Nama => $"Level {Nomor}";
    public IReadOnlyList<Soal> DaftarSoal => _daftarSoal;
    public int Indeks => _indeks;
    public Soal SoalAktif => _daftarSoal[_indeks];
    public int JumlahDijawab => _daftarSoal.Count(s => SudahDijawab(s.Id));
    public bool BisaSelesai => !Selesai && JumlahDijawab == _daftarSoal.Count;
    public bool Selesai { get; private set; }
    public IReadOnlyList<HasilSoal> HasilAkhir { get; private set; } = Array.Empty<HasilSoal>();
    public int JumlahBenar => HasilAkhir.Count(h => h.Benar);
    public int JumlahSalah => HasilAkhir.Count(h => !h.Benar);
    public int Skor => JumlahBenar * PoinBenar;
    public int SkorTerbaik { get; private set; }
    public bool Tuntas => Selesai && JumlahBenar == _daftarSoal.Count;
    public bool PernahTuntas { get; private set; }
    public event EventHandler? SkorBerubah;
    public event EventHandler? LevelSelesai;

    public Kuis(int nomor, IPenyimpanan penyimpanan, IEnumerable<Soal> soal)
    {
        if (nomor is < LevelAwal or > LevelAkhir) throw new ArgumentOutOfRangeException(nameof(nomor));
        ArgumentNullException.ThrowIfNull(penyimpanan);
        ArgumentNullException.ThrowIfNull(soal);
        var daftar = soal.ToArray();
        if (daftar.Length != JumlahSoal || daftar.Any(x => x is null) ||
            daftar.Select(x => x.Id).Distinct(StringComparer.Ordinal).Count() != JumlahSoal ||
            daftar.Count(x => x.Jenis == JenisSoal.PilihanTunggal) != JumlahPG ||
            daftar.Count(x => x.Jenis == JenisSoal.SeleksiGambar) != JumlahSG ||
            daftar.Count(x => x.Jenis == JenisSoal.Menjodohkan) != JumlahMJ)
            throw new ArgumentException("Setiap level harus berisi 5 PG, 2 seleksi gambar, dan 3 menjodohkan.", nameof(soal));
        Nomor = nomor;
        _penyimpanan = penyimpanan;
        _daftarSoal = Array.AsReadOnly(daftar);
        SkorTerbaik = MuatAngka($"skor-kuis-{Nomor}", 0, 0, SkorMaksimum);
        PernahTuntas = penyimpanan.Muat($"tuntas-kuis-{Nomor}") == "ya";
    }

    // Menyimpan pilihan soal aktif, tanpa memeriksa kunci atau mengubah skor.
    public bool SimpanJawaban(IEnumerable<string> jawaban)
    {
        if (Selesai) return false;
        ArgumentNullException.ThrowIfNull(jawaban);
        _jawaban[SoalAktif.Id] = Array.AsReadOnly(jawaban.Distinct(StringComparer.Ordinal).ToArray());
        return true;
    }

    public IReadOnlyList<string> AmbilJawaban(string id) =>
        _jawaban.TryGetValue(id, out var jawaban) ? jawaban : Array.Empty<string>();

    public bool SudahDijawab(string id)
    {
        var soal = _daftarSoal.FirstOrDefault(s => s.Id == id);
        return soal is not null && soal.JawabanLengkap(AmbilJawaban(id));
    }

    public bool PindahKe(int indeks)
    {
        if (Selesai || indeks < 0 || indeks >= _daftarSoal.Count) return false;
        _indeks = indeks;
        return true;
    }

    public bool Berikutnya() => PindahKe(_indeks + 1);
    public bool Sebelumnya() => PindahKe(_indeks - 1);

    // Satu kali penilaian, hanya setelah semua jawaban lengkap.
    public bool Selesaikan()
    {
        if (!BisaSelesai) return false;
        var hasil = new List<HasilSoal>();
        foreach (var soal in _daftarSoal)
        {
            var jawaban = AmbilJawaban(soal.Id);
            var diperiksa = soal.PeriksaJawaban(jawaban);
            hasil.Add(new HasilSoal(soal, jawaban, soal.AmbilKunci(), diperiksa.Berhasil));
        }
        HasilAkhir = hasil.AsReadOnly();
        Selesai = true;
        SimpanProgres();
        SkorBerubah?.Invoke(this, EventArgs.Empty);
        LevelSelesai?.Invoke(this, EventArgs.Empty);
        return true;
    }

    private void SimpanProgres()
    {
        if (Skor > SkorTerbaik)
        {
            _penyimpanan.Simpan($"skor-kuis-{Nomor}", Skor.ToString());
            SkorTerbaik = Skor;
        }
        int bintang = SkorTerbaik >= SkorMaksimum ? BintangMaksimum : SkorTerbaik >= AmbangDuaBintang ? 2 : SkorTerbaik >= AmbangSatuBintang ? 1 : 0;
        _penyimpanan.Simpan($"bintangLevel{Nomor}",
            Math.Max(bintang, MuatAngka($"bintangLevel{Nomor}", 0, 0, BintangMaksimum)).ToString());
        if (!Tuntas) return;

        _penyimpanan.Simpan($"tuntas-kuis-{Nomor}", "ya");
        PernahTuntas = true;
        int terbuka = Math.Max(MuatAngka("levelTerbuka", LevelAwal, LevelAwal, LevelAkhir), Math.Min(LevelAkhir, Nomor + 1));
        _penyimpanan.Simpan("levelTerbuka", terbuka.ToString());
    }

    private int MuatAngka(string kunci, int baku, int min, int max) =>
        int.TryParse(_penyimpanan.Muat(kunci), out int n) ? Math.Clamp(n, min, max) : baku;
}
