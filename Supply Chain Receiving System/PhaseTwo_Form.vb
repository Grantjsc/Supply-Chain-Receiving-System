Public Class PhaseTwo_Form
    Private Sub PhaseTwo_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        Show_MyOrder()
        'Highlight_MyOrder()
        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next
    End Sub
    Private Sub PhaseTwo_Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Highlight_MyOrder()
    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        PhaseTwoReceiving_Form.ShowDialog()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        Show_MyOrder()
    End Sub
End Class