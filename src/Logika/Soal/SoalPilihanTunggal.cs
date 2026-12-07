namespace Logika;

public sealed class SoalPilihanTunggal : Soal
{
    private const int JumlahOpsi = 4;

    private readonly string _kunciId;
    public IReadOnlyList<OpsiSoal> Opsi { get; }
    public override JenisSoal Jenis => JenisSoal.PilihanTunggal;
    public override string Petunjuk => "Pilih satu jawaban.";

    public SoalPilihanTunggal(string id, string pertanyaan, IEnumerable<OpsiSoal> opsi,
        string kunciId, string penjelasan, string sumber)
        : base(id, pertanyaan, penjelasan, sumber)
    {
        Opsi = Bekukan(opsi, x => x.Id);
        if (Opsi.Count != JumlahOpsi || Opsi.Any(x => string.IsNullOrWhiteSpace(x.Teks)))
            throw new ArgumentException("Opsi harus berjumlah empat.", nameof(opsi));
        if (!Opsi.Any(x => x.Id == kunciId))
            throw new ArgumentException("Kunci jawaban tidak sesuai.", nameof(kunciId));
        _kunciId = kunciId;
    }

    public override bool JawabanLengkap(IEnumerable<string> jawaban)
    {
        var pilihan = HimpunanJawaban(jawaban);
        return pilihan.Count == 1 && Opsi.Any(x => pilihan.Contains(x.Id));
    }

    public override HasilPeriksa PeriksaJawaban(IEnumerable<string> jawaban)
    {
        var pilihan = HimpunanJawaban(jawaban);
        return Hasil(pilihan.Count == 1 && pilihan.Contains(_kunciId));
    }

    internal override IReadOnlyList<string> AmbilKunci() => Array.AsReadOnly(new[] { _kunciId });
}
