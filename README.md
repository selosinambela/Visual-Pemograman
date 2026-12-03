# Praktikum Pemrograman Visual

Indeks materi dan proyek **VB.NET Windows Forms**, dari pengenalan antarmuka sampai database dan proyek akhir. Tautan **Panduan** menjelaskan apa yang dikerjakan dan cara memeriksa hasilnya; tautan **Proyek** membuka solusi Visual Studio bila tersedia.

## Daftar pertemuan

| No. | Topik | Panduan | Proyek |
| :-- | :-- | :-- | :-- |
| 01 | Pengenalan Pemrograman Visual | [Catatan pengantar](./Pertemuan%2001%20-%20Pengenalan%20Pemrograman%20Visual/README.md) | Materi, tidak ada solusi terpisah |
| 02 | Komponen Visual dan Event | [Panduan](./docs/pertemuan-02.md) | [Biodata](./Pertemuan%202-Komponen%20Visual.slnx) |
| 03 | Operator dan Struktur Kendali | [Panduan](./docs/pertemuan-03.md) | [Penilaian](./Pertemuan%203-Operator-Struktur-Kendali/Pertemuan%203-Operator-Struktur-Kendali.slnx) |
| 04 | Struktur Perulangan | [Panduan](./docs/pertemuan-04.md) | [Urutan bilangan](./Pertemuan%204%20%20-%20Struktur%20Perulangan/Pertemuan%204%20%20-%20Struktur%20Perulangan.slnx) |
| 05 | Modul, Fungsi, dan Array | [Panduan](./docs/pertemuan-05.md) | [Latihan array](./Pertemuan%205%20-%20Modul%20fungsi%20array/Pertemuan%205%20-%20Modul%20fungsi%20array.slnx) |
| 06 | PostgreSQL dan Npgsql | [Penyiapan koneksi](./docs/pertemuan-06.md) | [Data mahasiswa](./Pertemuan%206%20-%20Database/Pertemuan%206%20-%20Database.slnx) |
| 07 | Validasi Input dan Penanganan Kesalahan | [Panduan](./Pertemuan%2007%20-%20Validasi%20Input%20dan%20Penanganan%20Kesalahan/README.md) | [Form pendaftaran](./Pertemuan%2007%20-%20Validasi%20Input%20dan%20Penanganan%20Kesalahan/FormPendaftaran.slnx) |
| 08 | DataGridView dan Koleksi Data | [Panduan](./Pertemuan%2008%20-%20DataGridView%20dan%20Koleksi%20Data/README.md) | [Data mahasiswa](./Pertemuan%2008%20-%20DataGridView%20dan%20Koleksi%20Data/DataMahasiswa.slnx) |
| 09–10 | Responsi | [Perbaikan responsi](./docs/evaluasi-09-10.md) | Tidak ada praktikum reguler |
| 11 | Windows API dan Timer Presentasi | [Panduan](./Pertemuan%2011%20-%20Windows%20API%20dan%20Timer%20Presentasi/README.md) | [Timer presentasi](./Pertemuan%2011%20-%20Windows%20API%20dan%20Timer%20Presentasi/DemoWindowsApi.sln) |
| 12 | Menu, Dialog, dan MDI | [Panduan](./Pertemuan%2012%20-%20Menu%2C%20Dialog%2C%20dan%20MDI/README.md) | [Administrasi mahasiswa](./Pertemuan%2012%20-%20Menu%2C%20Dialog%2C%20dan%20MDI/AdministrasiMahasiswaMdi.sln) |
| 13 | Proyek Akhir dan Packaging | [Status bukti dan berkas UAS](./Pertemuan%2013%20-%20Proyek%20Akhir%20dan%20Packaging/README.md) | [RANTAU Gear — repositori kelompok](https://github.com/ElaineKeishamp/RANTAU-Gear) |

## Tugas dan latihan tambahan

[Indeks tugas dan latihan](./docs/tugas.md) mengelompokkan solusi yang sudah ada: login dan pajak, dua latihan perulangan, peminjaman buku, inventaris buku, serta laundry. Untuk Pertemuan 09–10, gunakan [panduan perbaikan responsi](./docs/evaluasi-09-10.md), bukan folder praktikum tambahan.

## Menjalankan proyek

1. Gunakan Windows dan Visual Studio dengan workload **.NET desktop development**.
2. Buka solusi pertemuan, pilih proyek yang sesuai, lalu tekan **F5**. Proyek modern memerlukan .NET 10; proyek lama memerlukan targeting pack .NET Framework yang ditetapkan pada proyeknya.
3. Untuk Pertemuan 06, siapkan database latihan mengikuti panduan. Latihan Pertemuan 07 dan 08 memakai data di memori; tidak memerlukan koneksi database.

## Cara membaca bukti

Nama folder baru mengikuti pola **Pertemuan NN - Topik**. Jalur lama yang sudah terbit tetap dipertahankan. Khusus Pertemuan 11, tautan di tabel membuka versi timer yang berjalan, bukan versi awal desain form.

Skenario pada panduan dapat diulang untuk demonstrasi. Catatan materi, kode program, paket rilis, dan bukti pengumpulan adalah hal yang berbeda; jika buktinya belum tersedia, statusnya dicatat pada pertemuan terkait. Gunakan data contoh, bukan akun atau identitas nyata. Konfigurasi lokal, ZIP cadangan, dan keluaran build tidak diperlukan untuk menilai kode sumber.
