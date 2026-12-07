using System.Text.Json;
using Logika;

static void Pastikan(bool kondisi, string pesan)
{
    if (!kondisi) throw new InvalidOperationException(pesan);
}

static string[] JawabanSalah(Soal soal, string[] benar)
{
    if (soal is SoalPilihanTunggal pg)
        return new[] { pg.Opsi.First(x => x.Id != benar[0]).Id };
    if (soal is SoalSeleksiGambar sg)
        return sg.Gambar.Select(x => x.Id).ToArray();
    if (soal is SoalMenjodohkan mj)
    {
        var kanan = mj.Kanan.Select(x => x.Id).ToArray();
        return benar.Select(kode =>
        {
            var p = kode.Split(':');
            int i = Array.IndexOf(kanan, p[1]);
            return new Pasangan(p[0], kanan[(i + 1) % kanan.Length]).Kode;
        }).ToArray();
    }
    throw new InvalidOperationException("Jenis soal tidak dikenal.");
}

var kunci = JsonSerializer.Deserialize<Dictionary<string, string[]>>(
    File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "kunci.json")))!;
var penyimpanan = new PenyimpananMemori();
var ids = new HashSet<string>();
Pastikan(BankSoal.Terbuka(1, penyimpanan) && !BankSoal.Terbuka(2, penyimpanan), "Level awal salah");

for (int n = 1; n <= 3; n++)
{
    var level = BankSoal.BuatLevel(n, penyimpanan);
    Pastikan(level.DaftarSoal.Count == 10, "Jumlah soal salah");
    Pastikan(level.DaftarSoal.Count(s => s.Jenis == JenisSoal.PilihanTunggal) == 5, "Jumlah PG salah");
    Pastikan(level.DaftarSoal.Count(s => s.Jenis == JenisSoal.SeleksiGambar) == 2, "Jumlah SG salah");
    Pastikan(level.DaftarSoal.Count(s => s.Jenis == JenisSoal.Menjodohkan) == 3, "Jumlah MJ salah");
    Pastikan(!level.Selesaikan() && !level.Selesai, "Level kosong dapat diselesaikan");
    int eventSkor = 0, eventSelesai = 0;
    level.SkorBerubah += (_, _) => eventSkor++;
    level.LevelSelesai += (_, _) => eventSelesai++;

    for (int i = 0; i < 10; i++)
    {
        Pastikan(level.PindahKe(i), "Navigasi gagal");
        Soal soal = level.SoalAktif;
        Pastikan(ids.Add(soal.Id), $"ID duplikat {soal.Id}");
        string[] benar = kunci[soal.Id];
        string[] salah = JawabanSalah(soal, benar);
        Pastikan(!soal.JawabanLengkap(Array.Empty<string>()), $"Jawaban kosong dianggap lengkap {soal.Id}");
        Pastikan(!soal.PeriksaJawaban(Array.Empty<string>()).Berhasil, $"Kosong diterima {soal.Id}");
        Pastikan(!soal.PeriksaJawaban(benar.Append("BUKAN-ID")).Berhasil, $"Jawaban tambahan diterima {soal.Id}");
        Pastikan(!soal.PeriksaJawaban(benar.Skip(1)).Berhasil, $"Jawaban kurang diterima {soal.Id}");
        Pastikan(soal.PeriksaJawaban(benar.Reverse()).Berhasil, $"Kunci ditolak {soal.Id}");
        Pastikan(soal.PeriksaJawaban(salah).Pesan == "Salah", "Feedback membocorkan pembahasan");
        Pastikan(soal.JawabanLengkap(salah) && !soal.PeriksaJawaban(salah).Berhasil, "Kelengkapan bergantung pada kunci");
        Pastikan(level.SimpanJawaban(salah), "Gagal menyimpan");
        Pastikan(level.SudahDijawab(soal.Id), "Jawaban salah dianggap belum dijawab");
        Pastikan(level.SimpanJawaban(benar.Reverse()), "Gagal mengubah jawaban");
        Pastikan(level.AmbilJawaban(soal.Id).SequenceEqual(benar.Reverse()), "Jawaban tidak tersimpan");
        Pastikan(level.Skor == 0 && level.HasilAkhir.Count == 0 && eventSkor == 0 && eventSelesai == 0,
            "Hasil muncul sebelum selesai");
        Pastikan(penyimpanan.Muat($"skor-kuis-{n}") is null, "Skor disimpan sebelum selesai");
        if (soal is SoalSeleksiGambar sg)
            foreach (var gambar in sg.Gambar)
                Pastikan(File.Exists(Path.Combine(AppContext.BaseDirectory, gambar.LokasiAset)), $"Aset hilang {gambar.LokasiAset}");
    }

    // Buat tiga jawaban salah yang tetap lengkap: masing-masing satu per tipe.
    foreach (int i in new[] { 0, 5, 7 })
    {
        level.PindahKe(i);
        var soal = level.SoalAktif;
        level.SimpanJawaban(JawabanSalah(soal, kunci[soal.Id]));
    }
    Pastikan(level.JumlahDijawab == 10 && level.BisaSelesai, "Status kelengkapan salah");
    Pastikan(level.Selesaikan(), "Submit gagal");
    Pastikan(level.Selesai && !level.Tuntas && level.Skor == 70 && level.JumlahSalah == 3, "Skor campuran salah");
    Pastikan(level.HasilAkhir.Count == 10 && eventSkor == 1 && eventSelesai == 1, "Event atau hasil akhir salah");
    foreach (var hasil in level.HasilAkhir)
    {
        Pastikan(kunci[hasil.Soal.Id].ToHashSet().SetEquals(hasil.KunciJawaban), "Kunci review salah");
        Pastikan(!string.IsNullOrWhiteSpace(hasil.Pembahasan), "Pembahasan kosong");
    }
    Pastikan(!level.Selesaikan() && !level.SimpanJawaban(new[] { "A" }) && !level.PindahKe(0), "Sesi selesai masih bisa diubah");
    Pastikan(level.Skor == 70 && eventSkor == 1 && eventSelesai == 1, "Submit ganda mengubah skor");
    Pastikan(penyimpanan.Muat($"skor-kuis-{n}") == "70", "Skor 70 tidak tersimpan");
    if (n < 3) Pastikan(!BankSoal.Terbuka(n + 1, penyimpanan), "Level terbuka sebelum tuntas");

    // Sesi baru, semua jawaban benar.
    var ulang = BankSoal.BuatLevel(n, penyimpanan);
    Pastikan(ulang.Skor == 0 && ulang.SkorTerbaik == 70 && !ulang.PernahTuntas, "Progres gagal dimuat");
    for (int i = 0; i < 10; i++)
    {
        ulang.PindahKe(i);
        ulang.SimpanJawaban(kunci[ulang.SoalAktif.Id]);
    }
    Pastikan(!ulang.Berikutnya(), "Navigasi keluar batas");
    Pastikan(ulang.Selesaikan() && ulang.Skor == 100 && ulang.Tuntas && ulang.PernahTuntas, "Tuntas gagal");
    Pastikan(penyimpanan.Muat($"bintangLevel{n}") == "3", "Bintang salah");
    if (n < 3) Pastikan(BankSoal.Terbuka(n + 1, penyimpanan), "Level berikut tidak terbuka");
}
Pastikan(ids.Count == 30 && kunci.Count == 30, "Total harus 30");
Console.WriteLine("PASS: 30 soal, jawaban lengkap/salah, navigasi, submit akhir, skor, review, progres, dan 36 aset.");
