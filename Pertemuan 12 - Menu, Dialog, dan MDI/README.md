# Pertemuan 12 — MenuStrip, ContextMenuStrip, dan MDI

Buka [AdministrasiMahasiswaMdi.sln](./AdministrasiMahasiswaMdi.sln) di Visual Studio dan tekan F5. Proyek ini menggunakan VB.NET Windows Forms dan .NET 10.

## Alur program

- [FrmUtama](./FrmUtama.vb) adalah induk MDI. Saat menu **Data** dipilih, aplikasi memeriksa `MdiChildren`. Jika jendela yang diminta sudah ada, aplikasi mengaktifkannya alih-alih membuat salinan baru. Jika belum, aplikasi mengatur `MdiParent` lalu memanggil `Show()`.
- [FrmMahasiswa](./FrmMahasiswa.vb) menampilkan tiga data latihan dan kotak catatan. Tombol **Bersihkan catatan** dan perintah klik kanan **Bersihkan** memakai prosedur yang sama. Saat catatan kosong, perintah untuk memilih semua atau membersihkan dinonaktifkan.
- [FrmJurusan](./FrmJurusan.vb) menunjukkan jurusan yang dipilih. [FrmTentang](./FrmTentang.vb) berbeda dari kedua jendela itu: ia dibuka dengan `ShowDialog(Me)`, jadi induk menunggu sampai dialog ditutup.

## Coba dan jelaskan

1. Tekan **Ctrl+1** dan **Ctrl+2**. Buka **Mahasiswa** lagi: tetap ada satu jendela Mahasiswa dan satu jendela Jurusan.
2. Coba ketiga susunan pada menu **Jendela**, lalu tekan **Ctrl+W** untuk menutup anak yang aktif. Daftar anak pada menu **Jendela** mengikuti jendela yang masih terbuka.
3. Isi catatan, klik kanan, lalu pilih **Pilih semua** atau **Bersihkan**. Tutup dan buka kembali jendela Mahasiswa: catatan tidak tersimpan.
4. Buka **Tentang** dengan **F1**. Setelah dialog ditutup, tekan **Ctrl+Q**: pilih **No** untuk tetap di aplikasi atau **Yes** untuk keluar.

**Poin untuk dijelaskan:** `MenuStrip` berisi navigasi untuk seluruh aplikasi. `ContextMenuStrip` pada kotak catatan berisi tindakan yang hanya berlaku untuk kotak itu. `LayoutMdi` mengatur jendela yang terdaftar sebagai anak, bukan dialog **Tentang**.

Rujukan: arsip latihan `kode-pertemuan-12.zip`. ZIP praktikum pembanding digunakan untuk memeriksa kelengkapan form dan menu, bukan sebagai bukti pelaksanaan.
