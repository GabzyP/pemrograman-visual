Public Class FrmKasir
    Private ReadOnly daftarPesanan As New List(Of Pesanan)
    Private ReadOnly bsPesanan As New BindingSource()

    Private Sub FrmKasir_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each layanan As String In NamaLayanan
            cboLayanan.Items.Add(layanan)
        Next

        cboLayanan.DropDownStyle = ComboBoxStyle.DropDownList
        cboLayanan.SelectedIndex = -1
        colLayanan.DataPropertyName = NameOf(Pesanan.Layanan)
        colJumlah.DataPropertyName = NameOf(Pesanan.Jumlah)
        colHargaSatuan.DataPropertyName = NameOf(Pesanan.Harga)
        colDiskon.DataPropertyName = NameOf(Pesanan.Diskon)
        colSubtotal.DataPropertyName = NameOf(Pesanan.Subtotal)

        For Each kolom As DataGridViewColumn In {colHargaSatuan, colDiskon, colSubtotal}
            kolom.DefaultCellStyle.Format = "N0"
            kolom.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Next

        bsPesanan.DataSource = daftarPesanan
        dgvPesanan.AutoGenerateColumns = False
        dgvPesanan.DataSource = bsPesanan
        lblTotal.Text = "Rp 0"
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Try
            errInput.Clear()

            Dim inputValid As Boolean = True
            If cboLayanan.SelectedIndex = -1 Then
                errInput.SetError(cboLayanan, "Pilih layanan dhulu")
                inputValid = False
            End If

            Dim jumlah As Integer
            If Not Integer.TryParse(txtJumlah.Text, jumlah) OrElse jumlah < 1 OrElse jumlah > 1000 Then
                errInput.SetError(txtJumlah, "Masukkan jumlah antara 1 sampai 1000")
                inputValid = False
            End If

            If Not inputValid Then
                Return
            End If

            Dim layananDipilih As String = cboLayanan.SelectedItem.ToString()
            Dim pesananAda As Pesanan = Nothing
            For Each pesanan As Pesanan In daftarPesanan
                If pesanan.Layanan = layananDipilih Then
                    pesananAda = pesanan
                    Exit For
                End If
            Next

            Dim jumlahBaru As Integer = jumlah
            If pesananAda IsNot Nothing Then
                jumlahBaru += pesananAda.Jumlah
                If jumlahBaru > 1000 Then
                    errInput.SetError(txtJumlah, "Jumlah gabungan untuk layanan ga boleh lebih dari 1000")
                    Return
                End If
            End If

            Dim harga As Decimal = ModTarif.HargaSatuan(layananDipilih)
            Dim nilaiKotor As Decimal = harga * jumlahBaru
            Dim diskon As Decimal = If(jumlahBaru >= 100, nilaiKotor * 0.1D, 0D)
            Dim subtotal As Decimal = nilaiKotor - diskon

            If pesananAda Is Nothing Then
                daftarPesanan.Add(New Pesanan With {
                    .Layanan = layananDipilih,
                    .Jumlah = jumlahBaru,
                    .Harga = harga,
                    .Diskon = diskon,
                    .Subtotal = subtotal
                })
            Else
                pesananAda.Jumlah = jumlahBaru
                pesananAda.Harga = harga
                pesananAda.Diskon = diskon
                pesananAda.Subtotal = subtotal
            End If

            bsPesanan.ResetBindings(False)

            Dim totalBayar As Decimal = 0D
            For Each pesanan As Pesanan In daftarPesanan
                totalBayar += pesanan.Subtotal
            Next
            lblTotal.Text = "Rp " & totalBayar.ToString("N0", Globalization.CultureInfo.GetCultureInfo("id-ID"))

            cboLayanan.SelectedIndex = -1
            txtJumlah.Clear()
            errInput.Clear()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        Dim jawaban As DialogResult = MessageBox.Show(
            "Hapus semua pesanan dan mulai transaksi baru?", "Transaksi Baru",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If jawaban = DialogResult.Yes Then
            daftarPesanan.Clear()
            bsPesanan.ResetBindings(False)
            lblTotal.Text = "Rp 0"
            cboLayanan.SelectedIndex = -1
            txtJumlah.Clear()
            errInput.Clear()
        End If
    End Sub
End Class
