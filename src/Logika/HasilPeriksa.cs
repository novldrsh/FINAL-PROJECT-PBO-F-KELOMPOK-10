namespace Logika;

public class HasilPeriksa
{
    public bool Berhasil { get; private set; }

    public string Pesan { get; private set; }

    public HasilPeriksa(bool berhasil, string pesan)
    {
        if (string.IsNullOrWhiteSpace(pesan))
            throw new ArgumentException("Pesan hasil tidak boleh kosong.", nameof(pesan));

        Berhasil = berhasil;
        Pesan = pesan;
    }
}