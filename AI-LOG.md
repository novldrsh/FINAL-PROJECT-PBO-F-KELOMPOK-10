# AI-LOG

Satu bagian per anggota. Catat setiap penggunaan AI, termasuk untuk memikirkan ide: prompt (ringkas), bagian yang dipakai, dan apa yang
diubah dari hasil AI. Tulis "tidak memakai AI" bila memang tidak. Log yang jujur tidak mengurangi nilai.

## Anggota 1 (akun GitHub: novldrsh)

AI dipakai sebagai asisten, untuk bertanya materi dan meminta saran rancangan maupun kode. Pemilihan saran yang dipakai, penyesuaian dengan aturan kode kelompok, build, dan commit dilakukan sendiri atas nama akun ini. Kutipan wawancara dan persona tidak dibuat oleh AI.

| Tanggal | Keperluan (prompt ringkas) | Bagian yang dipakai | Yang diputuskan atau diubah |
|---|---|---|---|
| 19–22 Nov | Meminta saran kerangka panduan wawancara, Pengajuan Ide, dan Proposal | Kerangka dokumen dan susunan kalimat | Kutipan, temuan, dan persona diambil dari wawancara langsung |
| 22–29 Nov | Meminta saran rancangan diagram kelas dan revisinya | Bentuk diagram dan relasi antarkelas | Kelas yang dipakai diputuskan sesuai ide kelompok |
| 29–30 Nov | Bertanya konsep pewarisan dan interface, lalu meminta saran kode Motif, Potongan, Susunan, IKaidah, dan dua kaidah pertama | Saran kode per berkas | Disesuaikan dengan aturan penamaan kelompok (maksimal dua kata, tanpa menyingkat, tanpa magic number), lalu di-build dan diuji sebelum dipakai |
| 5 Des | Bertanya konsep exception, IDisposable, dan event, lalu meminta saran kode exception kustom, Pencatat, event di Tantangan, dan Level | Saran kode per berkas untuk K5 dan K6 | Disambungkan dengan Tantangan yang sudah ada, lalu di-build |
| 6 Des | Meminta saran kode KaidahKeseimbangan, fitur tebak jenis motif, dan perbaikan KaidahPengulangan untuk pola ABAB | Saran kode dan pesan umpan balik ke siswa | Dibaca ulang dan di-build, lalu dipakai bagian yang sesuai |
| 7–8 Des | Merapikan isi README, diagram kelas Mermaid, dan catatan rilis | Isi README dan teks rilis | Disesuaikan dengan kode terbaru dan masukan anggota |
| 9 Des | Mengecek aturan K1 untuk PilihanJenis di Tantangan | Satu baris perbaikan | Diubah, di-build, lalu di-commit |
| 9 Des | Menyusun lembar uji coba pengguna | Daftar tugas dan pertanyaan penguji | Disesuaikan dengan rencana uji coba kelompok |
| 13 Des | Meminta saran komentar singkat di bagian penting berkas Logika | Teks komentar | Dipilih dan disesuaikan sendiri, kode tidak berubah, lalu di-build |

## Anggota 2 (akun GitHub: Linney1)

AI dipakai untuk meminta saran arsitektur tampilan WinForms, draf kode layar dan komponen UI, penyusunan konten awal, serta pelacakan bug tampilan di Windows. Struktur navigasi, tata letak tiap layar, penghubungan ke proyek `Logika`, pengujian di Windows, dan commit dikerjakan sendiri.

