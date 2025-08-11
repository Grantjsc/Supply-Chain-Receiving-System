Public Class PhaseFourViewing_Form
    Private Sub PhaseFourViewing_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next

        Get_BuyersEmail()
        cboBuyer.SelectedItem = "All"

        DocOne_clicked()

    End Sub

    Private Sub btnDocOne_Click(sender As Object, e As EventArgs) Handles btnDocOne.Click
        DocOne_clicked()
    End Sub

    Private Sub btnDocTwo_Click(sender As Object, e As EventArgs) Handles btnDocTwo.Click
        DocTwo_clicked()
    End Sub

    Private Sub btnDocThree_Click(sender As Object, e As EventArgs) Handles btnDocThree.Click
        DocThree_clicked()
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
End Class