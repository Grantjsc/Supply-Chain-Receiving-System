Public Class Project2Receiving_Form
    Private Sub Project2Receiving_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        Project2_Get_ID()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnReceive_Click(sender As Object, e As EventArgs) Handles btnReceive.Click
        Select Case Project2_Trig
            Case 1 ' Finance
                Project2_Received("Pro2_Finance_RecDate", "Pro2_Finance_Total_Hrs", "Pro2_Finance_Status")
            Case 2 ' Logistics
                Project2_Received("Pro2_Logistics_RecDate", "Pro2_Logistics_Total_Hrs", "Pro2_Logistics_Status")
        End Select
    End Sub
End Class