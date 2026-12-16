<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmKasir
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
        lblJudul = New Label()
        lblLayanan = New Label()
        lblJumlah = New Label()
        cboLayanan = New ComboBox()
        txtJumlah = New TextBox()
        btnTambah = New Button()
        btnBaru = New Button()
        lblTotalbayar = New Label()
        lblTotal = New Label()
        dgvPesanan = New DataGridView()
        colLayanan = New DataGridViewTextBoxColumn()
        colJumlah = New DataGridViewTextBoxColumn()
        colHargaSatuan = New DataGridViewTextBoxColumn()
        colDiskon = New DataGridViewTextBoxColumn()
        colSubtotal = New DataGridViewTextBoxColumn()
        errInput = New ErrorProvider(components)
        CType(dgvPesanan, ComponentModel.ISupportInitialize).BeginInit()
        CType(errInput, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.Location = New Point(12, 9)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(161, 30)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Kasir Fotokopi"
        ' 
        ' lblLayanan
        ' 
        lblLayanan.AutoSize = True
        lblLayanan.Location = New Point(12, 63)
        lblLayanan.Name = "lblLayanan"
        lblLayanan.Size = New Size(76, 25)
        lblLayanan.TabIndex = 1
        lblLayanan.Text = "Layanan"
        ' 
        ' lblJumlah
        ' 
        lblJumlah.AutoSize = True
        lblJumlah.Location = New Point(12, 114)
        lblJumlah.Name = "lblJumlah"
        lblJumlah.Size = New Size(137, 25)
        lblJumlah.TabIndex = 2
        lblJumlah.Text = "Jumlah (lembar)"
        ' 
        ' cboLayanan
        ' 
        cboLayanan.FormattingEnabled = True
        cboLayanan.Location = New Point(124, 60)
        cboLayanan.Name = "cboLayanan"
        cboLayanan.Size = New Size(330, 33)
        cboLayanan.TabIndex = 3
        ' 
        ' txtJumlah
        ' 
        txtJumlah.Location = New Point(168, 111)
        txtJumlah.Name = "txtJumlah"
        txtJumlah.Size = New Size(150, 31)
        txtJumlah.TabIndex = 4
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(502, 59)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(112, 34)
        btnTambah.TabIndex = 5
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnBaru
        ' 
        btnBaru.Location = New Point(637, 58)
        btnBaru.Name = "btnBaru"
        btnBaru.Size = New Size(141, 34)
        btnBaru.TabIndex = 6
        btnBaru.Text = "Transaksi Baru"
        btnBaru.UseVisualStyleBackColor = True
        ' 
        ' lblTotalbayar
        ' 
        lblTotalbayar.AutoSize = True
        lblTotalbayar.Location = New Point(681, 594)
        lblTotalbayar.Name = "lblTotalbayar"
        lblTotalbayar.Size = New Size(97, 25)
        lblTotalbayar.TabIndex = 7
        lblTotalbayar.Text = "Total Bayar"
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotal.Location = New Point(916, 594)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(55, 25)
        lblTotal.TabIndex = 8
        lblTotal.Text = "Rp. 0"
        ' 
        ' dgvPesanan
        ' 
        dgvPesanan.AllowUserToAddRows = False
        dgvPesanan.AllowUserToDeleteRows = False
        dgvPesanan.AllowUserToOrderColumns = True
        dgvPesanan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPesanan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPesanan.Columns.AddRange(New DataGridViewColumn() {colLayanan, colJumlah, colHargaSatuan, colDiskon, colSubtotal})
        dgvPesanan.Location = New Point(12, 161)
        dgvPesanan.MultiSelect = False
        dgvPesanan.Name = "dgvPesanan"
        dgvPesanan.ReadOnly = True
        dgvPesanan.RowHeadersWidth = 62
        dgvPesanan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPesanan.Size = New Size(959, 403)
        dgvPesanan.TabIndex = 9
        ' 
        ' colLayanan
        ' 
        colLayanan.HeaderText = "Layanan"
        colLayanan.MinimumWidth = 8
        colLayanan.Name = "colLayanan"
        colLayanan.ReadOnly = True
        ' 
        ' colJumlah
        ' 
        colJumlah.HeaderText = "Jumlah"
        colJumlah.MinimumWidth = 8
        colJumlah.Name = "colJumlah"
        colJumlah.ReadOnly = True
        ' 
        ' colHargaSatuan
        ' 
        colHargaSatuan.HeaderText = "Harga Satuan"
        colHargaSatuan.MinimumWidth = 8
        colHargaSatuan.Name = "colHargaSatuan"
        colHargaSatuan.ReadOnly = True
        ' 
        ' colDiskon
        ' 
        colDiskon.HeaderText = "Diskon"
        colDiskon.MinimumWidth = 8
        colDiskon.Name = "colDiskon"
        colDiskon.ReadOnly = True
        ' 
        ' colSubtotal
        ' 
        colSubtotal.HeaderText = "Subtotal"
        colSubtotal.MinimumWidth = 8
        colSubtotal.Name = "colSubtotal"
        colSubtotal.ReadOnly = True
        ' 
        ' errInput
        ' 
        errInput.ContainerControl = Me
        ' 
        ' FrmKasir
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1048, 648)
        Controls.Add(dgvPesanan)
        Controls.Add(lblTotal)
        Controls.Add(lblTotalbayar)
        Controls.Add(btnBaru)
        Controls.Add(btnTambah)
        Controls.Add(txtJumlah)
        Controls.Add(cboLayanan)
        Controls.Add(lblJumlah)
        Controls.Add(lblLayanan)
        Controls.Add(lblJudul)
        Name = "FrmKasir"
        Text = "Kasir Fotokopi"
        CType(dgvPesanan, ComponentModel.ISupportInitialize).EndInit()
        CType(errInput, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblLayanan As Label
    Friend WithEvents lblJumlah As Label
    Friend WithEvents cboLayanan As ComboBox
    Friend WithEvents txtJumlah As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnBaru As Button
    Friend WithEvents lblTotalbayar As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents dgvPesanan As DataGridView
    Friend WithEvents colLayanan As DataGridViewTextBoxColumn
    Friend WithEvents colJumlah As DataGridViewTextBoxColumn
    Friend WithEvents colHargaSatuan As DataGridViewTextBoxColumn
    Friend WithEvents colDiskon As DataGridViewTextBoxColumn
    Friend WithEvents colSubtotal As DataGridViewTextBoxColumn
    Friend WithEvents errInput As ErrorProvider

End Class
