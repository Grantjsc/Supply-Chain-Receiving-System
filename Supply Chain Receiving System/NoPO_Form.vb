Imports System.Threading

Public Class NoPO_Form
    Private Sub NoPO_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        NoPo_WH_clicked()
        'Highlight_MyOrder()
        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next

        MsgBox("Please click the Reload All button to view the complete list of no PO documents.", MsgBoxStyle.Information)
    End Sub


    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        NoPO_Insert_Form.ShowDialog()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        Show_NoPO()

        Loading_Form.Close()
    End Sub

    Public ExportLocation As String
    Private Sub btmExport_Click(sender As Object, e As EventArgs) Handles btmExport.Click

        Dim year As String = Date.Now.ToString("MMM dd yyyy HH-mm")

        FolderBrowserDialog1.Description = "Select download location"
        If FolderBrowserDialog1.ShowDialog() = DialogResult.OK Then
            ExportLocation = FolderBrowserDialog1.SelectedPath.ToString

            ExportLocation &= "\" & year & " No PO.xlsx"

            Thread.Sleep(500)

            ExportNoPO(DataGridView1, ExportLocation)
            MessageBox.Show("Export complete! File saved at: " & ExportLocation)
        Else
            MessageBox.Show("Export canceled. No folder selected.")
        End If
    End Sub

    Private Sub btnWH_Click(sender As Object, e As EventArgs) Handles btnWH.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        NoPo_WH_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub btnSP_Click(sender As Object, e As EventArgs) Handles btnSP.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        NoPO_SP_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub btnAll_Click(sender As Object, e As EventArgs) Handles btnAll.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        NoPO_LoadAll_clicked()

        Loading_Form.Close()
    End Sub
End Class