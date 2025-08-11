Public Class DownloadFile_Form

    Private Sub DownloadFile_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Get_PO_Suggestion()
        Control.CheckForIllegalCrossThreadCalls = False
    End Sub

    Private Sub txtSearch_KeyUp(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyUp
        If e.KeyCode = Keys.Enter Then
            getPO_Files()
        End If
    End Sub

    Private Sub btmBrowse_Click(sender As Object, e As EventArgs) Handles btmBrowse.Click
        FolderBrowserDialog1.Description = "Select download location"
        FolderBrowserDialog1.ShowDialog()
        txtLocation.Text = FolderBrowserDialog1.SelectedPath.ToString
    End Sub

    Private Sub btnDownload_Click(sender As Object, e As EventArgs) Handles btnDownload.Click
        If txtSearch.Text = "" Then
            MsgBox("Kindly check the PO to see if any files are available.", MsgBoxStyle.Information)
        ElseIf txtLocation.Text = "" Then
            MsgBox("Select a destination for the downloaded file.", MsgBoxStyle.Critical)

            'btmBrowse.PerformClick() 'click
            btmBrowse_Click(Nothing, EventArgs.Empty) 'Perform code inside
        Else

            If radDelfile.Checked Then
                Attachment_Number = 1

            ElseIf radBuyerRes1.Checked Then
                Attachment_Number = 2

            ElseIf radBuyerRes2.Checked Then
                Attachment_Number = 3

            ElseIf radBuyerRes3.Checked Then
                Attachment_Number = 4
            End If

            Select Case Attachment_Number
                Case 1
                    Download_File_Attachment(DocTitle_1, "P1_Attachment", "P1_Attachment_Name")

                Case 2
                    Download_File_Attachment(DocTitle_2, "P4_Attacment_1", "P4_Attacment_1_Name")

                Case 3
                    Download_File_Attachment(DocTitle_3, "P4_Attacment_2", "P4_Attacment_2_Name")

                Case 4
                    Download_File_Attachment(DocTitle_4, "P4_Attacment_3", "P4_Attacment_3_Name")

            End Select
        End If
    End Sub

End Class