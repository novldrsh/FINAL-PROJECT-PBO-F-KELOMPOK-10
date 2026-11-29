namespace Logika;

public class MotifFlora : Motif
{
    public MotifFlora(string nama, int jumlahPetak) : base(nama, jumlahPetak)
    {
    }

    public override string Jenis
    {
        get { return "Flora"; }
    }

    public override string Keterangan()
    {
        return "Motif tumbuhan, hasil stilasi dari bentuk daun, bunga, atau sulur.";
    }
}