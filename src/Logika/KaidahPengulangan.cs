namespace Logika;

public class KaidahPengulangan : IKaidah
{
    public string Nama
    {
        get { return "Pengulangan Bentuk"; }
    }

    public HasilPeriksa Periksa(Susunan susunan)
    {
        bool adaBarisPenuh = false;

        for (int baris = 0; baris < susunan.JumlahBaris; baris++)
        {
            if (!BarisTerisiPenuh(susunan, baris))
                continue;

            adaBarisPenuh = true;

            if (!SeparuhKiriSamaDenganKanan(susunan, baris))
                return new HasilPeriksa(false, $"Baris {baris + 1} belum berulang. Pola di sebelah kiri harus diulang sama persis di sebelah kanan.");
        }

        if (!adaBarisPenuh)
            return new HasilPeriksa(false, "Barisnya belum penuh. Isi satu baris sampai habis dulu, baru polanya kelihatan.");

        return new HasilPeriksa(true, "Bagus, polanya sudah berulang dengan rapi.");
    }

    private bool BarisTerisiPenuh(Susunan susunan, int baris)
    {
        for (int kolom = 0; kolom < susunan.JumlahKolom; kolom++)
        {
            if (susunan.AmbilPetak(baris, kolom) == null)
                return false;
        }

        return true;
    }

    private bool SeparuhKiriSamaDenganKanan(Susunan susunan, int baris)
    {
        int lebarSeparuh = susunan.JumlahKolom / 2;

        for (int kolom = 0; kolom < lebarSeparuh; kolom++)
        {
            Potongan? petakKiri = susunan.AmbilPetak(baris, kolom);
            Potongan? petakKanan = susunan.AmbilPetak(baris, kolom + lebarSeparuh);

            if (petakKiri == null || petakKanan == null)
                return false;

            if (!petakKiri.SamaDengan(petakKanan))
                return false;
        }

        return true;
    }
}