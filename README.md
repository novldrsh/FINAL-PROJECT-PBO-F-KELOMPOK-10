# Susun Ragam Hias

## Tautan

- Paket rilis (GitHub Releases, zip yang dapat langsung dijalankan): https://github.com/novldrsh/FINAL-PROJECT-PBO-F-KELOMPOK-10/releases/tag/v0.3

## Kelompok

| Nama | NRP | Akun GitHub |
|---|---|---|
| NOVALDI RAYHAN ASSHIDDIQI | 5025251188 | novldrsh |
| ALTHOF RAHMATULLAH| 5025251204| Linney1|
| RADEN RORO FABRONITA SECTIA FARELA | 5025251228 | fabronitasf |

## Ide dan pembeda

- Ide dalam satu kalimat: Siswa SMP menyusun motif ragam hias di papan sesuai kaidah pola (pengulangan, simetri, keseimbangan), lalu menebak jenis motifnya (flora, fauna, atau geometris), dilengkapi latihan kuis untuk persiapan ujian.
- Apa yang membuatnya berbeda dari aplikasi serupa lain: Aplikasi kuis biasa (misalnya Quizizz atau Google Form) hanya bisa menilai jawaban pilihan. Di sini susunan motif buatan siswa langsung diperiksa sesuai kaidah pola, dan siswa mendapat pesan yang menunjukkan bagian mana yang belum tepat, misalnya baris yang belum berulang.

## Untuk guru

- Mata pelajaran dan jenjang: Seni Budaya (Seni Rupa), SMP kelas VII
- Tujuan belajar: Siswa dapat membedakan ragam hias flora, fauna, dan geometris, serta menyusun motif dengan pola pengulangan, simetri, dan keseimbangan.
- Cakupan materi (dan sumber rujukannya): Ragam hias flora, fauna, dan geometris, pola susunan motif (pengulangan, simetri, keseimbangan), unsur seni rupa, serta prinsip komposisi, proporsi, kesatuan, kontras, dan tekstur. Sumber rujukan ada di bagian **Sumber rujukan soal kuis** di bawah.
- Cara menjalankan dan memakai:
  1. Unduh zip dari tautan paket rilis di atas, klik kanan lalu pilih "Extract All".
  2. Buka folder hasil ekstrak, klik dua kali `Aplikasi.exe`. Jika muncul layar "Windows protected your PC", klik "More info", lalu "Run anyway".
  3. Di beranda ada tiga pilihan, yaitu **Materi**, **Susun Ragam Hias**, dan **Latihan Soal**.
  4. **Materi**: ringkasan tiga jenis motif dan tiga kaidah penyusunan. Disarankan dibaca sebelum bermain.
  5. **Susun Ragam Hias**: pilih level, klik motif di sebelah kanan, lalu klik petak di papan (klik Putar bila perlu, klik petak terisi untuk mengangkat motif). Klik Cek Jawaban, lalu tebak jenis motifnya (Flora, Fauna, atau Geometris). Setiap level berisi 3 soal, dan level berikutnya terbuka setelah semua soal di level itu benar.
  6. **Latihan Soal**: kuis singkat untuk persiapan ujian, berisi soal pilihan ganda, pilih gambar, dan menjodohkan. Skor dan pembahasan muncul setelah semua soal dijawab.

### Sumber rujukan soal kuis

SMP Al Falah Deltasari. (2026). **Asesmen Sumatif Akhir Semester 1, Seni Budaya dan Keterampilan, Kelas VII, Tahun Ajaran 2026/2027.**

- Dokumen: `Soal ASAS Ganjil SBK (Kelas 7) 26-27.docx`.
- Dokumen diperoleh dari guru sebagai rujukan penyusunan bank soal.
- Soal pilihan ganda menggunakan soal asli dan hasil adaptasi.
- Soal seleksi gambar dan menjodohkan dikembangkan berdasarkan materi yang relevan.
- Aset gambar dibuat dengan bantuan AI.
- Dokumen asesmen asli tidak disertakan dalam repository.

## Rancangan

