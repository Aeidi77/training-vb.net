Imports MySql.Data.MySqlClient
Public Class Form1
    Sub tampilData()
        konek()
        da = New MySqlDataAdapter("SELECT * FROM tmahasiswa ", koneksi)
        dt = New DataTable
        da.Fill(dt)
        DGV.Rows.Clear()
        For i = 0 To dt.Rows.Count - 1
            DGV.Rows.Add(dt.Rows(i).Item(0))
            DGV.Rows(i).Cells(1).Value = dt.Rows(i).Item(1)
            DGV.Rows(i).Cells(2).Value = dt.Rows(i).Item(2)
            DGV.Rows(i).Cells(3).Value = dt.Rows(i).Item(3)
            DGV.Rows(i).Cells(4).Value = dt.Rows(i).Item(4)
        Next
        Diskonek()
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tampilData()
    End Sub

    Private Sub bkeluar_Click(sender As Object, e As EventArgs) Handles bkeluar.Click
        Me.Close()
    End Sub

    Private Sub bkosongkan_Click(sender As Object, e As EventArgs) Handles bkosongkan.Click
        tnim.Text = ""
        tnama.Text = ""
        rpria.Checked = False
        rwanita.Checked = False
        cprodi.Text = ""
        talamat.Text = ""
        tnim.Focus()

    End Sub

    Private Sub bsimpan_Click(sender As Object, e As EventArgs) Handles bsimpan.Click

        Dim jekel As String
        If rpria.Checked = True Then
            jekel = "pria"
        ElseIf rwanita.Checked = True Then
            jekel = "wanita"
        End If

        If ketemu = True Then
            Try
                konek()
                cmd = New MySqlCommand("UPDATE tmahasiswa SET nama = '" & tnama.Text & "', jekel = '" & jekel & "', prodi = '" & cprodi.Text & "', alamat =  '" & talamat.Text & "' WHERE nim = '" & tnim.Text & "' ", koneksi)
                cmd.ExecuteNonQuery()
                MsgBox("ubah data sukses")
                Diskonek()
            Catch ex As Exception
                MsgBox(ex.Message)

            End Try

        Else
            Try
                konek()
                cmd = New MySqlCommand("INSERT INTO tmahasiswa(nim,nama,jekel,prodi,alamat) VALUES 
            ('" & tnim.Text & "', '" & tnama.Text & "', '" & jekel & "', '" & cprodi.Text & "', '" & talamat.Text & "')", koneksi)
                cmd.ExecuteNonQuery()
                MsgBox("simpan data  sukses")
                Diskonek()
            Catch ex As Exception
                MsgBox(ex.Message)

            End Try

        End If
        tampilData()
        bkosongkan_Click(sender, e)
    End Sub


    Private Sub tnim_KeyPress(sender As Object, e As KeyPressEventArgs) Handles tnim.KeyPress
        If e.KeyChar = Chr(13) Then
            konek()
            Dim jekel As String
            cmd = New MySqlCommand("SELECT * FROM tmahasiswa WHERE nim = '" & tnim.Text & "'", koneksi)
            dr = cmd.ExecuteReader
            If dr.Read Then
                tnim.Text = dr.Item(0)
                tnama.Text = dr.Item(1)
                jekel = dr.Item(2)
                If jekel = "pria" Then
                    rpria.Checked = True
                Else
                    rwanita.Checked = True
                End If
                cprodi.Text = dr.Item(3)
                talamat.Text = dr.Item(4)
                MsgBox("data ditemukan")
                ketemu = True
            Else
                MsgBox("data tidak ditemukan")
                bkosongkan_Click(sender, e)
                tnim.Focus()
                ketemu = False
            End If
            Diskonek()
        End If
    End Sub

    Private Sub bhapus_Click(sender As Object, e As EventArgs) Handles bhapus.Click
        If ketemu = True Then

            Try
                konek()
                If MessageBox.Show("Apakah Anda yakin ingin menghapus data ini?", "Konfirasi", MessageBoxButtons.YesNo
                                   ) = Windows.Forms.DialogResult.Yes Then
                    cmd = New MySqlCommand("DELETE FROM tmahasiswa WHERE nim = '" & tnim.Text & "'", koneksi)
                    cmd.ExecuteNonQuery()
                    MsgBox("hapus data sukses")
                    tampilData()
                    bkosongkan_Click(sender, e)

                End If

                Diskonek()

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub
End Class
