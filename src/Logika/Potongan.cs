namespace Logika;

// motif yang sudah ditaruh di papan, beserta arah putarnya
public class Potongan
{
    public Motif MotifDipakai { get; private set; }

    public int Rotasi { get; private set; }

    public Potongan(Motif motifDipakai, int rotasi)
    {
        if (motifDipakai == null)
            throw new ArgumentNullException(nameof(motifDipakai));

        if (rotasi != 0 && rotasi != 90 && rotasi != 180 && rotasi != 270)
            throw new ArgumentException("Rotasi hanya boleh 0, 90, 180, atau 270.", nameof(rotasi));

        MotifDipakai = motifDipakai;
        Rotasi = rotasi;
    }

    public void Putar()
    {
        // setelah 270 derajat kembali ke 0
        Rotasi = (Rotasi + 90) % 360;
    }

    // dipakai kaidah pengulangan, motif dan rotasinya harus sama
    public bool SamaDengan(Potongan potonganLain)
    {
        if (potonganLain == null)
            return false;

        return MotifDipakai.Nama == potonganLain.MotifDipakai.Nama
            && Rotasi == potonganLain.Rotasi;
    }

    // dipakai kaidah simetri, cukup motifnya yang sama
    public bool MotifSamaDengan(Potongan potonganLain)
    {
        if (potonganLain == null)
            return false;

        return MotifDipakai.Nama == potonganLain.MotifDipakai.Nama;
    }

    public override string ToString()
    {
        return $"{MotifDipakai.Nama} rotasi {Rotasi} derajat";
    }
}