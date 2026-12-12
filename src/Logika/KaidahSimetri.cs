namespace Logika;

// sisi kiri dan kanan papan harus seperti bayangan cermin
public class KaidahSimetri : IKaidah
{
    public string Nama
    {
        get { return "Komposisi Simetris"; }
    }

    public HasilPeriksa Periksa(Susunan susunan)
    {
        // papan yang hampir kosong tidak dianggap simetris
        if (!AdaCukupMotif(susunan))
            return new HasilPeriksa(false, "Motifnya masih sedikit. Taruh dulu minimal dua motif.");

        for (int baris = 0; baris < susunan.JumlahBaris; baris++)
        {
            for (int kolom = 0; kolom < susunan.JumlahKolom / 2; kolom++)
            {
                // kolom pasangannya di sisi kanan, misalnya kolom pertama dengan kolom terakhir
                int kolomPasangan = susunan.JumlahKolom - 1 - kolom;

                if (!PasanganSama(susunan, baris, kolom, kolomPasangan))
                    return new HasilPeriksa(false, $"Belum simetris. Motif di kolom {kolom + 1} dan kolom {kolomPasangan + 1} harus sama, seperti bayangan di cermin.");
            }
        }

        return new HasilPeriksa(true, "Bagus, sisi kiri dan kanan sudah saling mencerminkan.");
    }

    private bool AdaCukupMotif(Susunan susunan)
    {
        int jumlah = 0;
        foreach (Potongan? petak in susunan.DaftarPetak)
        {
            if (petak != null)
                jumlah++;
        }

        return jumlah >= 2;
    }

    private bool PasanganSama(Susunan susunan, int baris, int kolomKiri, int kolomKanan)
    {
        Potongan? petakKiri = susunan.AmbilPetak(baris, kolomKiri);
        Potongan? petakKanan = susunan.AmbilPetak(baris, kolomKanan);

        if (petakKiri == null && petakKanan == null)
            return true;

        if (petakKiri == null || petakKanan == null)
            return false;

        return petakKiri.MotifSamaDengan(petakKanan);
    }
}