Public Class Project2RecRemarks_Form
    Private Sub Project2RecRemarks_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        Project2_Get_ID()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnOkay_Click(sender As Object, e As EventArgs) Handles btnOkay.Click
        Select Case Project2_Trig
            Case 1 ' Finance
                Project2_AddRemarks("Pro2_Finance_Remarks")
            Case 2 ' Logistics
                Project2_AddRemarks("Pro2_Logistics_Remarks")
        End Select
    End Sub
End Class