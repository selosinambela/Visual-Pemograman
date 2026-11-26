Option Strict On

Imports System.ComponentModel
Imports System.IO

Public Class FrmPeminjaman
    ' Kode buku yang sedang dipinjam, untuk mencegah pinjam ganda
    Private ReadOnly daftarKode As New List(Of String)

    ' File CSV disimpan di folder Documents pengguna
    Private ReadOnly lokasiEkspor As String =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                     "peminjaman.csv")

    ' Memeriksa semua isian sekaligus. True jika semuanya valid.
    Private Function ValidasiInput() As Boolean
        errPinjam.Clear()
        Dim valid As Boolean = True
        Dim kode As String = txtKodeBuku.Text.Trim().ToUpper()

        If Not KodeBukuValid(kode) Then
            errPinjam.SetError(txtKodeBuku, "Kode harus 'BK' + 4 digit, contoh BK0012.")
            valid = False
        ElseIf daftarKode.Contains(kode) Then
            errPinjam.SetError(txtKodeBuku, "Buku ini sedang dipinjam.")
            valid = False
        End If

        If Kosong(txtJudul.Text) Then
            errPinjam.SetError(txtJudul, "Judul buku wajib diisi.")
            valid = False
        End If

        If cboKategori.SelectedIndex = -1 Then
            errPinjam.SetError(cboKategori, "Pilih salah satu kategori.")
            valid = False
        End If

        If txtNamaPeminjam.Text.Trim().Length < 3 Then
            errPinjam.SetError(txtNamaPeminjam, "Nama minimal 3 karakter.")
            valid = False
        End If

        Dim lama As Integer
        If Not Integer.TryParse(txtLamaPinjam.Text, lama) OrElse lama < 1 OrElse lama > 14 Then
            errPinjam.SetError(txtLamaPinjam, "Lama pinjam harus bilangan bulat 1 s.d. 14.")
            valid = False
        End If

        Return valid
    End Function

    ' Mencatat peminjaman jika semua isian valid
    Private Sub btnPinjam_Click(sender As Object, e As EventArgs) Handles btnPinjam.Click
        If Not ValidasiInput() Then
            lblStatus.Text = "Periksa isian yang bertanda merah."
            Return
        End If

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpper()   ' disimpan huruf besar
        Dim lama As Integer
        Integer.TryParse(txtLamaPinjam.Text, lama)               ' sudah pasti valid
        Dim tglKembali As String = Date.Today.AddDays(lama).ToString("dd/MM/yyyy")

        lstPeminjaman.Items.Add(kode & " | " & txtJudul.Text.Trim() & " | " &
                                cboKategori.Text & " | " & txtNamaPeminjam.Text.Trim() & " | " &
                                lama.ToString() & " hari | kembali " & tglKembali)
        daftarKode.Add(kode)
        lblStatus.Text = "Jumlah peminjaman: " & lstPeminjaman.Items.Count.ToString()
        BersihkanForm()
    End Sub

    ' Mengosongkan isian dan semua tanda error
    Private Sub BersihkanForm()
        txtKodeBuku.Clear()
        txtJudul.Clear()
        cboKategori.SelectedIndex = -1
        txtNamaPeminjam.Clear()
        txtLamaPinjam.Clear()
        errPinjam.Clear()
        txtKodeBuku.Focus()
    End Sub

    ' Tombol Bersihkan
    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        BersihkanForm()
    End Sub

    ' Menyimpan daftar peminjaman ke CSV di folder Documents
    Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        If lstPeminjaman.Items.Count = 0 Then
            MessageBox.Show("Belum ada data peminjaman untuk diekspor.", "Ekspor",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return                                   ' keluar sebelum file dibuat
        End If

        Dim penulis As StreamWriter = Nothing
        Try
            penulis = New StreamWriter(lokasiEkspor)
            penulis.WriteLine("Kode;Judul;Kategori;Peminjam;Lama;Kembali")   ' baris judul kolom
            For Each baris As Object In lstPeminjaman.Items
                penulis.WriteLine(baris.ToString().Replace(" | ", ";"))
            Next
            lblStatus.Text = "Data diekspor ke " & lokasiEkspor
        Catch ex As UnauthorizedAccessException
            MessageBox.Show("Anda tidak punya izin menulis ke file ini. " &
                            "Pastikan file tidak berstatus read-only, atau hubungi admin." &
                            vbCrLf & ex.Message, "Ekspor Gagal")
        Catch ex As IOException
            MessageBox.Show("File peminjaman.csv sedang dipakai program lain, mungkin Excel. " &
                            "Tutup dulu lalu coba lagi." & vbCrLf & ex.Message, "Ekspor Gagal")
        Finally
            If penulis IsNot Nothing Then penulis.Close()   ' file selalu ditutup
        End Try
    End Sub
    ' Memeriksa format kode saat fokus pindah dari txtKodeBuku
    Private Sub txtKodeBuku_Validating(sender As Object, e As CancelEventArgs) Handles txtKodeBuku.Validating
        If txtKodeBuku.Text = "" Then Return          ' kosong dicek saat Pinjam
        If KodeBukuValid(txtKodeBuku.Text) Then
            errPinjam.SetError(txtKodeBuku, "")
        Else
            errPinjam.SetError(txtKodeBuku, "Kode harus 'BK' + 4 digit, contoh BK0012.")
        End If
    End Sub
End Class