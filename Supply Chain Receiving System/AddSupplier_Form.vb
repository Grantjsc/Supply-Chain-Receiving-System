Public Class AddSupplier_Form
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Main_Form.btnDelivery.Enabled = True
        Main_Form.btnPickUp.Enabled = True
        Main_Form.btnSAP.Enabled = True
        Main_Form.btnBuyesRes.Enabled = True
        Main_Form.btnSummary.Enabled = True
        Main_Form.btnDownload.Enabled = True
        Main_Form.btnFinance.Enabled = True
        Main_Form.btnLogistics.Enabled = True
        Main_Form.btnNoPO.Enabled = True
        Me.Close()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If String.IsNullOrEmpty(txtSupplierName.Text) Then
            MsgBox("Please enter the supplier name!", MsgBoxStyle.Critical)
        Else
            Save_NewSupplier()
        End If
    End Sub

    Private Sub txtVcode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtVcode.KeyPress
        Dim allowedChars As String = "0123456789"

        If Not Char.IsControl(e.KeyChar) AndAlso Not allowedChars.Contains(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub
End Class