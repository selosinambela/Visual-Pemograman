Public Class Pesanan

    Public Property Layanan As String
    Public Property Jumlah As Integer
    Public Property Harga As Decimal
    Public Property Diskon As Decimal
    Public Property Subtotal As Decimal

    ' Fitur 5: hitung harga, diskon, subtotal dari Layanan dan Jumlah
    Public Sub Hitung()
        Harga = HargaSatuan(Layanan)
        Dim kotor As Decimal = Harga * Jumlah
        Diskon = If(Jumlah >= 100, kotor * 0.1D, 0D)
        Subtotal = kotor - Diskon
    End Sub

End Class
