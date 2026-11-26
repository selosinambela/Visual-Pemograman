Option Strict On

Public Class FrmInventaris
    ' Tabel data buku di memori (pengganti database)
    Private ReadOnly tabelBuku As New DataTable()

    ' Membuat kolom-kolom tabelBuku beserta tipe datanya
    Private Sub BuatTabel()
        tabelBuku.Columns.Add("KodeBuku", GetType(String))
        tabelBuku.Columns.Add("Judul", GetType(String))
        tabelBuku.Columns.Add("Penulis", GetType(String))
        tabelBuku.Columns.Add("Kategori", GetType(String))
        tabelBuku.Columns.Add("Tahun", GetType(Integer))
        tabelBuku.Columns.Add("Stok", GetType(Integer))
    End Sub

    ' Mengisi data awal (10 buku, 4 kategori, 2 buku bestok 0)
    Private Sub IsiDataAwal()
        tabelBuku.Rows.Add("BK0001", "Laskar Pelangi", "Andrea Hirata", "Fiksi", 2005, 5)
        tabelBuku.Rows.Add("BK0002", "Bumi Manusia", "Pramoedya Ananta Toer", "Fiksi", 1980, 0)
        tabelBuku.Rows.Add("BK0003", "Negeri 5 Menara", "Ahmad Fuadi", "Fiksi", 2009, 3)
        tabelBuku.Rows.Add("BK0004", "Sapiens", "Yuval Noah Harari", "Nonfiksi", 2011, 4)
        tabelBuku.Rows.Add("BK0005", "Atomic Habits", "James Clear", "Nonfiksi", 2018, 6)
        tabelBuku.Rows.Add("BK0006", "Filosofi Teras", "Henry Manampiring", "Nonfiksi", 2018, 0)
        tabelBuku.Rows.Add("BK0007", "Kamus Besar Bahasa Indonesia", "Tim Penyusun", "Referensi", 2016, 2)
        tabelBuku.Rows.Add("BK0008", "Ensiklopedia Sains", "Tim Penyusun", "Referensi", 2012, 1)
        tabelBuku.Rows.Add("BK0009", "Majalah Tempo Edisi Khusus", "Redaksi Tempo", "Majalah", 2020, 7)
        tabelBuku.Rows.Add("BK0010", "Majalah Sains Populer", "Redaksi Sains", "Majalah", 2021, 3)
    End Sub

    ' Menyiapkan data, menghubungkan ke grid, dan mengatur tampilan awal
    Private Sub FrmInventaris_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BuatTabel()
        IsiDataAwal()
        bsBuku.DataSource = tabelBuku        ' DataTable -> BindingSource
        dgvBuku.DataSource = bsBuku          ' BindingSource -> grid
        AturKolomGrid()
        cboKategori.SelectedIndex = -1
        cboFilterKategori.SelectedIndex = 0  ' pilih "Semua"
        TerapkanFilter()                     ' hitung ringkasan awal
    End Sub

    ' Merapikan judul, lebar, dan perataan kolom (fitur wajib 3)
    Private Sub AturKolomGrid()
        dgvBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBuku.Columns("KodeBuku").HeaderText = "Kode Buku"
        dgvBuku.Columns("Judul").FillWeight = 200       ' kolom Judul lebih lebar
        dgvBuku.Columns("Tahun").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvBuku.Columns("Stok").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    End Sub

    ' True jika kode sudah ada di tabelBuku (dicek dengan perulangan)
    Private Function KodeSudahAda(kode As String) As Boolean
        For Each baris As DataRow In tabelBuku.Rows
            If baris("KodeBuku").ToString() = kode Then Return True
        Next
        Return False
    End Function

    ' Memeriksa semua isian sekaligus. True jika semuanya valid.
    Private Function ValidasiInput() As Boolean
        errBuku.Clear()
        Dim valid As Boolean = True
        Dim kode As String = txtKodeBuku.Text.Trim().ToUpper()

        If Not KodeBukuValid(kode) Then
            errBuku.SetError(txtKodeBuku, "Kode harus 'BK' + 4 digit, contoh BK0012.")
            valid = False
        ElseIf KodeSudahAda(kode) Then
            errBuku.SetError(txtKodeBuku, "Kode buku sudah ada di inventaris.")
            valid = False
        End If

        If Kosong(txtJudul.Text) Then
            errBuku.SetError(txtJudul, "Judul wajib diisi.")
            valid = False
        End If

        If Kosong(txtPenulis.Text) Then
            errBuku.SetError(txtPenulis, "Penulis wajib diisi.")
            valid = False
        End If

        If cboKategori.SelectedIndex = -1 Then
            errBuku.SetError(cboKategori, "Pilih salah satu kategori.")
            valid = False
        End If

        Dim tahun As Integer
        If Not Integer.TryParse(txtTahun.Text, tahun) OrElse tahun < 1900 OrElse tahun > Date.Today.Year Then
            errBuku.SetError(txtTahun, "Tahun harus bilangan bulat 1900 s.d. tahun ini.")
            valid = False
        End If

        Dim stok As Integer
        If Not Integer.TryParse(txtStok.Text, stok) OrElse stok < 0 Then
            errBuku.SetError(txtStok, "Stok harus bilangan bulat 0 atau lebih.")
            valid = False
        End If

        Return valid
    End Function

    ' Menambah buku baru jika semua isian valid
    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If Not ValidasiInput() Then Return

        tabelBuku.Rows.Add(txtKodeBuku.Text.Trim().ToUpper(), txtJudul.Text.Trim(),
                           txtPenulis.Text.Trim(), cboKategori.Text,
                           Integer.Parse(txtTahun.Text), Integer.Parse(txtStok.Text))
        BersihkanForm()
        PerbaruiRingkasan()
    End Sub

    ' Mengosongkan isian dan semua tanda error
    Private Sub BersihkanForm()
        txtKodeBuku.Clear()
        txtJudul.Clear()
        txtPenulis.Clear()
        cboKategori.SelectedIndex = -1
        txtTahun.Clear()
        txtStok.Clear()
        errBuku.Clear()
        txtKodeBuku.Focus()
    End Sub

    ' Tombol Bersihkan
    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        BersihkanForm()
    End Sub

    ' Mengamankan karakter khusus agar aman dipakai di bsBuku.Filter
    Private Function AmankanFilter(teks As String) As String
        Dim hasil As String = ""
        For Each karakter As Char In teks
            Select Case karakter
                Case "'"c
                    hasil &= "''"                       ' kutip tunggal digandakan
                Case "*"c, "%"c, "["c, "]"c
                    hasil &= "[" & karakter.ToString() & "]"   ' karakter wildcard dikurung
                Case Else
                    hasil &= karakter.ToString()
            End Select
        Next
        Return hasil
    End Function

    ' Menyusun filter dari teks pencarian dan kategori, lalu menerapkannya
    Private Sub TerapkanFilter()
        Dim syarat As New List(Of String)
        Dim kata As String = AmankanFilter(txtCari.Text.Trim())

        If kata <> "" Then
            syarat.Add("(Judul LIKE '%" & kata & "%' OR Penulis LIKE '%" & kata & "%')")
        End If
        If cboFilterKategori.SelectedIndex > 0 Then          ' indeks 0 = "Semua"
            syarat.Add("Kategori = '" & cboFilterKategori.Text & "'")
        End If

        bsBuku.Filter = String.Join(" AND ", syarat)         ' kosong = tampilkan semua
        PerbaruiRingkasan()
    End Sub

    ' Pencarian berjalan saat mengetik
    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        TerapkanFilter()
    End Sub

    ' Filter kategori berubah
    Private Sub cboFilterKategori_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterKategori.SelectedIndexChanged
        TerapkanFilter()
    End Sub

    ' Memperbarui "Menampilkan X dari Y buku" dan total stok yang sedang tampil
    Private Sub PerbaruiRingkasan()
        Dim totalStok As Integer = 0
        For Each baris As DataGridViewRow In dgvBuku.Rows
            totalStok += CInt(baris.Cells("Stok").Value)
        Next
        lblJumlah.Text = "Menampilkan " & dgvBuku.Rows.Count.ToString() &
                         " dari " & tabelBuku.Rows.Count.ToString() & " buku"
        lblTotalStok.Text = "Total stok: " & totalStok.ToString()
    End Sub

    ' Mengatur urutan tampilan grid
    Private Sub cboUrut_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboUrut.SelectedIndexChanged
        Select Case cboUrut.SelectedIndex
            Case 1
                bsBuku.Sort = "Judul ASC"
            Case 2
                bsBuku.Sort = "Tahun DESC"
            Case 3
                bsBuku.Sort = "Stok DESC"
            Case Else
                bsBuku.Sort = ""
        End Select
    End Sub
End Class



