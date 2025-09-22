Imports System.ComponentModel
Imports System.IO
Imports System.Net.Mail
Imports System.Security.Cryptography
Imports OfficeOpenXml
Imports OfficeOpenXml.Style

Module Funtion_Module
    Sub Load_LogInForm()
        With LogIn_Form
            .TopLevel = False
            Form1.MasterPanel.Controls.Add(LogIn_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With
    End Sub

    Sub Load_MainForm()
        With Main_Form
            .TopLevel = False
            Form1.MasterPanel.Controls.Add(Main_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With
    End Sub

    Sub Load_PhaseOne()
        With PhaseOne_Form
            .TopLevel = False
            Main_Form.Panel.Controls.Add(PhaseOne_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With

        Main_Form.btnDelivery.FillColor = Color.Orange
        Main_Form.btnPickUp.FillColor = Color.Transparent
        Main_Form.btnSAP.FillColor = Color.Transparent
        Main_Form.btnBuyesRes.FillColor = Color.Transparent
        Main_Form.btnSummary.FillColor = Color.Transparent
        Main_Form.btnDownload.FillColor = Color.Transparent
        Main_Form.btnFinance.FillColor = Color.Transparent
        Main_Form.btnLogistics.FillColor = Color.Transparent
        Main_Form.btnNoPO.FillColor = Color.Transparent

    End Sub

    Sub Load_PhaseTwo()
        With PhaseTwo_Form
            .TopLevel = False
            Main_Form.Panel.Controls.Add(PhaseTwo_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With

        Main_Form.btnDelivery.FillColor = Color.Transparent
        Main_Form.btnPickUp.FillColor = Color.Orange
        Main_Form.btnSAP.FillColor = Color.Transparent
        Main_Form.btnBuyesRes.FillColor = Color.Transparent
        Main_Form.btnSummary.FillColor = Color.Transparent
        Main_Form.btnDownload.FillColor = Color.Transparent
        Main_Form.btnFinance.FillColor = Color.Transparent
        Main_Form.btnLogistics.FillColor = Color.Transparent
        Main_Form.btnNoPO.FillColor = Color.Transparent

    End Sub

    Sub Load_PhaseThree()
        With PhaseThreeViewing_Form
            .TopLevel = False
            Main_Form.Panel.Controls.Add(PhaseThreeViewing_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With

        Main_Form.btnDelivery.FillColor = Color.Transparent
        Main_Form.btnPickUp.FillColor = Color.Transparent
        Main_Form.btnSAP.FillColor = Color.Orange
        Main_Form.btnBuyesRes.FillColor = Color.Transparent
        Main_Form.btnSummary.FillColor = Color.Transparent
        Main_Form.btnDownload.FillColor = Color.Transparent
        Main_Form.btnFinance.FillColor = Color.Transparent
        Main_Form.btnLogistics.FillColor = Color.Transparent
        Main_Form.btnNoPO.FillColor = Color.Transparent

    End Sub

    Sub Load_PhaseFour()
        With PhaseFourViewing_Form
            .TopLevel = False
            Main_Form.Panel.Controls.Add(PhaseFourViewing_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With

        Main_Form.btnDelivery.FillColor = Color.Transparent
        Main_Form.btnPickUp.FillColor = Color.Transparent
        Main_Form.btnSAP.FillColor = Color.Transparent
        Main_Form.btnBuyesRes.FillColor = Color.Orange
        Main_Form.btnSummary.FillColor = Color.Transparent
        Main_Form.btnDownload.FillColor = Color.Transparent
        Main_Form.btnFinance.FillColor = Color.Transparent
        Main_Form.btnLogistics.FillColor = Color.Transparent
        Main_Form.btnNoPO.FillColor = Color.Transparent

    End Sub

    Sub Load_Summary()
        With Summary_Form
            .TopLevel = False
            Main_Form.Panel.Controls.Add(Summary_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With

        Main_Form.btnDelivery.FillColor = Color.Transparent
        Main_Form.btnPickUp.FillColor = Color.Transparent
        Main_Form.btnSAP.FillColor = Color.Transparent
        Main_Form.btnBuyesRes.FillColor = Color.Transparent
        Main_Form.btnSummary.FillColor = Color.Orange
        Main_Form.btnDownload.FillColor = Color.Transparent
        Main_Form.btnFinance.FillColor = Color.Transparent
        Main_Form.btnLogistics.FillColor = Color.Transparent
        Main_Form.btnNoPO.FillColor = Color.Transparent

    End Sub

    Sub Load_DownloadFile()
        With DownloadFile_Form
            .TopLevel = False
            Main_Form.Panel.Controls.Add(DownloadFile_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With

        Main_Form.btnDelivery.FillColor = Color.Transparent
        Main_Form.btnPickUp.FillColor = Color.Transparent
        Main_Form.btnSAP.FillColor = Color.Transparent
        Main_Form.btnBuyesRes.FillColor = Color.Transparent
        Main_Form.btnSummary.FillColor = Color.Transparent
        Main_Form.btnDownload.FillColor = Color.Orange
        Main_Form.btnFinance.FillColor = Color.Transparent
        Main_Form.btnLogistics.FillColor = Color.Transparent
        Main_Form.btnNoPO.FillColor = Color.Transparent

    End Sub

    Public Project2_Trig As Integer ' 1 = Finance | 2 = Logistics

    Sub Load_Project2Form()

        With Project2_Form
            .TopLevel = False
            Main_Form.Panel.Controls.Add(Project2_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With

        Select Case Project2_Trig
            Case 1 ' 1 = Finance
                Main_Form.btnDelivery.FillColor = Color.Transparent
                Main_Form.btnPickUp.FillColor = Color.Transparent
                Main_Form.btnSAP.FillColor = Color.Transparent
                Main_Form.btnBuyesRes.FillColor = Color.Transparent
                Main_Form.btnSummary.FillColor = Color.Transparent
                Main_Form.btnDownload.FillColor = Color.Transparent
                Main_Form.btnFinance.FillColor = Color.Orange
                Main_Form.btnLogistics.FillColor = Color.Transparent
                Main_Form.btnNoPO.FillColor = Color.Transparent

            Case 2 ' 2 = Logistics

                Main_Form.btnDelivery.FillColor = Color.Transparent
                Main_Form.btnPickUp.FillColor = Color.Transparent
                Main_Form.btnSAP.FillColor = Color.Transparent
                Main_Form.btnBuyesRes.FillColor = Color.Transparent
                Main_Form.btnSummary.FillColor = Color.Transparent
                Main_Form.btnDownload.FillColor = Color.Transparent
                Main_Form.btnFinance.FillColor = Color.Transparent
                Main_Form.btnLogistics.FillColor = Color.Orange
                Main_Form.btnNoPO.FillColor = Color.Transparent
        End Select

    End Sub

    Sub Load_Project2ReceivedDocsForm()

        With Project2ReceivedDocs_Form
            .TopLevel = False
            Main_Form.Panel.Controls.Add(Project2ReceivedDocs_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With

        Main_Form.btnDelivery.Enabled = False
        Main_Form.btnPickUp.Enabled = False
        Main_Form.btnSAP.Enabled = False
        Main_Form.btnBuyesRes.Enabled = False
        Main_Form.btnSummary.Enabled = False
        Main_Form.btnDownload.Enabled = False
        Main_Form.btnFinance.Enabled = False
        Main_Form.btnLogistics.Enabled = False
        Main_Form.btnNoPO.Enabled = False

    End Sub

    Sub Load_NoPOForm()

        With NoPO_Form
            .TopLevel = False
            Main_Form.Panel.Controls.Add(NoPO_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With

        Main_Form.btnDelivery.FillColor = Color.Transparent
        Main_Form.btnPickUp.FillColor = Color.Transparent
        Main_Form.btnSAP.FillColor = Color.Transparent
        Main_Form.btnBuyesRes.FillColor = Color.Transparent
        Main_Form.btnSummary.FillColor = Color.Transparent
        Main_Form.btnDownload.FillColor = Color.Transparent
        Main_Form.btnFinance.FillColor = Color.Transparent
        Main_Form.btnLogistics.FillColor = Color.Transparent
        Main_Form.btnNoPO.FillColor = Color.Orange


    End Sub

    Sub Load_AddUserForm()

        With AddUser_Form
            .TopLevel = False
            Main_Form.Panel.Controls.Add(AddUser_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With

        Main_Form.btnDelivery.Enabled = False
        Main_Form.btnPickUp.Enabled = False
        Main_Form.btnSAP.Enabled = False
        Main_Form.btnBuyesRes.Enabled = False
        Main_Form.btnSummary.Enabled = False
        Main_Form.btnDownload.Enabled = False
        Main_Form.btnFinance.Enabled = False
        Main_Form.btnLogistics.Enabled = False
        Main_Form.btnNoPO.Enabled = False

    End Sub

    Sub Load_AddSupplierForm()

        With AddSupplier_Form
            .TopLevel = False
            Main_Form.Panel.Controls.Add(AddSupplier_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With

        Main_Form.btnDelivery.Enabled = False
        Main_Form.btnPickUp.Enabled = False
        Main_Form.btnSAP.Enabled = False
        Main_Form.btnBuyesRes.Enabled = False
        Main_Form.btnSummary.Enabled = False
        Main_Form.btnDownload.Enabled = False
        Main_Form.btnFinance.Enabled = False
        Main_Form.btnLogistics.Enabled = False
        Main_Form.btnNoPO.Enabled = False

    End Sub

    Sub Load_EditPhaseOneViewFOrm()
        With EditPhaseOneView_Form
            .TopLevel = False
            Form1.MasterPanel.Controls.Add(EditPhaseOneView_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With
    End Sub

    Sub Load_EditPhaseOneFOrm()
        With EditPhaseOne_Form
            .TopLevel = False
            Form1.MasterPanel.Controls.Add(EditPhaseOne_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With
    End Sub


    '=============================< PhaseOne_Form Code >=========================

    Sub PhaseOne_ClearDetails()
        PhaseOne_Form.cboDeliveryType.Text = Nothing
        PhaseOne_Form.cboSupplier.Text = Nothing
        PhaseOne_Form.cboSupplier.ReadOnly = False
        PhaseOne_Form.cboCategory.Text = Nothing
        PhaseOne_Form.txtDocPO.Clear()
        PhaseOne_Form.txtInvoiceNum.Clear()
        PhaseOne_Form.txtDRnumber.Clear()
        PhaseOne_Form.txtPEZA.Clear()
        PhaseOne_Form.cboOrigin.Text = Nothing
        PhaseOne_Form.txtAWB.Clear()
        PhaseOne_Form.cboDocStatus.Text = Nothing
        PhaseOne_Form.txtEndorseBy.Clear()
        PhaseOne_Form.txtRecEmail.Clear()
        PhaseOne_Form.txtAddEmail.Clear()
        PhaseOne_Form.txtEmailList.Clear()
        PhaseOne_Form.txtAttachment.Clear()
        PhaseOne_Form.txtDepartment.Clear()
        PhaseOne_Form.txtReceivedBy.Clear()
        'PhaseOne_Form.txtEnteredBy.Clear()
        PhaseOne_Form.txtRemarks.Clear()
        PhaseOne_Form.txtAttachment.Clear()

    End Sub

    '=============================< PhaseTwo_Form Code >=========================

    Public Sub ExportMyOrder(dgv As DataGridView, filePath As String)

        OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial

        Using package As New ExcelPackage()
            Dim ws = package.Workbook.Worksheets.Add("For Pick-up")

            ' --- Step 1: Define the columns you want to export ---

            Dim selectedCols_FinanceLog As String() = {
            "P1_DelType",
            "P1_Supplier",
            "P1_Category",
            "P1_Origin",
            "P1_DocPO",
            "P1_InvoiceNum",
            "P1_DRnum",
            "P1_PEZA",
            "P1_AWBBL",
            "P1_ReceiverEmail",
            "P1_Remarks",
            "P2_Status"
        }
            ' --- Step 2: Write column headers using DataGridView HeaderText ---
            Dim colIndex As Integer = 1
            For Each colName In selectedCols_FinanceLog
                If dgv.Columns.Contains(colName) Then
                    ws.Cells(1, colIndex).Value = dgv.Columns(colName).HeaderText
                    ws.Cells(1, colIndex).Style.Font.Bold = True
                    ws.Cells(1, colIndex).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(1, colIndex).Style.Fill.BackgroundColor.SetColor(Color.LightGray)
                    colIndex += 1
                End If
            Next

            ' --- Step 3: Write data rows ---
            Dim rowIndex As Integer = 2
            For Each row As DataGridViewRow In dgv.Rows
                If Not row.IsNewRow Then
                    colIndex = 1
                    For Each colName In selectedCols_FinanceLog
                        If dgv.Columns.Contains(colName) Then
                            ws.Cells(rowIndex, colIndex).Value = row.Cells(colName).Value
                            colIndex += 1
                        End If
                    Next
                    rowIndex += 1
                End If
            Next

            ' --- Step 4: Auto-fit columns ---
            ws.Cells(ws.Dimension.Address).AutoFitColumns()

            ' --- Step 5: Save file ---
            Dim fileInfo As New FileInfo(filePath)
            package.SaveAs(fileInfo)
        End Using
    End Sub

    '=============================< PhaseThree_Form Code >=========================

    Sub PhaseThreeClearDetails()
        PhaseThree_Form.txtSAPDoc.Clear()
        PhaseThree_Form.txtPOnum.Clear()
        PhaseThree_Form.txtSAPrem.Clear()
        PhaseThree_Form.cboHoldCode.Text = Nothing
        PhaseThree_Form.txtBuyersEmail.Clear()
        PhaseThree_Form.txtHC_rem.Clear()
        PhaseThree_Form.cboStatus.Text = Nothing

        PhaseThree_Form.txtEmailList.Clear()
        PhaseThree_Form.txtCCList.Clear()

        PhaseThree_Form.radEmailGroup.Checked = False
        PhaseThree_Form.radEmailIndividual.Checked = False
        PhaseThree_Form.radCCgroup.Checked = False
        PhaseThree_Form.radCCindividual.Checked = False
    End Sub

    '=============================< PhaseThreeViewing_Form Code >=========================

    Public SAP_DocumentNum_ID As Integer
    Sub PhaseThree_DocOne_clicked()

        PhaseThreeViewing_Form.cboSearch.Text = Nothing
        PhaseThreeViewing_Form.txtSearch.Clear()
        PhaseThreeViewing_Form.Search_go = True
        PhaseThreeViewing_Form.cboSupplier.Clear()

        SAP_DocumentNum_ID = 1

        Select Case PhaseThree_Section_Ind
            Case 1 ' Warehouse
                Show_dataFor_SAP_byCategory("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P3_BuyersEmail_1")

            Case 2 ' Spare Parts
                Show_dataFor_SAP_byCategory("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P3_BuyersEmail_1")

            Case 3 'Load All
                Show_dataFor_SAP("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P3_BuyersEmail_1")
        End Select

        PhaseThreeViewing_Form.btnDocOne.ForeColor = Color.White
        PhaseThreeViewing_Form.btnDocOne.FillColor = SystemColors.ActiveCaption

        PhaseThreeViewing_Form.btnDocTwo.ForeColor = Color.Black
        PhaseThreeViewing_Form.btnDocTwo.FillColor = Color.Transparent

        PhaseThreeViewing_Form.btnDocThree.ForeColor = Color.Black
        PhaseThreeViewing_Form.btnDocThree.FillColor = Color.Transparent

        Count_ForResponse_PhaseThreeViewing("P4_ReceivedDate_1", "P4_DateTime_1", "P3_Status_1")

    End Sub

    Sub PhaseThree_DocTwo_clicked()

        PhaseThreeViewing_Form.cboSearch.Text = Nothing
        PhaseThreeViewing_Form.txtSearch.Clear()
        PhaseThreeViewing_Form.Search_go = True
        PhaseThreeViewing_Form.cboSupplier.Clear()

        SAP_DocumentNum_ID = 2

        Select Case PhaseThree_Section_Ind
            Case 1 ' Warehouse
                Show_dataFor_SAP_byCategory("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P3_BuyersEmail_2")

            Case 2 ' Spare Parts
                Show_dataFor_SAP_byCategory("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P3_BuyersEmail_2")

            Case 3 'Load All
                Show_dataFor_SAP("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P3_BuyersEmail_2")
        End Select

        'Show_dataFor_SAP("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P3_BuyersEmail_2")

        PhaseThreeViewing_Form.btnDocOne.ForeColor = Color.Black
        PhaseThreeViewing_Form.btnDocOne.FillColor = Color.Transparent

        PhaseThreeViewing_Form.btnDocTwo.ForeColor = Color.White
        PhaseThreeViewing_Form.btnDocTwo.FillColor = SystemColors.ActiveCaption

        PhaseThreeViewing_Form.btnDocThree.ForeColor = Color.Black
        PhaseThreeViewing_Form.btnDocThree.FillColor = Color.Transparent

        Count_ForResponse_PhaseThreeViewing("P4_ReceivedDate_2", "P4_DateTime_2", "P3_Status_2")

    End Sub

    Sub PhaseThree_DocThree_clicked()

        PhaseThreeViewing_Form.cboSearch.Text = Nothing
        PhaseThreeViewing_Form.txtSearch.Clear()
        PhaseThreeViewing_Form.Search_go = True
        PhaseThreeViewing_Form.cboSupplier.Clear()

        SAP_DocumentNum_ID = 3

        Select Case PhaseThree_Section_Ind
            Case 1 ' Warehouse
                Show_dataFor_SAP_byCategory("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P3_BuyersEmail_3")

            Case 2 ' Spare Parts
                Show_dataFor_SAP_byCategory("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P3_BuyersEmail_3")

            Case 3 'Load All
                Show_dataFor_SAP("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P3_BuyersEmail_3")
        End Select

        'Show_dataFor_SAP("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P3_BuyersEmail_3")

        PhaseThreeViewing_Form.btnDocOne.ForeColor = Color.Black
        PhaseThreeViewing_Form.btnDocOne.FillColor = Color.Transparent

        PhaseThreeViewing_Form.btnDocTwo.ForeColor = Color.Black
        PhaseThreeViewing_Form.btnDocTwo.FillColor = Color.Transparent

        PhaseThreeViewing_Form.btnDocThree.ForeColor = Color.White
        PhaseThreeViewing_Form.btnDocThree.FillColor = SystemColors.ActiveCaption

        Count_ForResponse_PhaseThreeViewing("P4_ReceivedDate_3", "P4_DateTime_3", "P3_Status_3")

    End Sub

    Public selectedCols_PhaseThree As String()

    Public Sub ExportPhase3_SAP_Data(dgv As DataGridView, filePath As String)

        OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial

        Using package As New ExcelPackage()
            Dim ws = package.Workbook.Worksheets.Add("SAP Data")

            ' --- Step 1: Define the columns you want to export ---
            Select Case SAP_DocumentNum_ID
                Case 1
                    selectedCols_PhaseThree = {
                        "P1_DateTime",
                        "P1_DelType",
                        "P1_Supplier",
                        "P1_Category",
                        "P1_Origin",
                        "P1_DocPO",
                        "P1_InvoiceNum",
                        "P1_DRnum",
                        "P1_PEZA",
                        "P1_AWBBL",
                        "P1_ReceiverEmail",
                        "P1_ReceivedBy",
                        "P1_EnteredBy",
                        "P1_Remarks",
                        "P2_Status",
                        "P3_SAPDocNum_1",
                        "P3_POnum_1",
                        "P3_Remarks_1",
                        "P3_HoldCode_1",
                        "P3_HC_Remarks_1",
                        "P3_Status_1",
                        "P4_DateTime_1",
                        "P4_ReceivedDate_1",
                        "P4_POnum_1",
                        "P4_Response_1"
                    }

                Case 2
                    selectedCols_PhaseThree = {
                        "P1_DateTime",
                        "P1_DelType",
                        "P1_Supplier",
                        "P1_Category",
                        "P1_Origin",
                        "P1_DocPO",
                        "P1_InvoiceNum",
                        "P1_DRnum",
                        "P1_PEZA",
                        "P1_AWBBL",
                        "P1_ReceiverEmail",
                        "P1_ReceivedBy",
                        "P1_EnteredBy",
                        "P1_Remarks",
                        "P2_Status",
                        "P3_SAPDocNum_2",
                        "P3_POnum_2",
                        "P3_Remarks_2",
                        "P3_HoldCode_2",
                        "P3_HC_Remarks_2",
                        "P3_Status_2",
                        "P4_DateTime_2",
                        "P4_ReceivedDate_2",
                        "P4_POnum_2",
                        "P4_Response_2"
                    }

                Case 3

                    selectedCols_PhaseThree = {
                       "P1_DateTime",
                       "P1_DelType",
                       "P1_Supplier",
                       "P1_Category",
                       "P1_Origin",
                       "P1_DocPO",
                       "P1_InvoiceNum",
                       "P1_DRnum",
                       "P1_PEZA",
                       "P1_AWBBL",
                       "P1_ReceiverEmail",
                       "P1_ReceivedBy",
                        "P1_EnteredBy",
                       "P1_Remarks",
                       "P2_Status",
                       "P3_SAPDocNum_3",
                       "P3_POnum_3",
                       "P3_Remarks_3",
                       "P3_HoldCode_3",
                       "P3_HC_Remarks_3",
                       "P3_Status_3",
                       "P4_DateTime_3",
                       "P4_ReceivedDate_3",
                       "P4_POnum_3",
                       "P4_Response_3"
                   }
            End Select

            ' --- Step 2: Write column headers ---
            Dim colIndex As Integer = 1
            For Each colName In selectedCols_PhaseThree
                If dgv.Columns.Contains(colName) Then
                    ws.Cells(1, colIndex).Value = dgv.Columns(colName).HeaderText
                    ws.Cells(1, colIndex).Style.Font.Bold = True
                    ws.Cells(1, colIndex).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(1, colIndex).Style.Fill.BackgroundColor.SetColor(Color.LightGray)
                    colIndex += 1
                End If
            Next

            ' --- Step 3: Write data rows ---
            Dim rowIndex As Integer = 2
            For Each row As DataGridViewRow In dgv.Rows
                If Not row.IsNewRow Then
                    colIndex = 1
                    For Each colName In selectedCols_PhaseThree
                        If dgv.Columns.Contains(colName) Then
                            Dim cellValue = row.Cells(colName).Value

                            ' Check if this is a date column
                            If colName.ToLower().Contains("date") AndAlso cellValue IsNot Nothing AndAlso Not IsDBNull(cellValue) Then
                                Dim dt As DateTime
                                If TypeOf cellValue Is DateTime Then
                                    dt = CType(cellValue, DateTime)
                                ElseIf IsNumeric(cellValue) Then
                                    ' Convert from Excel serial if numeric
                                    dt = DateTime.FromOADate(Convert.ToDouble(cellValue))
                                Else
                                    ' Try parse string
                                    DateTime.TryParse(cellValue.ToString(), dt)
                                End If

                                ws.Cells(rowIndex, colIndex).Value = dt
                                ws.Cells(rowIndex, colIndex).Style.Numberformat.Format = "MM/dd/yyyy hh:mm AM/PM"
                            Else
                                ' Non-date values
                                ws.Cells(rowIndex, colIndex).Value = cellValue
                            End If

                            colIndex += 1
                        End If
                    Next
                    rowIndex += 1
                End If
            Next

            ' --- Step 4: Auto-fit columns ---
            ws.Cells(ws.Dimension.Address).AutoFitColumns()

            ' --- Step 5: Save file ---
            Dim fileInfo As New FileInfo(filePath)
            package.SaveAs(fileInfo)
        End Using
    End Sub


    '=============================< PhaseFourViewing_Form Code >=========================

    Public DocumentNum_ID As Integer
    Sub DocOne_clicked()

        DocumentNum_ID = 1
        If PhaseFourViewing_Form.cboBuyer.Text = "All" Then
            Show_dataFor_Buyers("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P3_BuyersEmail_1")

        Else
            Show_dataFor_Buyers_FilterBuyer("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_HoldCode_1", "P3_HC_Remarks_1", "P3_Status_1", "P4_DateTime_1", "P4_ReceivedDate_1", "P4_POnum_1", "P4_Response_1", "P3_BuyersEmail_1")
        End If
        PhaseFourViewing_Form.btnDocOne.ForeColor = Color.White
        PhaseFourViewing_Form.btnDocOne.FillColor = SystemColors.ActiveCaption

        PhaseFourViewing_Form.btnDocTwo.ForeColor = Color.Black
        PhaseFourViewing_Form.btnDocTwo.FillColor = Color.Transparent

        PhaseFourViewing_Form.btnDocThree.ForeColor = Color.Black
        PhaseFourViewing_Form.btnDocThree.FillColor = Color.Transparent

        Count_ForResponse_Buyer("P4_ReceivedDate_1", "P4_DateTime_1", "P3_Status_1")

    End Sub

    Sub DocTwo_clicked()

        DocumentNum_ID = 2
        If PhaseFourViewing_Form.cboBuyer.Text = "All" Then
            Show_dataFor_Buyers("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P3_BuyersEmail_2")
        Else
            Show_dataFor_Buyers_FilterBuyer("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_HoldCode_2", "P3_HC_Remarks_2", "P3_Status_2", "P4_DateTime_2", "P4_ReceivedDate_2", "P4_POnum_2", "P4_Response_2", "P3_BuyersEmail_2")
        End If
        PhaseFourViewing_Form.btnDocOne.ForeColor = Color.Black
        PhaseFourViewing_Form.btnDocOne.FillColor = Color.Transparent

        PhaseFourViewing_Form.btnDocTwo.ForeColor = Color.White
        PhaseFourViewing_Form.btnDocTwo.FillColor = SystemColors.ActiveCaption

        PhaseFourViewing_Form.btnDocThree.ForeColor = Color.Black
        PhaseFourViewing_Form.btnDocThree.FillColor = Color.Transparent

        Count_ForResponse_Buyer("P4_ReceivedDate_2", "P4_DateTime_2", "P3_Status_2")

    End Sub

    Sub DocThree_clicked()

        DocumentNum_ID = 3
        If PhaseFourViewing_Form.cboBuyer.Text = "All" Then
            Show_dataFor_Buyers("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P3_BuyersEmail_3")
        Else
            Show_dataFor_Buyers_FilterBuyer("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_HoldCode_3", "P3_HC_Remarks_3", "P3_Status_3", "P4_DateTime_3", "P4_ReceivedDate_3", "P4_POnum_3", "P4_Response_3", "P3_BuyersEmail_3")

        End If
        PhaseFourViewing_Form.btnDocOne.ForeColor = Color.Black
        PhaseFourViewing_Form.btnDocOne.FillColor = Color.Transparent

        PhaseFourViewing_Form.btnDocTwo.ForeColor = Color.Black
        PhaseFourViewing_Form.btnDocTwo.FillColor = Color.Transparent

        PhaseFourViewing_Form.btnDocThree.ForeColor = Color.White
        PhaseFourViewing_Form.btnDocThree.FillColor = SystemColors.ActiveCaption

        Count_ForResponse_Buyer("P4_ReceivedDate_3", "P4_DateTime_3", "P3_Status_3")

    End Sub

    Public selectedCols_PhaseFour As String()

    Public Sub ExportPhaseFour_SAP_Data(dgv As DataGridView, filePath As String)

        OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial

        Using package As New ExcelPackage()
            Dim ws = package.Workbook.Worksheets.Add("Buyers Response Data")

            ' --- Step 1: Define the columns you want to export ---
            Select Case DocumentNum_ID
                Case 1
                    selectedCols_PhaseFour = {
                        "P1_DateTime",
                        "P1_DelType",
                        "P1_Supplier",
                        "P1_Category",
                        "P1_Origin",
                        "P1_DocPO",
                        "P1_InvoiceNum",
                        "P1_DRnum",
                        "P1_PEZA",
                        "P1_AWBBL",
                        "P1_ReceiverEmail",
                        "P1_ReceivedBy",
                        "P1_EnteredBy",
                        "P1_Remarks",
                        "P2_Status",
                        "P3_SAPDocNum_1",
                        "P3_POnum_1",
                        "P3_Remarks_1",
                        "P3_HoldCode_1",
                        "P3_HC_Remarks_1",
                        "P3_Status_1",
                        "P4_DateTime_1",
                        "P4_ReceivedDate_1",
                        "P3_BuyersEmail_1",
                        "P4_POnum_1",
                        "P4_Response_1"
                    }

                Case 2
                    selectedCols_PhaseFour = {
                        "P1_DateTime",
                        "P1_DelType",
                        "P1_Supplier",
                        "P1_Category",
                        "P1_Origin",
                        "P1_DocPO",
                        "P1_InvoiceNum",
                        "P1_DRnum",
                        "P1_PEZA",
                        "P1_AWBBL",
                        "P1_ReceiverEmail",
                        "P1_ReceivedBy",
                        "P1_EnteredBy",
                        "P1_Remarks",
                        "P2_Status",
                        "P3_SAPDocNum_2",
                        "P3_POnum_2",
                        "P3_Remarks_2",
                        "P3_HoldCode_2",
                        "P3_HC_Remarks_2",
                        "P3_Status_2",
                        "P4_DateTime_2",
                        "P4_ReceivedDate_2",
                        "P3_BuyersEmail_2",
                        "P4_POnum_2",
                        "P4_Response_2"
                    }

                Case 3

                    selectedCols_PhaseFour = {
                       "P1_DateTime",
                       "P1_DelType",
                       "P1_Supplier",
                       "P1_Category",
                       "P1_Origin",
                       "P1_DocPO",
                       "P1_InvoiceNum",
                       "P1_DRnum",
                       "P1_PEZA",
                       "P1_AWBBL",
                       "P1_ReceiverEmail",
                       "P1_ReceivedBy",
                        "P1_EnteredBy",
                       "P1_Remarks",
                       "P2_Status",
                       "P3_SAPDocNum_3",
                       "P3_POnum_3",
                       "P3_Remarks_3",
                       "P3_HoldCode_3",
                       "P3_HC_Remarks_3",
                       "P3_Status_3",
                       "P4_DateTime_3",
                       "P4_ReceivedDate_3",
                       "P3_BuyersEmail_3",
                       "P4_POnum_3",
                       "P4_Response_3"
                   }
            End Select

            ' --- Step 2: Write column headers ---
            Dim colIndex As Integer = 1
            For Each colName In selectedCols_PhaseFour
                If dgv.Columns.Contains(colName) Then
                    ws.Cells(1, colIndex).Value = dgv.Columns(colName).HeaderText
                    ws.Cells(1, colIndex).Style.Font.Bold = True
                    ws.Cells(1, colIndex).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(1, colIndex).Style.Fill.BackgroundColor.SetColor(Color.LightGray)
                    colIndex += 1
                End If
            Next

            ' --- Step 3: Write data rows ---
            Dim rowIndex As Integer = 2
            For Each row As DataGridViewRow In dgv.Rows
                If Not row.IsNewRow Then
                    colIndex = 1
                    For Each colName In selectedCols_PhaseFour
                        If dgv.Columns.Contains(colName) Then
                            Dim cellValue = row.Cells(colName).Value

                            ' Check if this is a date column
                            If colName.ToLower().Contains("date") AndAlso cellValue IsNot Nothing AndAlso Not IsDBNull(cellValue) Then
                                Dim dt As DateTime
                                If TypeOf cellValue Is DateTime Then
                                    dt = CType(cellValue, DateTime)
                                ElseIf IsNumeric(cellValue) Then
                                    ' Convert from Excel serial if numeric
                                    dt = DateTime.FromOADate(Convert.ToDouble(cellValue))
                                Else
                                    ' Try parse string
                                    DateTime.TryParse(cellValue.ToString(), dt)
                                End If

                                ws.Cells(rowIndex, colIndex).Value = dt
                                ws.Cells(rowIndex, colIndex).Style.Numberformat.Format = "MM/dd/yyyy hh:mm AM/PM"
                            Else
                                ' Non-date values
                                ws.Cells(rowIndex, colIndex).Value = cellValue
                            End If

                            colIndex += 1
                        End If
                    Next
                    rowIndex += 1
                End If
            Next

            ' --- Step 4: Auto-fit columns ---
            ws.Cells(ws.Dimension.Address).AutoFitColumns()

            ' --- Step 5: Save file ---
            Dim fileInfo As New FileInfo(filePath)
            package.SaveAs(fileInfo)
        End Using
    End Sub

    '=============================< Summary_Form Code >=========================

    Public RA_Summary_byCateg As Integer

    Sub btnWH_clicked()

        RA_Summary_byCateg = 1
        Summary_Form.btnReload.Visible = True

        'Show_Summary_byCategory_withLIM("Warehouse")

        Summary_Form.btnWH.ForeColor = Color.White
        Summary_Form.btnWH.FillColor = SystemColors.ActiveCaption

        Summary_Form.btnSP.ForeColor = Color.Black
        Summary_Form.btnSP.FillColor = Color.Transparent

        Summary_Form.btnLoadAll.ForeColor = Color.Black
        Summary_Form.btnLoadAll.FillColor = Color.Transparent


        If String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Show_Summary_byCategory_withLIM("Warehouse")

        End If

        ' Documnet number Search only
        If Not String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Select Case Summary_Form.cboSearch.Text
                Case "P.O #"
                    Summary_Search_byControls("P1_DocPO", Summary_Form.txtSearch.Text)
                Case "Invoice #"
                    Summary_Search_byControls("P1_InvoiceNum", Summary_Form.txtSearch.Text)
                Case "DR #"
                    Summary_Search_byControls("P1_DRnum", Summary_Form.txtSearch.Text)
                Case "AWB/ BL"
                    Summary_Search_byControls("P1_AWBBL", Summary_Form.txtSearch.Text)
            End Select
        End If

        ' Receiver Search only
        If String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Summary_Search_byControls("P1_ReceiverEmail", Summary_Form.txtRecEmail.Text)

        End If

        ' Supplier Search only
        If String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Summary_Search_byControls("P1_Supplier", Summary_Form.cboSupplier.Text)

        End If

        '=============================< Seacrh by Two Controls >=============================

        ' Dcoument number and Receiver Search only
        If Not String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Select Case Summary_Form.cboSearch.Text
                Case "P.O #"
                    Summary_Search_byTWO_Controls("P1_DocPO", Summary_Form.txtSearch.Text, "P1_ReceiverEmail", Summary_Form.txtRecEmail.Text)
                Case "Invoice #"
                    Summary_Search_byTWO_Controls("P1_InvoiceNum", Summary_Form.txtSearch.Text, "P1_ReceiverEmail", Summary_Form.txtRecEmail.Text)
                Case "DR #"
                    Summary_Search_byTWO_Controls("P1_DRnum", Summary_Form.txtSearch.Text, "P1_ReceiverEmail", Summary_Form.txtRecEmail.Text)
                Case "AWB/ BL"
                    Summary_Search_byTWO_Controls("P1_AWBBL", Summary_Form.txtSearch.Text, "P1_ReceiverEmail", Summary_Form.txtRecEmail.Text)
            End Select

        End If

        ' Dcoument number and Supplier Search only
        If Not String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Select Case Summary_Form.cboSearch.Text
                Case "P.O #"
                    Summary_Search_byTWO_Controls("P1_DocPO", Summary_Form.txtSearch.Text, "P1_Supplier", Summary_Form.cboSupplier.Text)
                Case "Invoice #"
                    Summary_Search_byTWO_Controls("P1_InvoiceNum", Summary_Form.txtSearch.Text, "P1_Supplier", Summary_Form.cboSupplier.Text)
                Case "DR #"
                    Summary_Search_byTWO_Controls("P1_DRnum", Summary_Form.txtSearch.Text, "P1_Supplier", Summary_Form.cboSupplier.Text)
                Case "AWB/ BL"
                    Summary_Search_byTWO_Controls("P1_AWBBL", Summary_Form.txtSearch.Text, "P1_Supplier", Summary_Form.cboSupplier.Text)
            End Select

        End If

        ' Receiver number and Supplier Search only
        If String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Summary_Search_byTWO_Controls("P1_ReceiverEmail", Summary_Form.txtRecEmail.Text, "P1_Supplier", Summary_Form.cboSupplier.Text)

        End If

        '=============================< Seacrh by Three Controls >=============================

        ' Search all
        If Not String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Select Case Summary_Form.cboSearch.Text
                Case "P.O #"
                    Summary_Search("P1_DocPO", Summary_Form.txtSearch.Text, Summary_Form.txtRecEmail.Text, Summary_Form.cboSupplier.Text)
                Case "Invoice #"
                    Summary_Search("P1_InvoiceNum", Summary_Form.txtSearch.Text, Summary_Form.txtRecEmail.Text, Summary_Form.cboSupplier.Text)
                Case "DR #"
                    Summary_Search("P1_DRnum", Summary_Form.txtSearch.Text, Summary_Form.txtRecEmail.Text, Summary_Form.cboSupplier.Text)
                Case "AWB/ BL"
                    Summary_Search("P1_AWBBL", Summary_Form.txtSearch.Text, Summary_Form.txtRecEmail.Text, Summary_Form.cboSupplier.Text)
            End Select
        End If


    End Sub

    Sub btnSP_clicked()

        RA_Summary_byCateg = 2
        Summary_Form.btnReload.Visible = True

        'Show_Summary_byCategory_withLIM("Spare Parts")

        Summary_Form.btnWH.ForeColor = Color.Black
        Summary_Form.btnWH.FillColor = Color.Transparent

        Summary_Form.btnSP.ForeColor = Color.White
        Summary_Form.btnSP.FillColor = SystemColors.ActiveCaption

        Summary_Form.btnLoadAll.ForeColor = Color.Black
        Summary_Form.btnLoadAll.FillColor = Color.Transparent

        If String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Show_Summary_byCategory_withLIM("Spare Parts")

        End If

        ' Documnet number Search only
        If Not String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Select Case Summary_Form.cboSearch.Text
                Case "P.O #"
                    Summary_Search_byControls("P1_DocPO", Summary_Form.txtSearch.Text)
                Case "Invoice #"
                    Summary_Search_byControls("P1_InvoiceNum", Summary_Form.txtSearch.Text)
                Case "DR #"
                    Summary_Search_byControls("P1_DRnum", Summary_Form.txtSearch.Text)
                Case "AWB/ BL"
                    Summary_Search_byControls("P1_AWBBL", Summary_Form.txtSearch.Text)
            End Select
        End If

        ' Receiver Search only
        If String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Summary_Search_byControls("P1_ReceiverEmail", Summary_Form.txtRecEmail.Text)

        End If

        ' Supplier Search only
        If String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Summary_Search_byControls("P1_Supplier", Summary_Form.cboSupplier.Text)

        End If

        '=============================< Seacrh by Two Controls >=============================

        ' Dcoument number and Receiver Search only
        If Not String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Select Case Summary_Form.cboSearch.Text
                Case "P.O #"
                    Summary_Search_byTWO_Controls("P1_DocPO", Summary_Form.txtSearch.Text, "P1_ReceiverEmail", Summary_Form.txtRecEmail.Text)
                Case "Invoice #"
                    Summary_Search_byTWO_Controls("P1_InvoiceNum", Summary_Form.txtSearch.Text, "P1_ReceiverEmail", Summary_Form.txtRecEmail.Text)
                Case "DR #"
                    Summary_Search_byTWO_Controls("P1_DRnum", Summary_Form.txtSearch.Text, "P1_ReceiverEmail", Summary_Form.txtRecEmail.Text)
                Case "AWB/ BL"
                    Summary_Search_byTWO_Controls("P1_AWBBL", Summary_Form.txtSearch.Text, "P1_ReceiverEmail", Summary_Form.txtRecEmail.Text)
            End Select

        End If

        ' Dcoument number and Supplier Search only
        If Not String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Select Case Summary_Form.cboSearch.Text
                Case "P.O #"
                    Summary_Search_byTWO_Controls("P1_DocPO", Summary_Form.txtSearch.Text, "P1_Supplier", Summary_Form.cboSupplier.Text)
                Case "Invoice #"
                    Summary_Search_byTWO_Controls("P1_InvoiceNum", Summary_Form.txtSearch.Text, "P1_Supplier", Summary_Form.cboSupplier.Text)
                Case "DR #"
                    Summary_Search_byTWO_Controls("P1_DRnum", Summary_Form.txtSearch.Text, "P1_Supplier", Summary_Form.cboSupplier.Text)
                Case "AWB/ BL"
                    Summary_Search_byTWO_Controls("P1_AWBBL", Summary_Form.txtSearch.Text, "P1_Supplier", Summary_Form.cboSupplier.Text)
            End Select

        End If

        ' Receiver number and Supplier Search only
        If String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Summary_Search_byTWO_Controls("P1_ReceiverEmail", Summary_Form.txtRecEmail.Text, "P1_Supplier", Summary_Form.cboSupplier.Text)

        End If

        '=============================< Seacrh by Three Controls >=============================

        ' Search all
        If Not String.IsNullOrWhiteSpace(Summary_Form.txtSearch.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.txtRecEmail.Text) AndAlso Not String.IsNullOrWhiteSpace(Summary_Form.cboSupplier.Text) Then

            Select Case Summary_Form.cboSearch.Text
                Case "P.O #"
                    Summary_Search("P1_DocPO", Summary_Form.txtSearch.Text, Summary_Form.txtRecEmail.Text, Summary_Form.cboSupplier.Text)
                Case "Invoice #"
                    Summary_Search("P1_InvoiceNum", Summary_Form.txtSearch.Text, Summary_Form.txtRecEmail.Text, Summary_Form.cboSupplier.Text)
                Case "DR #"
                    Summary_Search("P1_DRnum", Summary_Form.txtSearch.Text, Summary_Form.txtRecEmail.Text, Summary_Form.cboSupplier.Text)
                Case "AWB/ BL"
                    Summary_Search("P1_AWBBL", Summary_Form.txtSearch.Text, Summary_Form.txtRecEmail.Text, Summary_Form.cboSupplier.Text)
            End Select
        End If

    End Sub

    Sub btnLA_clicked()

        RA_Summary_byCateg = 3
        Show_Summary()
        Summary_Form.btnReload.Visible = False

        Summary_Form.btnWH.ForeColor = Color.Black
        Summary_Form.btnWH.FillColor = Color.Transparent

        Summary_Form.btnSP.ForeColor = Color.Black
        Summary_Form.btnSP.FillColor = Color.Transparent

        Summary_Form.btnLoadAll.ForeColor = Color.White
        Summary_Form.btnLoadAll.FillColor = SystemColors.ActiveCaption

    End Sub

    Public selectedCols_Summary As String()

    Public Sub ExportSummary(dgv As DataGridView, filePath As String)

        OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial

        Using package As New ExcelPackage()
            Dim ws = package.Workbook.Worksheets.Add("Summary")

            selectedCols_Summary = {
                        "P1_DateTime",
                        "P1_DelType",
                        "P1_Supplier",
                        "P1_Category",
                        "P1_Origin",
                        "P1_DocPO",
                        "P1_InvoiceNum",
                        "P1_DRnum",
                        "P1_PEZA",
                        "P1_AWBBL",
                        "P1_ReceiverEmail",
                        "P1_ReceivedBy",
                        "P1_EnteredBy",
                        "P1_Remarks",
                        "P2_DateTime",
                        "P2_TotalTime",
                        "P2_PickupBy",
                        "P2_EndorseBy",
                        "P2_Status",
                        "P2_Remarks",
                        "P3_SAPDocNum_1",
                        "P3_POnum_1",
                        "P3_Remarks_1",
                        "P3_DateTime_1",
                        "P3_HoldCode_1",
                        "P3_BuyersEmail_1",
                        "P3_HC_Remarks_1",
                        "P3_Status_1",
                        "P3_SAP_Total_Hrs_1",
                        "P3_CompletedBy_1",
                        "P4_DateTime_1",
                        "P4_ReceivedDate_1",
                        "P4_POnum_1",
                        "P4_Response_1",
                        "P4_Response_Total_Hrs_1",
                        "P3_SAPDocNum_2",
                        "P3_POnum_2",
                        "P3_Remarks_2",
                        "P3_DateTime_2",
                        "P3_HoldCode_2",
                        "P3_BuyersEmail_2",
                        "P3_HC_Remarks_2",
                        "P3_Status_2",
                        "P3_SAP_Total_Hrs_2",
                        "P3_CompletedBy_2",
                        "P4_DateTime_2",
                        "P4_ReceivedDate_2",
                        "P4_POnum_2",
                        "P4_Response_2",
                        "P4_Response_Total_Hrs_2",
                        "P3_SAPDocNum_3",
                        "P3_POnum_3",
                        "P3_Remarks_3",
                        "P3_DateTime_3",
                        "P3_HoldCode_3",
                        "P3_BuyersEmail_3",
                        "P3_HC_Remarks_3",
                        "P3_Status_3",
                        "P3_SAP_Total_Hrs_3",
                        "P3_CompletedBy_3",
                        "P4_DateTime_3",
                        "P4_ReceivedDate_3",
                        "P4_POnum_3",
                        "P4_Response_3",
                        "P4_Response_Total_Hrs_3",
                        "Pro2_Finance_RecDate",
                        "Pro2_Finance_Total_Hrs",
                        "Pro2_Finance_Status",
                        "Pro2_Finance_Receiver",
                        "Pro2_Finance_Remarks",
                        "Pro2_Logistics_RecDate",
                        "Pro2_Logistics_Total_Hrs",
                        "Pro2_Logistics_Status",
                        "Pro2_Logistics_Receiver",
                        "Pro2_Logistics_Remarks"
                    }

            ' --- Step 2: Write column headers ---
            Dim colIndex As Integer = 1
            For Each colName In selectedCols_Summary
                If dgv.Columns.Contains(colName) Then
                    ws.Cells(1, colIndex).Value = dgv.Columns(colName).HeaderText
                    ws.Cells(1, colIndex).Style.Font.Bold = True
                    ws.Cells(1, colIndex).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(1, colIndex).Style.Fill.BackgroundColor.SetColor(Color.LightGray)
                    colIndex += 1
                End If
            Next

            ' --- Step 3: Write data rows ---
            Dim rowIndex As Integer = 2
            For Each row As DataGridViewRow In dgv.Rows
                If Not row.IsNewRow Then
                    colIndex = 1
                    For Each colName In selectedCols_Summary
                        If dgv.Columns.Contains(colName) Then
                            Dim cellValue = row.Cells(colName).Value

                            ' Check if this is a date column
                            If colName.ToLower().Contains("date") AndAlso cellValue IsNot Nothing AndAlso Not IsDBNull(cellValue) Then
                                Dim dt As DateTime
                                If TypeOf cellValue Is DateTime Then
                                    dt = CType(cellValue, DateTime)
                                ElseIf IsNumeric(cellValue) Then
                                    ' Convert from Excel serial if numeric
                                    dt = DateTime.FromOADate(Convert.ToDouble(cellValue))
                                Else
                                    ' Try parse string
                                    DateTime.TryParse(cellValue.ToString(), dt)
                                End If

                                ws.Cells(rowIndex, colIndex).Value = dt
                                ws.Cells(rowIndex, colIndex).Style.Numberformat.Format = "MM/dd/yyyy hh:mm AM/PM"
                            Else
                                ' Non-date values
                                ws.Cells(rowIndex, colIndex).Value = cellValue
                            End If

                            colIndex += 1
                        End If
                    Next
                    rowIndex += 1
                End If
            Next

            ' --- Step 4: Auto-fit columns ---
            ws.Cells(ws.Dimension.Address).AutoFitColumns()

            ' --- Step 5: Save file ---
            Dim fileInfo As New FileInfo(filePath)
            package.SaveAs(fileInfo)
        End Using
    End Sub

    '=============================< Project2_Form Code >=========================

    Public Project2_Categ_ID As Integer ' 1 = Warehouse | 2 = Spare Parts | 3 = All

    Sub Project2_WH_clicked()

        Project2_Categ_ID = 1 ' Warehouse

        Select Case Project2_Trig
            Case 1
                Show_Project2("Pro2_Finance_Indicator", "Pro2_Finance_Remarks")
            Case 2
                Show_Project2("Pro2_Logistics_Indicator", "Pro2_Logistics_Remarks")
        End Select

        Project2_Form.cboSearch.Text = Nothing
        Project2_Form.txtSearch.Clear()
        Project2_Form.Search_go = True
        Project2_Form.cboSupplier.Clear()


        Project2_Form.btnWH.ForeColor = Color.White
        Project2_Form.btnWH.FillColor = SystemColors.ActiveCaption

        Project2_Form.btnSP.ForeColor = Color.Black
        Project2_Form.btnSP.FillColor = Color.Transparent

        Project2_Form.btnAll.ForeColor = Color.Black
        Project2_Form.btnAll.FillColor = Color.Transparent

    End Sub

    Sub Project2_SP_clicked()

        Project2_Categ_ID = 2 ' Spare Parts

        Select Case Project2_Trig
            Case 1
                Show_Project2("Pro2_Finance_Indicator", "Pro2_Finance_Remarks")
            Case 2
                Show_Project2("Pro2_Logistics_Indicator", "Pro2_Logistics_Remarks")
        End Select

        Project2_Form.cboSearch.Text = Nothing
        Project2_Form.txtSearch.Clear()
        Project2_Form.Search_go = True
        Project2_Form.cboSupplier.Clear()


        Project2_Form.btnWH.ForeColor = Color.Black
        Project2_Form.btnWH.FillColor = Color.Transparent

        Project2_Form.btnSP.ForeColor = Color.White
        Project2_Form.btnSP.FillColor = SystemColors.ActiveCaption

        Project2_Form.btnAll.ForeColor = Color.Black
        Project2_Form.btnAll.FillColor = Color.Transparent

    End Sub

    Sub Project2_LoadAll_clicked()

        Project2_Categ_ID = 3 ' All

        Select Case Project2_Trig
            Case 1
                Show_Project2("Pro2_Finance_Indicator", "Pro2_Finance_Remarks")
            Case 2
                Show_Project2("Pro2_Logistics_Indicator", "Pro2_Logistics_Remarks")
        End Select

        Project2_Form.cboSearch.Text = Nothing
        Project2_Form.txtSearch.Clear()
        Project2_Form.Search_go = True
        Project2_Form.cboSupplier.Clear()


        Project2_Form.btnWH.ForeColor = Color.Black
        Project2_Form.btnWH.FillColor = Color.Transparent

        Project2_Form.btnSP.ForeColor = Color.Black
        Project2_Form.btnSP.FillColor = Color.Transparent

        Project2_Form.btnAll.ForeColor = Color.White
        Project2_Form.btnAll.FillColor = SystemColors.ActiveCaption

    End Sub

    Public selectedCols_ForReceiveDocs As String()

    Public Sub Export_ForReceiveDocs(dgv As DataGridView, filePath As String)

        OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial

        Using package As New ExcelPackage()
            Dim ws = package.Workbook.Worksheets.Add("For Receiving Documents")

            ' --- Step 1: Define the columns you want to export ---
            Select Case Project2_Trig
                Case 1 ' Finance
                    selectedCols_ForReceiveDocs = {
                      "P1_DateTime",
                      "P1_DelType",
                      "P1_Supplier",
                      "P1_Category",
                      "P1_Origin",
                      "P1_DocPO",
                      "P1_InvoiceNum",
                      "P1_DRnum",
                      "P1_PEZA",
                      "P1_AWBBL",
                      "P1_ReceiverEmail",
                      "P1_Remarks",
                      "Pro2_Finance_Remarks"
                  }

                Case 2 ' Logistics
                    selectedCols_ForReceiveDocs = {
                      "P1_DateTime",
                      "P1_DelType",
                      "P1_Supplier",
                      "P1_Category",
                      "P1_Origin",
                      "P1_DocPO",
                      "P1_InvoiceNum",
                      "P1_DRnum",
                      "P1_PEZA",
                      "P1_AWBBL",
                      "P1_ReceiverEmail",
                      "P1_Remarks",
                      "Pro2_Logistics_Remarks"
                  }
            End Select

            ' --- Step 2: Write column headers ---
            Dim colIndex As Integer = 1
            For Each colName In selectedCols_ForReceiveDocs
                If dgv.Columns.Contains(colName) Then
                    ws.Cells(1, colIndex).Value = dgv.Columns(colName).HeaderText
                    ws.Cells(1, colIndex).Style.Font.Bold = True
                    ws.Cells(1, colIndex).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(1, colIndex).Style.Fill.BackgroundColor.SetColor(Color.LightGray)
                    colIndex += 1
                End If
            Next

            ' --- Step 3: Write data rows ---
            Dim rowIndex As Integer = 2
            For Each row As DataGridViewRow In dgv.Rows
                If Not row.IsNewRow Then
                    colIndex = 1
                    For Each colName In selectedCols_ForReceiveDocs
                        If dgv.Columns.Contains(colName) Then
                            Dim cellValue = row.Cells(colName).Value

                            ' Check if this is a date column
                            If colName.ToLower().Contains("datetime") AndAlso cellValue IsNot Nothing AndAlso Not IsDBNull(cellValue) Then
                                Dim dt As DateTime
                                If TypeOf cellValue Is DateTime Then
                                    dt = CType(cellValue, DateTime)
                                ElseIf IsNumeric(cellValue) Then
                                    ' Convert from Excel serial if numeric
                                    dt = DateTime.FromOADate(Convert.ToDouble(cellValue))
                                Else
                                    ' Try parse string
                                    DateTime.TryParse(cellValue.ToString(), dt)
                                End If

                                ws.Cells(rowIndex, colIndex).Value = dt
                                ws.Cells(rowIndex, colIndex).Style.Numberformat.Format = "MM/dd/yyyy hh:mm AM/PM"
                            Else
                                ' Non-date values
                                ws.Cells(rowIndex, colIndex).Value = cellValue
                            End If

                            colIndex += 1
                        End If
                    Next
                    rowIndex += 1
                End If
            Next

            ' --- Step 4: Auto-fit columns ---
            ws.Cells(ws.Dimension.Address).AutoFitColumns()

            ' --- Step 5: Save file ---
            Dim fileInfo As New FileInfo(filePath)
            package.SaveAs(fileInfo)
        End Using
    End Sub

    '=============================< Project2ReceivedDocs_Form Code >=========================

    Public Project2_RecDocsCateg_ID As Integer ' 1 = Warehouse | 2 = Spare Parts | 3 = All

    Sub Project2_RecDocs_WH_clicked()

        Project2_RecDocsCateg_ID = 1 ' Warehouse

        Select Case Project2_Trig
            Case 1 ' 1 = Finance
                Show_Project2_RcvdDocs_ByDate("Pro2_Finance_Indicator", "Pro2_Finance_Status", "Pro2_Finance_RecDate", "Pro2_Finance_Receiver", "Pro2_Finance_Remarks")

            Case 2 ' 2 = Logistics
                Show_Project2_RcvdDocs_ByDate("Pro2_Logistics_Indicator", "Pro2_Logistics_Status", "Pro2_Logistics_RecDate", "Pro2_Logistics_Receiver", "Pro2_Logistics_Remarks")
        End Select

        Project2ReceivedDocs_Form.cboSearch.Text = Nothing
        Project2ReceivedDocs_Form.txtSearch.Clear()
        Project2ReceivedDocs_Form.Search_go = True
        'Project2ReceivedDocs_Form.cboSupplier.Clear()


        Project2ReceivedDocs_Form.btnWH.ForeColor = Color.White
        Project2ReceivedDocs_Form.btnWH.FillColor = SystemColors.ActiveCaption

        Project2ReceivedDocs_Form.btnSP.ForeColor = Color.Black
        Project2ReceivedDocs_Form.btnSP.FillColor = Color.Transparent

        Project2ReceivedDocs_Form.btnAll.ForeColor = Color.Black
        Project2ReceivedDocs_Form.btnAll.FillColor = Color.Transparent

    End Sub

    Sub Project2_RecDocs_SP_clicked()

        Project2_RecDocsCateg_ID = 2 ' Spare Parts

        Select Case Project2_Trig
            Case 1 ' 1 = Finance
                Show_Project2_RcvdDocs_ByDate("Pro2_Finance_Indicator", "Pro2_Finance_Status", "Pro2_Finance_RecDate", "Pro2_Finance_Receiver", "Pro2_Finance_Remarks")

            Case 2 ' 2 = Logistics
                Show_Project2_RcvdDocs_ByDate("Pro2_Logistics_Indicator", "Pro2_Logistics_Status", "Pro2_Logistics_RecDate", "Pro2_Logistics_Receiver", "Pro2_Logistics_Remarks")
        End Select

        Project2ReceivedDocs_Form.cboSearch.Text = Nothing
        Project2ReceivedDocs_Form.txtSearch.Clear()
        Project2ReceivedDocs_Form.Search_go = True
        'Project2ReceivedDocs_Form.cboSupplier.Clear()


        Project2ReceivedDocs_Form.btnWH.ForeColor = Color.Black
        Project2ReceivedDocs_Form.btnWH.FillColor = Color.Transparent

        Project2ReceivedDocs_Form.btnSP.ForeColor = Color.White
        Project2ReceivedDocs_Form.btnSP.FillColor = SystemColors.ActiveCaption

        Project2ReceivedDocs_Form.btnAll.ForeColor = Color.Black
        Project2ReceivedDocs_Form.btnAll.FillColor = Color.Transparent

    End Sub

    Sub Project2_RecDocs_LoadAll_clicked()

        Project2_RecDocsCateg_ID = 3 ' All

        Select Case Project2_Trig
            Case 1 ' 1 = Finance
                Show_Project2_RcvdDocs_ByDate("Pro2_Finance_Indicator", "Pro2_Finance_Status", "Pro2_Finance_RecDate", "Pro2_Finance_Receiver", "Pro2_Finance_Remarks")

            Case 2 ' 2 = Logistics
                Show_Project2_RcvdDocs_ByDate("Pro2_Logistics_Indicator", "Pro2_Logistics_Status", "Pro2_Logistics_RecDate", "Pro2_Logistics_Receiver", "Pro2_Logistics_Remarks")
        End Select

        Project2ReceivedDocs_Form.cboSearch.Text = Nothing
        Project2ReceivedDocs_Form.txtSearch.Clear()
        Project2ReceivedDocs_Form.Search_go = True
        'Project2ReceivedDocs_Form.cboSupplier.Clear()


        Project2ReceivedDocs_Form.btnWH.ForeColor = Color.Black
        Project2ReceivedDocs_Form.btnWH.FillColor = Color.Transparent

        Project2ReceivedDocs_Form.btnSP.ForeColor = Color.Black
        Project2ReceivedDocs_Form.btnSP.FillColor = Color.Transparent

        Project2ReceivedDocs_Form.btnAll.ForeColor = Color.White
        Project2ReceivedDocs_Form.btnAll.FillColor = SystemColors.ActiveCaption

    End Sub

    Public selectedCols_FinanceLog As String()

    'Public Sub ExportReceivedDocs(dgv As DataGridView, filePath As String)

    '    OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial

    '    Using package As New ExcelPackage()
    '        Dim ws = package.Workbook.Worksheets.Add("ReceivedDocument")

    '        ' --- Step 1: Define the columns you want to export ---


    '        Select Case Project2_Trig
    '            Case 1 ' 1 = Finance

    '                selectedCols_FinanceLog = {
    '        "P1_DelType",
    '        "P1_Supplier",
    '        "P1_Category",
    '        "P1_Origin",
    '        "P1_DocPO",
    '        "P1_InvoiceNum",
    '        "P1_DRnum",
    '        "P1_PEZA",
    '        "P1_AWBBL",
    '        "P1_ReceiverEmail",
    '        "P1_Remarks",
    '        "Pro2_Finance_Status",
    '        "Pro2_Finance_RecDate"
    '    }

    '            Case 2 ' 2 = Logistics

    '                selectedCols_FinanceLog = {
    '        "P1_DelType",
    '        "P1_Supplier",
    '        "P1_Category",
    '        "P1_Origin",
    '        "P1_DocPO",
    '        "P1_InvoiceNum",
    '        "P1_DRnum",
    '        "P1_PEZA",
    '        "P1_AWBBL",
    '        "P1_ReceiverEmail",
    '        "P1_Remarks",
    '        "Pro2_Logistics_Status",
    '        "Pro2_Logistics_RecDate"
    '    }

    '        End Select


    '        ' --- Step 2: Write column headers using DataGridView HeaderText ---
    '        Dim colIndex As Integer = 1
    '        For Each colName In selectedCols_FinanceLog
    '            If dgv.Columns.Contains(colName) Then
    '                ws.Cells(1, colIndex).Value = dgv.Columns(colName).HeaderText
    '                ws.Cells(1, colIndex).Style.Font.Bold = True
    '                ws.Cells(1, colIndex).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(1, colIndex).Style.Fill.BackgroundColor.SetColor(Color.LightGray)
    '                colIndex += 1
    '            End If
    '        Next

    '        ' --- Step 3: Write data rows ---
    '        Dim rowIndex As Integer = 2
    '        For Each row As DataGridViewRow In dgv.Rows
    '            If Not row.IsNewRow Then
    '                colIndex = 1
    '                For Each colName In selectedCols_FinanceLog
    '                    If dgv.Columns.Contains(colName) Then
    '                        ws.Cells(rowIndex, colIndex).Value = row.Cells(colName).Value
    '                        colIndex += 1
    '                    End If
    '                Next
    '                rowIndex += 1
    '            End If
    '        Next

    '        ' --- Step 4: Auto-fit columns ---
    '        ws.Cells(ws.Dimension.Address).AutoFitColumns()

    '        ' --- Step 5: Save file ---
    '        Dim fileInfo As New FileInfo(filePath)
    '        package.SaveAs(fileInfo)
    '    End Using
    'End Sub

    Public Sub ExportReceivedDocs(dgv As DataGridView, filePath As String)

        OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial

        Using package As New ExcelPackage()
            Dim ws = package.Workbook.Worksheets.Add("ReceivedDocument")

            ' --- Step 1: Define the columns you want to export ---
            Select Case Project2_Trig
                Case 1 ' Finance
                    selectedCols_FinanceLog = {
                        "P1_DelType",
                        "P1_Supplier",
                        "P1_Category",
                        "P1_Origin",
                        "P1_DocPO",
                        "P1_InvoiceNum",
                        "P1_DRnum",
                        "P1_PEZA",
                        "P1_AWBBL",
                        "P1_ReceiverEmail",
                        "P1_Remarks",
                        "Pro2_Finance_Status",
                        "Pro2_Finance_RecDate",
                        "Pro2_Finance_Receiver",
                        "Pro2_Finance_Remarks"
                    }

                Case 2 ' Logistics
                    selectedCols_FinanceLog = {
                        "P1_DelType",
                        "P1_Supplier",
                        "P1_Category",
                        "P1_Origin",
                        "P1_DocPO",
                        "P1_InvoiceNum",
                        "P1_DRnum",
                        "P1_PEZA",
                        "P1_AWBBL",
                        "P1_ReceiverEmail",
                        "P1_Remarks",
                        "Pro2_Logistics_Status",
                        "Pro2_Logistics_RecDate",
                        "Pro2_Logistics_Receiver",
                        "Pro2_Logistics_Remarks"
                    }
            End Select

            ' --- Step 2: Write column headers ---
            Dim colIndex As Integer = 1
            For Each colName In selectedCols_FinanceLog
                If dgv.Columns.Contains(colName) Then
                    ws.Cells(1, colIndex).Value = dgv.Columns(colName).HeaderText
                    ws.Cells(1, colIndex).Style.Font.Bold = True
                    ws.Cells(1, colIndex).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(1, colIndex).Style.Fill.BackgroundColor.SetColor(Color.LightGray)
                    colIndex += 1
                End If
            Next

            ' --- Step 3: Write data rows ---
            Dim rowIndex As Integer = 2
            For Each row As DataGridViewRow In dgv.Rows
                If Not row.IsNewRow Then
                    colIndex = 1
                    For Each colName In selectedCols_FinanceLog
                        If dgv.Columns.Contains(colName) Then
                            Dim cellValue = row.Cells(colName).Value

                            ' Check if this is a date column
                            If colName.ToLower().Contains("recdate") AndAlso cellValue IsNot Nothing AndAlso Not IsDBNull(cellValue) Then
                                Dim dt As DateTime
                                If TypeOf cellValue Is DateTime Then
                                    dt = CType(cellValue, DateTime)
                                ElseIf IsNumeric(cellValue) Then
                                    ' Convert from Excel serial if numeric
                                    dt = DateTime.FromOADate(Convert.ToDouble(cellValue))
                                Else
                                    ' Try parse string
                                    DateTime.TryParse(cellValue.ToString(), dt)
                                End If

                                ws.Cells(rowIndex, colIndex).Value = dt
                                ws.Cells(rowIndex, colIndex).Style.Numberformat.Format = "MM/dd/yyyy hh:mm AM/PM"
                            Else
                                ' Non-date values
                                ws.Cells(rowIndex, colIndex).Value = cellValue
                            End If

                            colIndex += 1
                        End If
                    Next
                    rowIndex += 1
                End If
            Next

            ' --- Step 4: Auto-fit columns ---
            ws.Cells(ws.Dimension.Address).AutoFitColumns()

            ' --- Step 5: Save file ---
            Dim fileInfo As New FileInfo(filePath)
            package.SaveAs(fileInfo)
        End Using
    End Sub

    '=============================< NoPO_Form Code >=========================

    Public NoPO_Categ_ID As Integer ' 1 = Warehouse | 2 = Spare Parts | 3 = All

    Sub NoPo_WH_clicked()

        NoPO_Categ_ID = 1 ' Warehouse

        Show_NoPO_withLIM()

        NoPO_Form.btnWH.ForeColor = Color.White
        NoPO_Form.btnWH.FillColor = SystemColors.ActiveCaption

        NoPO_Form.btnSP.ForeColor = Color.Black
        NoPO_Form.btnSP.FillColor = Color.Transparent

        NoPO_Form.btnAll.ForeColor = Color.Black
        NoPO_Form.btnAll.FillColor = Color.Transparent

    End Sub

    Sub NoPO_SP_clicked()

        NoPO_Categ_ID = 2 ' Spare Parts

        Show_NoPO_withLIM()

        NoPO_Form.btnWH.ForeColor = Color.Black
        NoPO_Form.btnWH.FillColor = Color.Transparent

        NoPO_Form.btnSP.ForeColor = Color.White
        NoPO_Form.btnSP.FillColor = SystemColors.ActiveCaption

        NoPO_Form.btnAll.ForeColor = Color.Black
        NoPO_Form.btnAll.FillColor = Color.Transparent

    End Sub

    Sub NoPO_LoadAll_clicked()

        NoPO_Categ_ID = 3 ' All

        Show_NoPO()

        NoPO_Form.btnWH.ForeColor = Color.Black
        NoPO_Form.btnWH.FillColor = Color.Transparent

        NoPO_Form.btnSP.ForeColor = Color.Black
        NoPO_Form.btnSP.FillColor = Color.Transparent

        NoPO_Form.btnAll.ForeColor = Color.White
        NoPO_Form.btnAll.FillColor = SystemColors.ActiveCaption

    End Sub

    Public Sub ExportNoPO(dgv As DataGridView, filePath As String)

        OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial

        Using package As New ExcelPackage()
            Dim ws = package.Workbook.Worksheets.Add("No PO")

            ' --- Step 1: Define the columns you want to export ---

            Dim selectedCols_FinanceLog As String() = {
            "P1_DelType",
            "P1_Supplier",
            "P1_Category",
            "P1_Origin",
            "P1_DocPO",
            "P1_InvoiceNum",
            "P1_DRnum",
            "P1_PEZA",
            "P1_AWBBL",
            "P1_ReceiverEmail",
            "P1_Remarks"
        }
            ' --- Step 2: Write column headers using DataGridView HeaderText ---
            Dim colIndex As Integer = 1
            For Each colName In selectedCols_FinanceLog
                If dgv.Columns.Contains(colName) Then
                    ws.Cells(1, colIndex).Value = dgv.Columns(colName).HeaderText
                    ws.Cells(1, colIndex).Style.Font.Bold = True
                    ws.Cells(1, colIndex).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(1, colIndex).Style.Fill.BackgroundColor.SetColor(Color.LightGray)
                    colIndex += 1
                End If
            Next

            ' --- Step 3: Write data rows ---
            Dim rowIndex As Integer = 2
            For Each row As DataGridViewRow In dgv.Rows
                If Not row.IsNewRow Then
                    colIndex = 1
                    For Each colName In selectedCols_FinanceLog
                        If dgv.Columns.Contains(colName) Then
                            ws.Cells(rowIndex, colIndex).Value = row.Cells(colName).Value
                            colIndex += 1
                        End If
                    Next
                    rowIndex += 1
                End If
            Next

            ' --- Step 4: Auto-fit columns ---
            ws.Cells(ws.Dimension.Address).AutoFitColumns()

            ' --- Step 5: Save file ---
            Dim fileInfo As New FileInfo(filePath)
            package.SaveAs(fileInfo)
        End Using
    End Sub

End Module

Module SendEmail_Module

    Private Email As MailMessage
    Sub SendEmail_Pickup()

        Get_Emails(PhaseOne_Form.cboCategory.Text)

        Try
            Dim EmailAdd As String

            'If String.IsNullOrWhiteSpace(PhaseOne_Form.txtEmailList.Text) Then
            '    EmailAdd = PhaseOne_ReceiverEmailAdd
            'Else
            '    EmailAdd = PhaseOne_ReceiverEmailAdd & "; " & PhaseOne_Form.txtEmailList.Text
            'End If

            EmailAdd = PhaseOne_ReceiverEmailAdd

            Dim Recipients As String() = EmailAdd.Split(";"c)

            'LFEmail '& "; dl_Warehouse@Littelfuse.com"

            'Email_List
            'LFEmail

            Dim CCEmailAdd As String

            If String.IsNullOrWhiteSpace(PhaseOne_Form.txtEmailList.Text) Then
                CCEmailAdd = Email_List
            Else
                CCEmailAdd = Email_List & "; " & PhaseOne_Form.txtEmailList.Text
            End If

            Dim CCRecipients As String() = CCEmailAdd.Split(";"c)

            Dim SMTP As New SmtpClient

            Email = New MailMessage

            For Each Reciever As String In Recipients
                Email.To.Add(New MailAddress(Reciever.ToString()))
            Next

            ' Add CC recipients
            For Each CCReciever As String In CCRecipients
                If Not String.IsNullOrWhiteSpace(CCReciever) Then
                    Email.CC.Add(New MailAddress(CCReciever.ToString()))
                End If
            Next

            Dim Origin As String = PhaseOne_Form.cboOrigin.Text

            Dim po As String = PhaseOne_Form.txtDocPO.Text
            Dim awbbl As String = PhaseOne_Form.txtAWB.Text
            Dim sup As String = PhaseOne_Form.cboSupplier.Text
            Dim rec As String = PhaseOne_ReceiverEmailAdd
            rec = rec.Replace("@littelfuse.com", "")
            rec = rec.Replace("@Littelfuse.com", "")

            Email.From = New MailAddress("IDReceivingSystem@littelfuse.com")

            Select Case Origin
                Case "Local"
                    Email.Subject = "USER PICK-UP " & po & "/" & sup & "/" & rec & " "

                Case "Imported"
                    Email.Subject = "USER PICK-UP " & awbbl & "/" & sup & "/" & rec & " "

            End Select

            'Email.Subject = "Sample Email for Pick-up " & po & "/" & sup & "/" & rec & " "
            Email.Body = "<div style='font-family: Arial, sans-serif; font-size: 12pt;'><b>Hi Ma’am/Sir,</b><br><br>
                                        Please do pick-up your delivery  here at building 2 under above mentioned details. 
                                       <br><br> <b> Hi Buyers,</b> <br>
                                       FYI, for your P.O  and delivery monitoring <br><br>
                                       <b>Reminders:</b> <br><br>
                                       &emsp; 1. <b>Please pick-up your item within 24 hours and or once you receive this information.</b> <br>
                                       &emsp; &emsp; a. We have limited space and  we are not liable if your item is missing after 48 hours. <br>
                                       &emsp; &emsp; b. After 48 hours, without pick-up  this will be elevated to your respective managers for your action as considered 2nd follow-up information. <br><br>

                                       &emsp; 2. <b>Items with temperature control, high value  items, and or critical items should be pick-up immediately upon receiving of this email information.</b> <br>
                                       &emsp; &emsp; a. No P.O items, should be inform to warehouse in advance in order to monitor and secure the item. <br>
                                       &emsp; &emsp; b. Items will place at warehouse area and wait for your directions and pick-up information. <br><br>

                                       &emsp; 3. <b>Items with temperature control, high value  items, and or critical items should be pick-up immediately upon receiving of this email information.</b> <br>
                                       &emsp; &emsp; a. DR/Packing slip/other PEZA docs  to warehouse for GR entry.<br>
                                       &emsp; &emsp; b. Drop the delivery invoice to  finance box ( if any).<br>
                                       &emsp; &emsp; c. Log to Delivery log sheet and possible to the documents to warehouse.<br><br>

                                       &emsp; 4. <b>If you are not available to pick-up the item, please do response to this email and give the name of your representative who will pick-up your delivery.</b> <br>
                                       &emsp; &emsp; a. Please do print this email for reference.<br>
                                       &emsp; &emsp; b. Inform your representative to open the box to get all delivery documents and endorse to warehouse for GR entry.<br><br>

                                       &emsp; 5. <b>Please provide PSAV for any  services for GR/Goods Receipt entry.</b> <br>
                                       &emsp; &emsp; a. Warehouse will proceed to do GR entry and you need to submit PSAV to warehouse for recording and P.O endorsement to finance.<br>

                                       <br><br>
                                        <i>Thank you.</i></div>
                                        <br> <small style='color:Gray;'><i> This is a system generated mail. Please do not reply.</i></small>"
            Email.IsBodyHtml = True

            ' Set high importance
            Email.Priority = MailPriority.High

            ' === ATTACH FILE HERE ===
            Dim filePath As String = PhaseOne_Form.txtAttachment.Text
            If File.Exists(filePath) Then
                Dim attachment As New Attachment(filePath)
                Email.Attachments.Add(attachment)
            End If

            'AddHandler SMTP.SendCompleted, AddressOf SendCompletedCallback

            SMTP.Host = "mailrelay.america.littelfuse.com"
            SMTP.SendAsync(Email, Nothing)

        Catch ex As Exception

            Console.WriteLine("An error occurred: " & ex.Message)
        End Try

        Email_List = "" 'clear the list of Emails
    End Sub

    Public CCEmailAdd As String

    Sub SendEmail_SAP_DataEntry()

        'User_Section
        Get_Emails(PhaseOne_Form.cboCategory.Text)

        Try
            Dim EmailAdd As String

            If String.IsNullOrWhiteSpace(PhaseOne_Form.txtEmailList.Text) Then
                EmailAdd = PhaseOne_ReceiverEmailAdd
            Else
                EmailAdd = PhaseOne_ReceiverEmailAdd & "; " & PhaseOne_Form.txtEmailList.Text
            End If

            Dim Recipients As String() = EmailAdd.Split(";"c)

            'Email_List
            'LFEmail

            CCEmailAdd = Email_List

            'Select Case User_Section
            '    Case "Spare Parts"
            '        CCEmailAdd = Email_List '& "; dl_Warehouse@Littelfuse.com"

            '    Case "Warehouse"
            '        CCEmailAdd = Email_List '& "; dl_Spareparts@Littelfuse.com"

            'End Select

            Dim CCRecipients As String() = CCEmailAdd.Split(";"c)

            Dim SMTP As New SmtpClient

            Email = New MailMessage

            For Each Reciever As String In Recipients
                Email.To.Add(New MailAddress(Reciever.ToString()))
            Next

            ' Add CC recipients
            For Each CCReciever As String In CCRecipients
                If Not String.IsNullOrWhiteSpace(CCReciever) Then
                    Email.CC.Add(New MailAddress(CCReciever.ToString()))
                End If
            Next

            Dim dt As String = Date.Now.ToString("MM/dd/yyyy hh:mm tt")

            ' Get values from form
            Dim DelType As String = PhaseOne_Form.cboDeliveryType.Text
            Dim Supplier As String = PhaseOne_Form.cboSupplier.Text
            Dim Categ As String = PhaseOne_Form.cboCategory.Text
            Dim PO As String = PhaseOne_Form.txtDocPO.Text
            Dim Invoice As String = PhaseOne_Form.txtInvoiceNum.Text
            Dim DR As String = PhaseOne_Form.txtDRnumber.Text
            Dim PEZA As String = PhaseOne_Form.txtPEZA.Text
            Dim Awb As String = PhaseOne_Form.txtAWB.Text
            Dim ReceiverEmail As String = PhaseOne_ReceiverEmailAdd
            Dim RecBy As String = PhaseOne_Form.txtReceivedBy.Text
            Dim EnteredBy As String = PhaseOne_Form.txtEnteredBy.Text
            Dim Remarks As String = PhaseOne_Form.txtRemarks.Text


            ReceiverEmail = ReceiverEmail.Replace("@littelfuse.com", "")
            ReceiverEmail = ReceiverEmail.Replace("@Littelfuse.com", "")

            Email.From = New MailAddress("IDReceivingSystem@littelfuse.com")

            'User_Section
            'PhaseOne_Form.cboCategory.Text

            Select Case PhaseOne_Form.cboCategory.Text
                Case "Warehouse"
                    Email.Subject = "SAP  DOCUMENT FOR POSTING-REMINDER NOTIFICAITON (Warehouse)"

                Case "Spare Parts"
                    Email.Subject = "SAP  DOCUMENT FOR POSTING-REMINDER NOTIFICAITON (Spare Parts)"

            End Select

            'Email.Subject = "Sample Email for SAP Data Entry " & awb & "/" & sup & "/" & rec & " "
            Email.Body = "<div style='font-family: Arial, sans-serif; font-size: 12pt;'><b>Hi Ma’am/Sir,</b><br><br>
                                        You have documents ready for posting. 
                                       <br><br> 
                                       <table border=1 cellspacing=0 cellpadding= 5 style=border-collapse: collapse; text-align: left;>
                                              
                                            <tbody>
                                                <tr>
                                                     <td style='color: black; font-weight: bold;text-align: center;'>Receive Date:</td>
                                                    <td>" & dt & "</td>
                                                </tr>
                                                <tr>
                                                    <td style='color: black; font-weight: bold;text-align: center;'>Supplier:</td>
                                                    <td>" & Supplier & "</td>
                                                </tr>
                                                <tr>
                                                    <td style='color: black; font-weight: bold;text-align: center;'>AWB/BL:</td>
                                                    <td>" & Awb & "</td>
                                                </tr>
                                                <tr>
                                                    <td style='color: black; font-weight: bold;text-align: center;'>Invoice:</td>
                                                    <td>" & Invoice & "</td>
                                                </tr>
                                                 <tr>
                                                    <td style='color: black; font-weight: bold;text-align: center;'>DR:</td>
                                                    <td>" & DR & "</td>
                                                </tr>
                                            </tbody>
                                        </table><br><br>

                                         Please visit INBOUND  DELIVERY ONLINE SYSTEM App.<br><br>

                                       <br><br>
                                        <i>Thank you.</i></div>
                                        <br> <small style='color:Gray;'><i> This is a system generated mail. Please do not reply.</i></small>"
            Email.IsBodyHtml = True

            ' Set high importance
            Email.Priority = MailPriority.High

            ' === ATTACH FILE HERE ===
            Dim filePath As String = PhaseOne_Form.txtAttachment.Text
            If File.Exists(filePath) Then
                Dim attachment As New Attachment(filePath)
                Email.Attachments.Add(attachment)
            End If

            'AddHandler SMTP.SendCompleted, AddressOf SendCompletedCallback

            SMTP.Host = "mailrelay.america.littelfuse.com"
            SMTP.SendAsync(Email, Nothing)

        Catch ex As Exception

            Console.WriteLine("An error occurred: " & ex.Message)
        End Try

        Email_List = "" 'clear the list of Emails
    End Sub

    Sub SendEmail_Buyers_WithIssue()


        Try
            Dim EmailAdd As String

            If String.IsNullOrWhiteSpace(PhaseThree_Form.txtEmailList.Text) Then
                EmailAdd = PhaseThree_ReceiverEmailAdd
            Else
                EmailAdd = PhaseThree_ReceiverEmailAdd & "; " & PhaseThree_Form.txtEmailList.Text
            End If

            Dim Recipients As String() = EmailAdd.Split(";"c)

            If String.IsNullOrWhiteSpace(PhaseThree_Form.txtCCList.Text) Then
                CCEmailAdd = LFEmail
            Else
                CCEmailAdd = LFEmail & "; " & PhaseThree_Form.txtCCList.Text
            End If

            Dim CCRecipients As String() = CCEmailAdd.Split(";"c)

            Dim SMTP As New SmtpClient

            Email = New MailMessage

            For Each Reciever As String In Recipients
                Email.To.Add(New MailAddress(Reciever.ToString()))
            Next

            ' Add CC recipients
            For Each CCReciever As String In CCRecipients
                If Not String.IsNullOrWhiteSpace(CCReciever) Then
                    Email.CC.Add(New MailAddress(CCReciever.ToString()))
                End If
            Next

            Dim SAP_Doc As String = PhaseThree_Form.txtSAPDoc.Text
            Dim PO As String = PhaseThree_Form.txtPOnum.Text
            Dim HC As String = PhaseThree_Form.cboHoldCode.Text

            Dim DocNum As String = PhaseThree_Form.lblDocNum.Text

            Email.From = New MailAddress("IDReceivingSystem@littelfuse.com")
            Email.Subject = "Buyer's  Alert Problem Notification"
            'Email.Subject = "Sample Email for ALERT NOTIFICATION- WAREHOUSE/SPARE PARTS REQUEST"
            Email.Body = "<div style='font-family: Arial, sans-serif; font-size: 12pt;'><b>Dear Sir/Madam,</b><br><br>
                                        Please check your item for fixing, and  ensure to feedback immediately. 
                                       <br><br> 

                                        <table border=1 cellspacing=0 cellpadding= 5 style=border-collapse: collapse; text-align: left;>
                                                 <thead>
                                                    <tr>
                                                        <th colspan='2' style='text-align: center;'><b> " & DocNum & " </b></th>
                                                    </tr>
                                                </thead>

                                            <tbody>
                                                <tr>
                                                     <td style='color: black; font-weight: bold;text-align: center;'>SAP Number:</td>
                                                    <td>" & SAP_Doc & "</td>
                                                </tr>
                                                <tr>
                                                    <td style='color: black; font-weight: bold;text-align: center;'>PO Number:</td>
                                                    <td>" & PO & "</td>
                                                </tr>
                                                <tr>
                                                    <td style='color: black; font-weight: bold;text-align: center;'>Hold Code:</td>
                                                    <td>" & HC & "</td>
                                                </tr>
                                            </tbody>
                                        </table><br><br>
                                       Please visit INBOUND  DELIVERY ONLINE SYSTEM App.<br><br>
                                      
                                        <i>Thank you.</i></div>
                                        <br> <small style='color:Gray;'><i> This is a system generated mail. Please do not reply.</i></small>"
            Email.IsBodyHtml = True

            ' Set high importance
            Email.Priority = MailPriority.High

            '' === ATTACH FILE HERE ===
            'Dim filePath As String = PhaseThree_Form.txtAttachment.Text
            'If File.Exists(filePath) Then
            '    Dim attachment As New Attachment(filePath)
            '    Email.Attachments.Add(attachment)
            'End If

            'AddHandler SMTP.SendCompleted, AddressOf SendCompletedCallback

            SMTP.Host = "mailrelay.america.littelfuse.com"
            SMTP.SendAsync(Email, Nothing)

        Catch ex As Exception

            Console.WriteLine("An error occurred: " & ex.Message)
        End Try

        Email_List = "" 'clear the list of Emails
    End Sub

    Public BuyersRes_DocNum As String
    Sub SendEmail_Buyers_Response()

        Try
            Get_Emails(PhaseFour_Response_Categ)

            'Email_List
            'LFEmail

            Dim EmailAdd As String = Email_List
            Dim Recipients As String() = EmailAdd.Split(";"c)

            Dim CCEmailAdd As String = LFEmail
            Dim CCRecipients As String() = CCEmailAdd.Split(";"c)

            Dim SMTP As New SmtpClient

            Email = New MailMessage

            For Each Reciever As String In Recipients
                Email.To.Add(New MailAddress(Reciever.ToString()))
            Next

            ' Add CC recipients
            For Each CCReciever As String In CCRecipients
                If Not String.IsNullOrWhiteSpace(CCReciever) Then
                    Email.CC.Add(New MailAddress(CCReciever.ToString()))
                End If
            Next

            Dim SAP_Doc As String = PhaseFour_Form.txtSAPdoc.Text
            Dim PO As String = PhaseFour_Form.txtPOnum.Text
            Dim Sup As String = PhaseFour_Form.txtSupplier.Text
            Dim awb As String = PhaseFour_Form.txtAWB.Text
            Dim response As String = PhaseFour_Form.txtResponse.Text

            Dim Received As String = PhaseFour_Form.txtRecDate.Text

            'Dim receivedDate As Date

            '' Try parsing the date
            'If Date.TryParseExact(Received, "yyyy-MM-dd", Nothing, Globalization.DateTimeStyles.None, receivedDate) Then
            '    Dim daysPassed As Integer = (Date.Now.Date - receivedDate.Date).Days
            '    'MessageBox.Show("Days passed: " & daysPassed.ToString())
            'Else
            '    'MessageBox.Show("Invalid date format.")
            'End If


            Select Case DocumentNum_ID
                Case 1
                    BuyersRes_DocNum = "Buyers Response 1"
                Case 2
                    BuyersRes_DocNum = "Buyers Response 2"
                Case 3
                    BuyersRes_DocNum = "Buyers Response 3"
            End Select

            Email.From = New MailAddress("IDReceivingSystem@littelfuse.com")
            'Email.Subject = "INBOUND  DELIVERY ONLINE SYSTEM ALERT NOTIFICATION- WAREHOUSE/SPARE PARTS REQUEST"
            Email.Subject = "BUYERS PROBLEM RESPONSE"
            Email.Body = "<div style='font-family: Arial, sans-serif; font-size: 12pt;'><b>Dear Sir/Madam,</b><br><br>
                                        Please see the response to your concern.
                                       <br><br> 

                                        <table border=1 cellspacing=0 cellpadding= 5 style=border-collapse: collapse; text-align: left;>
                                                 <thead>
                                                    <tr>
                                                        <th colspan='2' style='text-align: center;'><b> " & BuyersRes_DocNum & " </b></th>
                                                    </tr>
                                                </thead>

                                            <tbody>
                                                <tr>
                                                     <td style='color: black; font-weight: bold;text-align: center;'>SAP Number:</td>
                                                    <td>" & SAP_Doc & "</td>
                                                </tr>
                                                <tr>
                                                    <td style='color: black; font-weight: bold;text-align: center;'>PO Number:</td>
                                                    <td>" & PO & "</td>
                                                </tr>
                                                <tr>
                                                    <td style='color: black; font-weight: bold;text-align: center;'>Buyer's Response:</td>
                                                    <td>" & response & "</td>
                                                </tr>

                                            </tbody>
                                        </table><br><br>
                                       Please visit INBOUND  DELIVERY ONLINE SYSTEM App.<br><br>
                                      
                                        <i>Thank you.</i></div>
                                        <br> <small style='color:Gray;'><i> This is a system generated mail. Please do not reply.</i></small>"
            Email.IsBodyHtml = True

            ' Set high importance
            Email.Priority = MailPriority.High

            ' === ATTACH FILE HERE ===
            Dim filePath As String = PhaseFour_Form.txtAttach.Text
            If File.Exists(filePath) Then
                Dim attachment As New Attachment(filePath)
                Email.Attachments.Add(attachment)
            End If

            'AddHandler SMTP.SendCompleted, AddressOf SendCompletedCallback

            SMTP.Host = "mailrelay.america.littelfuse.com"
            SMTP.SendAsync(Email, Nothing)

        Catch ex As Exception

            Console.WriteLine("An error occurred: " & ex.Message)
        End Try

        Email_List = "" 'clear the list of Emails
    End Sub
End Module