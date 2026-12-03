# Pertemuan 13 — Proyek Akhir dan Packaging

Folder ini mendokumentasikan bukti yang tersedia, bukan proyek baru. Aplikasi penyewaan RANTAU Gear dikelola di [repositori proyek kelompok](https://github.com/ElaineKeishamp/RANTAU-Gear). Kode dan riwayat proyek kelompok tetap terpisah dari repositori praktikum ini.

| Bukti UAS | Lokasi atau status |
| --- | --- |
| Kode aplikasi desktop, langkah menjalankan, dan kebutuhan .NET | [README proyek kelompok](https://github.com/ElaineKeishamp/RANTAU-Gear) |
| Struktur dan data contoh database | Migrasi serta seed Supabase di repositori kelompok. Gunakan lingkungan uji untuk demonstrasi. |
| Uji operasi utama dan akses pengguna | Daftar uji di repositori kelompok; hasil demo akun uji dan penerimaan dosen tidak diklaim di sini. |
| ZIP yang siap dikumpulkan dan laporan PDF | Belum dilampirkan. Gunakan paket bersih tanpa konfigurasi lokal dan laporan kelompok yang sudah diperiksa. |

Uji teknis lokal: publish **Release** yang menggunakan runtime .NET terpasang berhasil menghasilkan EXE dan tidak membawa berkas konfigurasi lokal. Ini bukan paket pengumpulan atau bukti pengujian database Supabase langsung.

Untuk mengulang pemeriksaan tersebut dari salinan repositori kelompok, jalankan:

```powershell
dotnet publish ./RANTAUGear/RANTAUGear.vbproj -c Release --self-contained false
```

Dokumen ketentuan UAS meminta aplikasi yang dapat dijalankan, kode, basis data atau skrip SQL, petunjuk menjalankan, laporan PDF, dan demonstrasi. ZIP pembanding memberi contoh lain untuk metadata aplikasi dan publish Windows x64; contoh itu tidak menggantikan bukti proyek kelompok. Jika Pertemuan 13 mewajibkan latihan `DaftarTugas` secara terpisah, ketentuan tersebut masih perlu dikonfirmasi.
