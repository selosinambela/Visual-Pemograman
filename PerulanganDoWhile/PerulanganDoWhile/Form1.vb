Public Class Form1
    Private Sub btnProses_Click(sender As Object, e As EventArgs) Handles btnProses.Click
        Dim bilangan As Integer
        Dim sisa As Integer
        Dim digit As Integer
        Dim totalDigit As Integer = 0
        Dim iterasi As Integer = 0

        lstOutput.Items.Clear()

        ' Validasi input: harus bilangan bulat dan lebih dari 0
        If Not Integer.TryParse(txtInput.Text, bilangan) OrElse bilangan <= 0 Then
            MessageBox.Show("Masukkan bilangan bulat positif yang valid!")
            txtInput.Focus()
            Return
        End If

        ' Perulangan Do While
        sisa = bilangan
        Do While sisa > 0
            iterasi += 1
            digit = sisa Mod 10          ' ambil digit paling belakang
            totalDigit += digit          ' jumlahkan ke total
            lstOutput.Items.Add("Iterasi " & iterasi & ": digit = " & digit &
                            ", total sementara = " & totalDigit)
            sisa = sisa \ 10             ' buang digit paling belakang
        Loop

        lstOutput.Items.Add("Jumlah seluruh digit dari " & bilangan & " = " & totalDigit)
    End Sub

End Class
