Imports System.Globalization
Imports System.Windows.Forms

Public Class FrmKasir

    Private ReadOnly daftarPesanan As New List(Of Pesanan)
    Private ReadOnly budayaId As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

    ' Fitur 2 dan 10: isi ComboBox, hubungkan grid, format kolom
    Private Sub FrmKasir_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each nama As String In DaftarLayanan
            cboLayanan.Items.Add(nama)
        Next

        bsPesanan.DataSource = daftarPesanan

        With dgvPesanan
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .DataSource = bsPesanan
            .Columns("Harga").HeaderText = "Harga Satuan"
            For Each kolom As String In {"Harga", "Diskon", "Subtotal"}
                With .Columns(kolom).DefaultCellStyle
                    .Format = "N0"
                    .FormatProvider = budayaId
                    .Alignment = DataGridViewContentAlignment.MiddleRight
                End With
            Next
        End With

        HitungTotal()
    End Sub

    ' Fitur 4: validasi, mengembalikan True jika semua isian benar
    Private Function ValidasiInput(ByRef jumlah As Integer) As Boolean
        errInput.Clear()
        Dim valid As Boolean = True

        If cboLayanan.SelectedIndex < 0 Then
            errInput.SetError(cboLayanan, "Pilih layanan terlebih dahulu.")
            valid = False
        End If

        If Not Integer.TryParse(txtJumlah.Text.Trim(), jumlah) _
           OrElse jumlah < 1 OrElse jumlah > 1000 Then
            errInput.SetError(txtJumlah, "Jumlah harus bilangan bulat 1 sampai 1000.")
            valid = False
        End If

        Return valid
    End Function

    ' Fitur 6: total dengan For Each
    Private Sub HitungTotal()
        Dim total As Decimal = 0D
        For Each p As Pesanan In daftarPesanan
            total += p.Subtotal
        Next
        lblTotal.Text = "Rp " & total.ToString("N0", budayaId)
    End Sub

    ' Fitur 4, 5, 7, 9
    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Try
            Dim jumlah As Integer
            If Not ValidasiInput(jumlah) Then Return

            Dim layanan As String = cboLayanan.SelectedItem.ToString()

            ' cari layanan yang sama di List
            Dim ada As Pesanan = Nothing
            For Each p As Pesanan In daftarPesanan
                If p.Layanan = layanan Then
                    ada = p
                    Exit For
                End If
            Next

            If ada IsNot Nothing Then
                Dim gabungan As Integer = ada.Jumlah + jumlah
                If gabungan > 1000 Then
                    errInput.SetError(txtJumlah, "Jumlah gabungan " & gabungan & " melebihi 1000.")
                    Return
                End If
                ada.Jumlah = gabungan
                ada.Hitung()
            Else
                Dim baru As New Pesanan With {.Layanan = layanan, .Jumlah = jumlah}
                baru.Hitung()
                daftarPesanan.Add(baru)
            End If

            bsPesanan.ResetBindings(False)
            HitungTotal()

            txtJumlah.Clear()
            cboLayanan.SelectedIndex = -1
            errInput.Clear()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Fitur 8
    Private Sub btnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        Dim jawaban As DialogResult = MessageBox.Show(
            "Hapus semua pesanan dan mulai transaksi baru?", "Transaksi Baru",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If jawaban = DialogResult.Yes Then
            daftarPesanan.Clear()
            bsPesanan.ResetBindings(False)
            HitungTotal()
        End If
    End Sub

End Class
