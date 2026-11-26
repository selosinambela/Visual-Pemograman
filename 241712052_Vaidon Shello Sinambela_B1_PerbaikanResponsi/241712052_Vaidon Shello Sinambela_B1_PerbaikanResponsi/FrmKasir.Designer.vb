<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmKasir
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.lblLayanan = New System.Windows.Forms.Label()
        Me.cboLayanan = New System.Windows.Forms.ComboBox()
        Me.lblJumlah = New System.Windows.Forms.Label()
        Me.txtJumlah = New System.Windows.Forms.TextBox()
        Me.btnTambah = New System.Windows.Forms.Button()
        Me.btnBaru = New System.Windows.Forms.Button()
        Me.dgvPesanan = New System.Windows.Forms.DataGridView()
        Me.lblTotalBayar = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.errInput = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.bsPesanan = New System.Windows.Forms.BindingSource(Me.components)
        CType(Me.dgvPesanan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.errInput, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.bsPesanan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblJudul
        '
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.Location = New System.Drawing.Point(247, 9)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(400, 58)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "Kasir Fotokopi"
        '
        'lblLayanan
        '
        Me.lblLayanan.Location = New System.Drawing.Point(12, 77)
        Me.lblLayanan.Name = "lblLayanan"
        Me.lblLayanan.Size = New System.Drawing.Size(92, 32)
        Me.lblLayanan.TabIndex = 1
        Me.lblLayanan.Text = "Layanan"
        '
        'cboLayanan
        '
        Me.cboLayanan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboLayanan.Location = New System.Drawing.Point(105, 73)
        Me.cboLayanan.Name = "cboLayanan"
        Me.cboLayanan.Size = New System.Drawing.Size(240, 36)
        Me.cboLayanan.TabIndex = 2
        '
        'lblJumlah
        '
        Me.lblJumlah.Location = New System.Drawing.Point(17, 119)
        Me.lblJumlah.Name = "lblJumlah"
        Me.lblJumlah.Size = New System.Drawing.Size(83, 30)
        Me.lblJumlah.TabIndex = 3
        Me.lblJumlah.Text = "Jumlah"
        '
        'txtJumlah
        '
        Me.txtJumlah.Location = New System.Drawing.Point(105, 115)
        Me.txtJumlah.Name = "txtJumlah"
        Me.txtJumlah.Size = New System.Drawing.Size(95, 34)
        Me.txtJumlah.TabIndex = 4
        '
        'btnTambah
        '
        Me.btnTambah.Location = New System.Drawing.Point(557, 70)
        Me.btnTambah.Name = "btnTambah"
        Me.btnTambah.Size = New System.Drawing.Size(90, 34)
        Me.btnTambah.TabIndex = 5
        Me.btnTambah.Text = "Tambah"
        '
        'btnBaru
        '
        Me.btnBaru.Location = New System.Drawing.Point(662, 70)
        Me.btnBaru.Name = "btnBaru"
        Me.btnBaru.Size = New System.Drawing.Size(130, 34)
        Me.btnBaru.TabIndex = 6
        Me.btnBaru.Text = "Transaksi Baru"
        '
        'dgvPesanan
        '
        Me.dgvPesanan.AllowUserToAddRows = False
        Me.dgvPesanan.AllowUserToDeleteRows = False
        Me.dgvPesanan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPesanan.BackgroundColor = System.Drawing.Color.DarkGray
        Me.dgvPesanan.ColumnHeadersHeight = 34
        Me.dgvPesanan.Location = New System.Drawing.Point(24, 186)
        Me.dgvPesanan.MultiSelect = False
        Me.dgvPesanan.Name = "dgvPesanan"
        Me.dgvPesanan.ReadOnly = True
        Me.dgvPesanan.RowHeadersVisible = False
        Me.dgvPesanan.RowHeadersWidth = 62
        Me.dgvPesanan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPesanan.Size = New System.Drawing.Size(768, 275)
        Me.dgvPesanan.TabIndex = 7
        '
        'lblTotalBayar
        '
        Me.lblTotalBayar.Location = New System.Drawing.Point(430, 480)
        Me.lblTotalBayar.Name = "lblTotalBayar"
        Me.lblTotalBayar.Size = New System.Drawing.Size(130, 30)
        Me.lblTotalBayar.TabIndex = 8
        Me.lblTotalBayar.Text = "Total Bayar"
        '
        'lblTotal
        '
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotal.Location = New System.Drawing.Point(565, 476)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(227, 40)
        Me.lblTotal.TabIndex = 9
        Me.lblTotal.Text = "Rp 0"
        Me.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'errInput
        '
        Me.errInput.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.errInput.ContainerControl = Me
        '
        'FrmKasir
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 28.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(820, 554)
        Me.Controls.Add(Me.lblJudul)
        Me.Controls.Add(Me.lblLayanan)
        Me.Controls.Add(Me.cboLayanan)
        Me.Controls.Add(Me.lblJumlah)
        Me.Controls.Add(Me.txtJumlah)
        Me.Controls.Add(Me.btnTambah)
        Me.Controls.Add(Me.btnBaru)
        Me.Controls.Add(Me.dgvPesanan)
        Me.Controls.Add(Me.lblTotalBayar)
        Me.Controls.Add(Me.lblTotal)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "FrmKasir"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Kasir Fotokopi"
        CType(Me.dgvPesanan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.errInput, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.bsPesanan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblLayanan As System.Windows.Forms.Label
    Friend WithEvents cboLayanan As System.Windows.Forms.ComboBox
    Friend WithEvents lblJumlah As System.Windows.Forms.Label
    Friend WithEvents txtJumlah As System.Windows.Forms.TextBox
    Friend WithEvents btnTambah As System.Windows.Forms.Button
    Friend WithEvents btnBaru As System.Windows.Forms.Button
    Friend WithEvents dgvPesanan As System.Windows.Forms.DataGridView
    Friend WithEvents lblTotalBayar As System.Windows.Forms.Label
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents colLayanan As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colJumlah As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colHarga As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colDiskon As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colSubtotal As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents errInput As System.Windows.Forms.ErrorProvider
    Friend WithEvents bsPesanan As System.Windows.Forms.BindingSource
End Class
