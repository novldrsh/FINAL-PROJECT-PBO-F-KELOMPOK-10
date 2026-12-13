namespace Logika;

// induk dari semua jenis motif (Flora, Fauna, Geometris)
public abstract class Motif
{
    public string Nama { get; private set; }

    public int JumlahPetak { get; private set; }

    protected Motif(string nama, int jumlahPetak)
    {
        if (string.IsNullOrWhiteSpace(nama))
            throw new ArgumentException("Nama motif tidak boleh kosong.", nameof(nama));

        if (jumlahPetak < 1)
            throw new ArgumentException("Jumlah petak minimal 1.", nameof(jumlahPetak));

        Nama = nama;
        JumlahPetak = jumlahPetak;
    }

    // setiap turunan wajib mengisi Jenis dan Keterangan sendiri
    public abstract string Jenis { get; }

    public abstract string Keterangan();

    public override string ToString()
    {
        return $"{Jenis} {Nama}, {JumlahPetak} petak";
    }
}