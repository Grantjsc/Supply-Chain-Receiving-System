Public Class Project2_Form
    Private Sub Pro2Finance_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        Select Case Project2_Trig
            Case 1
                Show_Project2("Pro2_Finance_Indicator")
            Case 2
                Show_Project2("Pro2_Logistics_Indicator")
        End Select
    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        'Project2Receiving_Form.ShowDialog()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        Select Case Project2_Trig
            Case 1
                Show_Project2("Pro2_Finance_Indicator")
            Case 2
                Show_Project2("Pro2_Logistics_Indicator")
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
                UpdateCheckedRows("Pro2_Finance_Status", "Pro2_Finance_Indicator", "Pro2_Finance_Total_Hrs", "Pro2_Finance_RecDate")
            Case 2
                UpdateCheckedRows("Pro2_Logistics_Status", "Pro2_Logistics_Indicator", "Pro2_Logistics_Total_Hrs", "Pro2_Logistics_RecDate")
        End Select

        txtSearch.Clear()
    End Sub

    Private Sub btnViewRcvdDocs_Click(sender As Object, e As EventArgs) Handles btnViewRcvdDocs.Click
        Load_Project2ReceivedDocsForm()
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
                            Show_Project2_TextSearch("Pro2_Finance_Indicator", "P1_InvoiceNum")
                        Case "DR #"
                            Show_Project2_TextSearch("Pro2_Finance_Indicator", "P1_DRnum")
                        Case "AWB/BL"
                            Show_Project2_TextSearch("Pro2_Finance_Indicator", "P1_AWBBL")

                    End Select

                Case 2 ' 2 = Logistics

                    Select Case cboSearch.Text

                        Case "Invoice #"
                            Show_Project2_TextSearch("Pro2_Logistics_Indicator", "P1_InvoiceNum")
                        Case "DR #"
                            Show_Project2_TextSearch("Pro2_Logistics_Indicator", "P1_DRnum")
                        Case "AWB/BL"
                            Show_Project2_TextSearch("Pro2_Logistics_Indicator", "P1_AWBBL")

                    End Select

            End Select
        End If

    End Sub
    Public Search_go As Boolean = False
    Private Sub cboSearch_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboSearch.SelectedValueChanged
        Search_go = True
        txtSearch.Clear()
    End Sub
    Public Remind As Boolean = False
    Private Sub txtSearch_Enter(sender As Object, e As EventArgs) Handles txtSearch.Enter
        If Remind = False Then
            MsgBox("Please click the Received button after checking the document." & vbNewLine &
                   "Searching for a new document will remove the check mark.", MsgBoxStyle.Information)
            Remind = True
        End If
    End Sub
End Class