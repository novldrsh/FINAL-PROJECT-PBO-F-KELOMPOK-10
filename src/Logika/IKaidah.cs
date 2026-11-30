namespace Logika;

public interface IKaidah
{
    string Nama { get; }

    HasilPeriksa Periksa(Susunan susunan);
}