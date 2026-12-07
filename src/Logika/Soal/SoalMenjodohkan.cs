namespace Logika;

public enum ModePasangan { SatuKeSatu, SatuKeBanyak, BanyakKeBanyak }

public sealed class SoalMenjodohkan : Soal
{
    private readonly HashSet<string> _kunci;
    public IReadOnlyList<OpsiSoal> Kiri { get; }
    public IReadOnlyList<OpsiSoal> Kanan { get; }
    public ModePasangan Mode { get; }
    public int? MaksimumPerKiri { get; }
    public override JenisSoal Jenis => JenisSoal.Menjodohkan;

    public override string Petunjuk => Mode switch
    {
        ModePasangan.SatuKeSatu => "Pasangkan setiap item dengan satu jawaban.",
        ModePasangan.SatuKeBanyak => "Setiap jawaban di kanan digunakan sekali.",
        _ => MaksimumPerKiri is int jumlah
            ? $"Pilih {jumlah} jawaban untuk setiap kasus. Jawaban boleh digunakan kembali."
            : "Jawaban boleh digunakan kembali."
    };

    public SoalMenjodohkan(string id, string pertanyaan, IEnumerable<OpsiSoal> kiri,
        IEnumerable<OpsiSoal> kanan, IEnumerable<Pasangan> kunci, ModePasangan mode,
        string penjelasan, string sumber, int? maksimumPerKiri = null)
        : base(id, pertanyaan, penjelasan, sumber)
    {
        Kiri = Bekukan(kiri, x => x.Id);
        Kanan = Bekukan(kanan, x => x.Id);
        Mode = mode;
        MaksimumPerKiri = maksimumPerKiri;
        if (!Enum.IsDefined(mode) || maksimumPerKiri is < 1)
            throw new ArgumentException("Aturan soal tidak sesuai.");
        ArgumentNullException.ThrowIfNull(kunci);
        var pasangan = kunci.ToArray();
        if (pasangan.Any(p => p is null))
            throw new ArgumentException("Kunci jawaban tidak sesuai.", nameof(kunci));
        _kunci = HimpunanJawaban(pasangan.Select(p => p.Kode));
        if (_kunci.Count != pasangan.Length || !JawabanLengkap(_kunci) ||
            Kiri.Any(x => !pasangan.Any(p => p.Kiri == x.Id)) ||
            Kanan.Any(x => !pasangan.Any(p => p.Kanan == x.Id)))
            throw new ArgumentException("Kunci jawaban tidak sesuai.", nameof(kunci));
    }

    public override bool JawabanLengkap(IEnumerable<string> jawaban)
    {
        var pilihan = HimpunanJawaban(jawaban);
        if (pilihan.Count == 0) return false;

        var pasangan = new List<Pasangan>();
        foreach (var kode in pilihan)
        {
            var bagian = kode?.Split(':');
            if (bagian is null || bagian.Length != 2 ||
                !Kiri.Any(x => x.Id == bagian[0]) || !Kanan.Any(x => x.Id == bagian[1]))
                return false;
            pasangan.Add(new Pasangan(bagian[0], bagian[1]));
        }

        // Hanya memeriksa aturan pengerjaan, bukan benar atau salah.
        if (Mode == ModePasangan.SatuKeSatu)
            return Kiri.All(x => pasangan.Count(p => p.Kiri == x.Id) == 1) &&
                   Kanan.All(x => pasangan.Count(p => p.Kanan == x.Id) == 1);

        if (Mode == ModePasangan.SatuKeBanyak)
            return Kanan.All(x => pasangan.Count(p => p.Kanan == x.Id) == 1);

        // Level 3: setiap kasus memang meminta dua jawaban.
        if (MaksimumPerKiri is int jumlah)
            return Kiri.All(x => pasangan.Count(p => p.Kiri == x.Id) == jumlah);

        return Kiri.All(x => pasangan.Any(p => p.Kiri == x.Id));
    }

    public override HasilPeriksa PeriksaJawaban(IEnumerable<string> jawaban)
    {
        return Hasil(_kunci.SetEquals(HimpunanJawaban(jawaban)));
    }

    internal override IReadOnlyList<string> AmbilKunci() =>
        Array.AsReadOnly(_kunci.OrderBy(x => x, StringComparer.Ordinal).ToArray());
}
