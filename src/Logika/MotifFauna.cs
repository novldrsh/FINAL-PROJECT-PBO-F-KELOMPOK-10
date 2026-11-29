namespace Logika;

public class MotifFauna : Motif
{
    public MotifFauna(string nama, int jumlahPetak) : base(nama, jumlahPetak)
    {
    }

    public override string Jenis
    {
        get { return "Fauna"; }
    }

    public override string Keterangan()
    {
        return "Motif hewan, hasil stilasi dari bentuk burung, kupu-kupu, atau ikan.";
    }
}