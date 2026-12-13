namespace Logika;

// Data satu soal susun motif beserta instruksi dan daftar pilihan di palet.
public sealed record PaketTantangan(
    Tantangan Tantangan,
    string Instruksi,
    IReadOnlyList<Motif> PilihanMotif);

// Metadata satu level susun motif beserta daftar paket soalnya.
public sealed record InfoLevelSusun(
    int Nomor,
    string KunciLevel,
    string Judul,
    string Ringkasan,
    IKaidah Kaidah,
    IReadOnlyList<PaketTantangan> Paket);

// Katalog statis 3 level permainan Susun Ragam Hias dan pengatur status terbukanya level.
public static class BankTantangan
{
    public const int JumlahLevel = 3;

    public static string KunciUntuk(int nomor)
    {
        if (nomor is < 1 or > JumlahLevel)
            throw new ArgumentOutOfRangeException(nameof(nomor), "Nomor level harus 1 sampai 3.");

        return $"Susun-{nomor}";
    }

    // Level 1 selalu terbuka. Level berikutnya terbuka setelah level sebelumnya tuntas.
    public static bool Terbuka(int nomor, IPenyimpanan penyimpanan)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        if (nomor is < 1 or > JumlahLevel)
            return false;

        string? kunciSebelumnya = nomor == 1 ? null : KunciUntuk(nomor - 1);
        return Level.Terbuka(kunciSebelumnya, penyimpanan);
    }

    public static int HitungLevelTerbuka(IPenyimpanan penyimpanan)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        int jumlah = 0;
        for (int n = 1; n <= JumlahLevel; n++)
        {
            if (Terbuka(n, penyimpanan))
                jumlah++;
        }

        return Math.Max(1, jumlah);
    }

    public static InfoLevelSusun BuatInfo(int nomor, IPenyimpanan penyimpanan)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        return nomor switch
        {
            1 => BuatLevel1(penyimpanan),
            2 => BuatLevel2(penyimpanan),
            3 => BuatLevel3(penyimpanan),
            _ => throw new ArgumentOutOfRangeException(nameof(nomor), "Nomor level harus 1 sampai 3."),
        };
    }

    // Merakit objek Level dan mendaftarkan semua Tantangan agar event skor aktif.
    public static (Level Level, InfoLevelSusun Info) BuatSesi(int nomor, IPenyimpanan penyimpanan)
    {
        var info = BuatInfo(nomor, penyimpanan);
        var level = new Level(info.KunciLevel, penyimpanan);
        foreach (var paket in info.Paket)
        {
            level.Tambah(paket.Tantangan);
        }

        return (level, info);
    }

    private static InfoLevelSusun BuatLevel1(IPenyimpanan penyimpanan)
    {
        IKaidah kaidah = new KaidahPengulangan();
        var p1 = BuatPaket(
            kaidah, penyimpanan,
            new MotifFlora("Bunga", 1),
            "Susun motif supaya polanya berulang sampai ujung kanan baris.",
            new Motif[] { new MotifFlora("Bunga", 1), new MotifFlora("Daun", 1), new MotifFlora("Kuncup", 2) });
        var p2 = BuatPaket(
            kaidah, penyimpanan,
            new MotifFauna("Burung", 1),
            "Susun motif hingga satu baris penuh dengan pola berulang rapi.",
            new Motif[] { new MotifFauna("Burung", 1), new MotifFauna("Kupu-kupu", 1), new MotifFauna("Ikan", 2) });
        var p3 = BuatPaket(
            kaidah, penyimpanan,
            new MotifGeometris("Belah Ketupat", 1),
            "Susun pola berulang secara teratur dari kiri sampai kanan.",
            new Motif[] { new MotifGeometris("Belah Ketupat", 1), new MotifGeometris("Lingkaran", 1), new MotifGeometris("Segitiga", 2) });

        return new InfoLevelSusun(
            1,
            KunciUntuk(1),
            "Pengulangan",
            "Pola motif diulang terus sampai ujung.",
            kaidah,
            Array.AsReadOnly(new[] { p1, p2, p3 }));
    }

    private static InfoLevelSusun BuatLevel2(IPenyimpanan penyimpanan)
    {
        IKaidah kaidah = new KaidahSimetri();
        var p1 = BuatPaket(
            kaidah, penyimpanan,
            new MotifFlora("Bunga", 1),
            "Susun motif agar sisi kiri dan kanan saling mencerminkan.",
            new Motif[] { new MotifFlora("Bunga", 1), new MotifFlora("Daun", 1), new MotifFlora("Sulur", 1) });
        var p2 = BuatPaket(
            kaidah, penyimpanan,
            new MotifFauna("Kupu-kupu", 1),
            "Buat komposisi simetris kiri dan kanan seperti bayangan cermin.",
            new Motif[] { new MotifFauna("Kupu-kupu", 1), new MotifFauna("Burung", 1), new MotifFauna("Capung", 1) });
        var p3 = BuatPaket(
            kaidah, penyimpanan,
            new MotifGeometris("Belah Ketupat", 1),
            "Susun motif pada kolom kiri dan kolom pasangannya di kanan agar simetris.",
            new Motif[] { new MotifGeometris("Belah Ketupat", 1), new MotifGeometris("Persegi", 1), new MotifGeometris("Lingkaran", 1) });

        return new InfoLevelSusun(
            2,
            KunciUntuk(2),
            "Simetri",
            "Sisi kiri dan kanan seperti bayangan cermin.",
            kaidah,
            Array.AsReadOnly(new[] { p1, p2, p3 }));
    }

    private static InfoLevelSusun BuatLevel3(IPenyimpanan penyimpanan)
    {
        IKaidah kaidah = new KaidahKeseimbangan();
        var p1 = BuatPaket(
            kaidah, penyimpanan,
            new MotifFlora("Kuncup", 2),
            "Buat sisi kiri dan kanan sama berat (jumlah petak terisi sama).",
            new Motif[] { new MotifFlora("Kuncup", 2), new MotifFlora("Bunga", 1), new MotifFlora("Daun", 1) });
        var p2 = BuatPaket(
            kaidah, penyimpanan,
            new MotifFauna("Ikan", 2),
            "Seimbangkan bobot petak kiri dan kanan memakai variasi motif.",
            new Motif[] { new MotifFauna("Ikan", 2), new MotifFauna("Burung", 1), new MotifFauna("Kupu-kupu", 1) });
        var p3 = BuatPaket(
            kaidah, penyimpanan,
            new MotifGeometris("Segitiga", 2),
            "Isi bidang kiri dan kanan hingga jumlah petaknya seimbang.",
            new Motif[] { new MotifGeometris("Segitiga", 2), new MotifGeometris("Belah Ketupat", 1), new MotifGeometris("Lingkaran", 1) });

        return new InfoLevelSusun(
            3,
            KunciUntuk(3),
            "Keseimbangan",
            "Sisi kiri dan kanan sama berat.",
            kaidah,
            Array.AsReadOnly(new[] { p1, p2, p3 }));
    }

    // Menyuntikkan implementasi IKaidah dan IPenyimpanan ke objek Tantangan baru.
    private static PaketTantangan BuatPaket(
        IKaidah kaidah,
        IPenyimpanan penyimpanan,
        Motif motifSoal,
        string instruksi,
        Motif[] pilihan)
    {
        var tantangan = new Tantangan(kaidah, penyimpanan, motifSoal);
        return new PaketTantangan(tantangan, instruksi, Array.AsReadOnly(pilihan));
    }
}
