namespace Logika;

// satu soal menyusun motif di papan, lalu menebak jenis motifnya
public class Tantangan
{
    private const int BarisBaku = 4;
    private const int KolomBaku = 6;
    private const string AwalanKunci = "catatan-";

    public static IReadOnlyList<string> PilihanJenis { get; } = new string[] { "Flora", "Fauna", "Geometris" };

    private readonly IKaidah _kaidah;
    private readonly IPenyimpanan _penyimpanan;

    public Susunan BidangSusunan { get; private set; }

    public Motif MotifSoal { get; private set; }

    public int JumlahLangkah { get; private set; }

    public bool SusunanBenar { get; private set; }

    public bool TebakanBenar { get; private set; }

    // dipanggil setiap jawaban selesai diperiksa, dipakai Level untuk menghitung skor
    public event EventHandler<HasilPeriksa>? JawabanDiperiksa;

    // ukuran papan default 4 x 6
    public Tantangan(IKaidah kaidah, IPenyimpanan penyimpanan, Motif motifSoal)
        : this(kaidah, penyimpanan, motifSoal, BarisBaku, KolomBaku)
    {
    }

    public Tantangan(IKaidah kaidah, IPenyimpanan penyimpanan, Motif motifSoal, int jumlahBaris, int jumlahKolom)
    {
        if (kaidah == null)
            throw new ArgumentNullException(nameof(kaidah));

        if (penyimpanan == null)
            throw new ArgumentNullException(nameof(penyimpanan));

        if (motifSoal == null)
            throw new ArgumentNullException(nameof(motifSoal));

        _kaidah = kaidah;
        _penyimpanan = penyimpanan;
        MotifSoal = motifSoal;
        BidangSusunan = new Susunan(jumlahBaris, jumlahKolom);
    }

    public string NamaKaidah
    {
        get { return _kaidah.Nama; }
    }

    public bool Tuntas
    {
        get { return SusunanBenar && TebakanBenar; }
    }

    public HasilPeriksa Taruh(Potongan potongan, int baris, int kolom)
    {
        // kalau petak sudah terisi atau motif tidak muat, tampilkan pesan tanpa menghentikan aplikasi
        try
        {
            BidangSusunan.Taruh(potongan, baris, kolom);
            return new HasilPeriksa(true, "Motif berhasil ditaruh.");
        }
        catch (PetakTerisiException kesalahan)
        {
            return new HasilPeriksa(false, kesalahan.Message);
        }
        catch (TidakMuatException kesalahan)
        {
            return new HasilPeriksa(false, kesalahan.Message);
        }
        // berhasil atau gagal tetap dihitung satu langkah
        finally
        {
            JumlahLangkah++;
        }
    }

    public HasilPeriksa Periksa()
    {
        // cek susunan sesuai kaidah yang dipakai tantangan ini
        HasilPeriksa hasil = _kaidah.Periksa(BidangSusunan);

        if (hasil.Berhasil)
            SusunanBenar = true;

        // simpan catatan langkah, pencatat otomatis ditutup setelah selesai
        using (Pencatat pencatat = new Pencatat(_penyimpanan, AwalanKunci + NamaKaidah))
        {
            pencatat.Catat($"Langkah {JumlahLangkah}, {hasil.Pesan}");
        }

        // beri tahu Level bahwa jawaban sudah diperiksa
        if (JawabanDiperiksa != null)
            JawabanDiperiksa(this, hasil);

        return hasil;
    }

    public HasilPeriksa TebakJenis(string jenis)
    {
        // jenis motif baru bisa ditebak setelah susunannya benar
        if (!SusunanBenar)
            return new HasilPeriksa(false, "Susun dulu motifnya sampai benar, baru tebak jenisnya.");

        HasilPeriksa hasil;

        if (jenis == MotifSoal.Jenis)
        {
            TebakanBenar = true;
            hasil = new HasilPeriksa(true, $"Benar, ini motif {MotifSoal.Jenis}. {MotifSoal.Keterangan()}");
        }
        else
        {
            hasil = new HasilPeriksa(false, "Belum tepat. Coba perhatikan lagi bentuk motifnya.");
        }

        if (JawabanDiperiksa != null)
            JawabanDiperiksa(this, hasil);

        return hasil;
    }
}