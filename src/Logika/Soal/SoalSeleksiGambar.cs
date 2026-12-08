namespace Logika;

public sealed class SoalSeleksiGambar : Soal
{
    private const int JumlahGambar = 6;

    private readonly HashSet<string> _kunci;
    public IReadOnlyList<ItemGambar> Gambar { get; }
    public override JenisSoal Jenis => JenisSoal.SeleksiGambar;
    public override string Petunjuk => "Pilih semua gambar yang sesuai.";

    public SoalSeleksiGambar(string id, string pertanyaan, IEnumerable<ItemGambar> gambar,
        IEnumerable<string> kunci, string penjelasan, string sumber)
        : base(id, pertanyaan, penjelasan, sumber)
    {
        Gambar = Bekukan(gambar, x => x.Id);
        if (Gambar.Count != JumlahGambar || Gambar.Any(x => string.IsNullOrWhiteSpace(x.LokasiAset)))
            throw new ArgumentException("Gambar harus berjumlah enam.", nameof(gambar));
        _kunci = HimpunanJawaban(kunci);
        if (_kunci.Count == 0 || _kunci.Count >= Gambar.Count || !_kunci.IsSubsetOf(Gambar.Select(x => x.Id)))
            throw new ArgumentException("Kunci jawaban tidak sesuai.", nameof(kunci));
    }

    public override bool JawabanLengkap(IEnumerable<string> jawaban)
    {
        var pilihan = HimpunanJawaban(jawaban);
        // Satu gambar pun boleh dipilih. Jangan membocorkan jumlah kunci.
        return pilihan.Count > 0 && pilihan.IsSubsetOf(Gambar.Select(x => x.Id));
    }

    public override HasilPeriksa PeriksaJawaban(IEnumerable<string> jawaban)
    {
        return Hasil(_kunci.SetEquals(HimpunanJawaban(jawaban)));
    }

    internal override IReadOnlyList<string> AmbilKunci() =>
        Array.AsReadOnly(_kunci.OrderBy(x => x, StringComparer.Ordinal).ToArray());
}
