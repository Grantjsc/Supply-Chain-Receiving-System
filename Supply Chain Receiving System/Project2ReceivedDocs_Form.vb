Public Class Project2ReceivedDocs_Form
    Private Sub Project2ReceivedDocs_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Select Case Project2_Trig
            Case 1 ' 1 = Finance
                Show_Project2_RcvdDocs("Pro2_Finance_Indicator", "Pro2_Finance_Status", "Pro2_Finance_RecDate")

            Case 2 ' 2 = Logistics
                Show_Project2_RcvdDocs("Pro2_Logistics_Indicator", "Pro2_Logistics_Status", "Pro2_Logistics_RecDate")
        End Select

        dtpStartDate.Value = Date.Now
        dtpEndDate.Value = Date.Now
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

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        Select Case Project2_Trig
            Case 1 ' 1 = Finance
                Show_Project2_RcvdDocs_ByDate("Pro2_Finance_Indicator", "Pro2_Finance_Status", "Pro2_Finance_RecDate")

            Case 2 ' 2 = Logistics
                Show_Project2_RcvdDocs_ByDate("Pro2_Logistics_Indicator", "Pro2_Logistics_Status", "Pro2_Logistics_RecDate")
        End Select
    End Sub

End Class