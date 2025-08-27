Public Class EditPhaseOne_Form
    Private Sub EditPhaseOne_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        Get_EditData_Supplier_Suggestion()
        Get_EditData_Email_Suggestion()

        cboDeliveryType.SelectedItem = Edit_P1_DelType
        cboSupplier.Text = Edit_P1_Supplier
        cboCategory.SelectedItem = Edit_P1_Category
        txtDocPO.Text = Edit_P1_DocPO
        txtInvoiceNum.Text = Edit_P1_InvoiceNum
        txtDRnumber.Text = Edit_P1_DRnum
        txtPEZA.Text = Edit_P1_PEZA
        cboOrigin.SelectedItem = Edit_P1_Origin

        txtAWB.Text = Edit_P1_AWBBL
        txtRecEmail.Text = Edit_P1_ReceiverEmail
        txtDepartment.Text = Edit_Department
        txtReceivedBy.Text = Edit_P1_ReceivedBy
        txtEnteredBy.Text = Edit_P1_EnteredBy
        txtRemarks.Text = Edit_P1_Remarks

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()

        cboDeliveryType.Text = Nothing
        cboSupplier.Clear()
        cboCategory.Text = Nothing
        txtDocPO.Clear()
        txtInvoiceNum.Clear()
        txtDRnumber.Clear()
        txtPEZA.Clear()
        cboOrigin.Text = Nothing

        txtAWB.Clear()
        txtRecEmail.Clear()
        txtDepartment.Clear()
        txtReceivedBy.Clear()
        txtEnteredBy.Clear()
        txtRemarks.Clear()

    End Sub

    Private Sub cboDeliveryType_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboDeliveryType.SelectedValueChanged
        Select Case cboDeliveryType.Text
            Case "SERVICES/AFE"
                MsgBox("This delivery type is still in progress (software development). Kindly select another delivery option.", MsgBoxStyle.Critical)
                cboDeliveryType.Text = Nothing

            Case "RETURN/REPLACEMENT"
                MsgBox("This delivery type is still in progress (software development). Kindly select another delivery option.", MsgBoxStyle.Critical)
                cboDeliveryType.Text = Nothing

            Case "Sample"
                MsgBox("This delivery type is still in progress (software development). Kindly select another delivery option.", MsgBoxStyle.Critical)
                cboDeliveryType.Text = Nothing

            Case "Pick-up"
                MsgBox("This delivery type is still in progress (software development). Kindly select another delivery option.", MsgBoxStyle.Critical)
                cboDeliveryType.Text = Nothing
        End Select
    End Sub

    Private Sub cboSupplier_Enter(sender As Object, e As EventArgs) Handles cboSupplier.Enter
        Get_EditData_Supplier_Suggestion()
    End Sub

    Private Sub txtRecEmail_Enter(sender As Object, e As EventArgs) Handles txtRecEmail.Enter
        Get_EditData_Supplier_Suggestion()
    End Sub

    Private Sub txtRecEmail_KeyUp(sender As Object, e As KeyEventArgs) Handles txtRecEmail.KeyUp
        If e.KeyCode = Keys.Enter Then
            geDept_EditPhaseOne_Form()
        End If
    End Sub

    Private Sub txtRecEmail_TextChanged(sender As Object, e As EventArgs) Handles txtRecEmail.TextChanged
        If String.IsNullOrEmpty(txtRecEmail.Text) Then
            txtDepartment.Clear()
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrEmpty(cboDeliveryType.Text) Then
            MsgBox("Please select a delivery type!", MsgBoxStyle.Critical)
            cboDeliveryType.Focus()

        ElseIf String.IsNullOrEmpty(cboSupplier.Text) Then
            MsgBox("Please enter a supplier!", MsgBoxStyle.Critical)
            cboSupplier.Focus()

        ElseIf String.IsNullOrEmpty(cboCategory.Text) Then
            MsgBox("Please select a category!", MsgBoxStyle.Critical)
            cboCategory.Focus()

        ElseIf String.IsNullOrEmpty(txtReceivedBy.Text) Then
            MsgBox("Please enter who received the document/item!", MsgBoxStyle.Critical)
            txtReceivedBy.Focus()

        ElseIf String.IsNullOrEmpty(txtEnteredBy.Text) Then
            MsgBox("Please enter who enter the delivery data entry!", MsgBoxStyle.Critical)
            txtEnteredBy.Focus()

        Else
            If String.IsNullOrEmpty(txtDepartment.Text) Then
                MsgBox("Please press the Enter key after entering the receiver's email.", MsgBoxStyle.Critical)
            Else

                If cboOrigin.Text = "Imported" And String.IsNullOrEmpty(txtAWB.Text) Then
                    MsgBox("Please enter the AWB/BL!", MsgBoxStyle.Critical)
                    txtAWB.Focus()

                    'ElseIf cboOrigin.Text = "Local" And String.IsNullOrEmpty(txtDRnumber.Text) Then
                    '    MsgBox("Please enter the DR numver!", MsgBoxStyle.Critical)
                    '    txtDRnumber.Focus()

                ElseIf cboOrigin.Text = "Local" And String.IsNullOrEmpty(txtDRnumber.Text) And String.IsNullOrEmpty(txtInvoiceNum.Text) Then
                    MsgBox("Invoice or DR fields cannot be empty.", MsgBoxStyle.Critical)

                ElseIf cboOrigin.Text = "Local" And String.IsNullOrEmpty(txtInvoiceNum.Text) Then

                    EditPhaseOne_Edit_done()

                ElseIf cboOrigin.Text = "Local" And String.IsNullOrEmpty(txtDRnumber.Text) Then

                    EditPhaseOne_Edit_done()
                Else

                    EditPhaseOne_Edit_done()

                End If

            End If
        End If

    End Sub

End Class