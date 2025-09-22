Imports System.Threading

Public Class PhaseThreeViewing_Form
    Private Sub PhaseThreeViewing_Form_Load(sender As Object, e As EventArgs) Handles Me.Load

        Select Case User_Section
            Case "Warehouse"
                PhaseThree_Section_Ind = 1

            Case "Spare Parts"
                PhaseThree_Section_Ind = 2

            Case Else
                PhaseThree_Section_Ind = 3

        End Select

        PhaseThree_DocOne_clicked()
        'Highlight_MyOrder()
        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next
        Get_PhaseThree_Supplier_Suggestion()

        Select Case AccLevel
            Case "Admin"
                GroupBoxFilter.Visible = True
        End Select
    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        PhaseThree_Form.ShowDialog()
    End Sub

    Private Sub btnDocOne_Click(sender As Object, e As EventArgs) Handles btnDocOne.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        PhaseThree_DocOne_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub btnDocTwo_Click(sender As Object, e As EventArgs) Handles btnDocTwo.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        PhaseThree_DocTwo_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub btnDocThree_Click(sender As Object, e As EventArgs) Handles btnDocThree.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        PhaseThree_DocThree_clicked()

        Loading_Form.Close()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        Select Case User_Section
            Case "Warehouse"
                PhaseThree_Section_Ind = 1

            Case "Spare Parts"
                PhaseThree_Section_Ind = 2

            Case Else
                PhaseThree_Section_Ind = 3

        End Select

        Select Case SAP_DocumentNum_ID
            Case 1
                PhaseThree_DocOne_clicked()
            Case 2
                PhaseThree_DocTwo_clicked()
            Case 3
                PhaseThree_DocTwo_clicked()
        End Select

        Loading_Form.Close()

    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        If Not String.IsNullOrEmpty(txtSearch.Text) And Search_go = False Then
            MsgBox("Please select a search category", MsgBoxStyle.Critical)
            cboSearch.Focus()
            txtSearch.Clear()
        Else
            Select Case SAP_DocumentNum_ID
                Case 1

                    Select Case cboSearch.Text

                        Case "Invoice #"

                            Select Case PhaseThree_Section_Ind
                                Case 1, 2 '1 = Warehouse | 2 = Spare Parts
                                    Show_dataFor_SAP_TextSearch_byCategory("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P1_InvoiceNum", "P3_BuyersEmail_1")

                                Case 3 'Load All
                                    Show_dataFor_SAP_TextSearch("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P1_InvoiceNum", "P3_BuyersEmail_1")
                            End Select

                        Case "DR #"

                            Select Case PhaseThree_Section_Ind
                                Case 1, 2 '1 = Warehouse | 2 = Spare Parts
                                    Show_dataFor_SAP_TextSearch_byCategory("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P1_DRnum", "P3_BuyersEmail_1")

                                Case 3 'Load All
                                    Show_dataFor_SAP_TextSearch("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P1_DRnum", "P3_BuyersEmail_1")
                            End Select

                            'Show_dataFor_SAP_TextSearch("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P1_DRnum", "P3_BuyersEmail_1")

                        Case "AWB/BL"
                            Select Case PhaseThree_Section_Ind
                                Case 1, 2 '1 = Warehouse | 2 = Spare Parts
                                    Show_dataFor_SAP_TextSearch_byCategory("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P1_AWBBL", "P3_BuyersEmail_1")

                                Case 3 'Load All
                                    Show_dataFor_SAP_TextSearch("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P1_AWBBL", "P3_BuyersEmail_1")

                            End Select

                            'Show_dataFor_SAP_TextSearch("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P1_AWBBL", "P3_BuyersEmail_1")

                    End Select

                Case 2

                    Select Case cboSearch.Text

                        Case "Invoice #"

                            Select Case PhaseThree_Section_Ind
                                Case 1, 2 '1 = Warehouse | 2 = Spare Parts
                                    Show_dataFor_SAP_TextSearch_byCategory("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P1_InvoiceNum", "P3_BuyersEmail_2")

                                Case 3 'Load All
                                    Show_dataFor_SAP_TextSearch("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P1_InvoiceNum", "P3_BuyersEmail_2")
                            End Select

                        Case "DR #"

                            Select Case PhaseThree_Section_Ind
                                Case 1, 2 '1 = Warehouse | 2 = Spare Parts
                                    Show_dataFor_SAP_TextSearch_byCategory("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P1_DRnum", "P3_BuyersEmail_2")

                                Case 3 'Load All
                                    Show_dataFor_SAP_TextSearch("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P1_DRnum", "P3_BuyersEmail_2")
                            End Select

                            'Show_dataFor_SAP_TextSearch("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P1_DRnum", "P3_BuyersEmail_2")

                        Case "AWB/BL"
                            Select Case PhaseThree_Section_Ind
                                Case 1, 2 '1 = Warehouse | 2 = Spare Parts
                                    Show_dataFor_SAP_TextSearch_byCategory("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P1_AWBBL", "P3_BuyersEmail_2")

                                Case 3 'Load All
                                    Show_dataFor_SAP_TextSearch("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P1_AWBBL", "P3_BuyersEmail_2")

                            End Select

                            'Show_dataFor_SAP_TextSearch("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P1_AWBBL", "P3_BuyersEmail_2")

                    End Select

                Case 3

                    Select Case cboSearch.Text

                        Case "Invoice #"

                            Select Case PhaseThree_Section_Ind
                                Case 1, 2 '1 = Warehouse | 2 = Spare Parts
                                    Show_dataFor_SAP_TextSearch_byCategory("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P1_InvoiceNum", "P3_BuyersEmail_3")

                                Case 3 'Load All
                                    Show_dataFor_SAP_TextSearch("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P1_InvoiceNum", "P3_BuyersEmail_3")
                            End Select

                        Case "DR #"

                            Select Case PhaseThree_Section_Ind
                                Case 1, 2 '1 = Warehouse | 2 = Spare Parts
                                    Show_dataFor_SAP_TextSearch_byCategory("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P1_DRnum", "P3_BuyersEmail_3")

                                Case 3 'Load All
                                    Show_dataFor_SAP_TextSearch("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P1_DRnum", "P3_BuyersEmail_3")
                            End Select

                            'Show_dataFor_SAP_TextSearch("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P1_DRnum", "P3_BuyersEmail_3")

                        Case "AWB/BL"
                            Select Case PhaseThree_Section_Ind
                                Case 1, 2 '1 = Warehouse | 2 = Spare Parts
                                    Show_dataFor_SAP_TextSearch_byCategory("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P1_AWBBL", "P3_BuyersEmail_3")

                                Case 3 'Load All
                                    Show_dataFor_SAP_TextSearch("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P1_AWBBL", "P3_BuyersEmail_3")

                            End Select

                            'Show_dataFor_SAP_TextSearch("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P1_AWBBL", "P3_BuyersEmail_3")

                    End Select

            End Select
        End If

    End Sub

    Public Search_go As Boolean = False
    Private Sub cboSearch_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboSearch.SelectedValueChanged
        Search_go = True
        txtSearch.Clear()
    End Sub

    'Private Sub cboSupplier_MouseClick(sender As Object, e As MouseEventArgs)
    '    cboSupplier.Items.Clear()
    '    PhaseThree_Get_Supplie()
    'End Sub

    Private Sub cboSupplier_SelectedValueChanged(sender As Object, e As EventArgs)
        If Not String.IsNullOrEmpty(cboSupplier.Text) Then

            Select Case SAP_DocumentNum_ID
                Case 1
                    Show_dataFor_SAP_DeptSearch("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P1_Supplier", "P3_BuyersEmail_1")
                Case 2
                    Show_dataFor_SAP_DeptSearch("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P1_Supplier", "P3_BuyersEmail_2")
                Case 3
                    Show_dataFor_SAP_DeptSearch("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P1_Supplier", "P3_BuyersEmail_3")
            End Select

        End If
    End Sub

    Private Sub cboSupplier_Enter(sender As Object, e As EventArgs) Handles cboSupplier.Enter
        Get_PhaseThree_Supplier_Suggestion()
    End Sub

    Private Sub cboSupplier_KeyUp(sender As Object, e As KeyEventArgs) Handles cboSupplier.KeyUp
        If e.KeyCode = Keys.Enter Then
            If Not String.IsNullOrEmpty(cboSupplier.Text) Then

                Loading_Form.Show()
                Loading_Form.Refresh()

                Select Case SAP_DocumentNum_ID
                    Case 1

                        Select Case PhaseThree_Section_Ind
                            Case 1 ' Warehouse
                                Show_dataFor_SAP_DeptSearch_byCategory("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P1_Supplier", "P3_BuyersEmail_1")

                            Case 2 ' Spare Parts
                                Show_dataFor_SAP_DeptSearch_byCategory("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P1_Supplier", "P3_BuyersEmail_1")

                            Case 3 'Load All

                                Show_dataFor_SAP_DeptSearch("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P1_Supplier", "P3_BuyersEmail_1")
                        End Select

                        'Show_dataFor_SAP_DeptSearch("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P1_Supplier", "P3_BuyersEmail_1")

                    Case 2

                        Select Case PhaseThree_Section_Ind
                            Case 1 ' Warehouse
                                Show_dataFor_SAP_DeptSearch_byCategory("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P1_Supplier", "P3_BuyersEmail_2")

                            Case 2 ' Spare Parts
                                Show_dataFor_SAP_DeptSearch_byCategory("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P1_Supplier", "P3_BuyersEmail_2")

                            Case 3 'Load All
                                Show_dataFor_SAP_DeptSearch("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P1_Supplier", "P3_BuyersEmail_2")

                        End Select

                        'Show_dataFor_SAP_DeptSearch("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P1_Supplier", "P3_BuyersEmail_2")

                    Case 3

                        Select Case PhaseThree_Section_Ind
                            Case 1 ' Warehouse
                                Show_dataFor_SAP_DeptSearch_byCategory("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P1_Supplier", "P3_BuyersEmail_3")

                            Case 2 ' Spare Parts
                                Show_dataFor_SAP_DeptSearch_byCategory("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P1_Supplier", "P3_BuyersEmail_3")

                            Case 3 'Load All
                                Show_dataFor_SAP_DeptSearch("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P1_Supplier", "P3_BuyersEmail_3")

                        End Select

                        'Show_dataFor_SAP_DeptSearch("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P1_Supplier", "P3_BuyersEmail_3")
                End Select

                Loading_Form.Close()
            End If
        End If
    End Sub

    Public ExportLocation As String
    Private Sub btmExport_Click(sender As Object, e As EventArgs) Handles btmExport.Click

        Dim year As String = Date.Now.ToString("MMM dd yyyy HH-mm")

        FolderBrowserDialog1.Description = "Select download location"
        If FolderBrowserDialog1.ShowDialog() = DialogResult.OK Then
            ExportLocation = FolderBrowserDialog1.SelectedPath.ToString

            Select Case SAP_DocumentNum_ID
                Case 1
                    ExportLocation &= "\" & year & " SAP Data Entry 1.xlsx"
                Case 2
                    ExportLocation &= "\" & year & " SAP Data Entry 2.xlsx"
                Case 3
                    ExportLocation &= "\" & year & " SAP Data Entry 3.xlsx"
            End Select

            Thread.Sleep(500)

            ExportPhase3_SAP_Data(DataGridView1, ExportLocation)
            MessageBox.Show("Export complete! File saved at: " & ExportLocation)
        Else
            MessageBox.Show("Export canceled. No folder selected.")
        End If
    End Sub

    Private Sub btnWarehouse_Click(sender As Object, e As EventArgs) Handles btnWarehouse.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        PhaseThree_Section_Ind = 1 ' Warehouse
        Select Case SAP_DocumentNum_ID
            Case 1
                PhaseThree_DocOne_clicked()
            Case 2
                PhaseThree_DocTwo_clicked()
            Case 3
                PhaseThree_DocTwo_clicked()
        End Select

        Loading_Form.Close()
    End Sub

    Private Sub btnSpareParts_Click(sender As Object, e As EventArgs) Handles btnSpareParts.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        PhaseThree_Section_Ind = 2 'Spare Parts
        Select Case SAP_DocumentNum_ID
            Case 1
                PhaseThree_DocOne_clicked()
            Case 2
                PhaseThree_DocTwo_clicked()
            Case 3
                PhaseThree_DocTwo_clicked()
        End Select

        Loading_Form.Close()
    End Sub

    Private Sub btnLoadAll_Click(sender As Object, e As EventArgs) Handles btnLoadAll.Click
        Loading_Form.Show()
        Loading_Form.Refresh()

        PhaseThree_Section_Ind = 3 'WH and SP
        Select Case SAP_DocumentNum_ID
            Case 1
                PhaseThree_DocOne_clicked()
            Case 2
                PhaseThree_DocTwo_clicked()
            Case 3
                PhaseThree_DocTwo_clicked()
        End Select

        Loading_Form.Close()
    End Sub
End Class