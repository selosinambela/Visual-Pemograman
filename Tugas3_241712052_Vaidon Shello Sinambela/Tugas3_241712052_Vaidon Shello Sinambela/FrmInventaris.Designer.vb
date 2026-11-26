<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmInventaris
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        components = New ComponentModel.Container()
        lblJudulForm = New Label()
        txtKodeBuku = New TextBox()
        txtJudul = New TextBox()
        txtPenulis = New TextBox()
        cboKategori = New ComboBox()
        txtTahun = New TextBox()
        txtStok = New TextBox()
        btnTambah = New Button()
        btnBersihkan = New Button()
        txtCari = New TextBox()
        cboFilterKategori = New ComboBox()
        dgvBuku = New DataGridView()
        lblJumlah = New Label()
        lblTotalStok = New Label()
        bsBuku = New BindingSource(components)
        errBuku = New ErrorProvider(components)
        cboUrut = New ComboBox()
        CType(dgvBuku, ComponentModel.ISupportInitialize).BeginInit()
        CType(bsBuku, ComponentModel.ISupportInitialize).BeginInit()
        CType(errBuku, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudulForm
        ' 
        lblJudulForm.AutoSize = True
        lblJudulForm.Font = New Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulForm.Location = New Point(233, 9)
        lblJudulForm.Name = "lblJudulForm"
        lblJudulForm.Size = New Size(391, 38)
        lblJudulForm.TabIndex = 0
        lblJudulForm.Text = "Inventaris Buku Perpustakaan"
        ' 
        ' txtKodeBuku
        ' 
        txtKodeBuku.Location = New Point(29, 63)
        txtKodeBuku.MaxLength = 6
        txtKodeBuku.Name = "txtKodeBuku"
        txtKodeBuku.Size = New Size(150, 31)
        txtKodeBuku.TabIndex = 1
        txtKodeBuku.Text = "Kode Buku"
        ' 
        ' txtJudul
        ' 
        txtJudul.Location = New Point(30, 105)
        txtJudul.Name = "txtJudul"
        txtJudul.Size = New Size(150, 31)
        txtJudul.TabIndex = 2
        txtJudul.Text = "Judul Buku"
        ' 
        ' txtPenulis
        ' 
        txtPenulis.Location = New Point(31, 155)
        txtPenulis.Name = "txtPenulis"
        txtPenulis.Size = New Size(150, 31)
        txtPenulis.TabIndex = 3
        txtPenulis.Text = "Penulis"
        ' 
        ' cboKategori
        ' 
        cboKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cboKategori.FormattingEnabled = True
        cboKategori.Items.AddRange(New Object() {"Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        cboKategori.Location = New Point(29, 198)
        cboKategori.Name = "cboKategori"
        cboKategori.Size = New Size(182, 33)
        cboKategori.TabIndex = 4
        ' 
        ' txtTahun
        ' 
        txtTahun.Location = New Point(30, 248)
        txtTahun.MaxLength = 4
        txtTahun.Name = "txtTahun"
        txtTahun.Size = New Size(150, 31)
        txtTahun.TabIndex = 5
        txtTahun.Text = "tahun Terbit"
        ' 
        ' txtStok
        ' 
        txtStok.Location = New Point(31, 289)
        txtStok.MaxLength = 4
        txtStok.Name = "txtStok"
        txtStok.Size = New Size(150, 31)
        txtStok.TabIndex = 6
        txtStok.Text = "Stok"
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(54, 347)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(112, 34)
        btnTambah.TabIndex = 7
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnBersihkan
        ' 
        btnBersihkan.CausesValidation = False
        btnBersihkan.Location = New Point(54, 400)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(112, 34)
        btnBersihkan.TabIndex = 8
        btnBersihkan.Text = "Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = True
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(233, 63)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(564, 31)
        txtCari.TabIndex = 9
        ' 
        ' cboFilterKategori
        ' 
        cboFilterKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cboFilterKategori.FormattingEnabled = True
        cboFilterKategori.Items.AddRange(New Object() {"Semua", "Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        cboFilterKategori.Location = New Point(233, 105)
        cboFilterKategori.Name = "cboFilterKategori"
        cboFilterKategori.Size = New Size(182, 33)
        cboFilterKategori.TabIndex = 10
        ' 
        ' dgvBuku
        ' 
        dgvBuku.AllowUserToAddRows = False
        dgvBuku.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBuku.Location = New Point(233, 144)
        dgvBuku.MultiSelect = False
        dgvBuku.Name = "dgvBuku"
        dgvBuku.ReadOnly = True
        dgvBuku.RowHeadersWidth = 62
        dgvBuku.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvBuku.Size = New Size(597, 312)
        dgvBuku.TabIndex = 11
        ' 
        ' lblJumlah
        ' 
        lblJumlah.AutoSize = True
        lblJumlah.Location = New Point(233, 475)
        lblJumlah.Name = "lblJumlah"
        lblJumlah.Size = New Size(0, 25)
        lblJumlah.TabIndex = 12
        ' 
        ' lblTotalStok
        ' 
        lblTotalStok.AutoSize = True
        lblTotalStok.Location = New Point(561, 475)
        lblTotalStok.Name = "lblTotalStok"
        lblTotalStok.Size = New Size(0, 25)
        lblTotalStok.TabIndex = 13
        ' 
        ' errBuku
        ' 
        errBuku.ContainerControl = Me
        ' 
        ' cboUrut
        ' 
        cboUrut.DropDownStyle = ComboBoxStyle.DropDownList
        cboUrut.FormattingEnabled = True
        cboUrut.Items.AddRange(New Object() {"   Urutan awal", "   Judul A-Z", "   Tahun terbaru", "   Stok terbanyak"})
        cboUrut.Location = New Point(638, 105)
        cboUrut.Name = "cboUrut"
        cboUrut.Size = New Size(182, 33)
        cboUrut.TabIndex = 14
        ' 
        ' FrmInventaris
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(853, 536)
        Controls.Add(cboUrut)
        Controls.Add(lblTotalStok)
        Controls.Add(lblJumlah)
        Controls.Add(dgvBuku)
        Controls.Add(cboFilterKategori)
        Controls.Add(txtCari)
        Controls.Add(btnBersihkan)
        Controls.Add(btnTambah)
        Controls.Add(txtStok)
        Controls.Add(txtTahun)
        Controls.Add(cboKategori)
        Controls.Add(txtPenulis)
        Controls.Add(txtJudul)
        Controls.Add(txtKodeBuku)
        Controls.Add(lblJudulForm)
        Name = "FrmInventaris"
        Text = "Form Investaris"
        CType(dgvBuku, ComponentModel.ISupportInitialize).EndInit()
        CType(bsBuku, ComponentModel.ISupportInitialize).EndInit()
        CType(errBuku, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudulForm As Label
    Friend WithEvents txtKodeBuku As TextBox
    Friend WithEvents txtJudul As TextBox
    Friend WithEvents txtPenulis As TextBox
    Friend WithEvents cboKategori As ComboBox
    Friend WithEvents txtTahun As TextBox
    Friend WithEvents txtStok As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents txtCari As TextBox
    Friend WithEvents cboFilterKategori As ComboBox
    Friend WithEvents dgvBuku As DataGridView
    Friend WithEvents lblJumlah As Label
    Friend WithEvents lblTotalStok As Label
    Friend WithEvents bsBuku As BindingSource
    Friend WithEvents errBuku As ErrorProvider
    Friend WithEvents cboUrut As ComboBox

End Class
