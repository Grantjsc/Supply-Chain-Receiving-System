Public Class AddUser_Form
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If String.IsNullOrEmpty(txtFirstName.Text) Then
            MsgBox("Please enter the first name!", MsgBoxStyle.Critical)
            txtFirstName.Focus()

        ElseIf String.IsNullOrEmpty(txtLastName.Text) Then
            MsgBox("Please enter the last name!", MsgBoxStyle.Critical)
            txtLastName.Focus()

        ElseIf String.IsNullOrEmpty(txtLFEmail.Text) Then
            MsgBox("Please enter the Littelfuse email address!", MsgBoxStyle.Critical)
            txtLFEmail.Focus()

        ElseIf String.IsNullOrEmpty(txtManagersEmail.Text) Then
            MsgBox("Please enter the Managers Littelfuse email address!", MsgBoxStyle.Critical)
            txtManagersEmail.Focus()

        ElseIf String.IsNullOrEmpty(cboDepartments.Text) Then
            MsgBox("Please enter the department!", MsgBoxStyle.Critical)
            cboDepartments.Focus()

        Else

            Check_UserName_Duplicate()

        End If
    End Sub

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

    Private Sub cboDepartments_MouseClick(sender As Object, e As MouseEventArgs) Handles cboDepartments.MouseClick
        cboDepartments.Items.Clear()
        Get_Deparment_AddUser()
    End Sub
End Class