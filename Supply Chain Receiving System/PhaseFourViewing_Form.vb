Imports System.Threading

Public Class PhaseFourViewing_Form
    Private Sub PhaseFourViewing_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next

        Get_BuyersEmail()
        cboBuyer.SelectedItem = "All"

        DocOne_clicked()

        Get_Supplier_Suggestion_Buyer()

    End Sub

    Private Sub btnDocOne_Click(sender As Object, e As EventArgs) Handles btnDocOne.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        DocOne_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub btnDocTwo_Click(sender As Object, e As EventArgs) Handles btnDocTwo.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        DocTwo_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub btnDocThree_Click(sender As Object, e As EventArgs) Handles btnDocThree.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        DocThree_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        PhaseFour_Form.ShowDialog()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        Select Case DocumentNum_ID
            Case 1
                DocOne_clicked()
            Case 2
                DocTwo_clicked()
            Case 3
                DocThree_clicked()
        End Select
    End Sub

    Private Sub cboBuyer_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboBuyer.SelectedValueChanged
        Select Case DocumentNum_ID
            Case 1
                DocOne_clicked()
            Case 2
                DocTwo_clicked()
            Case 3
                DocThree_clicked()
        End Select
    End Sub

    Private Sub cboBuyer_MouseClick(sender As Object, e As MouseEventArgs) Handles cboBuyer.MouseClick
        'cboBuyer.Items.Clear()
        Get_BuyersEmail()
    End Sub

    Public ExportLocation As String
    Private Sub btmExport_Click(sender As Object, e As EventArgs) Handles btmExport.Click

        Dim year As String = Date.Now.ToString("MMM dd yyyy HH-mm ")

        FolderBrowserDialog1.Description = "Select download location"
        If FolderBrowserDialog1.ShowDialog() = DialogResult.OK Then
            ExportLocation = FolderBrowserDialog1.SelectedPath.ToString

            Select Case DocumentNum_ID
                Case 1
                    ExportLocation &= "\" & year & cboBuyer.Text & " Response 1.xlsx"
                Case 2
                    ExportLocation &= "\" & year & cboBuyer.Text & " Response 2.xlsx"
                Case 3
                    ExportLocation &= "\" & year & cboBuyer.Text & " Response 3.xlsx"
            End Select

            Thread.Sleep(500)

            ExportPhaseFour_SAP_Data(DataGridView1, ExportLocation)
            MessageBox.Show("Export complete! File saved at: " & ExportLocation)
        Else
            MessageBox.Show("Export canceled. No folder selected.")
        End If
    End Sub

    Private Sub cboSupplier_Enter(sender As Object, e As EventArgs) Handles cboSupplier.Enter
        Get_Supplier_Suggestion_Buyer()
    End Sub

    Private Sub cboSupplier_KeyUp(sender As Object, e As KeyEventArgs) Handles cboSupplier.KeyUp
        If e.KeyCode = Keys.Enter Then
            If Not String.IsNullOrEmpty(cboSupplier.Text) Then

                Loading_Form.Show()
                Loading_Form.Refresh()

                Select Case DocumentNum_ID
                    Case 1
                        DocOne_clicked()
                    Case 2
                        DocTwo_clicked()
                    Case 3
                        DocThree_clicked()
                End Select

                Loading_Form.Close()
            End If
        End If
    End Sub
End Class