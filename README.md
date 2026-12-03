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

Bagian `@nim`, `@nama`, dan `@jurusan` diisi sebagai parameter oleh aplikasi, bukan diketik sebagai kredensial atau dijalankan mentah-mentah di konsol SQL. Konfigurasi telah diuji tanpa menghubungi database produksi; demonstrasi koneksi nyata memerlukan database latihan yang sah.

### Pertemuan 07 — Validasi Input dan Penanganan Kesalahan

[FormPendaftaran](./Pertemuan%2007%20-%20Validasi%20Input%20dan%20Penanganan%20Kesalahan/FormPendaftaran.slnx) memisahkan demonstrasi konversi angka dari latihan pendaftaran. Form pendaftaran memakai `ErrorProvider` pada kontrol yang salah, menyimpan entri yang valid ke daftar sementara, dan dapat mengekspor entri ke CSV.

| Metode | Kapan berguna | Cara mengamati |
| --- | --- | --- |
| `CInt` | Konversi langsung jika data sudah diketahui sesuai. | Coba nilai `25`; input tidak valid dapat melempar exception. |
| `Val` | Melihat awalan numerik pada teks; bukan validasi penuh. | Input `12abc` menampilkan `12`. |
| `Integer.TryParse` | Memeriksa input biasa yang belum tentu valid. | Input `12abc` ditolak. |
| `Integer.Parse` dan `Try…Catch` | Mendemonstrasikan cara menangani kegagalan konversi. | Pada **Catch Bertingkat**, bandingkan `abc`, angka yang terlalu besar, dan `0`. Nilai `0` lolos parsing tetapi gagal sebagai pembagi. |

**Skenario latihan:** klik **Bersihkan** lalu **Simpan** untuk melihat penanda isian yang wajib. Isi NIM fiktif sembilan digit, nama, jurusan, angkatan yang valid, dan IPK dalam rentang 0–4. Simpan, lalu coba ulangi NIM yang sama: jumlah entri tidak bertambah. Terakhir, ekspor daftar dan periksa `data-mahasiswa.csv` di folder Dokumen. Nilai dipisahkan dengan titik koma. Blok `Finally` menutup penulis file yang sudah dibuka, baik saat ekspor berhasil maupun saat penulisan gagal.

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
| **DataTable dan Filter** | `DataTable` → `BindingSource.Filter` → grid. | Cari nama atau NIM, lalu kosongkan kata kunci: 8 baris tampil kembali. Coba juga karakter `'` atau `%` sebagai teks pencarian. |
| **Pencarian dengan Perulangan** | Daftar awal → `For Each` → daftar hasil → grid. | Cari `SARI`: dua nama cocok. Hapus kata kunci untuk mengembalikan delapan baris. |

**Yang perlu dibedakan:** filter mengubah **baris yang terlihat**, bukan menghapus isi data. `List(Of T)` biasa tidak menyediakan kemampuan filter yang sama dengan `DataTable`; pada contoh List, program membuat daftar hasil melalui perulangan. Contoh DataTable juga menunjukkan format kolom IPK tanpa mengubah nilai numerik aslinya.

### Pertemuan 09–10 — Responsi

Tidak ada praktikum reguler pada kedua pertemuan ini. Bukti yang ditautkan adalah [Perbaikan Responsi — Kasir Fotokopi](./docs/evaluasi-09-10.md). Buka proyek dari panduan tersebut, bukan berkas solusi lama yang menunjuk ke jalur proyek yang sudah tidak sesuai.

**Urutan demonstrasi:** tambah pesanan fotokopi, masukkan satu jenis layanan lain, lalu cocokkan subtotal, diskon, dan total. Setelah itu, coba jumlah yang tidak valid. Periksa bahwa pesanan ditolak dan total sebelumnya tidak ikut berubah. Dengan begitu, demonstrasi mencakup hasil hitung dan penanganan input salah.

### Pertemuan 11 — Windows API dan Timer Presentasi

Timer membaca selang waktu dari `GetTickCount64`. Event timer memperbarui tampilan berdasarkan waktu yang lewat, bukan mengasumsikan bahwa setiap callback selalu datang tepat satu detik.

1. Atur durasi singkat. Mulai, jeda, dan lanjutkan; pastikan hitungan melanjutkan sisa waktu, bukan mulai dari awal.
2. Coba **Ulangi**, lalu coba lagi sampai waktu habis. Periksa perubahan label dan warna.
3. Aktifkan **Tetap di atas** dan **Mode ringkas** untuk melihat perubahan posisi jendela dan panel pengaturan.
4. Uji **Ctrl+Alt+F9** untuk mulai/jeda dan **Ctrl+Alt+F10** untuk ulang. Jika shortcut sudah dipakai aplikasi lain, gunakan tombol di form. Shortcut dilepas saat handle form dihancurkan.

