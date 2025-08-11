Imports System.IO

Public Class PhaseFour_Form
    Private Sub PhaseFour_Form_Load(sender As Object, e As EventArgs) Handles Me.Load

        PhaseFour_ID()

        Select Case DocumentNum_ID
            Case 1
                Check_Sent("P4_DateTime_1")
            Case 2
                Check_Sent("P4_DateTime_2")
            Case 3
                Check_Sent("P4_DateTime_3")
        End Select

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        OpenFileDialog1.FileName = ""
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            ' Get the selected file path
            Dim filePath As String = OpenFileDialog1.FileName
            Dim fileInfo As New FileInfo(filePath)

            Dim maxFileSize As Long = 2.5 * 1024 * 1024


            If fileInfo.Length > maxFileSize Then
                MsgBox("The file size exceeds the 2.5 MB limit. Please select a smaller file.", vbCritical)
            Else

                txtAttach.Text = filePath
            End If
        End If
    End Sub

    Private Sub btnOkay_Click(sender As Object, e As EventArgs) Handles btnOkay.Click

        Select Case DocumentNum_ID
            Case 1
                PhaseFour_Enter_BuyersResponse("P4_DateTime_1", "P4_SAPDocNum_1", "P4_POnum_1", "P4_Remarks_1", "P4_Supplier_1", "P4_AWBBL_1", "P4_Response_1", "P4_Attacment_1", "P4_Response_Total_Hrs_1")

            Case 2
                PhaseFour_Enter_BuyersResponse("P4_DateTime_2", "P4_SAPDocNum_2", "P4_POnum_2", "P4_Remarks_2", "P4_Supplier_2", "P4_AWBBL_2", "P4_Response_2", "P4_Attacment_2", "P4_Response_Total_Hrs_2")

            Case 3
                PhaseFour_Enter_BuyersResponse("P4_DateTime_3", "P4_SAPDocNum_3", "P4_POnum_3", "P4_Remarks_3", "P4_Supplier_3", "P4_AWBBL_3", "P4_Response_3", "P4_Attacment_3", "P4_Response_Total_Hrs_3")

        End Select
    End Sub

    Private Sub txtAttach_DragDrop(sender As Object, e As DragEventArgs) Handles txtAttach.DragDrop
        Dim files() As String = CType(e.Data.GetData(DataFormats.FileDrop), String())

        If files.Length > 0 Then
            Dim filePath As String = files(0)
            Dim fileInfo As New IO.FileInfo(filePath)

            Dim maxSizeBytes As Long = 2.5 * 1024 * 1024 ' 2.5 MB

            If fileInfo.Length <= maxSizeBytes Then
                txtAttach.Text = filePath
            Else
                MessageBox.Show("File exceeds 2.5 MB limit.", "File Too Large", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If
    End Sub

    Private Sub txtAttach_DragEnter(sender As Object, e As DragEventArgs) Handles txtAttach.DragEnter
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then
            e.Effect = DragDropEffects.Copy
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub
End Class