Public Class Main_Form
    Private Sub btnDelivery_Click(sender As Object, e As EventArgs) Handles btnDelivery.Click
        Load_PhaseOne()
    End Sub

    Private Sub btnPickUp_Click(sender As Object, e As EventArgs) Handles btnPickUp.Click
        Load_PhaseTwo()
    End Sub

    Private Sub btnSAP_Click(sender As Object, e As EventArgs) Handles btnSAP.Click
        Load_PhaseThree()
    End Sub

    Private Sub btnBuyesRes_Click(sender As Object, e As EventArgs) Handles btnBuyesRes.Click
        Load_PhaseFour()
    End Sub

    Private Sub btnSummary_Click(sender As Object, e As EventArgs) Handles btnSummary.Click
        Load_Summary()
    End Sub

    Private Sub btnLogOff_Click(sender As Object, e As EventArgs) Handles btnLogOff.Click
        Me.Close()
        Load_LogInForm()
        AddUserToolStripMenuItem.Visible = False
    End Sub

    Private Sub btnDownload_Click(sender As Object, e As EventArgs) Handles btnDownload.Click
        Load_DownloadFile()
    End Sub

    Private Sub btnFinance_Click(sender As Object, e As EventArgs) Handles btnFinance.Click
        Project2_Form.Close()
        Project2_Trig = 1
        Load_Project2Form()
    End Sub

    Private Sub btnLogistics_Click(sender As Object, e As EventArgs) Handles btnLogistics.Click
        Project2_Form.Close()
        Project2_Trig = 2
        Load_Project2Form()
    End Sub

    Private Sub btnNoPO_Click(sender As Object, e As EventArgs) Handles btnNoPO.Click
        Load_NoPOForm()
    End Sub

    Private Sub AddUserToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddUserToolStripMenuItem.Click
        Load_AddUserForm()
    End Sub

    Private Sub AddSupplierToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddSupplierToolStripMenuItem.Click
        Load_AddSupplierForm()
    End Sub

    Private Sub DeliveryDataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeliveryDataToolStripMenuItem.Click
        Load_EditPhaseOneViewFOrm()
    End Sub
End Class