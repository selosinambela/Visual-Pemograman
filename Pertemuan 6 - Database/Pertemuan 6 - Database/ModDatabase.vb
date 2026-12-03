Imports Microsoft.Extensions.Configuration
Imports Npgsql

Module ModDatabase
    Public Function GetConnectionString() As String
        Dim connectionString = Environment.GetEnvironmentVariable("VISUAL_P06_CONNECTION_STRING")
        If Not String.IsNullOrWhiteSpace(connectionString) Then Return connectionString

        Dim config As IConfiguration =
            New ConfigurationBuilder() _
            .SetBasePath(AppContext.BaseDirectory) _
            .AddJsonFile("appsettings.json", optional:=True, reloadOnChange:=False) _
            .Build()

        connectionString = config.GetConnectionString("DefaultConnection")
        If String.IsNullOrWhiteSpace(connectionString) Then
            Throw New InvalidOperationException("Atur koneksi PostgreSQL sesuai panduan Pertemuan 6.")
        End If
        Return connectionString
    End Function
    Public Sub DatabaseKoneksi()
        Try
            Using conn As New NpgsqlConnection(GetConnectionString)
                conn.Open()

                MessageBox.Show("Koneksi database berhasil")
            End Using
        Catch ex As Exception
            MessageBox.Show("Koneksi database gagal. Periksa pengaturan PostgreSQL pada panduan Pertemuan 6.", "Database")
        End Try
    End Sub
End Module
