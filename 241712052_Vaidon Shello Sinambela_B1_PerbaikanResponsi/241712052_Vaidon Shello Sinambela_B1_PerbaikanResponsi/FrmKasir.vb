Imports System.Globalization

Public Class FrmKasir
    Private ReadOnly daftarPesanan As New List(Of Pesanan)()
    Private ReadOnly budaya As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

    Private Sub FrmKasir_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboLayanan.Items.Clear()
        For Each layanan As String In ModTarif.DaftarLayanan
            cboLayanan.Items.Add(layanan)
        Next
        cboLayanan.SelectedIndex = -1
        bsPesanan.DataSource = daftarPesanan
        dgvPesanan.DataSource = bsPesanan
        For Each nama As String In New String() {"colHarga", "colDiskon", "colSubtotal"}
            dgvPesanan.Columns(nama).DefaultCellStyle.Format = "N0"
            dgvPesanan.Columns(nama).DefaultCellStyle.FormatProvider = budaya
            dgvPesanan.Columns(nama).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Next
        HitungTotal()
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Try
            errInput.Clear()
            Dim valid As Boolean = True
            Dim jumlah As Integer

            If cboLayanan.SelectedIndex = -1 Then
                errInput.SetError(cboLayanan, "Pilih layanan terlebih dahulu.")
                valid = False
            End If
            If Not Integer.TryParse(txtJumlah.Text.Trim(), jumlah) OrElse jumlah < 1 OrElse jumlah > 1000 Then
                errInput.SetError(txtJumlah, "Jumlah harus berupa bilangan bulat antara 1 dan 1000.")
                valid = False
            End If
            If Not valid Then Return

            Dim layanan As String = CStr(cboLayanan.SelectedItem)
            Dim pesananLama As Pesanan = Nothing
            For Each item As Pesanan In daftarPesanan
                If item.Layanan = layanan Then
                    pesananLama = item
                    Exit For
                End If
            Next

            Dim jumlahGabungan As Integer = jumlah
            If pesananLama IsNot Nothing Then jumlahGabungan += pesananLama.Jumlah
            If jumlahGabungan > 1000 Then
                errInput.SetError(txtJumlah, "Jumlah gabungan untuk layanan ini tidak boleh melebihi 1000.")
                Return
            End If

            Dim harga As Decimal = ModTarif.HargaSatuan(layanan)
            Dim bruto As Decimal = harga * jumlahGabungan
            Dim diskon As Decimal = If(jumlahGabungan >= 100, bruto * 0.1D, 0D)
            Dim subtotal As Decimal = bruto - diskon

            If pesananLama Is Nothing Then
                daftarPesanan.Add(New Pesanan With {
                    .Layanan = layanan, .Jumlah = jumlahGabungan,
                    .Harga = harga, .Diskon = diskon, .Subtotal = subtotal
                })
            Else
                pesananLama.Jumlah = jumlahGabungan
                pesananLama.Harga = harga
                pesananLama.Diskon = diskon
                pesananLama.Subtotal = subtotal
            End If

            bsPesanan.ResetBindings(False)
            HitungTotal()
            BersihkanInput()
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Kesalahan",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub HitungTotal()
        Dim total As Decimal = 0D
        For Each item As Pesanan In daftarPesanan
            total += item.Subtotal
        Next
        lblTotal.Text = "Rp " & total.ToString("N0", budaya)
    End Sub

    Private Sub BersihkanInput()
        cboLayanan.SelectedIndex = -1
        txtJumlah.Clear()
        errInput.Clear()
        cboLayanan.Focus()
    End Sub

    Private Sub btnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        Dim jawaban As DialogResult = MessageBox.Show(
            "Hapus semua pesanan dan mulai transaksi baru?", "Transaksi Baru",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If jawaban = DialogResult.Yes Then
            daftarPesanan.Clear()
            bsPesanan.ResetBindings(False)
            HitungTotal()
            BersihkanInput()
        End If
    End Sub
End Class
