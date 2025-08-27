Public Class EditPhaseOneView_Form
    Private Sub EditPhaseOneView_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        Edit_Data_Show()

        Get_Edit_P1_View_Supplier_Suggestion()
    End Sub

    'Public Edit_ID As String
    'Public Edit_P1_DelType As String
    'Public Edit_P1_Supplier As String
    'Public Edit_P1_Category As String
    'Public Edit_P1_Origin As String
    'Public Edit_P1_DocPO As String
    'Public Edit_P1_InvoiceNum As String
    'Public Edit_P1_DRnum As String
    'Public Edit_P1_PEZA As String
    'Public Edit_P1_AWBBL As String
    'Public Edit_P1_ReceiverEmail As String
    'Public Edit_Department As String
    'Public Edit_P1_ReceivedBy As String
    'Public Edit_P1_EnteredBy As String
    'Public Edit_P1_Remarks As String

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

        ' Ensure the click is on the Edit button column
        If e.RowIndex >= 0 AndAlso DataGridView1.Columns(e.ColumnIndex).Name = "EditButton" Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            Edit_ID = row.Cells("ID").Value
            Edit_P1_DelType = row.Cells("P1_DelType").Value.ToString()
            Edit_P1_Supplier = row.Cells("P1_Supplier").Value.ToString()
            Edit_P1_Category = row.Cells("P1_Category").Value.ToString()
            Edit_P1_Origin = row.Cells("P1_Origin").Value.ToString()
            Edit_P1_DocPO = row.Cells("P1_DocPO").Value.ToString()
            Edit_P1_InvoiceNum = row.Cells("P1_InvoiceNum").Value.ToString()
            Edit_P1_DRnum = row.Cells("P1_DRnum").Value.ToString()
            Edit_P1_PEZA = row.Cells("P1_PEZA").Value.ToString()
            Edit_P1_AWBBL = row.Cells("P1_AWBBL").Value.ToString()
            Edit_P1_ReceiverEmail = row.Cells("P1_ReceiverEmail").Value.ToString()
            Edit_Department = row.Cells("Department").Value.ToString()
            Edit_P1_ReceivedBy = row.Cells("P1_ReceivedBy").Value.ToString()
            Edit_P1_EnteredBy = row.Cells("P1_EnteredBy").Value.ToString()
            Edit_P1_Remarks = row.Cells("P1_Remarks").Value.ToString()

            'MsgBox("ID: " & Edit_ID)
            Load_EditPhaseOneFOrm()

        ElseIf e.RowIndex >= 0 AndAlso DataGridView1.Columns(e.ColumnIndex).Name = "DeleteButton" Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            Delete_ID = row.Cells("ID").Value
            Console.WriteLine("ID for Delete: " & Delete_ID)

            Dim result As DialogResult
            result = MessageBox.Show("Do you want to delete this data entry?", "Delete Data Entry",
                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                'MsgBox("Delte")

                DeletePhaseOne_DataEntry()

            End If

        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
        cboSupplier.Clear()
        txtSearch.Clear()
        cboSearch.Text = Nothing
    End Sub

    Private Sub cboSupplier_Enter(sender As Object, e As EventArgs) Handles cboSupplier.Enter
        Get_Edit_P1_View_Supplier_Suggestion()
    End Sub

    Private Sub cboSupplier_KeyUp(sender As Object, e As KeyEventArgs) Handles cboSupplier.KeyUp
        If e.KeyCode = Keys.Enter Then
            If Not String.IsNullOrEmpty(cboSupplier.Text) Then

                Edit_Data_Show_BySupplier()

            End If
        End If
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        If Not String.IsNullOrEmpty(txtSearch.Text) And Search_go = False Then
            MsgBox("Please select a search category", MsgBoxStyle.Critical)
            cboSearch.Focus()
            txtSearch.Clear()
        Else
            Select Case cboSearch.Text

                Case "Invoice #"
                    Edit_Data_Show_TextSearch("P1_InvoiceNum")

                Case "DR #"
                    Edit_Data_Show_TextSearch("P1_DRnum")

                Case "AWB/BL"
                    Edit_Data_Show_TextSearch("P1_AWBBL")

            End Select

        End If

    End Sub

    Public Search_go As Boolean = False
    Private Sub cboSearch_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboSearch.SelectedValueChanged
        Search_go = True
        txtSearch.Clear()
        cboSupplier.Clear()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        If Not String.IsNullOrEmpty(cboSupplier.Text) Then

            Edit_Data_Show_BySupplier()

        Else

            If Not String.IsNullOrEmpty(cboSearch.Text) Then
                Select Case cboSearch.Text

                    Case "Invoice #"
                        Edit_Data_Show_TextSearch("P1_InvoiceNum")

                    Case "DR #"
                        Edit_Data_Show_TextSearch("P1_DRnum")

                    Case "AWB/BL"
                        Edit_Data_Show_TextSearch("P1_AWBBL")

                End Select

            Else
                Edit_Data_Show()
            End If

        End If
    End Sub
End Class