namespace Logika;

public sealed record ItemMateriMotif(
    string Kode,
    string Jenis,
    string Contoh,
    string Keterangan);

public sealed record ItemMateriKaidah(
    string Kode,
    string Nama,
    string Penjelasan);

// Katalog isi materi dasar ragam hias beserta status bacanya di penyimpanan.
public static class MateriRagamHias
{
    public const string KunciMateriSelesai = "materiSelesai";
    private const string NilaiSelesai = "ya";

    public static IReadOnlyList<ItemMateriMotif> DaftarMotif { get; } = BuatDaftarMotif();

    public static IReadOnlyList<ItemMateriKaidah> DaftarKaidah { get; } = BuatDaftarKaidah();

    public static bool SudahDibaca(IPenyimpanan penyimpanan)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        return penyimpanan.Muat(KunciMateriSelesai) == NilaiSelesai;
    }

    public static void TandaiSelesai(IPenyimpanan penyimpanan)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        penyimpanan.Simpan(KunciMateriSelesai, NilaiSelesai);
    }

    // Mengambil jenis dan keterangan dari turunan Motif agar teks materi mengikuti Logika.
    private static IReadOnlyList<ItemMateriMotif> BuatDaftarMotif()
    {
        (string Kode, Motif ContohMotif, string Contoh)[] daftar =
        [
            ("flora", new MotifFlora("Bunga", 1), "Contoh: bunga, daun, kuncup, dan sulur."),
            ("fauna", new MotifFauna("Burung", 1), "Contoh: burung, kupu-kupu, ikan, dan capung."),
            ("geometris", new MotifGeometris("Belah Ketupat", 1), "Contoh: belah ketupat, persegi, lingkaran, dan segitiga."),
        ];

        var hasil = new List<ItemMateriMotif>(daftar.Length);
        foreach (var (kode, motif, contoh) in daftar)
        {
            hasil.Add(new ItemMateriMotif(kode, motif.Jenis, contoh, motif.Keterangan()));
        }

        return Array.AsReadOnly(hasil.ToArray());
    }

    // Mengambil nama kaidah dari implementasi IKaidah agar konsisten dengan mesin pemeriksa.
    private static IReadOnlyList<ItemMateriKaidah> BuatDaftarKaidah()
    {
        (string Kode, IKaidah Kaidah, string Penjelasan)[] daftar =
        [
            ("pengulangan", new KaidahPengulangan(), "Pola motif diulang secara teratur (A - B - A - B) hingga ujung kanan baris."),
            ("simetri", new KaidahSimetri(), "Sisi kiri dan kanan tersusun seperti bayangan cermin pada sumbu tengah."),
            ("keseimbangan", new KaidahKeseimbangan(), "Bobot jumlah petak sisi kiri dan kanan sama berat walau bentuknya bervariasi."),
        ];

        var hasil = new List<ItemMateriKaidah>(daftar.Length);
        foreach (var (kode, kaidah, penjelasan) in daftar)
        {
            hasil.Add(new ItemMateriKaidah(kode, kaidah.Nama, penjelasan));
        }

        return Array.AsReadOnly(hasil.ToArray());
    }
}
