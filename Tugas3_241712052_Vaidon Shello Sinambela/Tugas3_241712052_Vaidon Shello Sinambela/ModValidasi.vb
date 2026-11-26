Option Strict On

' Kumpulan fungsi validasi yang bisa dipakai ulang oleh form mana pun
Public Module ModValidasi

    ' True jika teks kosong atau hanya berisi spasi
    Public Function Kosong(teks As String) As Boolean
        Return teks.Trim() = ""
    End Function

    ' True jika panjang teks tepat sesuai dan semua karakternya digit 0-9
    Public Function SemuaDigit(teks As String, panjang As Integer) As Boolean
        If teks.Length <> panjang Then Return False
        For Each karakter As Char In teks
            If karakter < "0"c OrElse karakter > "9"c Then Return False
        Next
        Return True
    End Function

    ' True jika kode berformat "BK" diikuti 4 digit (huruf besar/kecil sama saja)
    Public Function KodeBukuValid(kode As String) As Boolean
        Dim k As String = kode.Trim().ToUpper()
        If k.Length <> 6 Then Return False        ' cek panjang dulu agar Substring aman
        If Not k.StartsWith("BK") Then Return False
        Return SemuaDigit(k.Substring(2), 4)      ' "BK0012" -> "0012"
    End Function

End Module