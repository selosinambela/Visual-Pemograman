<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        lblJudul = New Label()
        lblJudulkecil = New Label()
        pnlTimer = New Panel()
        lblKeterangan = New Label()
        lblSisa = New Label()
        lblTahap = New Label()
        btnMulai = New Button()
        btnUlangi = New Button()
        btnRingkas = New Button()
        chkTeratas = New CheckBox()
        lblDurasi = New Label()
        lblMenit = New Label()
        nudMenit = New NumericUpDown()
        lblDetik = New Label()
        nudDetik = New NumericUpDown()
        chkBunyi = New CheckBox()
        lblShortcut = New Label()
        lblStatus = New Label()
        pnlTimer.SuspendLayout()
        CType(nudMenit, ComponentModel.ISupportInitialize).BeginInit()
        CType(nudDetik, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.Location = New Point(29, 35)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(265, 38)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Asisten Presenstasi"
        ' 
        ' lblJudulkecil
        ' 
        lblJudulkecil.AutoSize = True
        lblJudulkecil.Location = New Point(34, 84)
        lblJudulkecil.Name = "lblJudulkecil"
        lblJudulkecil.Size = New Size(354, 25)
        lblJudulkecil.TabIndex = 1
        lblJudulkecil.Text = "Jaga Durasi tanpa meninggalkan slide anda"
        ' 
        ' pnlTimer
        ' 
        pnlTimer.BackColor = SystemColors.WindowFrame
        pnlTimer.Controls.Add(lblKeterangan)
        pnlTimer.Controls.Add(lblSisa)
        pnlTimer.Controls.Add(lblTahap)
        pnlTimer.Location = New Point(39, 128)
        pnlTimer.Name = "pnlTimer"
        pnlTimer.Size = New Size(530, 279)
        pnlTimer.TabIndex = 2
        ' 
        ' lblKeterangan
        ' 
        lblKeterangan.AutoSize = True
        lblKeterangan.ForeColor = SystemColors.ControlLightLight
        lblKeterangan.Location = New Point(116, 210)
        lblKeterangan.Name = "lblKeterangan"
        lblKeterangan.Size = New Size(315, 25)
        lblKeterangan.TabIndex = 2
        lblKeterangan.Text = "Atur durasi lalu mulai ketika anda siap."
        ' 
        ' lblSisa
        ' 
        lblSisa.AutoSize = True
        lblSisa.Font = New Font("Segoe UI Semibold", 45.0F, FontStyle.Bold)
        lblSisa.ForeColor = SystemColors.ControlLightLight
        lblSisa.Location = New Point(138, 70)
        lblSisa.Name = "lblSisa"
        lblSisa.Size = New Size(272, 120)
        lblSisa.TabIndex = 1
        lblSisa.Text = "05:00"
        ' 
        ' lblTahap
        ' 
        lblTahap.AutoSize = True
        lblTahap.ForeColor = Color.White
        lblTahap.Location = New Point(206, 21)
        lblTahap.Name = "lblTahap"
        lblTahap.Size = New Size(131, 25)
        lblTahap.TabIndex = 0
        lblTahap.Text = "Siap presentasi"
        ' 
        ' btnMulai
        ' 
        btnMulai.BackColor = SystemColors.ActiveCaption
        btnMulai.Location = New Point(39, 435)
        btnMulai.Name = "btnMulai"
        btnMulai.Size = New Size(240, 46)
        btnMulai.TabIndex = 3
        btnMulai.Text = "Mulai Presentasi"
        btnMulai.UseVisualStyleBackColor = False
        ' 
        ' btnUlangi
        ' 
        btnUlangi.Location = New Point(327, 435)
        btnUlangi.Name = "btnUlangi"
        btnUlangi.Size = New Size(112, 46)
        btnUlangi.TabIndex = 4
        btnUlangi.Text = "Ulangi"
        btnUlangi.UseVisualStyleBackColor = True
        ' 
        ' btnRingkas
        ' 
        btnRingkas.Location = New Point(463, 435)
        btnRingkas.Name = "btnRingkas"
        btnRingkas.Size = New Size(138, 46)
        btnRingkas.TabIndex = 5
        btnRingkas.Text = "Mode Ringkas"
        btnRingkas.UseVisualStyleBackColor = True
        ' 
        ' chkTeratas
        ' 
        chkTeratas.AutoSize = True
        chkTeratas.Location = New Point(43, 499)
        chkTeratas.Name = "chkTeratas"
        chkTeratas.Size = New Size(227, 29)
        chkTeratas.TabIndex = 6
        chkTeratas.Text = "Tetap diatas aplikasi lain"
        chkTeratas.UseVisualStyleBackColor = True
        ' 
        ' lblDurasi
        ' 
        lblDurasi.AutoSize = True
        lblDurasi.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDurasi.Location = New Point(39, 566)
        lblDurasi.Name = "lblDurasi"
        lblDurasi.Size = New Size(201, 32)
        lblDurasi.TabIndex = 7
        lblDurasi.Text = "Durasi Presentasi"
        ' 
        ' lblMenit
        ' 
        lblMenit.AutoSize = True
        lblMenit.Location = New Point(43, 614)
        lblMenit.Name = "lblMenit"
        lblMenit.Size = New Size(57, 25)
        lblMenit.TabIndex = 8
        lblMenit.Text = "Menit"
        ' 
        ' nudMenit
        ' 
        nudMenit.Location = New Point(106, 612)
        nudMenit.Name = "nudMenit"
        nudMenit.Size = New Size(90, 31)
        nudMenit.TabIndex = 9
        ' 
        ' lblDetik
        ' 
        lblDetik.AutoSize = True
        lblDetik.Location = New Point(222, 614)
        lblDetik.Name = "lblDetik"
        lblDetik.Size = New Size(53, 25)
        lblDetik.TabIndex = 10
        lblDetik.Text = "Detik"
        ' 
        ' nudDetik
        ' 
        nudDetik.Location = New Point(288, 612)
        nudDetik.Name = "nudDetik"
        nudDetik.Size = New Size(75, 31)
        nudDetik.TabIndex = 11
        ' 
        ' chkBunyi
        ' 
        chkBunyi.AutoSize = True
        chkBunyi.Location = New Point(418, 613)
        chkBunyi.Name = "chkBunyi"
        chkBunyi.Size = New Size(174, 29)
        chkBunyi.TabIndex = 12
        chkBunyi.Text = "Bunyi saat selesai"
        chkBunyi.UseVisualStyleBackColor = True
        ' 
        ' lblShortcut
        ' 
        lblShortcut.AutoSize = True
        lblShortcut.Font = New Font("Segoe UI", 8.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblShortcut.Location = New Point(43, 683)
        lblShortcut.Name = "lblShortcut"
        lblShortcut.Size = New Size(372, 42)
        lblShortcut.TabIndex = 13
        lblShortcut.Text = "Ctrl+Alt+F9: Mulai/jeda" & vbCrLf & "Ctrl+Alt+F10: ulangi. Tombol tetap dapat digunakan." & vbCrLf
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Segoe UI", 8.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblStatus.Location = New Point(44, 763)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(475, 21)
        lblStatus.TabIndex = 14
        lblStatus.Text = "Timer siap. Aktifkan tetap di atas agar terlihat saat berganti aplikasi."
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(625, 927)
        Controls.Add(lblStatus)
        Controls.Add(lblShortcut)
        Controls.Add(chkBunyi)
        Controls.Add(nudDetik)
        Controls.Add(lblDetik)
        Controls.Add(nudMenit)
        Controls.Add(lblMenit)
        Controls.Add(lblDurasi)
        Controls.Add(chkTeratas)
        Controls.Add(btnRingkas)
        Controls.Add(btnUlangi)
        Controls.Add(btnMulai)
        Controls.Add(pnlTimer)
        Controls.Add(lblJudulkecil)
        Controls.Add(lblJudul)
        Name = "Form1"
        Text = "Form1"
        pnlTimer.ResumeLayout(False)
        pnlTimer.PerformLayout()
        CType(nudMenit, ComponentModel.ISupportInitialize).EndInit()
        CType(nudDetik, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblJudulkecil As Label
    Friend WithEvents pnlTimer As Panel
    Friend WithEvents lblSisa As Label
    Friend WithEvents lblTahap As Label
    Friend WithEvents lblKeterangan As Label
    Friend WithEvents btnMulai As Button
    Friend WithEvents btnUlangi As Button
    Friend WithEvents btnRingkas As Button
    Friend WithEvents chkTeratas As CheckBox
    Friend WithEvents lblDurasi As Label
    Friend WithEvents lblMenit As Label
    Friend WithEvents nudMenit As NumericUpDown
    Friend WithEvents lblDetik As Label
    Friend WithEvents nudDetik As NumericUpDown
    Friend WithEvents chkBunyi As CheckBox
    Friend WithEvents lblShortcut As Label
    Friend WithEvents lblStatus As Label

End Class