Aplikasi dibagi menjadi dua proyek. Proyek **Logika** berisi semua aturan permainan dan tidak mengenal tampilan sama sekali. Proyek **Aplikasi** (WinForms) hanya menampilkan layar dan meneruskan klik siswa ke Logika.

Pola desain yang dipakai:
- **Strategy** untuk penilaian susunan. `IKaidah` punya tiga implementasi (`KaidahPengulangan`, `KaidahSimetri`, `KaidahKeseimbangan`), dan `Tantangan` bisa memakai kaidah mana saja tanpa kodenya diubah.
- **Dependency injection lewat konstruktor**. `Tantangan` menerima `IKaidah` dan `IPenyimpanan`, sedangkan `Kuis` menerima `IPenyimpanan`, semuanya dari luar.
- **Observer lewat event**. `Level` berlangganan event `JawabanDiperiksa` milik `Tantangan` untuk menghitung skor. Tampilan berlangganan event `SkorBerubah` dan `LevelSelesai` milik `Level` dan `Kuis`.

Isi permainan disimpan di Logika juga. `BankTantangan` menyiapkan 3 soal susun untuk tiap level, `BankSoal` menyiapkan soal kuis, dan `MateriRagamHias` menyiapkan isi halaman materi.

Daftar layar di proyek Aplikasi (`src/Aplikasi/Layar`):

| Layar | Isi | Kelas Logika yang dipakai |
|---|---|---|
| `LayarAwal.cs` | Beranda, pilihan Materi, Susun Ragam Hias, dan Latihan Soal | `BankTantangan`, `MateriRagamHias`, `Kuis` |
| `LayarMateri.cs` | Jenis motif dan kaidah penyusunan | `MateriRagamHias` |
| `LayarPilihLevelSusun.cs` | Pilih level susun (Pengulangan, Simetri, Keseimbangan) | `BankTantangan`, `Level` |
| `LayarSusun.cs` | Menyusun motif dan menebak jenisnya | `Tantangan`, `Level`, `BankTantangan` |
| `LayarLevelSusunSelesai.cs` | Hasil setelah satu level susun selesai | `Level`, `BankTantangan` |
| `LayarPilihLevelKuis.cs` | Pilih level kuis | `BankSoal` |
| `LayarKuis.cs` | Mengerjakan soal kuis | `Kuis`, `Soal` |
| `LayarKuisSelesai.cs` | Skor, bintang, dan pembahasan kuis | `Kuis`, `BankSoal` |

