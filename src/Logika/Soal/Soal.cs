namespace Logika;

public enum JenisSoal { PilihanTunggal, SeleksiGambar, Menjodohkan }
public sealed record OpsiSoal(string Id, string Teks);
public sealed record ItemGambar(string Id, string LokasiAset, string Deskripsi);
public sealed record Pasangan(string Kiri, string Kanan)
{
    public string Kode => $"{Kiri}:{Kanan}";
}

public abstract class Soal
{
    public string Id { get; }
    public string Pertanyaan { get; }
    public string Penjelasan { get; }
    public string Sumber { get; }
    public abstract JenisSoal Jenis { get; }
    public abstract string Petunjuk { get; }

    protected Soal(string id, string pertanyaan, string penjelasan, string sumber)
    {
        Id = Wajib(id, nameof(id));
        Pertanyaan = Wajib(pertanyaan, nameof(pertanyaan));
        Penjelasan = Wajib(penjelasan, nameof(penjelasan));
        Sumber = Wajib(sumber, nameof(sumber));
    }

    // Kelengkapan jawaban tidak bergantung pada kunci.
    public abstract bool JawabanLengkap(IEnumerable<string> jawaban);
    public abstract HasilPeriksa PeriksaJawaban(IEnumerable<string> jawaban);
    internal abstract IReadOnlyList<string> AmbilKunci();

    protected HasilPeriksa Hasil(bool benar) => new(benar, benar ? "Benar" : "Salah");

    protected static string Wajib(string teks, string nama)
    {
        if (string.IsNullOrWhiteSpace(teks))
            throw new ArgumentException("Tidak boleh kosong.", nama);
        return teks;
    }

    protected static IReadOnlyList<T> Bekukan<T>(IEnumerable<T> data, Func<T, string> id)
    {
        ArgumentNullException.ThrowIfNull(data);
        var daftar = data.ToArray();
        if (daftar.Length == 0 || daftar.Any(x => x is null || string.IsNullOrWhiteSpace(id(x))) ||
            daftar.Select(id).Distinct(StringComparer.Ordinal).Count() != daftar.Length)
            throw new ArgumentException("Data tidak lengkap atau ID berulang.");
        return Array.AsReadOnly(daftar);
    }

    protected static HashSet<string> HimpunanJawaban(IEnumerable<string> jawaban)
    {
        ArgumentNullException.ThrowIfNull(jawaban);
        return new HashSet<string>(jawaban, StringComparer.Ordinal);
    }

    public override string ToString() => $"{Id} - {Pertanyaan}";
}
