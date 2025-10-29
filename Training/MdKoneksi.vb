Imports MySql.Data.MySqlClient
Module MdKoneksi

    Dim constring = "Server=localhost; Database=dblatihan; User=root; Password="
    Public koneksi As New MySqlConnection(constring)

    Public da As MySqlDataAdapter = Nothing
    Public cmd As MySqlCommand = Nothing
    Public dt As DataTable
    Public dr As MySqlDataReader

    Public ketemu As Boolean = False

    Public Sub konek()
        Try
            If Not koneksi Is Nothing Then koneksi.Close()
            koneksi.Open()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Function Diskonek()
        koneksi.Close()
        Return koneksi
    End Function



End Module
