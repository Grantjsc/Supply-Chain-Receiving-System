Imports System.Threading

Public Class Summary_Form
    Private Sub Summary_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        btnWH_clicked()
        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next

        dtpStartDate.Value = Date.Now
        dtpEndDate.Value = Date.Now

        Summary_Get_Receiver_Suggestion()

        Get_Summary_Supplier_Suggestion()
    End Sub

    Private Sub btnWH_Click(sender As Object, e As EventArgs) Handles btnWH.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        btnWH_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub btnSP_Click(sender As Object, e As EventArgs) Handles btnSP.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        btnSP_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub btnLoadAll_Click(sender As Object, e As EventArgs) Handles btnLoadAll.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        btnLA_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        Select Case RA_Summary_byCateg
            Case 1
                Show_Summary_byCategory("Warehouse")
            Case 2
                Show_Summary_byCategory("Spare Parts")
        End Select

        Loading_Form.Close()
    End Sub

    'Private Sub cboSupplier_MouseClick(sender As Object, e As MouseEventArgs)
    '    cboSupplier.Items.Clear()
    '    Summary_Get_Supplier()
    'End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        If dtpEndDate.Value < dtpStartDate.Value Then
            MsgBox("End date must not be earlier than start date!", MessageBoxIcon.Error)
        Else

            Loading_Form.Show()
            Loading_Form.Refresh()

            ' Filter by Date
            If String.IsNullOrWhiteSpace(txtSearch.Text) AndAlso String.IsNullOrWhiteSpace(txtRecEmail.Text) AndAlso String.IsNullOrWhiteSpace(cboSupplier.Text) Then

                Show_Summary_FilterbyDate()

            End If

            ' Documnet number Search only
            If Not String.IsNullOrWhiteSpace(txtSearch.Text) AndAlso String.IsNullOrWhiteSpace(txtRecEmail.Text) AndAlso String.IsNullOrWhiteSpace(cboSupplier.Text) Then

                Select Case cboSearch.Text
                    Case "P.O #"
                        Summary_Search_byControls("P1_DocPO", txtSearch.Text)
                    Case "Invoice #"
                        Summary_Search_byControls("P1_InvoiceNum", txtSearch.Text)
                    Case "DR #"
                        Summary_Search_byControls("P1_DRnum", txtSearch.Text)
                    Case "AWB/ BL"
                        Summary_Search_byControls("P1_AWBBL", txtSearch.Text)
                End Select
            End If

            ' Receiver Search only
            If String.IsNullOrWhiteSpace(txtSearch.Text) AndAlso Not String.IsNullOrWhiteSpace(txtRecEmail.Text) AndAlso String.IsNullOrWhiteSpace(cboSupplier.Text) Then

                Summary_Search_byControls("P1_ReceiverEmail", txtRecEmail.Text)

            End If

            ' Supplier Search only
            If String.IsNullOrWhiteSpace(txtSearch.Text) AndAlso String.IsNullOrWhiteSpace(txtRecEmail.Text) AndAlso Not String.IsNullOrWhiteSpace(cboSupplier.Text) Then

                Summary_Search_byControls("P1_Supplier", cboSupplier.Text)

            End If

            '=============================< Seacrh by Two Controls >=============================

            ' Dcoument number and Receiver Search only
            If Not String.IsNullOrWhiteSpace(txtSearch.Text) AndAlso Not String.IsNullOrWhiteSpace(txtRecEmail.Text) AndAlso String.IsNullOrWhiteSpace(cboSupplier.Text) Then

                Select Case cboSearch.Text
                    Case "P.O #"
                        Summary_Search_byTWO_Controls("P1_DocPO", txtSearch.Text, "P1_ReceiverEmail", txtRecEmail.Text)
                    Case "Invoice #"
                        Summary_Search_byTWO_Controls("P1_InvoiceNum", txtSearch.Text, "P1_ReceiverEmail", txtRecEmail.Text)
                    Case "DR #"
                        Summary_Search_byTWO_Controls("P1_DRnum", txtSearch.Text, "P1_ReceiverEmail", txtRecEmail.Text)
                    Case "AWB/ BL"
                        Summary_Search_byTWO_Controls("P1_AWBBL", txtSearch.Text, "P1_ReceiverEmail", txtRecEmail.Text)
                End Select

            End If

            ' Dcoument number and Supplier Search only
            If Not String.IsNullOrWhiteSpace(txtSearch.Text) AndAlso String.IsNullOrWhiteSpace(txtRecEmail.Text) AndAlso Not String.IsNullOrWhiteSpace(cboSupplier.Text) Then

                Select Case cboSearch.Text
                    Case "P.O #"
                        Summary_Search_byTWO_Controls("P1_DocPO", txtSearch.Text, "P1_Supplier", cboSupplier.Text)
                    Case "Invoice #"
                        Summary_Search_byTWO_Controls("P1_InvoiceNum", txtSearch.Text, "P1_Supplier", cboSupplier.Text)
                    Case "DR #"
                        Summary_Search_byTWO_Controls("P1_DRnum", txtSearch.Text, "P1_Supplier", cboSupplier.Text)
                    Case "AWB/ BL"
                        Summary_Search_byTWO_Controls("P1_AWBBL", txtSearch.Text, "P1_Supplier", cboSupplier.Text)
                End Select

            End If

            ' Receiver number and Supplier Search only
            If String.IsNullOrWhiteSpace(txtSearch.Text) AndAlso Not String.IsNullOrWhiteSpace(txtRecEmail.Text) AndAlso Not String.IsNullOrWhiteSpace(cboSupplier.Text) Then

                Summary_Search_byTWO_Controls("P1_ReceiverEmail", txtRecEmail.Text, "P1_Supplier", cboSupplier.Text)

            End If

            '=============================< Seacrh by Three Controls >=============================

            ' Search all
            If Not String.IsNullOrWhiteSpace(txtSearch.Text) AndAlso Not String.IsNullOrWhiteSpace(txtRecEmail.Text) AndAlso Not String.IsNullOrWhiteSpace(cboSupplier.Text) Then

                Select Case cboSearch.Text
                    Case "P.O #"
                        Summary_Search("P1_DocPO", txtSearch.Text, txtRecEmail.Text, cboSupplier.Text)
                    Case "Invoice #"
                        Summary_Search("P1_InvoiceNum", txtSearch.Text, txtRecEmail.Text, cboSupplier.Text)
                    Case "DR #"
                        Summary_Search("P1_DRnum", txtSearch.Text, txtRecEmail.Text, cboSupplier.Text)
                    Case "AWB/ BL"
                        Summary_Search("P1_AWBBL", txtSearch.Text, txtRecEmail.Text, cboSupplier.Text)
                End Select
            End If
        End If

        Loading_Form.Close()
    End Sub

    Private Sub cboSearch_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboSearch.SelectedValueChanged
        txtSearch.Clear()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        cboSearch.Text = Nothing
        txtSearch.Clear()
        txtRecEmail.Clear()
        cboSupplier.Text = Nothing
    End Sub

    Private Sub cboSupplier_Enter(sender As Object, e As EventArgs) Handles cboSupplier.Enter
        Get_Summary_Supplier_Suggestion()
    End Sub

    Private Sub cboSupplier_KeyUp(sender As Object, e As KeyEventArgs) Handles cboSupplier.KeyUp
        If e.KeyCode = Keys.Enter Then

        End If
    End Sub
    Public ExportLocation As String
    Private Sub btmExport_Click(sender As Object, e As EventArgs) Handles btmExport.Click

        Dim year As String = Date.Now.ToString("MMM dd yyyy HH-mm")

        FolderBrowserDialog1.Description = "Select download location"
        If FolderBrowserDialog1.ShowDialog() = DialogResult.OK Then
            ExportLocation = FolderBrowserDialog1.SelectedPath.ToString

            Select Case RA_Summary_byCateg
                Case 1
                    ExportLocation &= "\" & year & " Warehouse Inbound DOS Summary.xlsx"
                Case 2
                    ExportLocation &= "\" & year & " Spare parts Inbound DOS Summary.xlsx"
                Case 3
                    ExportLocation &= "\" & year & " Inbound DOS Summary.xlsx"
            End Select

            Thread.Sleep(500)

            ExportSummary(DataGridView1, ExportLocation)
            MessageBox.Show("Export complete! File saved at: " & ExportLocation)
        Else
            MessageBox.Show("Export canceled. No folder selected.")
        End If
    End Sub
End Class