### Main: menyusun motif dan memeriksa kaidah
```mermaid
classDiagram
    direction TB
    class Motif {
        <<abstract>>
        +Nama string
        +JumlahPetak int
        +Jenis* string
        +Keterangan()* string
        +ToString() string
    }
    class MotifFlora {
        +Jenis string
        +Keterangan() string
    }
    class MotifFauna {
        +Jenis string
        +Keterangan() string
    }
    class MotifGeometris {
        +Jenis string
        +Keterangan() string
    }
    Motif <|-- MotifFlora
    Motif <|-- MotifFauna
    Motif <|-- MotifGeometris
    class Potongan {
        +MotifDipakai Motif
        +Rotasi int
        +Putar()
        +SamaDengan(Potongan) bool
        +MotifSamaDengan(Potongan) bool
        +ToString() string
    }
    Potongan --> Motif : memiliki
    class Susunan {
        -List~Potongan~ _daftarPetak
        +JumlahBaris int
        +JumlahKolom int
        +DaftarPetak IReadOnlyList~Potongan~
        +AmbilPetak(int, int) Potongan
        +Taruh(Potongan, int, int)
        +Angkat(int, int) Potongan
    }
    Susunan o-- Potongan : memiliki
    class HasilPeriksa {
        +Berhasil bool
        +Pesan string
    }
    class IKaidah {
        <<interface>>
        +Nama string
        +Periksa(Susunan) HasilPeriksa
    }
    class KaidahPengulangan {
        +Periksa(Susunan) HasilPeriksa
    }
    class KaidahSimetri {
        +Periksa(Susunan) HasilPeriksa
    }
    class KaidahKeseimbangan {
        +Periksa(Susunan) HasilPeriksa
    }
    IKaidah <|.. KaidahPengulangan
    IKaidah <|.. KaidahSimetri
    IKaidah <|.. KaidahKeseimbangan
    IKaidah ..> HasilPeriksa : menghasilkan
    class Tantangan {
        -IKaidah _kaidah
        -IPenyimpanan _penyimpanan
        +PilihanJenis$ IReadOnlyList~string~
        +BidangSusunan Susunan
        +MotifSoal Motif
        +JumlahLangkah int
        +SusunanBenar bool
        +TebakanBenar bool
        +Tuntas bool
        +JawabanDiperiksa event
        +Taruh(Potongan, int, int) HasilPeriksa
        +Periksa() HasilPeriksa
        +TebakJenis(string) HasilPeriksa
    }
    Tantangan *-- Susunan : memiliki
    Tantangan --> IKaidah : disuntik
    Tantangan --> Motif : motif soal
    class Level {
        -List~Tantangan~ _daftarTantangan
        +Nama string
        +Skor int
        +SkorTerbaik int
        +Tuntas bool
        +DaftarTantangan IReadOnlyList~Tantangan~
        +SkorBerubah event
        +LevelSelesai event
        +Terbuka(string, IPenyimpanan)$ bool
        +Tambah(Tantangan)
        -CatatHasil(object, HasilPeriksa)
    }
    Level o-- Tantangan : memiliki, += JawabanDiperiksa
    class BankTantangan {
        <<static>>
        +JumlahLevel$ int
        +BuatSesi(int, IPenyimpanan)$ Level
        +Terbuka(int, IPenyimpanan)$ bool
        +HitungLevelTerbuka(IPenyimpanan)$ int
    }
    BankTantangan ..> Level : membuat
    BankTantangan ..> Tantangan : membuat
    class MateriRagamHias {
        <<static>>
        +DaftarMotif$ IReadOnlyList~ItemMateriMotif~
        +DaftarKaidah$ IReadOnlyList~ItemMateriKaidah~
        +SudahDibaca(IPenyimpanan)$ bool
        +TandaiSelesai(IPenyimpanan)$
    }
    MateriRagamHias ..> Motif : contoh
    MateriRagamHias ..> IKaidah : nama kaidah
    class Pencatat {
        <<IDisposable>>
        +Catat(string)
        +Dispose()
    }
    Tantangan ..> Pencatat : using
    class IPenyimpanan {
        <<interface>>
        +Muat(string) string
        +Simpan(string, string)
    }
    class PenyimpananMemori {
        +Muat(string) string
        +Simpan(string, string)
    }
    class PenyimpananBerkas {
        +Muat(string) string
        +Simpan(string, string)
    }
    IPenyimpanan <|.. PenyimpananMemori
    IPenyimpanan <|.. PenyimpananBerkas
    Tantangan --> IPenyimpanan : disuntik
    Level --> IPenyimpanan : disuntik
    Pencatat --> IPenyimpanan : memakai
    class PetakTerisiException {
        +Baris int
        +Kolom int
    }
    class TidakMuatException {
        +NamaMotif string
        +JumlahPetak int
    }
    Exception <|-- PetakTerisiException
    Exception <|-- TidakMuatException
    Susunan ..> PetakTerisiException : melempar
    Susunan ..> TidakMuatException : melempar
```

`PenyimpananBerkas` ada di proyek Aplikasi (`src/Aplikasi/Services`), sedangkan kelas lain di diagram ini ada di proyek Logika.

