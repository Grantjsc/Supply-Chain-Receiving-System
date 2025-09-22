Public Class PhaseTwoReceiving_Form
    Private Sub PhaseTwoReceiving_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtPickupBy.Text = User
        Order_ID()
        Get_PhaseTwo_EndorseBy_Suggestion()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnReceive_Click(sender As Object, e As EventArgs) Handles btnReceive.Click
        If {txtEndorseBy.Text, cboStatus.Text}.Any(Function(s) String.IsNullOrWhiteSpace(s)) Then
            MsgBox("Please complete all required fields!", MsgBoxStyle.Critical)
        Else
            Order_Received()
            Highlight_MyOrder()
        End If
    End Sub

    Private Sub txtEndorseBy_Enter(sender As Object, e As EventArgs) Handles txtEndorseBy.Enter
        Get_PhaseTwo_EndorseBy_Suggestion()
    End Sub
End Class