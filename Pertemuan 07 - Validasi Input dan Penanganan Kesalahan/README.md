# Pertemuan 7 — Validasi input dan penanganan kesalahan

Buka [FormPendaftaran.slnx](./FormPendaftaran.slnx) di Visual Studio, lalu tekan F5. Proyek ini menggunakan VB.NET Windows Forms, .NET 10, dan `Option Strict On`.

## Alur program

- [FrmUjiKonversi](./FormPendaftaran/FrmUjiKonversi.vb) menunjukkan perbedaan cara membaca angka. `CInt` tanpa `Try` bisa melempar exception. `Val` bisa menerima awalan angka dari teks yang salah, sehingga hasilnya bukan bukti bahwa seluruh input valid. `Integer.TryParse` mengembalikan `False` bila teks tidak bisa dibaca sebagai bilangan bulat.
- [FrmPendaftaran](./FormPendaftaran/FrmPendaftaran.vb) memakai [ModValidasi](./FormPendaftaran/ModValidasi.vb) untuk memeriksa NIM, nama, jurusan, angkatan, dan IPK. Lima pemeriksaan tidak berhenti pada kesalahan pertama. `ErrorProvider` menandai kontrol yang salah; daftar NIM terpisah dipakai untuk menolak data ganda.
- Setelah penyimpanan, isian dibersihkan tetapi baris di daftar tetap ada. Tombol **Ekspor ke CSV** menulis ulang `data-mahasiswa.csv` di folder Dokumen dengan pemisah titik koma. `Catch` menangani `IOException`, sedangkan `Finally` menutup penulis yang sudah dibuka.

## Coba dan jelaskan

| Percobaan | Hasil yang diharapkan |
| --- | --- |
| Masukkan `12abc`; bandingkan **Val** dan **TryParse**. | **Val** menampilkan 12; **TryParse** menolak input. |
| Coba **Catch Bertingkat** dengan `abc`, `99999999999`, `0`, dan `25`. | Berturut-turut: format salah, melampaui kapasitas Integer, pembagian dengan nol, dan hasil 40. |
| Klik **Bersihkan**, lalu **Simpan** untuk menguji form kosong. Isi NIM 9 digit, nama, jurusan, angkatan (2015 sampai tahun ini), dan IPK `3,85` atau `3.85`. Masukkan kembali NIM yang sama. | Form kosong menampilkan lima tanda; data valid ditambahkan; data kedua dengan NIM sama ditolak. |
| Ekspor setelah satu entri tersimpan. | File berisi satu baris dengan lima nilai yang dipisahkan titik koma. |

**Poin untuk dijelaskan:** Mengapa validasi memakai `TryParse`, sedangkan contoh **Catch Bertingkat** justru memakai `Parse`? Validasi menangani input salah sebagai hal biasa; demonstrasi membutuhkan exception supaya perbedaan tiap jenis kesalahan terlihat.

Rujukan: [modul praktik Pertemuan 7](https://github.com/shatahaq/pemograman-visual/blob/main/pertemuan-07/praktik.md) dan ZIP pembanding.