### Latihan: kuis dan bank soal
```mermaid
classDiagram
    direction TB
    class Soal {
        <<abstract>>
        +Id string
        +Pertanyaan string
        +Penjelasan string
        +Sumber string
        +Jenis* JenisSoal
        +Petunjuk* string
        +JawabanLengkap(IEnumerable~string~)* bool
        +PeriksaJawaban(IEnumerable~string~)* HasilPeriksa
        +ToString() string
    }
    class SoalPilihanTunggal {
        +Opsi IReadOnlyList~OpsiSoal~
    }
    class SoalSeleksiGambar {
        +Gambar IReadOnlyList~ItemGambar~
    }
    class SoalMenjodohkan {
        +Kiri IReadOnlyList~OpsiSoal~
        +Kanan IReadOnlyList~OpsiSoal~
        +Mode ModePasangan
    }
    Soal <|-- SoalPilihanTunggal
    Soal <|-- SoalSeleksiGambar
    Soal <|-- SoalMenjodohkan
    class Kuis {
        -IReadOnlyList~Soal~ _daftarSoal
        +Nomor int
        +Skor int
        +SkorTerbaik int
        +Tuntas bool
        +HasilAkhir IReadOnlyList~HasilSoal~
        +SkorBerubah event
        +LevelSelesai event
        +SimpanJawaban(IEnumerable~string~) bool
        +Berikutnya() bool
        +Sebelumnya() bool
        +Selesaikan() bool
    }
    Kuis o-- Soal : memiliki
    class HasilSoal {
        +Benar bool
        +Poin int
        +Pembahasan string
    }
    Kuis *-- HasilSoal : memiliki
    class BankSoal {
        <<static>>
        +BuatLevel(int, IPenyimpanan)$ Kuis
        +Terbuka(int, IPenyimpanan)$ bool
    }
    BankSoal ..> Kuis : membuat
    class IPenyimpanan {
        <<interface>>
        +Muat(string) string
        +Simpan(string, string)
    }
    Kuis --> IPenyimpanan : disuntik
```

## Cara menjalankan (untuk pengembang)

```bash
dotnet run --project src/Aplikasi     # menjalankan aplikasi
```

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi -c Release -r win-x64 --self-contained true -o terbit
```

Jika membuat paket dari macOS atau Linux, tambahkan `-p:EnableWindowsTargeting=true` pada perintah di atas.

Kompres folder `terbit` menjadi zip, lalu unggah ke GitHub Releases di repo ini (tab Releases > Draft a new release).
Salin tautannya ke bagian **Tautan** di atas. Uji paket itu di komputer lain sebelum pos berikutnya.

## Status persyaratan

Isi dengan `selesai`, `sebagian`, atau `belum`.

| ID | Persyaratan | Status | Catatan |
|---|---|---|---|
| P1-P7 | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | sebagian | Semua layar sudah tersedia di v0.3 (Materi, Susun Ragam Hias, Latihan Soal). Uji coba dengan siswa belum dilakukan |
| K1-K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | selesai | K1 `Motif.cs`, `Susunan.cs` (private set, IReadOnlyList). K2 `Motif.cs` dan 3 turunannya, `Soal.cs` dan 3 turunannya, `Tantangan.cs` memiliki `Susunan`, `Level.cs` memiliki daftar `Tantangan`. K3 `Jenis` dan `Keterangan()` di-override, `IKaidah.Periksa`, `Soal.PeriksaJawaban`. K4 `Motif.cs` dan `Soal.cs` abstract, `IKaidah` dengan 3 implementasi disuntik lewat konstruktor `Tantangan`, `IPenyimpanan` dengan 2 implementasi. K5 `PetakTerisiException.cs`, `TidakMuatException.cs`, try/catch/finally di `Tantangan.Taruh`, `Pencatat.cs` dengan `using`, `: this(...)` di `Tantangan.cs` |
| K6 | Event | selesai | Event `JawabanDiperiksa` di `Tantangan.cs`, langganan `+=` di `Level.cs`. Event `SkorBerubah` dan `LevelSelesai` di `Level.cs` dan `Kuis.cs`, langganan `+=` di layar Aplikasi |
| K7 | Logika murni | selesai | Proyek Logika tanpa WinForms, Bitmap, Graphics, maupun Image. Penyimpanan lewat `IPenyimpanan` |

## Yang belum selesai

- Perbaikan dari masukan uji silang dengan kelompok lain
- Uji coba dengan minimal 3 siswa dan perbaikan dari temuannya
- Paket rilis final yang sudah dicoba di Windows
