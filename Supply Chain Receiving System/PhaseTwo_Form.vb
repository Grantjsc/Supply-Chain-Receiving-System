Imports System.Threading

Public Class PhaseTwo_Form
    Private Sub PhaseTwo_Form_Load(sender As Object, e As EventArgs) Handles Me.Load

        Loading_Form.Show()
        Loading_Form.Refresh()

        Show_MyOrder()
        'Highlight_MyOrder()
        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next

        Loading_Form.Close()

    End Sub
    Private Sub PhaseTwo_Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Highlight_MyOrder()
    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        PhaseTwoReceiving_Form.ShowDialog()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        Show_MyOrder()

        Loading_Form.Close()
    End Sub

    Public ExportLocation As String
    Private Sub btmExport_Click(sender As Object, e As EventArgs) Handles btmExport.Click

        Dim year As String = Date.Now.ToString("MMM dd yyyy HH-mm ")

        FolderBrowserDialog1.Description = "Select download location"
        If FolderBrowserDialog1.ShowDialog() = DialogResult.OK Then
            ExportLocation = FolderBrowserDialog1.SelectedPath.ToString

            ExportLocation &= "\" & year & User & " Item for Pick-Up.xlsx"

            Thread.Sleep(500)

            ExportMyOrder(DataGridView1, ExportLocation)
            MessageBox.Show("Export complete! File saved at: " & ExportLocation)
        Else
            MessageBox.Show("Export canceled. No folder selected.")
        End If
    End Sub
End Class