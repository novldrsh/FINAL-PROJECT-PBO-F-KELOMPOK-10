namespace Logika;

// dilempar Susunan saat motif ditaruh di petak yang sudah terisi
public class PetakTerisiException : Exception
{
    public int Baris { get; private set; }

    public int Kolom { get; private set; }

    public PetakTerisiException(int baris, int kolom)
        : base($"Petak di baris {baris + 1} kolom {kolom + 1} sudah terisi.")
    {
        Baris = baris;
        Kolom = kolom;
    }
}