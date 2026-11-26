<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPeminjaman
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
        lblKodeBuku = New Label()
        lblJudul = New Label()
        lblKategori = New Label()
        lblNamaPeminjam = New Label()
        lblLamaPinjam = New Label()
        lblStatus = New Label()
        txtKodeBuku = New TextBox()
        txtJudul = New TextBox()
        txtNamaPeminjam = New TextBox()
        txtLamaPinjam = New TextBox()
        cboKategori = New ComboBox()
        btnPinjam = New Button()
        btnBersihkan = New Button()
        btnEkspor = New Button()
        lstPeminjaman = New ListBox()
        errPinjam = New ErrorProvider(components)
        CType(errPinjam, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudulForm
        ' 
        lblJudulForm.AutoSize = True
        lblJudulForm.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulForm.Location = New Point(286, 9)
        lblJudulForm.Name = "lblJudulForm"
        lblJudulForm.Size = New Size(211, 32)
        lblJudulForm.TabIndex = 0
        lblJudulForm.Text = "Peminjaman Buku"
        ' 
        ' lblKodeBuku
        ' 
        lblKodeBuku.AutoSize = True
        lblKodeBuku.Location = New Point(40, 73)
        lblKodeBuku.Name = "lblKodeBuku"
        lblKodeBuku.Size = New Size(97, 25)
        lblKodeBuku.TabIndex = 1
        lblKodeBuku.Text = "Kode Buku"
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Location = New Point(40, 129)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(53, 25)
        lblJudul.TabIndex = 2
        lblJudul.Text = "Judul"
        ' 
        ' lblKategori
        ' 
        lblKategori.AutoSize = True
        lblKategori.Location = New Point(40, 186)
        lblKategori.Name = "lblKategori"
        lblKategori.Size = New Size(78, 25)
        lblKategori.TabIndex = 3
        lblKategori.Text = "Kategori"
        ' 
        ' lblNamaPeminjam
        ' 
        lblNamaPeminjam.AutoSize = True
        lblNamaPeminjam.Location = New Point(40, 241)
        lblNamaPeminjam.Name = "lblNamaPeminjam"
        lblNamaPeminjam.Size = New Size(141, 25)
        lblNamaPeminjam.TabIndex = 4
        lblNamaPeminjam.Text = "Nama Peminjam"
        ' 
        ' lblLamaPinjam
        ' 
        lblLamaPinjam.AutoSize = True
        lblLamaPinjam.Location = New Point(40, 296)
        lblLamaPinjam.Name = "lblLamaPinjam"
        lblLamaPinjam.Size = New Size(112, 25)
        lblLamaPinjam.TabIndex = 5
        lblLamaPinjam.Text = "Lama Pinjam"
        ' 
        ' lblStatus
        ' 
        lblStatus.Location = New Point(330, 417)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(94, 38)
        lblStatus.TabIndex = 6
        lblStatus.Text = "Status"
        ' 
        ' txtKodeBuku
        ' 
        txtKodeBuku.Location = New Point(183, 70)
        txtKodeBuku.MaxLength = 6
        txtKodeBuku.Name = "txtKodeBuku"
        txtKodeBuku.Size = New Size(150, 31)
        txtKodeBuku.TabIndex = 7
        ' 
        ' txtJudul
        ' 
        txtJudul.Location = New Point(183, 129)
        txtJudul.Name = "txtJudul"
        txtJudul.Size = New Size(150, 31)
        txtJudul.TabIndex = 8
        ' 
        ' txtNamaPeminjam
        ' 
        txtNamaPeminjam.Location = New Point(183, 241)
        txtNamaPeminjam.MaxLength = 100
        txtNamaPeminjam.Name = "txtNamaPeminjam"
        txtNamaPeminjam.Size = New Size(150, 31)
        txtNamaPeminjam.TabIndex = 9
        ' 
        ' txtLamaPinjam
        ' 
        txtLamaPinjam.Location = New Point(179, 296)
        txtLamaPinjam.MaxLength = 2
        txtLamaPinjam.Name = "txtLamaPinjam"
        txtLamaPinjam.Size = New Size(150, 31)
        txtLamaPinjam.TabIndex = 10
        ' 
        ' cboKategori
        ' 
        cboKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cboKategori.FormattingEnabled = True
        cboKategori.Items.AddRange(New Object() {"Fiksi ", "Nonfiksi ", "Referensi", "Majalah"})
        cboKategori.Location = New Point(183, 183)
        cboKategori.Name = "cboKategori"
        cboKategori.Size = New Size(182, 33)
        cboKategori.TabIndex = 11
        ' 
        ' btnPinjam
        ' 
        btnPinjam.Location = New Point(395, 250)
        btnPinjam.Name = "btnPinjam"
        btnPinjam.Size = New Size(112, 34)
        btnPinjam.TabIndex = 12
        btnPinjam.Text = "Pinjam"
        btnPinjam.UseVisualStyleBackColor = True
        ' 
        ' btnBersihkan
        ' 
        btnBersihkan.CausesValidation = False
        btnBersihkan.Location = New Point(575, 250)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(112, 34)
        btnBersihkan.TabIndex = 13
        btnBersihkan.Text = "Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = True
        ' 
        ' btnEkspor
        ' 
        btnEkspor.CausesValidation = False
        btnEkspor.Location = New Point(481, 319)
        btnEkspor.Name = "btnEkspor"
        btnEkspor.Size = New Size(112, 34)
        btnEkspor.TabIndex = 14
        btnEkspor.Text = "Ekspor ke CSV"
        btnEkspor.UseVisualStyleBackColor = True
        ' 
        ' lstPeminjaman
        ' 
        lstPeminjaman.FormattingEnabled = True
        lstPeminjaman.HorizontalScrollbar = True
        lstPeminjaman.IntegralHeight = False
        lstPeminjaman.Location = New Point(469, 81)
        lstPeminjaman.Name = "lstPeminjaman"
        lstPeminjaman.Size = New Size(259, 144)
        lstPeminjaman.TabIndex = 15
        ' 
        ' errPinjam
        ' 
        errPinjam.ContainerControl = Me
        ' 
        ' FrmPeminjaman
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 488)
        Controls.Add(lstPeminjaman)
        Controls.Add(btnEkspor)
        Controls.Add(btnBersihkan)
        Controls.Add(btnPinjam)
        Controls.Add(cboKategori)
        Controls.Add(txtLamaPinjam)
        Controls.Add(txtNamaPeminjam)
        Controls.Add(txtJudul)
        Controls.Add(txtKodeBuku)
        Controls.Add(lblStatus)
        Controls.Add(lblLamaPinjam)
        Controls.Add(lblNamaPeminjam)
        Controls.Add(lblKategori)
        Controls.Add(lblJudul)
        Controls.Add(lblKodeBuku)
        Controls.Add(lblJudulForm)
        Name = "FrmPeminjaman"
        Text = "Form Peminjaman"
        CType(errPinjam, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudulForm As Label
    Friend WithEvents lblKodeBuku As Label
    Friend WithEvents lblJudul As Label
    Friend WithEvents lblKategori As Label
    Friend WithEvents lblNamaPeminjam As Label
    Friend WithEvents lblLamaPinjam As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents txtKodeBuku As TextBox
    Friend WithEvents txtJudul As TextBox
    Friend WithEvents txtNamaPeminjam As TextBox
    Friend WithEvents txtLamaPinjam As TextBox
    Friend WithEvents cboKategori As ComboBox
    Friend WithEvents btnPinjam As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents btnEkspor As Button
    Friend WithEvents lstPeminjaman As ListBox
    Friend WithEvents errPinjam As ErrorProvider

End Class
