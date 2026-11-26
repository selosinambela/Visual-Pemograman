Public Class Form1
    Private Sub btnProses_Click(sender As Object, e As EventArgs) Handles btnProses.Click
        Dim bilangan As Integer
        Dim hasilKali As Integer

        lstOutput.Items.Clear()

        ' Validasi input menggunakan Integer.TryParse
        If Not Integer.TryParse(txtInput.Text, bilangan) Then
            MessageBox.Show("Masukkan bilangan bulat yang valid!")
            txtInput.Focus()
            Return
        End If

        ' Perulangan For...Next
        lstOutput.Items.Add("Tabel Perkalian " & bilangan)
        For counter As Integer = 1 To 10 Step 1
            hasilKali = bilangan * counter
            lstOutput.Items.Add(bilangan & " x " & counter & " = " & hasilKali)
        Next
    End Sub

End Class