Indeks membuka versi timer yang berfungsi. Versi lama yang berisi desain awal tetap disimpan pada jalur terbitnya.

### Pertemuan 12 — Menu, Dialog, dan MDI

`MenuStrip` mengatur tindakan di tingkat aplikasi, sedangkan `ContextMenuStrip` mengikuti kontrol yang diklik kanan. Pada MDI, form induk menjadi wadah bagi beberapa form anak. Dialog **Tentang** dibuka secara modal, sehingga bukan bagian dari susunan jendela anak.

| Langkah | Hasil |
| --- | --- |
| **Ctrl+1** lalu **Ctrl+2** | Jendela Mahasiswa dan Jurusan dibuka di dalam form induk. |
| Pilih **Mahasiswa** lagi | Jendela yang sama diaktifkan, tidak dibuat salinan baru. |
| Ubah susunan di menu **Jendela**, lalu tekan **Ctrl+W** | Susunan form anak berubah; shortcut menutup anak yang aktif. |
| Isi catatan dan klik kanan | Perintah memilih teks atau membersihkan catatan tersedia ketika ada isi. |
| Tekan **F1** | Dialog **Tentang** tampil; form induk menunggu sampai dialog ditutup. |

Catatan pada form Mahasiswa bersifat sementara: menutup dan membuka kembali form bukan cara menyimpan catatan. Mekanisme penyimpanan tidak ditambahkan pada latihan ini.

### Pertemuan 13 — Proyek Akhir dan Packaging

