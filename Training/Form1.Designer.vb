<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.nama = New System.Windows.Forms.Label()
        Me.nim = New System.Windows.Forms.Label()
        Me.jenisKelamin = New System.Windows.Forms.Label()
        Me.programStudi = New System.Windows.Forms.Label()
        Me.alamat = New System.Windows.Forms.Label()
        Me.tnim = New System.Windows.Forms.TextBox()
        Me.tnama = New System.Windows.Forms.TextBox()
        Me.rpria = New System.Windows.Forms.RadioButton()
        Me.rwanita = New System.Windows.Forms.RadioButton()
        Me.cprodi = New System.Windows.Forms.ComboBox()
        Me.talamat = New System.Windows.Forms.TextBox()
        Me.bkosongkan = New System.Windows.Forms.Button()
        Me.bsimpan = New System.Windows.Forms.Button()
        Me.bhapus = New System.Windows.Forms.Button()
        Me.bkeluar = New System.Windows.Forms.Button()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DGV = New System.Windows.Forms.DataGridView()
        CType(Me.DGV, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'nama
        '
        Me.nama.AutoSize = True
        Me.nama.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nama.Location = New System.Drawing.Point(93, 106)
        Me.nama.Name = "nama"
        Me.nama.Size = New System.Drawing.Size(70, 24)
        Me.nama.TabIndex = 0
        Me.nama.Text = "Nama :"
        '
        'nim
        '
        Me.nim.AutoSize = True
        Me.nim.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nim.Location = New System.Drawing.Point(109, 58)
        Me.nim.Name = "nim"
        Me.nim.Size = New System.Drawing.Size(54, 24)
        Me.nim.TabIndex = 1
        Me.nim.Text = "Nim :"
        '
        'jenisKelamin
        '
        Me.jenisKelamin.AutoSize = True
        Me.jenisKelamin.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.jenisKelamin.Location = New System.Drawing.Point(26, 151)
        Me.jenisKelamin.Name = "jenisKelamin"
        Me.jenisKelamin.Size = New System.Drawing.Size(137, 24)
        Me.jenisKelamin.TabIndex = 2
        Me.jenisKelamin.Text = "Jenis Kelamin :"
        '
        'programStudi
        '
        Me.programStudi.AutoSize = True
        Me.programStudi.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.programStudi.Location = New System.Drawing.Point(27, 190)
        Me.programStudi.Name = "programStudi"
        Me.programStudi.Size = New System.Drawing.Size(136, 24)
        Me.programStudi.TabIndex = 3
        Me.programStudi.Text = "Program studi :"
        '
        'alamat
        '
        Me.alamat.AutoSize = True
        Me.alamat.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.alamat.Location = New System.Drawing.Point(86, 246)
        Me.alamat.Name = "alamat"
        Me.alamat.Size = New System.Drawing.Size(77, 24)
        Me.alamat.TabIndex = 4
        Me.alamat.Text = "Alamat :"
        '
        'tnim
        '
        Me.tnim.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tnim.Location = New System.Drawing.Point(193, 58)
        Me.tnim.Name = "tnim"
        Me.tnim.Size = New System.Drawing.Size(183, 29)
        Me.tnim.TabIndex = 5
        '
        'tnama
        '
        Me.tnama.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tnama.Location = New System.Drawing.Point(193, 106)
        Me.tnama.Name = "tnama"
        Me.tnama.Size = New System.Drawing.Size(321, 29)
        Me.tnama.TabIndex = 6
        '
        'rpria
        '
        Me.rpria.AutoSize = True
        Me.rpria.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rpria.Location = New System.Drawing.Point(193, 151)
        Me.rpria.Name = "rpria"
        Me.rpria.Size = New System.Drawing.Size(60, 28)
        Me.rpria.TabIndex = 7
        Me.rpria.TabStop = True
        Me.rpria.Text = "Pria"
        Me.rpria.UseVisualStyleBackColor = True
        '
        'rwanita
        '
        Me.rwanita.AutoSize = True
        Me.rwanita.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rwanita.Location = New System.Drawing.Point(273, 151)
        Me.rwanita.Name = "rwanita"
        Me.rwanita.Size = New System.Drawing.Size(85, 28)
        Me.rwanita.TabIndex = 8
        Me.rwanita.TabStop = True
        Me.rwanita.Text = "Wanita"
        Me.rwanita.UseVisualStyleBackColor = True
        '
        'cprodi
        '
        Me.cprodi.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cprodi.FormattingEnabled = True
        Me.cprodi.Items.AddRange(New Object() {"D3 Manajemen Informaika", "S1 Teknik Informatika", "S1 Teknik Industri"})
        Me.cprodi.Location = New System.Drawing.Point(193, 190)
        Me.cprodi.Name = "cprodi"
        Me.cprodi.Size = New System.Drawing.Size(203, 32)
        Me.cprodi.TabIndex = 9
        '
        'talamat
        '
        Me.talamat.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.talamat.Location = New System.Drawing.Point(193, 243)
        Me.talamat.Multiline = True
        Me.talamat.Name = "talamat"
        Me.talamat.Size = New System.Drawing.Size(321, 88)
        Me.talamat.TabIndex = 10
        '
        'bkosongkan
        '
        Me.bkosongkan.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bkosongkan.Location = New System.Drawing.Point(21, 360)
        Me.bkosongkan.Name = "bkosongkan"
        Me.bkosongkan.Size = New System.Drawing.Size(142, 40)
        Me.bkosongkan.TabIndex = 11
        Me.bkosongkan.Text = "Kosongkan"
        Me.bkosongkan.UseVisualStyleBackColor = True
        '
        'bsimpan
        '
        Me.bsimpan.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bsimpan.Location = New System.Drawing.Point(179, 360)
        Me.bsimpan.Name = "bsimpan"
        Me.bsimpan.Size = New System.Drawing.Size(114, 40)
        Me.bsimpan.TabIndex = 12
        Me.bsimpan.Text = "Simpan"
        Me.bsimpan.UseVisualStyleBackColor = True
        '
        'bhapus
        '
        Me.bhapus.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bhapus.Location = New System.Drawing.Point(299, 360)
        Me.bhapus.Name = "bhapus"
        Me.bhapus.Size = New System.Drawing.Size(114, 40)
        Me.bhapus.TabIndex = 13
        Me.bhapus.Text = "Hapus"
        Me.bhapus.UseVisualStyleBackColor = True
        '
        'bkeluar
        '
        Me.bkeluar.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bkeluar.Location = New System.Drawing.Point(428, 360)
        Me.bkeluar.Name = "bkeluar"
        Me.bkeluar.Size = New System.Drawing.Size(114, 40)
        Me.bkeluar.TabIndex = 14
        Me.bkeluar.Text = "Keluar"
        Me.bkeluar.UseVisualStyleBackColor = True
        '
        'Column5
        '
        Me.Column5.HeaderText = "Alamat"
        Me.Column5.Name = "Column5"
        Me.Column5.Width = 150
        '
        'Column4
        '
        Me.Column4.HeaderText = "Prodi"
        Me.Column4.Name = "Column4"
        Me.Column4.Width = 150
        '
        'Column3
        '
        Me.Column3.HeaderText = "Jekel"
        Me.Column3.Name = "Column3"
        '
        'Column2
        '
        Me.Column2.HeaderText = "Nama"
        Me.Column2.Name = "Column2"
        Me.Column2.Width = 150
        '
        'Column1
        '
        Me.Column1.HeaderText = "NIM"
        Me.Column1.Name = "Column1"
        '
        'DGV
        '
        Me.DGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DGV.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column5})
        Me.DGV.Location = New System.Drawing.Point(12, 417)
        Me.DGV.Name = "DGV"
        Me.DGV.Size = New System.Drawing.Size(554, 316)
        Me.DGV.TabIndex = 15
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(578, 739)
        Me.Controls.Add(Me.DGV)
        Me.Controls.Add(Me.bkeluar)
        Me.Controls.Add(Me.bhapus)
        Me.Controls.Add(Me.bsimpan)
        Me.Controls.Add(Me.bkosongkan)
        Me.Controls.Add(Me.talamat)
        Me.Controls.Add(Me.cprodi)
        Me.Controls.Add(Me.rwanita)
        Me.Controls.Add(Me.rpria)
        Me.Controls.Add(Me.tnama)
        Me.Controls.Add(Me.tnim)
        Me.Controls.Add(Me.alamat)
        Me.Controls.Add(Me.programStudi)
        Me.Controls.Add(Me.jenisKelamin)
        Me.Controls.Add(Me.nim)
        Me.Controls.Add(Me.nama)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form Data Mahasiswa"
        CType(Me.DGV, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents nama As Label
    Friend WithEvents nim As Label
    Friend WithEvents jenisKelamin As Label
    Friend WithEvents programStudi As Label
    Friend WithEvents alamat As Label
    Friend WithEvents tnim As TextBox
    Friend WithEvents tnama As TextBox
    Friend WithEvents rpria As RadioButton
    Friend WithEvents rwanita As RadioButton
    Friend WithEvents cprodi As ComboBox
    Friend WithEvents talamat As TextBox
    Friend WithEvents bkosongkan As Button
    Friend WithEvents bsimpan As Button
    Friend WithEvents bhapus As Button
    Friend WithEvents bkeluar As Button
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents DGV As DataGridView
End Class
