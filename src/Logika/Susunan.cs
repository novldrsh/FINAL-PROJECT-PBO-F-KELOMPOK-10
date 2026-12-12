namespace Logika;

// papan petak tempat siswa menaruh motif
public class Susunan
{
    // null berarti petak masih kosong
    private readonly List<Potongan?> _daftarPetak;

    public int JumlahBaris { get; private set; }

    public int JumlahKolom { get; private set; }

    public Susunan(int jumlahBaris, int jumlahKolom)
    {
        if (jumlahBaris < 1 || jumlahKolom < 1)
            throw new ArgumentException("Ukuran bidang minimal 1 kali 1.");

        JumlahBaris = jumlahBaris;
        JumlahKolom = jumlahKolom;

        _daftarPetak = new List<Potongan?>();
        for (int petakKe = 0; petakKe < jumlahBaris * jumlahKolom; petakKe++)
        {
            _daftarPetak.Add(null);
        }
    }

    public IReadOnlyList<Potongan?> DaftarPetak
    {
        get { return _daftarPetak; }
    }

    public Potongan? AmbilPetak(int baris, int kolom)
    {
        PeriksaPosisi(baris, kolom);
        return _daftarPetak[NomorPetak(baris, kolom)];
    }

    public void Taruh(Potongan potongan, int baris, int kolom)
    {
        if (potongan == null)
            throw new ArgumentNullException(nameof(potongan));

        PeriksaPosisi(baris, kolom);

        int jumlahPetak = potongan.MotifDipakai.JumlahPetak;

        // motif tidak boleh melewati batas kanan papan
        if (kolom + jumlahPetak > JumlahKolom)
            throw new TidakMuatException(potongan.MotifDipakai.Nama, jumlahPetak);

        // semua petak yang dipakai motif harus masih kosong
        for (int petakKe = 0; petakKe < jumlahPetak; petakKe++)
        {
            if (_daftarPetak[NomorPetak(baris, kolom + petakKe)] != null)
                throw new PetakTerisiException(baris, kolom + petakKe);
        }

        for (int petakKe = 0; petakKe < jumlahPetak; petakKe++)
        {
            _daftarPetak[NomorPetak(baris, kolom + petakKe)] = potongan;
        }
    }

    // mengosongkan semua petak yang dipakai motif tersebut
    public Potongan? Angkat(int baris, int kolom)
    {
        PeriksaPosisi(baris, kolom);

        Potongan? potongan = _daftarPetak[NomorPetak(baris, kolom)];
        if (potongan == null)
            return null;

        for (int kolomKe = 0; kolomKe < JumlahKolom; kolomKe++)
        {
            if (_daftarPetak[NomorPetak(baris, kolomKe)] == potongan)
                _daftarPetak[NomorPetak(baris, kolomKe)] = null;
        }

        return potongan;
    }

    // mengubah posisi baris dan kolom menjadi nomor urut di daftar
    private int NomorPetak(int baris, int kolom)
    {
        return baris * JumlahKolom + kolom;
    }

    private void PeriksaPosisi(int baris, int kolom)
    {
        if (baris < 0 || baris >= JumlahBaris)
            throw new ArgumentOutOfRangeException(nameof(baris), "Baris di luar bidang.");

        if (kolom < 0 || kolom >= JumlahKolom)
            throw new ArgumentOutOfRangeException(nameof(kolom), "Kolom di luar bidang.");
    }
}