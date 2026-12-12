namespace Logika;

// dilempar Susunan saat motif tidak muat di sisa kolom sebelah kanan
public class TidakMuatException : Exception
{
    public string NamaMotif { get; private set; }

    public int JumlahPetak { get; private set; }

    public TidakMuatException(string nama, int jumlahPetak)
        : base($"Motif {nama} butuh {jumlahPetak} petak, sedangkan petak di sebelah kanan tidak cukup.")
    {
        NamaMotif = nama;
        JumlahPetak = jumlahPetak;
    }
}