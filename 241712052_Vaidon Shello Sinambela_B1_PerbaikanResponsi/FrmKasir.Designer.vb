Partial Class FrmKasir
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.lblLayanan = New System.Windows.Forms.Label()
        Me.cboLayanan = New System.Windows.Forms.ComboBox()
        Me.btnTambah = New System.Windows.Forms.Button()
        Me.btnBaru = New System.Windows.Forms.Button()
        Me.lblJumlah = New System.Windows.Forms.Label()
        Me.txtJumlah = New System.Windows.Forms.TextBox()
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
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.Location = New System.Drawing.Point(20, 12)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(120, 21)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "Kasir Fotokopi"
        '
        'lblLayanan
        '
        Me.lblLayanan.AutoSize = True
        Me.lblLayanan.Location = New System.Drawing.Point(20, 58)
        Me.lblLayanan.Name = "lblLayanan"
        Me.lblLayanan.Size = New System.Drawing.Size(51, 15)
        Me.lblLayanan.TabIndex = 1
        Me.lblLayanan.Text = "Layanan"
        '
        'cboLayanan
        '
        Me.cboLayanan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboLayanan.FormattingEnabled = True
        Me.cboLayanan.Location = New System.Drawing.Point(130, 55)
        Me.cboLayanan.Name = "cboLayanan"
        Me.cboLayanan.Size = New System.Drawing.Size(200, 23)
        Me.cboLayanan.TabIndex = 2
        '
        'btnTambah
        '
        Me.btnTambah.Location = New System.Drawing.Point(390, 53)
        Me.btnTambah.Name = "btnTambah"
        Me.btnTambah.Size = New System.Drawing.Size(90, 27)
        Me.btnTambah.TabIndex = 4
        Me.btnTambah.Text = "Tambah"
        Me.btnTambah.UseVisualStyleBackColor = True
        '
        'btnBaru
        '
        Me.btnBaru.Location = New System.Drawing.Point(490, 53)
        Me.btnBaru.Name = "btnBaru"
        Me.btnBaru.Size = New System.Drawing.Size(110, 27)
        Me.btnBaru.TabIndex = 5
        Me.btnBaru.Text = "Transaksi Baru"
        Me.btnBaru.UseVisualStyleBackColor = True
        '
        'lblJumlah
        '
        Me.lblJumlah.AutoSize = True
        Me.lblJumlah.Location = New System.Drawing.Point(20, 93)
        Me.lblJumlah.Name = "lblJumlah"
        Me.lblJumlah.Size = New System.Drawing.Size(91, 15)
        Me.lblJumlah.TabIndex = 6
        Me.lblJumlah.Text = "Jumlah (lembar)"
        '
        'txtJumlah
        '
        Me.txtJumlah.Location = New System.Drawing.Point(130, 90)
        Me.txtJumlah.Name = "txtJumlah"
        Me.txtJumlah.Size = New System.Drawing.Size(80, 23)
        Me.txtJumlah.TabIndex = 3
        '
        'dgvPesanan
        '
        Me.dgvPesanan.AllowUserToAddRows = False
        Me.dgvPesanan.AllowUserToDeleteRows = False
        Me.dgvPesanan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPesanan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPesanan.Location = New System.Drawing.Point(20, 125)
        Me.dgvPesanan.Name = "dgvPesanan"
        Me.dgvPesanan.ReadOnly = True
        Me.dgvPesanan.RowHeadersVisible = False
        Me.dgvPesanan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPesanan.Size = New System.Drawing.Size(580, 230)
        Me.dgvPesanan.TabIndex = 7
        '
        'lblTotalBayar
        '
        Me.lblTotalBayar.AutoSize = True
        Me.lblTotalBayar.Location = New System.Drawing.Point(330, 374)
        Me.lblTotalBayar.Name = "lblTotalBayar"
        Me.lblTotalBayar.Size = New System.Drawing.Size(66, 15)
        Me.lblTotalBayar.TabIndex = 8
        Me.lblTotalBayar.Text = "Total Bayar"
        '
        'lblTotal
        '
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotal.Location = New System.Drawing.Point(450, 370)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(150, 23)
        Me.lblTotal.TabIndex = 9
        Me.lblTotal.Text = "Rp 0"
        Me.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'errInput
        '
        Me.errInput.ContainerControl = Me
        '
        'bsPesanan
        '
        '
        'FrmKasir
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(620, 410)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.lblTotalBayar)
        Me.Controls.Add(Me.dgvPesanan)
        Me.Controls.Add(Me.txtJumlah)
        Me.Controls.Add(Me.lblJumlah)
        Me.Controls.Add(Me.btnBaru)
        Me.Controls.Add(Me.btnTambah)
        Me.Controls.Add(Me.cboLayanan)
        Me.Controls.Add(Me.lblLayanan)
        Me.Controls.Add(Me.lblJudul)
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
    Friend WithEvents btnTambah As System.Windows.Forms.Button
    Friend WithEvents btnBaru As System.Windows.Forms.Button
    Friend WithEvents lblJumlah As System.Windows.Forms.Label
    Friend WithEvents txtJumlah As System.Windows.Forms.TextBox
    Friend WithEvents dgvPesanan As System.Windows.Forms.DataGridView
    Friend WithEvents lblTotalBayar As System.Windows.Forms.Label
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents errInput As System.Windows.Forms.ErrorProvider
    Friend WithEvents bsPesanan As System.Windows.Forms.BindingSource

End Class
