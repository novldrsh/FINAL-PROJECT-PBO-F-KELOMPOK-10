namespace Logika;

public class Tantangan
{
    private readonly IKaidah _kaidah;

    public Susunan BidangSusunan { get; private set; }

    public Tantangan(IKaidah kaidah, int jumlahBaris, int jumlahKolom)
    {
        if (kaidah == null)
            throw new ArgumentNullException(nameof(kaidah));

        _kaidah = kaidah;
        BidangSusunan = new Susunan(jumlahBaris, jumlahKolom);
    }

    public string NamaKaidah
    {
        get { return _kaidah.Nama; }
    }

    public HasilPeriksa Periksa()
    {
        return _kaidah.Periksa(BidangSusunan);
    }
}