| Tanggal | Keperluan (prompt ringkas) | Bagian yang dipakai | Yang diputuskan atau diubah |
|---|---|---|---|
| 1 Des | Meminta saran pola navigasi antarlayar `UserControl` di WinForms | Struktur pergantian layar di `FormUtama.cs` | Alur navigasi disesuaikan dengan tiga menu utama aplikasi, lalu di-build |
| 6 Des | Meminta saran komponen tombol sudut membulat, palet tema, dan tata letak beranda | Draf kode `KontrolBulat.cs`, `TemaAplikasi.cs`, dan `LayarAwal.cs` | Tata letak, warna, dan navigasi beranda disesuaikan dengan rancangan kelompok, lalu diuji di Windows |
| 8 Des | Meminta saran penyusunan katalog tantangan susun, ringkasan materi, dan event skor | Draf kode `BankTantangan.cs`, `MateriRagamHias.cs`, dan pembaruan `Level.cs` | Soal tiap level dan teks materi disesuaikan dengan bahan ajar guru narasumber |
| 8 Des | Meminta saran kode dialog dan seluruh layar permainan serta kuis | Draf kode `DialogAplikasi.cs`, `LayarMateri.cs`, `LayarPilihLevelSusun.cs`, `LayarSusun.cs`, `LayarLevelSusunSelesai.cs`, `LayarPilihLevelKuis.cs`, `LayarKuis.cs`, dan `LayarKuisSelesai.cs` | Seluruh layar disambungkan ke kelas di `Logika`, navigasi `FormUtama.cs` dan `LayarAwal.cs` diperbarui, lalu diuji per alur |
| 9 Des | Menanyakan penyebab teks terpotong di layar High DPI, beban render gambar, dan kedipan layar di WinForms | Pengaturan `ApplicationHighDpiMode` di `Aplikasi.csproj`, caching gambar di `TemaAplikasi.cs`, dan perbaikan redraw di `LayarKuis.cs` | Tinggi baris kartu di `LayarPilihLevelSusun.cs` dan `LayarPilihLevelKuis.cs` diubah, penerapan aset di `KontrolBulat.cs` dan `LayarMateri.cs` dirapikan, lalu diuji ulang di Windows |
| 13 Des | Merangkum riwayat commit untuk mengisi AI-LOG | Draf ringkasan tabel AI-LOG | Isi diperiksa ulang agar cocok dengan commit dan PR yang dikerjakan |

## Anggota 3 (akun GitHub: fabronitasf)

AI digunakan untuk diskusi ide, membantu implementasi kode, pembuatan aset, dan debugging. Rancangan sistem kuis, mekanisme permainan, aturan penilaian, serta arah revisi ditentukan sendiri dan disesuaikan dengan kebutuhan kelompok. Implementasi dengan bantuan AI diperiksa dan diuji sebelum di-commit.

| Tanggal | Keperluan (prompt ringkas) | Bagian yang dipakai | Yang diputuskan atau diubah |
|---|---|---|---|
| 19–27 Nov | Diskusi ide, wawancara, dan rancangan aplikasi | Saran fitur, pertanyaan, dan diagram | Menentukan kebutuhan pengguna dan merevisi rancangan berdasarkan masukan guru serta dosen |
| 27 Nov–6 Des | Implementasi tiga tipe soal | Bantuan struktur kelas dan kode C# | Menentukan mekanisme pilihan tunggal, seleksi gambar, menjodohkan, serta aturan pemeriksaan jawaban |
| 27 Nov–6 Des | Penyusunan bank soal dan aset kuis | Draf soal, pembahasan, dan 36 aset gambar | Menentukan materi, komposisi soal, tingkat kesulitan, serta melakukan revisi isi dan gambar |
| 6 Des | Implementasi sistem kuis | Bantuan kode navigasi, skor, review, dan progres | Menentukan alur pengerjaan, penyimpanan jawaban, penilaian, dan hasil di akhir kuis |
| 6–7 Des | Pengujian dan penyesuaian kode | KontenSmoke, refactoring, dan penggunaan konstanta | Menyesuaikan kode dengan struktur kelompok, menjalankan build, dan memeriksa hasil pengujian |
| 8 Des | Pembuatan aset susun motif | 12 aset PNG | Menentukan gaya visual, merevisi desain, dan menyesuaikan aset dengan katalog motif |
| 8 Des | Integrasi aset dan debugging | Kode rendering PNG, konfigurasi proyek, dan solusi kendala build | Mempertahankan logika serta rotasi bawaan, menjalankan pengujian, dan memeriksa output build |
| 11 Des | Penyusunan AI-LOG | Ringkasan penggunaan AI | Menyesuaikan catatan dengan kontribusi yang dilakukan |