RANTAU Gear adalah [proyek kelompok terpisah](https://github.com/ElaineKeishamp/RANTAU-Gear). Repositori praktikum ini menautkan bukti yang tersedia dan tidak menggandakan kode maupun riwayat proyek kelompok.

**Build** memeriksa bahwa sumber dapat dikompilasi. **Publish** menyiapkan aplikasi dan berkas yang dibutuhkan untuk didistribusikan. Dari repositori kelompok, perintah berikut membentuk keluaran Release yang mengandalkan runtime .NET terpasang:

```powershell
dotnet publish ./RANTAUGear/RANTAUGear.vbproj -c Release --self-contained false
```

Uji lokal menghasilkan EXE tanpa membawa konfigurasi lokal. Hasil itu bukan bukti login dan transaksi terhadap Supabase secara langsung, dan bukan pengganti ZIP pengumpulan atau laporan PDF. [Panduan proyek akhir](./Pertemuan%2013%20-%20Proyek%20Akhir%20dan%20Packaging/README.md) membedakan artefak yang tersedia dari yang belum dilampirkan.

## Tugas dan latihan tambahan

| Tugas | Fokus praktik | Cara menunjukkan hasil |
| --- | --- | --- |
| Tugas 1 — Login dan Pajak | Percabangan dan penggunaan lebih dari satu form. | Tunjukkan validasi login, lalu periksa perhitungan dengan contoh pendapatan. |
| Latihan For Next dan Do While | Kontrol pengulangan. | Jelaskan dari mana perulangan mulai, kapan berhenti, dan apa yang berubah di setiap putaran. |
| Tugas 2 — Peminjaman Buku | Validasi, daftar entri, dan ekspor CSV. | Tambahkan data valid, tolak data salah atau duplikat, lalu cek file hasil ekspor. |
| Tugas 3 — Inventaris Buku | `DataTable`, pencarian, penyaringan, dan pengurutan. | Gabungkan pencarian dan filter kategori; periksa apakah hasil dan ringkasan mengikuti baris yang tampil. |
| Tugas 5 — Laundry | Validasi berat dan perhitungan biaya. | Bandingkan input valid dengan masukan yang tidak dapat dikonversi, lalu periksa biaya. |
| Perbaikan Responsi | Pesanan, diskon, dan total transaksi. | Periksa satu transaksi dengan beberapa layanan, lalu coba jumlah yang tidak valid. |

Buka [indeks tugas dan latihan](./docs/tugas.md) untuk menuju solusi masing-masing. Latihan perulangan tidak diberi nomor Tugas 04 karena penomorannya belum dikonfirmasi.

## Panduan demonstrasi

Untuk setiap proyek, mulai dari form yang benar-benar berjalan, tunjukkan **satu alur berhasil dan satu input yang harus ditolak**, lalu jelaskan keputusan di kode yang membedakan hasilnya.

| Jika diminta menjelaskan… | Mulai dari… | Pembeda utama |
| --- | --- | --- |
| Mengapa input ditolak walau terlihat seperti angka? | Pertemuan 03 atau 07 | Konversi menentukan tipe; aturan rentang menentukan kelayakan. |
| Mengapa data timbul kembali setelah filter dihapus? | Pertemuan 08 | Data sumber tidak dihapus; hanya daftar atau tampilan hasil yang berubah. |
| Apakah data tetap ada setelah aplikasi ditutup? | Bandingkan Pertemuan 06, 07, dan 08 | Database menyimpan data di luar form; data latihan di memori bersifat sementara. CSV adalah file keluaran, bukan bukti adanya database. |
| Bagaimana membedakan form anak dan dialog? | Pertemuan 12 | Form anak berada di ruang kerja MDI; dialog modal memblokir interaksi dengan induk sampai ditutup. |

**Latihan adaptasi:** jika kasus diganti dari mahasiswa menjadi inventaris, tentukan dulu identitas data, tipe tiap kolom, aturan yang wajib, dan hasil yang ditampilkan. Untuk kode identitas yang mungkin diawali nol, simpan sebagai teks. Uji penambahan dan duplikat sebelum menambah filter; uji pula pencarian tanpa hasil dan pastikan penghapusan filter menampilkan kembali data.

## Pemecahan masalah

| Gejala | Yang perlu diperiksa |
| --- | --- |
| Solusi atau proyek tidak bisa dibuka | Cocokkan SDK dan targeting pack dengan proyek. Gunakan tautan solusi pada indeks atau berkas proyek yang disebut panduan Responsi. |
| Tombol tidak melakukan apa-apa | Periksa nama kontrol, handler `Handles …Click`, dan proyek startup. Pasang breakpoint pada baris pertama handler. |
| Kolom grid kosong atau jumlahnya tidak sesuai | Periksa apakah grid diisi manual atau melalui `DataSource`. Jangan menambah baris manual pada grid yang sedang diikat ke sumber data. |
| Daftar terlihat kosong setelah pencarian | Hapus kata kunci untuk membedakan data yang belum dimuat dari data yang sedang tersaring. |
| Koneksi PostgreSQL gagal | Periksa konfigurasi lokal, nama database, dan struktur tabel latihan. Uji akses menggunakan akun yang berwenang, tanpa menyalin string koneksi ke README atau tangkapan layar. |
| Shortcut timer tidak merespons | Periksa apakah shortcut dipakai aplikasi lain, lalu pakai tombol di form untuk memastikan fungsi timernya bekerja. |

## Verifikasi dan batas dokumentasi

- Paket kode yang dipublikasikan sebelumnya diverifikasi dari salinan bersih: **16 build berhasil** dan **64 pemeriksaan WinForms lulus** untuk skenario fungsi Pertemuan 07, 08, 11, dan 12. Solusi Pertemuan 07 juga dibangun ulang setelah perubahan nama folder.
- Status uji tidak berarti semua data, semua komputer, atau koneksi database nyata sudah diuji. PostgreSQL dan Supabase nyata tidak diklaim telah diuji dalam pemeriksaan tersebut.
- Folder lama yang sudah berisi bukti praktikum tetap pada jalur terbitnya kecuali perubahan yang memang diperlukan, seperti penamaan Pertemuan 07. Gunakan indeks di atas untuk mencari proyek, bukan menebak lokasi dari nama folder.
- Gunakan data fiktif jika membuat bukti demonstrasi. Jangan sertakan konfigurasi lokal, ZIP cadangan, folder `bin`/`obj`, atau kredensial. Nama folder tugas lama tetap mengarah ke bukti yang sudah tersedia; dokumen baru tidak menambahkan data identitas pada isi contoh.

## Cara membaca bukti

Nama folder baru mengikuti pola **Pertemuan NN - Topik**. Jalur lama yang sudah terbit tetap dipertahankan. Khusus Pertemuan 11, tautan di tabel membuka versi timer yang berjalan, bukan versi awal desain form.

Skenario pada panduan dapat diulang untuk demonstrasi. Catatan materi, kode program, paket rilis, dan bukti pengumpulan adalah hal yang berbeda; jika buktinya belum tersedia, statusnya dicatat pada pertemuan terkait. Gunakan data contoh, bukan akun atau identitas nyata. Konfigurasi lokal, ZIP cadangan, dan keluaran build tidak diperlukan untuk menilai kode sumber.
