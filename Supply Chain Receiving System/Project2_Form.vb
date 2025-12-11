Imports System.Threading

Public Class Project2_Form
    Private Sub Pro2Finance_Form_Load(sender As Object, e As EventArgs) Handles Me.Load

        'Select Case Project2_Trig
        '    Case 1
        '        Show_Project2("Pro2_Finance_Indicator", "Pro2_Finance_Remarks")
        '    Case 2
        '        Show_Project2("Pro2_Logistics_Indicator", "Pro2_Logistics_Remarks")
        'End Select

        Get_Project2_Supplier_Suggestion()

        Project2_WH_clicked()

        MsgBox("Please click the Reload All button to view the complete list of to be received documents.", MsgBoxStyle.Information)

        Select Case AccLevel

            Case "Project2"

                lblNote.Visible = True
                btnReceive.Visible = True
                CheckBox_RecAll.Visible = True

        End Select

    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        'Project2RecRemarks_Form.ShowDialog()

        Select Case AccLevel

            Case "Project2"

                Project2RecRemarks_Form.ShowDialog()

        End Select
    End Sub

    Private Sub CheckBox_RecAll_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox_RecAll.CheckedChanged
        Dim checkAll As Boolean = CheckBox_RecAll.Checked

        For Each row As DataGridViewRow In DataGridView1.Rows
            ' Skip new row placeholder if allowed
            If Not row.IsNewRow Then
                Select Case Project2_Trig
                    Case 1
                        row.Cells("Pro2_Finance_Indicator").Value = checkAll
                    Case 2
                        row.Cells("Pro2_Logistics_Indicator").Value = checkAll
                End Select
            End If
        Next
    End Sub

    Private Sub btnReceive_Click(sender As Object, e As EventArgs) Handles btnReceive.Click
        Select Case Project2_Trig
            Case 1
                UpdateCheckedRows("Pro2_Finance_Status", "Pro2_Finance_Indicator", "Pro2_Finance_Total_Hrs", "Pro2_Finance_RecDate", "Pro2_Finance_Receiver")
            Case 2
                UpdateCheckedRows("Pro2_Logistics_Status", "Pro2_Logistics_Indicator", "Pro2_Logistics_Total_Hrs", "Pro2_Logistics_RecDate", "Pro2_Logistics_Receiver")
        End Select

        txtSearch.Clear()
        cboSupplier.Clear()
    End Sub

    Private Sub btnViewRcvdDocs_Click(sender As Object, e As EventArgs) Handles btnViewRcvdDocs.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        Load_Project2ReceivedDocsForm()

        Loading_Form.Close()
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
                            Show_Project2_TextSearch("Pro2_Finance_Indicator", "P1_InvoiceNum", "Pro2_Finance_Remarks")
                        Case "DR #"
                            Show_Project2_TextSearch("Pro2_Finance_Indicator", "P1_DRnum", "Pro2_Finance_Remarks")
                        Case "AWB/BL"
                            Show_Project2_TextSearch("Pro2_Finance_Indicator", "P1_AWBBL", "Pro2_Finance_Remarks")

                    End Select

                Case 2 ' 2 = Logistics

                    Select Case cboSearch.Text

                        Case "Invoice #"
                            Show_Project2_TextSearch("Pro2_Logistics_Indicator", "P1_InvoiceNum", "Pro2_Logistics_Remarks")
                        Case "DR #"
                            Show_Project2_TextSearch("Pro2_Logistics_Indicator", "P1_DRnum", "Pro2_Logistics_Remarks")
                        Case "AWB/BL"
                            Show_Project2_TextSearch("Pro2_Logistics_Indicator", "P1_AWBBL", "Pro2_Logistics_Remarks")

                    End Select

            End Select
        End If

    End Sub
    Public Search_go As Boolean = False
    Private Sub cboSearch_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboSearch.SelectedValueChanged
        Search_go = True
        txtSearch.Clear()
        cboSupplier.Clear()
    End Sub
    Public Remind As Boolean = False
    Private Sub txtSearch_Enter(sender As Object, e As EventArgs) Handles txtSearch.Enter
        If Remind = False Then
            MsgBox("Please click the Received button after checking the document." & vbNewLine &
                   "Searching for a new document will remove the check mark.", MsgBoxStyle.Information)
            Remind = True
        End If
    End Sub

    Public SearchSupplier_go As Boolean = False

    Private Sub cboSupplier_Enter(sender As Object, e As EventArgs) Handles cboSupplier.Enter
        Get_Project2_Supplier_Suggestion()
        SearchSupplier_go = True
    End Sub

    Private Sub cboSupplier_KeyUp(sender As Object, e As KeyEventArgs) Handles cboSupplier.KeyUp
        If e.KeyCode = Keys.Enter Then
            If Not String.IsNullOrEmpty(cboSupplier.Text) Then

                Loading_Form.Show()
                Loading_Form.Refresh()

                Select Case Project2_Trig
                    Case 1
                        Show_Project2_DeptSearch("Pro2_Finance_Indicator", "P1_Supplier", "Pro2_Finance_Remarks")
                    Case 2
                        Show_Project2_DeptSearch("Pro2_Logistics_Indicator", "P1_Supplier", "Pro2_Logistics_Remarks")
                End Select

                Loading_Form.Close()
            End If
        End If
    End Sub

    Private Sub btnWH_Click(sender As Object, e As EventArgs) Handles btnWH.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        Project2_WH_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub btnSP_Click(sender As Object, e As EventArgs) Handles btnSP.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        Project2_SP_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click

        Loading_Form.Show()
        Loading_Form.Refresh()

        Select Case Project2_Trig
            Case 1
                Show_Project2_All("Pro2_Finance_Indicator", "Pro2_Finance_Remarks")
            Case 2
                Show_Project2_All("Pro2_Logistics_Indicator", "Pro2_Logistics_Remarks")
        End Select

        Loading_Form.Close()
    End Sub

    Private Sub btnAll_Click(sender As Object, e As EventArgs) Handles btnAll.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        Project2_LoadAll_clicked()

        Select Case Project2_Trig
            Case 1
                Show_Project2_All("Pro2_Finance_Indicator", "Pro2_Finance_Remarks")
            Case 2
                Show_Project2_All("Pro2_Logistics_Indicator", "Pro2_Logistics_Remarks")
        End Select

        Loading_Form.Close()
    End Sub

    Public ExportLocation As String

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Dim year As String = Date.Now.ToString("MMM dd yyyy HH-mm")

        FolderBrowserDialog1.Description = "Select download location"
        If FolderBrowserDialog1.ShowDialog() = DialogResult.OK Then
            ExportLocation = FolderBrowserDialog1.SelectedPath.ToString

            Select Case Project2_Trig
                Case 1 ' Finance
                    ExportLocation &= "\" & year & " Finance For Receiving Docs.xlsx"
                Case 2 ' Logistics
                    ExportLocation &= "\" & year & " Logistic For Receiving Docs.xlsx"
            End Select

            Thread.Sleep(500)

            Export_ForReceiveDocs(DataGridView1, ExportLocation)
            MessageBox.Show("Export complete! File saved at: " & ExportLocation)
        Else
            MessageBox.Show("Export canceled. No folder selected.")
        End If
    End Sub

    'Private Sub cboSupplier_TextChanged(sender As Object, e As EventArgs) Handles cboSupplier.TextChanged
    '    If String.IsNullOrEmpty(cboSupplier.Text) And SearchSupplier_go = True Then

    '        Select Case Project2_Trig
    '            Case 1
    '                Show_Project2("Pro2_Finance_Indicator")
    '            Case 2
    '                Show_Project2("Pro2_Logistics_Indicator")
    '        End Select

    '    End If
    'End Sub
End Class