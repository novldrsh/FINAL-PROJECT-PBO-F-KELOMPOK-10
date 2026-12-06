namespace Logika;

public static class BankSoal
{
    public static Level BuatLevel(int nomor, IPenyimpanan penyimpanan)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        return nomor switch
        {
            1 => new Level(1, penyimpanan, Level1.Buat()),
            2 => new Level(2, penyimpanan, Level2.Buat()),
            3 => new Level(3, penyimpanan, Level3.Buat()),
            _ => throw new ArgumentOutOfRangeException(nameof(nomor))
        };
    }

    public static bool Terbuka(int nomor, IPenyimpanan penyimpanan)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        if (nomor is < 1 or > 3) return false;
        int batas = int.TryParse(penyimpanan.Muat("levelTerbuka"), out int n) ? Math.Clamp(n, 1, 3) : 1;
        return nomor <= batas;
    }

    internal static SoalPilihanTunggal Pg(string id, string pertanyaan, string[] opsi, string kunci, string alasan, string sumber) =>
        new(id, pertanyaan, opsi.Select((x, i) => new OpsiSoal(((char)('A' + i)).ToString(), x)), kunci, alasan, sumber);

    internal static SoalSeleksiGambar Gambar(string id, string pertanyaan, string[] deskripsi, string[] kunci, string alasan, string sumber) =>
        new(id, pertanyaan, deskripsi.Select((x, i) => new ItemGambar(((char)('A' + i)).ToString(),
            $"Assets/Kuis/{id}-{(char)('A' + i)}.png", x)), kunci, alasan, sumber);

    internal static SoalMenjodohkan Jodoh(string id, string pertanyaan, string[] kiri, string[] kanan,
        string[] kunci, ModePasangan mode, string alasan, string sumber, int? maks = null) =>
        new(id, pertanyaan, kiri.Select((x, i) => new OpsiSoal((i + 1).ToString(), x)),
            kanan.Select((x, i) => new OpsiSoal(((char)('A' + i)).ToString(), x)),
            kunci.Select(x => { var p = x.Split(':'); return new Pasangan(p[0], p[1]); }), mode, alasan, sumber, maks);
}
