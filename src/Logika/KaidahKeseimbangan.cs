namespace Logika;

// jumlah petak terisi di sisi kiri dan kanan harus sama, motifnya boleh berbeda
public class KaidahKeseimbangan : IKaidah
{
    private const int MinimalPetak = 2;

    public string Nama
    {
        get { return "Keseimbangan Bidang"; }
    }

    public HasilPeriksa Periksa(Susunan susunan)
    {
        int separuh = susunan.JumlahKolom / 2;
        int isiKiri = 0;
        int isiKanan = 0;

        for (int baris = 0; baris < susunan.JumlahBaris; baris++)
        {
            for (int kolom = 0; kolom < susunan.JumlahKolom; kolom++)
            {
                if (susunan.AmbilPetak(baris, kolom) == null)
                    continue;

                // kolom tengah tidak dihitung kalau jumlah kolomnya ganjil
                if (kolom < separuh)
                    isiKiri++;
                else if (kolom >= susunan.JumlahKolom - separuh)
                    isiKanan++;
            }
        }

        if (isiKiri + isiKanan < MinimalPetak)
            return new HasilPeriksa(false, "Bidangnya masih kosong. Isi dulu sisi kiri dan kanan.");

        if (isiKiri != isiKanan)
            return new HasilPeriksa(false, $"Belum seimbang. Sisi kiri terisi {isiKiri} petak, sisi kanan {isiKanan} petak. Buat supaya sama berat.");

        return new HasilPeriksa(true, "Bagus, sisi kiri dan kanan sudah sama berat walaupun motifnya berbeda.");
    }
}