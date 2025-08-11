Public Class NoPO_Insert_Form
    Private Sub NoPO_Insert_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        NoPO_ID()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnOkay_Click(sender As Object, e As EventArgs) Handles btnOkay.Click
        If String.IsNullOrEmpty(txtPOnum.Text) Then
            MsgBox("Please enter P.O number!", MsgBoxStyle.Critical)
        Else
            Dim result As DialogResult = MessageBox.Show("Is this the correct P.O number?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                UpdateData_Without_PO()
            End If

        End If
    End Sub
End Class