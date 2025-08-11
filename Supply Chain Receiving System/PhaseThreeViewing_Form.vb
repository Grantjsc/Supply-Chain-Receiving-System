Public Class PhaseThreeViewing_Form
    Private Sub PhaseThreeViewing_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        PhaseThree_DocOne_clicked()
        'Highlight_MyOrder()
        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next
    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        PhaseThree_Form.ShowDialog()
    End Sub

    Private Sub btnDocOne_Click(sender As Object, e As EventArgs) Handles btnDocOne.Click
        PhaseThree_DocOne_clicked()
    End Sub

    Private Sub btnDocTwo_Click(sender As Object, e As EventArgs) Handles btnDocTwo.Click
        PhaseThree_DocTwo_clicked()
    End Sub

    Private Sub btnDocThree_Click(sender As Object, e As EventArgs) Handles btnDocThree.Click
        PhaseThree_DocThree_clicked()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        Select Case SAP_DocumentNum_ID
            Case 1
                PhaseThree_DocOne_clicked()
            Case 2
                PhaseThree_DocTwo_clicked()
            Case 3
                PhaseThree_DocTwo_clicked()
        End Select
    End Sub

End Class