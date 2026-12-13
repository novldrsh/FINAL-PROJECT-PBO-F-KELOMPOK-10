namespace Logika;

// setiap kaidah punya nama dan cara memeriksa susunannya sendiri
public interface IKaidah
{
    string Nama { get; }

    HasilPeriksa Periksa(Susunan susunan);
}