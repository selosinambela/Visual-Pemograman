# Pertemuan 06 — PostgreSQL dan Npgsql

[Solusi database](../Pertemuan%206%20-%20Database/Pertemuan%206%20-%20Database.slnx) adalah VB.NET Windows Forms untuk .NET Framework 4.7.2. Form membaca tabel `mahasiswa` melalui Npgsql dan menambah baris menggunakan parameter SQL.

## Menjalankan

1. Buka solusi dengan Visual Studio yang memiliki workload **.NET desktop development** dan targeting pack .NET Framework 4.7.2.
2. Gunakan database latihan dengan tabel `mahasiswa` yang mempunyai kolom `id`, `nim`, `nama`, dan `jurusan`. Aplikasi tidak membuat tabel secara otomatis.
3. Tetapkan `VISUAL_P06_CONNECTION_STRING` untuk proses yang menjalankan aplikasi, atau salin [appsettings.example.json](../Pertemuan%206%20-%20Database/Pertemuan%206%20-%20Database/appsettings.example.json) menjadi `appsettings.json` di samping proyek dan isi `ConnectionStrings.DefaultConnection` secara lokal. Variabel lingkungan didahulukan jika keduanya tersedia. Visual Studio menyalin konfigurasi lokal ke keluaran build; konfigurasi itu tidak dilacak Git.
4. Jalankan aplikasi, tampilkan data, tambahkan satu baris fiktif, lalu tampilkan kembali. Gunakan database uji yang Anda berwenang pakai.

Pesan kegagalan hanya memberi petunjuk umum, bukan detail exception atau string koneksi. Jangan unggah konfigurasi lokal, keluaran build, atau ZIP cadangan. Jika kata sandi dari versi lama masih aktif, rotasi atau cabut di penyedia database; mengabaikan berkas lokal tidak membersihkan riwayat Git.
