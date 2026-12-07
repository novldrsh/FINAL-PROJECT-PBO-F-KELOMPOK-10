# TULIS_DI_SINI: nama aplikasi

> Baca `SOAL.md` dulu. Proposal dan Laporan Akhir dikumpulkan di Classroom (bukan di repo). Ganti semua `TULIS_DI_SINI` di berkas ini dan berkas catatan lain. Berkas yang masih memuat
> `TULIS_DI_SINI` dianggap belum diisi.

## Tautan

- Paket rilis (GitHub Releases, zip yang dapat langsung dijalankan): https://github.com/novldrsh/FINAL-PROJECT-PBO-F-KELOMPOK-10/releases/tag/v0.1

## Kelompok

| Nama | NRP | Akun GitHub |
|---|---|---|
| NOVALDI RAYHAN ASSHIDDIQI | 5025251188 | novldrsh |
| ALTHOF RAHMATULLAH| 5025251204| Linney1|
| RADEN RORO FABRONITA SECTIA FARELA | 5025251228 | fabronitasf |

## Ide dan pembeda

- Ide dalam satu kalimat: TULIS_DI_SINI
- Apa yang membuatnya berbeda dari aplikasi serupa lain: TULIS_DI_SINI

## Untuk guru

- Mata pelajaran dan jenjang: TULIS_DI_SINI
- Tujuan belajar: TULIS_DI_SINI
- Cakupan materi (dan sumber rujukannya): Ragam hias flora dan fauna, unsur seni rupa, serta prinsip komposisi, proporsi, simetri, keseimbangan, kesatuan, kontras, dan tekstur.

### Sumber rujukan soal kuis

SMP Al Falah Deltasari. (2026). **Asesmen Sumatif Akhir Semester 1, Seni Budaya dan Keterampilan, Kelas VII, Tahun Ajaran 2026/2027.**

- Dokumen: `Soal ASAS Ganjil SBK (Kelas 7) 26-27.docx`.
- Dokumen diperoleh dari guru sebagai rujukan penyusunan bank soal.
- Soal pilihan ganda menggunakan soal asli dan hasil adaptasi.
- Soal seleksi gambar dan menjodohkan dikembangkan berdasarkan materi yang relevan.
- Aset gambar dibuat dengan bantuan AI.
- Dokumen asesmen asli tidak disertakan dalam repository.
- Cara menjalankan dan memakai: TULIS_DI_SINI

## Rancangan

Jelaskan singkat arsitektur aplikasi dan pola desain yang dipakai (mis. Strategy untuk penilaian). Tempel diagram kelas (Mermaid)
yang cocok dengan kode.

### menyusun motif dan memeriksa kaidah
```mermaid
classDiagram
    direction TB
    class Motif {
        <<abstract>>
        -string jenis
        -int petak
        +Jenis string
        +Petak int
        +Keterangan()* string
        +JumlahPetak()* int
        +ToString() string
    }
    class MotifFlora { +Keterangan() string
        +JumlahPetak() int }
    class MotifFauna { +Keterangan() string
        +JumlahPetak() int }
    class MotifGeometris { +Keterangan() string
        +JumlahPetak() int }
    Motif <|-- MotifFlora
    Motif <|-- MotifFauna
    Motif <|-- MotifGeometris
    class Potongan {
        -Motif motif
        -int rotasi
        +Motif Motif
        +Rotasi int
        +Putar()
        +ToString() string
    }
    Potongan o-- Motif : memiliki
    class Susunan {
        -List~Potongan~ _isi
        +Isi IReadOnlyList~Potongan~
        +Taruh(Potongan, int, int)
        +Angkat(int, int)
    }
    Susunan o-- Potongan : memiliki
    class IKaidah {
        <<interface>>
        +Nama string
        +Periksa(Susunan) HasilPeriksa
    }
    class KaidahPengulangan { +Periksa(Susunan) HasilPeriksa }
    class KaidahSimetri { +Periksa(Susunan) HasilPeriksa }
    class KaidahKeseimbangan { +Periksa(Susunan) HasilPeriksa }
    IKaidah <|.. KaidahPengulangan
    IKaidah <|.. KaidahSimetri
    IKaidah <|.. KaidahKeseimbangan
    class Tantangan {
        -IKaidah _kaidah
        +Susunan Susunan
        +Tantangan(IKaidah)
        +Tantangan(IKaidah, Susunan)
        +Periksa() HasilPeriksa
    }
    Tantangan --> IKaidah : memakai
    Tantangan *-- Susunan : memiliki
    class MotifTidakMuatException { +MotifTidakMuatException(string) }
    class KaidahTidakDikenalException { +KaidahTidakDikenalException(string) }
    Exception <|-- MotifTidakMuatException
    Exception <|-- KaidahTidakDikenalException
```

### level, butir latihan, dan sesi
```mermaid
classDiagram
    direction TB
    class Level {
        -List~Tantangan~ _tantangan
        -List~Soal~ _soal
        +Nomor int
        +Terbuka bool
        +Tantangan IReadOnlyList~Tantangan~
        +Soal IReadOnlyList~Soal~
        +event SkorBerubah
        +event LevelSelesai
    }
    class Tantangan { +Periksa() HasilPeriksa }
    class Soal {
        <<abstract>>
        -string id
        -string pertanyaan
        -string penjelasan
        +PeriksaJawaban(object)* HasilPeriksa
        +Petunjuk()* string
        +ToString() string
    }
    class SoalPilihanTunggal { +PeriksaJawaban(object) HasilPeriksa
        +Petunjuk() string }
    class SoalSeleksiGambar { +PeriksaJawaban(object) HasilPeriksa
        +Petunjuk() string }
    class SoalMenjodohkan { +PeriksaJawaban(object) HasilPeriksa
        +Petunjuk() string }
    Soal <|-- SoalPilihanTunggal
    Soal <|-- SoalSeleksiGambar
    Soal <|-- SoalMenjodohkan
    Level o-- Tantangan : memiliki
    Level o-- Soal : memiliki
    class SesiLatihan {
        <<IDisposable>>
        -IPenyimpanan _penyimpanan
        +Mulai(Level)
        +Dispose()
    }
    class IPenyimpanan {
        <<interface>>
        +Muat(string) string
        +Simpan(string, string)
    }
    class PenyimpananJson { +Muat(string) string
        +Simpan(string, string) }
    class PenyimpananMemori { +Muat(string) string
        +Simpan(string, string) }
    IPenyimpanan <|.. PenyimpananJson
    IPenyimpanan <|.. PenyimpananMemori
    SesiLatihan ..> IPenyimpanan : memakai
    SesiLatihan --> Level : memakai
```

## Cara menjalankan (untuk pengembang)

```bash
dotnet run --project src/Aplikasi     # menjalankan aplikasi
```

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi -c Release -r win-x64 --self-contained true -o terbit
```

Kompres folder `terbit` menjadi zip, lalu unggah ke GitHub Releases di repo ini (tab Releases > Draft a new release).
Salin tautannya ke bagian **Tautan** di atas. Uji paket itu di komputer lain sebelum pos berikutnya.

## Status persyaratan

Isi dengan `selesai`, `sebagian`, atau `belum`.

| ID | Persyaratan | Status | Catatan |
|---|---|---|---|
| P1-P7 | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | TULIS_DI_SINI | |
| K1-K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | TULIS_DI_SINI | |
| K6 | Event | TULIS_DI_SINI | |
| K7 | Logika murni | TULIS_DI_SINI | |

## Yang belum selesai

TULIS_DI_SINI (tulis "tidak ada" bila semuanya selesai)
