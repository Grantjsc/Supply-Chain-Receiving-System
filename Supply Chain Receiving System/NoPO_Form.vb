Public Class NoPO_Form
    Private Sub NoPO_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        Show_NoPO()
        'Highlight_MyOrder()
        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next
    End Sub


    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        NoPO_Insert_Form.ShowDialog()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        Show_NoPO()
    End Sub
End Class