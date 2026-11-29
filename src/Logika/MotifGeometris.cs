namespace Logika;

public class MotifGeometris : Motif
{
    public MotifGeometris(string nama, int jumlahPetak) : base(nama, jumlahPetak)
    {
    }

    public override string Jenis
    {
        get { return "Geometris"; }
    }

    public override string Keterangan()
    {
        return "Motif bidang dasar, bentuk kubistis dan silindris seperti belah ketupat dan lingkaran.";
    }
}