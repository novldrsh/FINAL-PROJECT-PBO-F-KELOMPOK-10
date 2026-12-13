namespace Logika;

// pola di awal baris harus diulang sampai ujung kanan, misalnya A B A B A B
public class KaidahPengulangan : IKaidah
{
    public string Nama
    {
        get { return "Pengulangan Bentuk"; }
    }

    public HasilPeriksa Periksa(Susunan susunan)
    {
        bool adaPenuh = false;

        for (int baris = 0; baris < susunan.JumlahBaris; baris++)
        {
            if (!BarisPenuh(susunan, baris))
                continue;

            adaPenuh = true;

            if (!PolaBerulang(susunan, baris))
                return new HasilPeriksa(false, $"Baris {baris + 1} belum berulang. Pola di awal baris harus diulang terus sampai ujung kanan.");
        }

        if (!adaPenuh)
            return new HasilPeriksa(false, "Barisnya belum penuh. Isi satu baris sampai habis dulu, baru polanya kelihatan.");

        return new HasilPeriksa(true, "Bagus, polanya sudah berulang dengan rapi.");
    }

    private bool BarisPenuh(Susunan susunan, int baris)
    {
        for (int kolom = 0; kolom < susunan.JumlahKolom; kolom++)
        {
            if (susunan.AmbilPetak(baris, kolom) == null)
                return false;
        }

        return true;
    }

    private bool PolaBerulang(Susunan susunan, int baris)
    {
        int separuh = susunan.JumlahKolom / 2;

        // coba panjang pola dari 1 sampai setengah lebar papan
        for (int panjang = 1; panjang <= separuh; panjang++)
        {
            if (BerulangTiap(susunan, baris, panjang))
                return true;
        }

        return false;
    }

    // tiap petak harus sama dengan petak sejauh panjang pola di sebelah kirinya
    private bool BerulangTiap(Susunan susunan, int baris, int panjang)
    {
        for (int kolom = panjang; kolom < susunan.JumlahKolom; kolom++)
        {
            Potongan? petakKiri = susunan.AmbilPetak(baris, kolom - panjang);
            Potongan? petakKanan = susunan.AmbilPetak(baris, kolom);

            if (petakKiri == null || petakKanan == null)
                return false;

            if (!petakKiri.SamaDengan(petakKanan))
                return false;
        }

        return true;
    }
}