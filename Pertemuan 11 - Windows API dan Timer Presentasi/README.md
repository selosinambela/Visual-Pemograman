# Pertemuan 11 — Windows API dan Timer Presentasi

Buka [DemoWindowsApi.sln](./DemoWindowsApi.sln) di Visual Studio, lalu tekan F5. Aplikasi ini menggunakan VB.NET Windows Forms dan .NET 10 pada Windows. Versi ini menjalankan timer dan tidak menggantikan proyek desain awal yang sudah terbit.

| Uji | Hasil yang diharapkan |
| --- | --- |
| Atur waktu, tekan **Mulai presentasi**, lalu **Jeda**. | Hitungan mundur berhenti saat dijeda dan lanjut dari sisa waktu ketika tombol ditekan kembali. |
| Tekan **Ulangi** atau biarkan waktu habis. | **Ulangi** mengembalikan durasi awal; ketika habis, label dan warna berubah. Bunyi hanya diminta jika opsi bunyi aktif. |
| Aktifkan **Tetap di atas** dan **Mode ringkas**. | Jendela tetap di atas jendela biasa; panel pengaturan dapat disembunyikan dan ditampilkan kembali. |
| Coba **Ctrl+Alt+F9** dan **Ctrl+Alt+F10**. | Shortcut memulai/menjeda dan mengulang. Jika dipakai aplikasi lain, status memberi tahu bahwa tombol pada form tetap bisa digunakan. |

[FrmDemoApi.vb](./FrmDemoApi.vb) memakai `GetTickCount64` untuk menghitung selang waktu, bukan mengurangi satu detik setiap event timer. [ModWindowsApi.vb](./ModWindowsApi.vb) mendeklarasikan panggilan Windows untuk shortcut global, posisi jendela, dan bunyi. Shortcut dilepas saat handle form dihancurkan.

Rujukan: arsip latihan `pertemuan-11-kode.zip`.
