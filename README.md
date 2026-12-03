# Praktikum Pemrograman Visual

Panduan dan dokumentasi praktik **VB.NET Windows Forms**: mulai dari membuat form, menangani input, dan mengolah data, sampai menghubungkan aplikasi ke PostgreSQL dan mempersiapkan proyek akhir. Setiap pertemuan di bawah menjelaskan **apa yang dipelajari, bagaimana program bekerja, dan bagaimana hasilnya bisa diperiksa**.

**Navigasi:** [Daftar pertemuan](#daftar-pertemuan) · [Menjalankan proyek](#menjalankan-proyek) · [Dasar Windows Forms](#dasar-windows-forms) · [Tutorial per pertemuan](#tutorial-per-pertemuan) · [Tugas dan latihan tambahan](#tugas-dan-latihan-tambahan) · [Panduan demonstrasi](#panduan-demonstrasi) · [Pemecahan masalah](#pemecahan-masalah)

> [!TIP]
> Untuk melihat alur praktik dalam waktu singkat, coba **Pertemuan 07** untuk validasi, **Pertemuan 08** untuk penyajian data, dan **Pertemuan 12** untuk navigasi antarform. Ketiganya memakai data latihan lokal dan tidak memerlukan koneksi database.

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

## Menjalankan proyek

| Kebutuhan | Panduan |
| --- | --- |
| Sistem operasi | Windows, karena proyek menggunakan Windows Forms. |
| IDE | Visual Studio dengan workload **.NET desktop development**. |
| Proyek modern | SDK .NET 10, misalnya untuk Pertemuan 07, 08, 11, dan 12. |
| Proyek lama | Pasang targeting pack sesuai berkas proyek. Pertemuan 06 menggunakan .NET Framework 4.7.2; Perbaikan Responsi yang ditautkan menggunakan .NET Framework 4.8. |
| Database | Diperlukan untuk Pertemuan 06 dan proyek kelompok. Tidak diperlukan untuk mencoba Pertemuan 07 atau 08. |

1. Buka tautan di kolom **Proyek** dan pilih berkas solusi `.sln` atau `.slnx`. Untuk Perbaikan Responsi, buka `.vbproj` yang ditunjuk pada [panduannya](./docs/evaluasi-09-10.md).
2. Di Visual Studio, pilih **Build → Build Solution**. Jika solusi berisi lebih dari satu proyek, periksa proyek yang dipilih sebagai **Startup Project**.
3. Tekan **F5** untuk menjalankan dengan debugger atau **Ctrl+F5** untuk menjalankan tanpa debugger. Untuk mengikuti logika program, pasang breakpoint dengan **F9**, lalu gunakan **F10** untuk menjalankan satu baris demi satu baris.
4. Gunakan input percobaan dari tutorial di bawah. Setelah input valid, uji juga input kosong, nilai batas, atau data ganda bila memang ditangani oleh proyek.

Untuk solusi .NET 10, contoh build dari root repositori:

```powershell
dotnet build ".\Pertemuan 08 - DataGridView dan Koleksi Data\DataMahasiswa.slnx"
```

Proyek .NET Framework lama lebih aman dibangun lewat Visual Studio dengan targeting pack yang cocok. Pertahankan jalur folder lama; bila Windows melaporkan jalur terlalu panjang, simpan salinan repositori di jalur pendek, misalnya `C:\Proyek\Vispro`.

## Dasar Windows Forms

Windows Forms bekerja berdasarkan **event**. Program tidak terus-menerus memeriksa apakah tombol diklik; WinForms menerima kejadian dari pengguna lalu memanggil prosedur yang didaftarkan untuk kejadian itu.

```mermaid
flowchart LR
    A["Pengguna mengisi form"] --> B["Event Click"]
    B --> C{"Input valid?"}
    C -->|Tidak| D["Tampilkan pesan pada kontrol"]
    C -->|Ya| E["Hitung atau simpan data"]
    E --> F["Perbarui hasil, daftar, atau grid"]
```

| Istilah | Contoh | Kegunaan |
| --- | --- | --- |
| **Property** | `Text`, `Enabled`, `Visible` | Membaca atau mengubah keadaan kontrol. |
| **Method** | `Clear()`, `Focus()`, `Close()` | Menjalankan tindakan pada kontrol atau form. |
| **Event** | `Click`, `Load`, `TextChanged` | Menentukan kapan kode dijalankan. |
| **Event handler** | `Handles btnSimpan.Click` | Menghubungkan tindakan pengguna dengan prosedur yang menanganinya. |

Contoh pola dasar, bukan proyek tambahan:

```vb
Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) _
    Handles btnTampilkan.Click
    lblHasil.Text = txtNama.Text.Trim()
End Sub
```

Di **Designer**, beri nama kontrol sesuai perannya, seperti `txtNama` atau `btnTampilkan`. Property **Name** adalah identitas yang dipakai di kode, sedangkan **Text** adalah isi yang dibaca pengguna. Logika klik diletakkan di file form, bukan di bagian Designer yang dibangkitkan Visual Studio. Saat membaca proyek, mulai dari form utama, cari event yang sesuai, lalu ikuti modul atau sumber data yang dipanggil.

## Tutorial per pertemuan

### Pertemuan 01 — Pengenalan Pemrograman Visual

[Catatan pengantar](./Pertemuan%2001%20-%20Pengenalan%20Pemrograman%20Visual/README.md) membahas perbedaan program konsol dan GUI. Konsol meminta input lewat teks, sedangkan GUI memberi cara berinteraksi melalui tombol, kotak isian, menu, atau dialog. Logika program tetap diperlukan pada keduanya.

**Latihan pengamatan:** ambil satu form, lalu pilih lima kontrol. Untuk setiap kontrol, catat apa yang terlihat, tindakan yang bisa dilakukan, dan hasilnya. Contohnya, saat tombol **Hapus** ditekan, apakah semua kotak yang relevan kosong? Pertemuan ini berupa pengantar, bukan solusi terpisah.

### Pertemuan 02 — Komponen Visual dan Event

Form biodata menggabungkan **Label**, **TextBox**, dan **Button**. Kode [Form1.vb](./Pertemuan%202-Komponen%20Visual/Form1.vb) mengumpulkan teks dari isian Nama, NIM, dan Kom ketika tombol ditekan, lalu menampilkannya lewat `MessageBox`.

1. Isi ketiga kotak dengan data fiktif. Klik **Tampilkan**: teks dialog harus sesuai dengan data yang baru diisi.
2. Klik **Hapus**: ketiga kotak isian kembali kosong.
3. Klik **Keluar**: form ditutup.

Saat menjelaskan kode, tunjukkan bahwa perubahan teks di kotak dan tindakan klik tombol adalah dua event berbeda. Yang membuka dialog adalah handler tombol **Tampilkan**.

### Pertemuan 03 — Operator dan Struktur Kendali

Program penilaian memisahkan dua pemeriksaan. `Integer.TryParse` memeriksa apakah teks dapat diubah menjadi bilangan bulat. Kondisi `nilai < 0 OrElse nilai > 100` memeriksa apakah bilangan itu masuk rentang yang diterima. Angka `101` lolos konversi tetapi tetap ditolak oleh aturan rentang.

| Uji | Yang perlu diperiksa |
| --- | --- |
| Isian kosong | Muncul pesan untuk memasukkan angka dan fokus kembali ke input. |
| Nilai `101` | Muncul pesan bahwa rentang yang diterima adalah 0 sampai 100. |
| Nilai `50`, `51`, `75`, dan `76` | Gunakan breakpoint untuk melihat cabang `If…ElseIf…Else` yang dijalankan pada setiap batas. |

Ketiga cabang pada [kode penilaian](./Pertemuan%203-Operator-Struktur-Kendali/WindowsApp1/Form1.vb) saat ini menggunakan aset gambar yang sama. Gunakan breakpoint untuk menunjukkan perbedaan cabang, bukan perubahan gambar yang memang belum diterapkan.

### Pertemuan 04 — Struktur Perulangan

Aplikasi menerima nilai awal dan akhir. Urutan naik dan turun memakai langkah yang berbeda; daftar hasil dikosongkan sebelum diisi ulang agar percobaan lama tidak bercampur dengan percobaan baru.

| Awal | Akhir | Hasil |
| --- | --- | --- |
| 2 | 5 | `2, 3, 4, 5` |
| 5 | 2 | `5, 4, 3, 2` |
| 3 | 3 | `3` |

Bandingkan [latihan For Next](./PerulanganForNext/PerulanganForNext.slnx), yang jumlah putarannya ditentukan oleh batas perulangan, dengan [latihan Do While](./PerulanganDoWhile/PerulanganDoWhile.slnx), yang berhenti ketika kondisinya tidak lagi benar. Jangan mengganti langkah turun `-1` dengan `-2` kecuali memang diminta soal; hasilnya berbeda.

### Pertemuan 05 — Modul, Fungsi, dan Array

Form memanggil data yang dipisahkan ke [ModArray.vb](./Pertemuan%205%20-%20Modul%20fungsi%20array/Pertemuan%205%20-%20Modul%20fungsi%20array/ModArray.vb). Klik **Tampil** untuk melihat nilai `82` dari elemen `nilai2D(1, 2)`. Karena indeks dimulai dari nol, ini berarti baris kedua dan kolom ketiga.

**Bedanya:** `Sub` melakukan tindakan tanpa mengembalikan nilai; `Function` menyatakan tipe nilai yang dikembalikan; `Module` mengelompokkan anggota yang dapat dipakai dari bagian lain. Contoh fungsi hitung di modul tidak terhubung dengan tombol ini. Untuk praktik koleksi yang dapat dijalankan, lanjutkan ke `List(Of Mahasiswa)` di Pertemuan 08.

### Pertemuan 06 — PostgreSQL dan Npgsql

Proyek ini membaca dan menambahkan data pada tabel `mahasiswa`. Alurnya: form membaca isian → modul menyiapkan perintah SQL → Npgsql menjalankan perintah → hasil baca ditampilkan di grid. Nilai untuk perintah tambah diteruskan sebagai **parameter**, tidak dirangkai menjadi potongan SQL.

1. Siapkan database latihan yang mempunyai kolom `id`, `nim`, `nama`, dan `jurusan`. Proyek tidak membuat tabel secara otomatis.
2. Ikuti [panduan koneksi](./docs/pertemuan-06.md): isi variabel lingkungan `VISUAL_P06_CONNECTION_STRING`, atau gunakan salinan lokal dari templat konfigurasi. Jika keduanya tersedia, variabel lingkungan didahulukan.
3. Tampilkan data, tambahkan satu mahasiswa fiktif, lalu baca kembali tabel. Periksa bahwa data muncul setelah aplikasi membaca database, bukan hanya dari label atau isian pada form.

Contoh cara membaca perintah tambah pada kode:

```sql
INSERT INTO mahasiswa (nim, nama, jurusan)
VALUES (@nim, @nama, @jurusan);
```

`@nim`, `@nama`, dan `@jurusan` adalah tempat untuk nilai yang dikirim terpisah dari teks SQL. Misalnya, tanda petik pada nama fiktif tidak perlu disambungkan ke perintah SQL. Parameter tidak menggantikan validasi isian: format NIM atau kewajiban mengisi nama tetap merupakan aturan aplikasi.

| Ikuti kode dari… | Tanggung jawab |
| --- | --- |
| [ModDatabase.vb](./Pertemuan%206%20-%20Database/Pertemuan%206%20-%20Database/ModDatabase.vb) | Mengambil konfigurasi koneksi. Periksa bagian ini jika aplikasi belum dapat tersambung. |
| [ModQuery.vb](./Pertemuan%206%20-%20Database/Pertemuan%206%20-%20Database/ModQuery.vb) | Menentukan operasi yang dilakukan pada tabel `mahasiswa`. |
| [ModFunction.vb](./Pertemuan%206%20-%20Database/Pertemuan%206%20-%20Database/ModFunction.vb) | Menjalankan query dan menambahkan nilai parameter melalui Npgsql. |

**Bukti hasil:** setelah menambah data fiktif, tutup dan buka lagi aplikasi, lalu tampilkan tabel. Jika baris tetap ada, hasilnya dibaca dari database, bukan dari grid lama. Pemuatan konfigurasi sudah diuji terpisah; skenario penyimpanan ini perlu database latihan yang sah dan tidak dicatat sebagai uji koneksi langsung yang sudah lulus.

### Pertemuan 07 — Validasi Input dan Penanganan Kesalahan

[FormPendaftaran](./Pertemuan%2007%20-%20Validasi%20Input%20dan%20Penanganan%20Kesalahan/FormPendaftaran.slnx) memisahkan demonstrasi konversi angka dari latihan pendaftaran. Form pendaftaran memakai `ErrorProvider` pada kontrol yang salah, menyimpan entri yang valid ke daftar sementara, dan dapat mengekspor entri ke CSV.

| Metode | Kapan berguna | Cara mengamati |
| --- | --- | --- |
| `CInt` | Konversi langsung jika data sudah diketahui sesuai. | Coba nilai `25`; input tidak valid dapat melempar exception. |
| `Val` | Melihat awalan numerik pada teks; bukan validasi penuh. | Input `12abc` menampilkan `12`. |
| `Integer.TryParse` | Memeriksa input biasa yang belum tentu valid. | Input `12abc` ditolak. |
| `Integer.Parse` dan `Try…Catch` | Mendemonstrasikan cara menangani kegagalan konversi. | Pada **Catch Bertingkat**, bandingkan `abc`, angka yang terlalu besar, dan `0`. Nilai `0` lolos parsing tetapi gagal sebagai pembagi. |

**Urutan demonstrasi pendaftaran:** mulai dari form bersih agar perubahan daftar mudah terlihat.

| Langkah | Input atau tindakan | Hasil yang harus terlihat |
| --- | --- | --- |
| 1 | Klik **Bersihkan**, lalu **Simpan**. | Isian yang belum valid ditandai oleh `ErrorProvider`; daftar tidak bertambah. |
| 2 | Isi NIM fiktif sembilan digit, nama, jurusan, angkatan yang valid, dan IPK `3,85`; klik **Simpan**. | Satu entri baru muncul, lalu kotak isian dibersihkan. |
| 3 | Isi kembali data valid dengan NIM yang sama. | NIM ditolak sebagai duplikat dan jumlah entri tidak berubah. |
| 4 | Klik **Ekspor ke CSV** dan periksa folder Dokumen. | `data-mahasiswa.csv` berisi entri yang berhasil disimpan dengan pemisah titik koma. Data yang ditolak tidak ikut. |

**Baca kodenya:** [FrmUjiKonversi.vb](./Pertemuan%2007%20-%20Validasi%20Input%20dan%20Penanganan%20Kesalahan/FormPendaftaran/FrmUjiKonversi.vb) berisi contoh konversi; [FrmPendaftaran.vb](./Pertemuan%2007%20-%20Validasi%20Input%20dan%20Penanganan%20Kesalahan/FormPendaftaran/FrmPendaftaran.vb) berisi validasi bisnis, penyimpanan, dan ekspor. Pemeriksaan NIM ganda berbeda dari pemeriksaan format: NIM dapat sah secara format tetapi tetap tidak boleh disimpan dua kali. Pada ekspor, blok `Finally` menutup penulis file yang sudah dibuka, baik saat penulisan berhasil maupun gagal.

Contoh pola validasi yang dapat diterapkan ke latihan lain:

```vb
Dim jumlah As Integer
If Not Integer.TryParse(txtJumlah.Text, jumlah) OrElse jumlah <= 0 Then
    MessageBox.Show("Masukkan jumlah berupa bilangan bulat positif.")
    txtJumlah.Focus()
    Return
End If
```

### Pertemuan 08 — DataGridView dan Koleksi Data

Keempat menu menampilkan data mahasiswa dari memori. Yang berubah bukan sekadar tampilan grid, melainkan cara baris diperoleh dan diperbarui.

| Menu | Alur data | Percobaan |
| --- | --- | --- |
| **DataGridView dari Array** | Array 2D → perulangan → baris grid. | Klik **Tampilkan** dua kali: jumlah tetap 8. **Kosongkan** mengembalikan jumlah ke 0. |
| **Binding List** | `List(Of Mahasiswa)` → `BindingSource` → grid. | Tambah satu data baru: 4 baris menjadi 5. Ulangi NIM yang sama: data duplikat ditolak. |
| **DataTable dan Filter** | `DataTable` → `BindingSource.Filter` → grid. | Cari `Fajar`: 1 baris tampil. Hapus kata kunci: 8 baris kembali. Coba karakter `'` atau `%` untuk memeriksa bahwa karakter itu diperlakukan sebagai teks pencarian. |
| **Pencarian dengan Perulangan** | Daftar awal → `For Each` → daftar hasil → grid. | Cari `SARI`: dua nama cocok. Hapus kata kunci untuk mengembalikan delapan baris. |

**Yang perlu dibedakan:** filter mengubah **baris yang terlihat**, bukan menghapus isi data. Lihat dua rute pencarian yang dipakai proyek:

```mermaid
flowchart TD
    A["Kata kunci pada TextBox"] --> B{"Jenis sumber data"}
    B -->|"DataTable"| C["Amankan teks pencarian lalu atur BindingSource.Filter"]
    B -->|"List biasa"| D["Periksa setiap mahasiswa dan buat daftar hasil"]
    C --> E["Grid menampilkan baris cocok"]
    D --> E
```

- [FrmDataTable.vb](./Pertemuan%2008%20-%20DataGridView%20dan%20Koleksi%20Data/DataMahasiswa/FrmDataTable.vb) menyaring nama atau NIM melalui `BindingSource.Filter`. Ini ekspresi pada tabel di memori, **bukan** query ke PostgreSQL. Tombol **Rapikan Kolom** mengubah format tampilan IPK, bukan nilai `Decimal` yang disimpan.
- [FrmCariList.vb](./Pertemuan%2008%20-%20DataGridView%20dan%20Koleksi%20Data/DataMahasiswa/FrmCariList.vb) memakai perulangan untuk membentuk daftar hasil. Daftar sumber tetap ada; ketika kata kunci dihapus, seluruh baris dapat ditampilkan lagi.

### Pertemuan 09–10 — Responsi

Tidak ada praktikum reguler pada kedua pertemuan ini. Bukti yang ditautkan adalah [Perbaikan Responsi — Kasir Fotokopi](./docs/evaluasi-09-10.md). Buka proyek dari panduan tersebut, bukan berkas solusi lama yang menunjuk ke jalur proyek yang sudah tidak sesuai.

**Skenario yang bisa dihitung ulang:** mulai dari transaksi kosong dan masukkan pesanan berikut secara berurutan. Diskon **10%** berlaku ketika jumlah gabungan untuk satu layanan mencapai **100**.

| Langkah | Perhitungan menurut aturan program | Total transaksi |
| --- | --- | ---: |
| Tambah 60 Fotokopi | `60 × Rp300`; belum mencapai batas diskon. | **Rp18.000** |
| Tambah 40 Fotokopi lagi | Baris Fotokopi menjadi 100. Bruto `Rp30.000`, dikurangi diskon `Rp3.000`. | **Rp27.000** |
| Tambah 1 Jilid | Tambah subtotal Jilid sebesar `Rp5.000`. | **Rp32.000** |
| Masukkan 0 sebagai jumlah | Isian ditolak; tidak ada pesanan baru. | **Rp32.000** |

Yang perlu dijelaskan bukan cuma rumus diskon: program **menggabungkan jumlah layanan yang sama**, menghitung ulang subtotal layanan itu, lalu menjumlahkan subtotal semua baris. Uji pesanan gabungan memperlihatkan apakah diskon diperbarui ketika pesanan melewati batas.

### Pertemuan 11 — Windows API dan Timer Presentasi

Timer mempunyai tiga tindakan berbeda: **Jeda** membekukan sisa waktu, **Lanjutkan** meneruskan hitungan, dan **Ulangi** mengembalikan timer ke durasi pengaturan. Lihat [FrmDemoApi.vb](./Pertemuan%2011%20-%20Windows%20API%20dan%20Timer%20Presentasi/FrmDemoApi.vb) untuk alur timer dan [ModWindowsApi.vb](./Pertemuan%2011%20-%20Windows%20API%20dan%20Timer%20Presentasi/ModWindowsApi.vb) untuk deklarasi panggilan Windows.

1. Atur durasi singkat. Mulai, jeda, dan lanjutkan; pastikan hitungan melanjutkan sisa waktu, bukan mulai dari awal.
2. Coba **Ulangi**, lalu coba lagi sampai waktu habis. Periksa perubahan label dan warna.
3. Aktifkan **Tetap di atas** dan **Mode ringkas** untuk melihat perubahan posisi jendela dan panel pengaturan.
4. Uji **Ctrl+Alt+F9** untuk mulai/jeda dan **Ctrl+Alt+F10** untuk ulang. Jika shortcut sudah dipakai aplikasi lain, gunakan tombol di form. Shortcut dilepas saat handle form dihancurkan.

**Kenapa memakai `GetTickCount64`?** Aplikasi mencatat waktu mulai dan membaca selisihnya untuk memperbarui tampilan. Jadi jika event timer terlambat diproses, hitungan berikutnya mengejar waktu yang benar-benar berlalu, bukan sekadar mengurangi satu detik per event. Panggilan Windows untuk shortcut dan posisi di atas adalah bagian yang terpisah dari perhitungan durasi.

Indeks membuka versi timer yang berfungsi, bukan versi awal desain form. Keduanya tidak dianggap dua praktikum yang berbeda.

### Pertemuan 12 — Menu, Dialog, dan MDI

[FrmUtama.vb](./Pertemuan%2012%20-%20Menu%2C%20Dialog%2C%20dan%20MDI/FrmUtama.vb) menjadi form induk. Menu **Data** memeriksa `MdiChildren`: jika form yang diminta sudah ada, program mengaktifkannya; jika belum, program membuatnya dan menetapkan `MdiParent`. Di form Mahasiswa, `ContextMenuStrip` hanya memberi tindakan untuk kotak catatan yang diklik kanan.

| Langkah | Hasil |
| --- | --- |
| **Ctrl+1** lalu **Ctrl+2** | Jendela Mahasiswa dan Jurusan dibuka di dalam form induk. |
| Pilih **Mahasiswa** lagi | Jendela yang sama diaktifkan, tidak dibuat salinan baru. |
| Ubah susunan di menu **Jendela**, lalu tekan **Ctrl+W** | Susunan form anak berubah; shortcut menutup anak yang aktif. |
| Isi catatan dan klik kanan | Perintah memilih teks atau membersihkan catatan tersedia ketika ada isi. |
| Tekan **F1** | Dialog **Tentang** tampil; form induk menunggu sampai dialog ditutup. |

**Uji pembeda:** setelah membuka Mahasiswa dan Jurusan, pilih susunan baru pada menu **Jendela**. Keduanya ikut tersusun melalui `LayoutMdi`. Lalu buka **Tentang**: selama dialog terbuka, interaksi dengan induk tertahan sampai dialog ditutup karena program memakai `ShowDialog(Me)`. Memilih Mahasiswa saat jendelanya masih terbuka mempertahankan catatan di jendela tersebut; menutup dan membuatnya ulang tidak menyimpan catatan karena tidak ada penyimpanan permanen.

### Pertemuan 13 — Proyek Akhir dan Packaging

RANTAU Gear adalah [proyek kelompok terpisah](https://github.com/ElaineKeishamp/RANTAU-Gear). Repositori praktikum ini menautkan bukti yang tersedia dan tidak menggandakan kode maupun riwayat proyek kelompok.

**Build** memeriksa bahwa sumber dapat dikompilasi. **Publish** menyiapkan aplikasi dan berkas yang dibutuhkan untuk didistribusikan. Dari repositori kelompok, perintah berikut membentuk keluaran Release yang mengandalkan runtime .NET terpasang:

```powershell
dotnet publish ./RANTAUGear/RANTAUGear.vbproj -c Release --self-contained false
```

| Bukti | Status yang dapat dijelaskan |
| --- | --- |
| Sumber aplikasi, migrasi dan seed database, petunjuk menjalankan | Ada di repositori kelompok, bukan disalin ke repo praktikum ini. |
| Uji publish Release | EXE dihasilkan tanpa menyertakan konfigurasi lokal. Paket ini bergantung pada runtime .NET terpasang; bukan paket mandiri. |
| Demo login dan transaksi dengan Supabase nyata | Tidak dibuktikan oleh build atau publish; perlu akun dan lingkungan uji yang sesuai. |
| ZIP pengumpulan dan laporan PDF | Belum dilampirkan dalam repo praktikum ini. |

Untuk mendemonstrasikan aplikasi dalam lingkungan kelompok, siapkan database uji, masuk dengan akun uji, lalu tunjukkan satu transaksi dari input sampai hasilnya dapat dibaca kembali. Pisahkan bukti itu dari hasil publish. Rincian lokasi bukti ada di [panduan proyek akhir](./Pertemuan%2013%20-%20Proyek%20Akhir%20dan%20Packaging/README.md).

## Tugas dan latihan tambahan

**Nomor tugas di folder bukan nomor pertemuan.** Contohnya, proyek **Tugas 2** adalah tugas **Pertemuan 07**, bukan Pertemuan 02. Kolom pertemuan membedakan nomor pada bukti pengumpulan dari kaitan materi yang dipraktikkan.

| Proyek atau bukti | Pertemuan | Yang bisa diperiksa |
| --- | --- | --- |
| **Tugas 1 — Login dan Pajak** | **Terkait materi 03–04:** struktur kendali, operator, dan ekspresi. | Uji login untuk membuka form pajak. Masukkan pendapatan pada dua rentang tarif berbeda untuk melihat bagaimana `If…ElseIf` memilih tarif dan perkalian menghasilkan jumlah pajak. |
| **Tugas 5 — Laundry** | **05**, berdasarkan laporan tugas dan modul percabangan. | Masukkan 5 kg: bruto Rp30.000. Tanpa member, hasil Rp27.000; dengan member, Rp25.500. Bandingkan kedua hasil untuk menguji pengaruh kondisi member. |
| **Tugas 2 — Peminjaman Buku** | **07**, sesuai arsip pengumpulan berlabel `Tugas07.zip`. | Uji lama pinjam `14` dan `15` dengan isian lain valid. Nilai pertama berada dalam rentang, yang kedua ditolak. Setelah ada entri, ekspor dan periksa `peminjaman.csv`. |
| **Tugas 3 — Inventaris Buku** | **08**, sesuai arsip pengumpulan berlabel `Tugas08.zip`. | Cari `Atomic` dengan kategori **Nonfiksi**: satu baris cocok pada data awal. Ganti kategori ke **Fiksi**: tidak ada baris cocok. Uji juga penghapusan filter dan perubahan urutan. |
| **Perbaikan Responsi — Kasir Fotokopi** | **09–10**, bukan praktikum reguler. | Gunakan transaksi contoh pada bagian Responsi untuk memeriksa penggabungan jumlah, ambang diskon, dan total. |
| **For Next dan Do While** | **Latihan perulangan.** | Periksa urutan hasil dan kondisi berhenti. Tidak dilabeli **Tugas 04** tanpa bukti penomoran. |

Solusinya dapat dibuka dari [indeks tugas dan latihan](./docs/tugas.md). Nama folder lama tetap dipakai untuk membuka bukti asli. Daftar ini mencatat proyek dan arsip yang tersedia, bukan status pengumpulan di LMS.

## Panduan demonstrasi

Gunakan pola **input → tindakan → hasil → pemicu di kode**. Mulai dari kondisi awal yang diketahui, jalankan satu skenario berhasil, lalu ulangi dengan satu hal yang diubah. Dengan begitu, penolakan atau perubahan hasil bisa dikaitkan ke aturan tertentu, bukan sekadar ditunjukkan lewat tangkapan layar.

| Jika diminta menjelaskan… | Mulai dari… | Pembeda utama |
| --- | --- | --- |
| Mengapa input ditolak walau terlihat seperti angka? | Pertemuan 03 atau 07 | Konversi menentukan tipe; aturan rentang menentukan kelayakan. |
| Mengapa data timbul kembali setelah filter dihapus? | Pertemuan 08 | Data sumber tidak dihapus; hanya daftar atau tampilan hasil yang berubah. |
| Apakah data tetap ada setelah aplikasi ditutup? | Bandingkan Pertemuan 06, 07, dan 08 | Database menyimpan data di luar form; data latihan di memori bersifat sementara. CSV adalah file keluaran, bukan bukti adanya database. |
| Bagaimana membedakan form anak dan dialog? | Pertemuan 12 | Form anak berada di ruang kerja MDI; dialog modal memblokir interaksi dengan induk sampai ditutup. |

**Contoh catatan uji yang informatif:** “Pertemuan 08 → **Binding List**. Awalnya 4 baris. Setelah menambah NIM baru, grid menjadi 5. Saat NIM yang sama dimasukkan kembali, muncul penanda kesalahan dan jumlah tetap 5.” Catatan itu menunjukkan kondisi awal, tindakan, dan perubahan yang dapat diperiksa kembali.

**Jika studi kasus diganti:** saat mengadaptasi data mahasiswa menjadi inventaris, tentukan kode unik, tipe setiap kolom, dan aturan validasi sebelum membuat filter. Simpan kode yang mungkin diawali nol sebagai teks. Uji urutannya: tambah data valid → tolak duplikat → cari kata yang tidak cocok → hapus filter → periksa bahwa data asli muncul lagi.

## Pemecahan masalah

| Gejala | Yang perlu diperiksa |
| --- | --- |
| Solusi tidak bisa dibuka atau dibangun | Cek lebih dulu apakah yang dibuka adalah solusi dari indeks atau `.vbproj` yang ditunjuk panduan Responsi. Jika pesan menyebut *reference assemblies*, periksa targeting pack .NET Framework; jika menyebut SDK yang tidak ditemukan, cek versi SDK proyek. |
| Tombol tidak melakukan apa-apa | Pasang breakpoint pada baris pertama handler. Jika breakpoint tidak tersentuh, cek `Handles …Click` dan startup project. Jika tersentuh, ikuti cabang validasi yang mungkin menghentikan proses. |
| Grid kosong setelah pengguna mencari | Hapus kata kunci terlebih dahulu. Jika data kembali, penyebabnya filter. Jika tidak, periksa jumlah baris pada sumber sebelum grid diikat. |
| Ekspor CSV tidak terlihat | Pastikan sudah ada entri yang tersimpan, buka folder Dokumen, dan tutup file jika sedang digunakan aplikasi lain. Periksa nama file: `data-mahasiswa.csv` untuk latihan pendaftaran atau `peminjaman.csv` untuk tugas buku. |
| Koneksi PostgreSQL gagal | Periksa konfigurasi yang dipakai proses. Jika variabel lingkungan terisi, perubahan pada file lokal tidak akan menggantikannya. Jika koneksi sudah benar tetapi baca/tambah masih gagal, periksa nama tabel dan hak akses akun uji. |
| Shortcut timer tidak merespons | Coba tombol **Mulai/Jeda** terlebih dahulu. Jika tombol berfungsi, masalahnya ada pada pendaftaran shortcut, bukan pada timer. |

## Verifikasi dan batas dokumentasi

| Pemeriksaan yang sudah dilakukan | Cakupan dan batasnya |
| --- | --- |
| **16 build berhasil** dari salinan bersih paket kode yang dipublikasikan. | Memeriksa bahwa proyek yang ditautkan dapat dibangun pada lingkungan uji. Pertemuan 07 juga dibangun ulang setelah foldernya diubah. |
| **64 pemeriksaan WinForms lulus**. | Meliputi contoh konversi, validasi dan CSV, pengisian dan pencarian grid, timer, serta interaksi MDI pada Pertemuan 07, 08, 11, dan 12. Angka ini bukan hasil uji untuk semua proyek. |
| Konfigurasi lokal dan publish kelompok diperiksa. | Pemuatan konfigurasi PostgreSQL diuji tanpa transaksi database nyata. Publish RANTAU Gear menghasilkan EXE, tetapi tidak membuktikan transaksi Supabase. |

Saat menyiapkan bukti penilaian, tautkan **proyek yang bisa dibuka** dan catat **skenario yang benar-benar dijalankan**. Jangan menyamakan README dengan laporan pengumpulan, hasil build dengan uji fungsional, atau konfigurasi contoh dengan koneksi aktif. Gunakan data fiktif; jangan unggah kredensial, konfigurasi lokal, ZIP cadangan, atau keluaran build.
