Imports System.Threading

Public Class Project2ReceivedDocs_Form
    Private Sub Project2ReceivedDocs_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Select Case Project2_Trig
        '    Case 1 ' 1 = Finance
        '        Show_Project2_RcvdDocs("Pro2_Finance_Indicator", "Pro2_Finance_Status", "Pro2_Finance_RecDate")

        '    Case 2 ' 2 = Logistics
        '        Show_Project2_RcvdDocs("Pro2_Logistics_Indicator", "Pro2_Logistics_Status", "Pro2_Logistics_RecDate")
        'End Select


        dtpStartDate.Value = Date.Now
        dtpEndDate.Value = Date.Now

        Project2_RecDocs_WH_clicked()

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
        If dtpEndDate.Value < dtpStartDate.Value Then
            MsgBox("End date must not be earlier than start date!", MessageBoxIcon.Error)
        Else
            Loading_Form.Show()
            Loading_Form.Refresh()

            Select Case Project2_Trig
                Case 1 ' 1 = Finance
                    Show_Project2_RcvdDocs_ByDate("Pro2_Finance_Indicator", "Pro2_Finance_Status", "Pro2_Finance_RecDate", "Pro2_Finance_Receiver", "Pro2_Finance_Remarks")

                Case 2 ' 2 = Logistics
                    Show_Project2_RcvdDocs_ByDate("Pro2_Logistics_Indicator", "Pro2_Logistics_Status", "Pro2_Logistics_RecDate", "Pro2_Logistics_Receiver", "Pro2_Logistics_Remarks")
            End Select

            Loading_Form.Close()
        End If
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        If Not String.IsNullOrEmpty(txtSearch.Text) And Search_go = False Then
            MsgBox("Please select a search category", MsgBoxStyle.Critical)
            cboSearch.Focus()
            txtSearch.Clear()
        Else
            Select Case Project2_Trig
                Case 1 ' 1 = Finance

                    Select Case cboSearch.Text

                        Case "Invoice #"
                            Show_Project2_RcvdDocs_TextSearch("Pro2_Finance_Indicator", "Pro2_Finance_Status", "Pro2_Finance_RecDate", "P1_InvoiceNum", "Pro2_Finance_Receiver", "Pro2_Finance_Remarks")

                        Case "DR #"
                            Show_Project2_RcvdDocs_TextSearch("Pro2_Finance_Indicator", "Pro2_Finance_Status", "Pro2_Finance_RecDate", "P1_DRnum", "Pro2_Finance_Receiver", "Pro2_Finance_Remarks")

                        Case "AWB/BL"
                            Show_Project2_RcvdDocs_TextSearch("Pro2_Finance_Indicator", "Pro2_Finance_Status", "Pro2_Finance_RecDate", "P1_AWBBL", "Pro2_Finance_Receiver", "Pro2_Finance_Remarks")

                    End Select

                Case 2 ' 2 = Logistics

                    Select Case cboSearch.Text

                        Case "Invoice #"
                            Show_Project2_RcvdDocs_TextSearch("Pro2_Logistics_Indicator", "Pro2_Logistics_Status", "Pro2_Logistics_RecDate", "P1_InvoiceNum", "Pro2_Logistics_Receiver", "Pro2_Logistics_Remarks")

                        Case "DR #"
                            Show_Project2_RcvdDocs_TextSearch("Pro2_Logistics_Indicator", "Pro2_Logistics_Status", "Pro2_Logistics_RecDate", "P1_DRnum", "Pro2_Logistics_Receiver", "Pro2_Logistics_Remarks")

                        Case "AWB/BL"
                            Show_Project2_RcvdDocs_TextSearch("Pro2_Logistics_Indicator", "Pro2_Logistics_Status", "Pro2_Logistics_RecDate", "P1_AWBBL", "Pro2_Logistics_Receiver", "Pro2_Logistics_Remarks")

                    End Select

            End Select
        End If

    End Sub
    Public Search_go As Boolean = False
    Private Sub cboSearch_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboSearch.SelectedValueChanged
        Search_go = True
        txtSearch.Clear()
    End Sub

    Public ExportLocation As String
    Private Sub btmExport_Click(sender As Object, e As EventArgs) Handles btmExport.Click

        Dim year As String = Date.Now.ToString("MMM dd yyyy HH-mm")

        FolderBrowserDialog1.Description = "Select download location"
        If FolderBrowserDialog1.ShowDialog() = DialogResult.OK Then
            ExportLocation = FolderBrowserDialog1.SelectedPath.ToString

            Select Case Project2_Trig
                Case 1 ' Finance
                    ExportLocation &= "\" & year & " Finance Received Docs.xlsx"
                Case 2 ' Logistics
                    ExportLocation &= "\" & year & " Logistic Received Docs.xlsx"
            End Select

            Thread.Sleep(500)

            ExportReceivedDocs(DataGridView1, ExportLocation)
            MessageBox.Show("Export complete! File saved at: " & ExportLocation)
        Else
            MessageBox.Show("Export canceled. No folder selected.")
        End If
    End Sub

    Private Sub btnWH_Click(sender As Object, e As EventArgs) Handles btnWH.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        Project2_RecDocs_WH_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub btnSP_Click(sender As Object, e As EventArgs) Handles btnSP.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        Project2_RecDocs_SP_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub btnAll_Click(sender As Object, e As EventArgs) Handles btnAll.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        Project2_RecDocs_LoadAll_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        Select Case Project2_Trig
            Case 1 ' 1 = Finance
                Show_Project2_RcvdDocs_ByDate("Pro2_Finance_Indicator", "Pro2_Finance_Status", "Pro2_Finance_RecDate", "Pro2_Finance_Receiver", "Pro2_Finance_Remarks")

            Case 2 ' 2 = Logistics
                Show_Project2_RcvdDocs_ByDate("Pro2_Logistics_Indicator", "Pro2_Logistics_Status", "Pro2_Logistics_RecDate", "Pro2_Logistics_Receiver", "Pro2_Logistics_Remarks")
        End Select

        Loading_Form.Close()
    End Sub
End Class