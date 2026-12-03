# Pertemuan 8 — DataGridView dan sumber data

Buka [DataMahasiswa.slnx](./DataMahasiswa.slnx) di Visual Studio, lalu tekan F5. Proyek menggunakan VB.NET Windows Forms dan .NET 10. Data contoh berada di memori, bukan di database.

| Menu | Cara grid memperoleh data | Percobaan |
| --- | --- | --- |
| [DataGridView dari Array](./DataMahasiswa/FrmDariArray.vb) | Dua perulangan mengambil baris dan kolom dari array 2D. Grid diisi manual, tanpa `DataSource`. | Klik **Tampilkan** dua kali: jumlah tetap 8 karena baris lama dibuang sebelum diisi ulang. **Kosongkan** mengembalikan jumlah ke 0. |
| [Binding List](./DataMahasiswa/FrmDariList.vb) | Setiap objek `Mahasiswa` menjadi satu baris. Penambahan melalui `BindingSource.Add` memperbarui daftar dan grid sekaligus. | Dari 4 baris awal, tambah satu data valid: jumlah menjadi 5. Ulangi NIM tadi: jumlah tetap 5 dan `ErrorProvider` muncul. |
| [DataTable dan Filter](./DataMahasiswa/FrmDataTable.vb) | `BindingSource.Filter` menyaring kolom Nama atau NIM. Tipe kolom tetap dipertahankan; IPK adalah `Decimal`. | Cari `231712001`: satu baris tampil. Coba tanda petik tunggal atau `%`: pencarian memperlakukannya sebagai teks. Kosongkan pencarian: 8 baris kembali. **Rapikan Kolom** membuat IPK tampil dengan dua desimal. |
| [Pencarian dengan Perulangan](./DataMahasiswa/FrmCariList.vb) | Daftar biasa tidak menerapkan `BindingSource.Filter`, jadi `For Each` membuat daftar hasil baru tanpa mengubah daftar awal. | Cari `SARI`: dua nama cocok. Hapus kata kunci: 8 baris tampil lagi. Grid hanya untuk membaca; tidak ada baris input kosong. |

**Poin untuk dijelaskan:** Di praktik Array, program menulis langsung pada sel grid. Tiga praktik lainnya memasang sumber data ke `BindingSource` dan grid menampilkannya. Pada praktik DataTable, [ModPencarian](./DataMahasiswa/ModPencarian.vb) menjaga agar tanda khusus dari kotak pencarian tidak mengubah arti ekspresi `LIKE`.

Rujukan utama: materi *DataGridView, Array & Koleksi Data* dan [modul praktik Pertemuan 8](https://github.com/shatahaq/pemograman-visual/blob/main/pertemuan-08/praktik.md). ZIP teman digunakan sebagai pembanding, bukan bukti pengumpulan.
