namespace Logika;

public class Tantangan
{
    private const int BarisBaku = 4;
    private const int KolomBaku = 6;
    private const string AwalanKunci = "catatan-";

    private readonly IKaidah _kaidah;
    private readonly IPenyimpanan _penyimpanan;

    public Susunan BidangSusunan { get; private set; }

    public int JumlahLangkah { get; private set; }

    public event EventHandler<HasilPeriksa>? JawabanDiperiksa;

    public Tantangan(IKaidah kaidah, IPenyimpanan penyimpanan)
        : this(kaidah, penyimpanan, BarisBaku, KolomBaku)
    {
    }

    public Tantangan(IKaidah kaidah, IPenyimpanan penyimpanan, int jumlahBaris, int jumlahKolom)
    {
        if (kaidah == null)
            throw new ArgumentNullException(nameof(kaidah));

        if (penyimpanan == null)
            throw new ArgumentNullException(nameof(penyimpanan));

        _kaidah = kaidah;
        _penyimpanan = penyimpanan;
        BidangSusunan = new Susunan(jumlahBaris, jumlahKolom);
    }

    public string NamaKaidah
    {
        get { return _kaidah.Nama; }
    }

    public HasilPeriksa Taruh(Potongan potongan, int baris, int kolom)
    {
        try
        {
            BidangSusunan.Taruh(potongan, baris, kolom);
            return new HasilPeriksa(true, "Motif berhasil ditaruh.");
        }
        catch (PetakTerisiException kesalahan)
        {
            return new HasilPeriksa(false, kesalahan.Message);
        }
        catch (TidakMuatException kesalahan)
        {
            return new HasilPeriksa(false, kesalahan.Message);
        }
        finally
        {
            JumlahLangkah++;
        }
    }

    public HasilPeriksa Periksa()
    {
        HasilPeriksa hasil = _kaidah.Periksa(BidangSusunan);

        using (Pencatat pencatat = new Pencatat(_penyimpanan, AwalanKunci + NamaKaidah))
        {
            pencatat.Catat($"Langkah {JumlahLangkah}, {hasil.Pesan}");
        }

        if (JawabanDiperiksa != null)
            JawabanDiperiksa(this, hasil);

        return hasil;
    }
}