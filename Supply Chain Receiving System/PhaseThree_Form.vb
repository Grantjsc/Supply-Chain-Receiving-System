Public Class PhaseThree_Form
    Private Sub PhaseThree_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        PhaseThree_ID()

        Select Case SendToBuyer_ID
            Case 1
                lblDocNum.Text = "SAP Data Entry 1"

            Case 2
                lblDocNum.Text = "SAP Data Entry 2"

            Case 3
                lblDocNum.Text = "SAP Data Entry 3"

        End Select

        Get_PhaseThree_Email_Suggestion()
        Control.CheckForIllegalCrossThreadCalls = False

        btnOkay.Enabled = False

        txtPOnum.Text = ForPhase3_PO
        txtSupplierName.Text = ForPhase3_Supplier
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        PhaseThreeClearDetails()
        Me.Close()
    End Sub

    Private Sub btnOkay_Click(sender As Object, e As EventArgs) Handles btnOkay.Click
        If {txtSAPDoc.Text, txtPOnum.Text, cboHoldCode.Text, txtBuyersEmail.Text, cboStatus.Text}.Any(Function(s) String.IsNullOrWhiteSpace(s)) Then
            MsgBox("Please complete all required fields!", MsgBoxStyle.Critical)
        Else

            Select Case SendToBuyer_ID

                Case 1
                    PhaseThree_EnterSAPdata("P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P3_DateTime_1", "P3_HoldCode_1", "P3_BuyersEmail_1", "P3_HC_Remarks_1", "P3_Status_1", "P3_SAP_Total_Hrs_1", "P3_CompletedBy_1", "P4_ReceivedDate_1")

                Case 2
                    PhaseThree_EnterSAPdata("P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P3_DateTime_2", "P3_HoldCode_2", "P3_BuyersEmail_2", "P3_HC_Remarks_2", "P3_Status_2", "P3_SAP_Total_Hrs_2", "P3_CompletedBy_2", "P4_ReceivedDate_2")

                Case 3
                    PhaseThree_EnterSAPdata("P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P3_DateTime_3", "P3_HoldCode_3", "P3_BuyersEmail_3", "P3_HC_Remarks_3", "P3_Status_3", "P3_SAP_Total_Hrs_3", "P3_CompletedBy_3", "P4_ReceivedDate_3")
            End Select

        End If
    End Sub

    Private Sub cboHoldCode_MouseClick(sender As Object, e As MouseEventArgs) Handles cboHoldCode.MouseClick
        cboHoldCode.Items.Clear()
        Get_HoldCode()
    End Sub

    Private Sub txtBuyersEmail_KeyUp(sender As Object, e As KeyEventArgs) Handles txtBuyersEmail.KeyUp
        If e.KeyCode = Keys.Enter Then
            PhaseThree_CheckEmail()
            btnOkay.Enabled = True
        End If
    End Sub

    Private Sub radEmailGroup_CheckedChanged(sender As Object, e As EventArgs) Handles radEmailGroup.CheckedChanged
        If radEmailGroup.Checked = True Then
            SAP_Email_Indicator = 1
            Get_PhaseThree_GroupEmail_Suggestion()
        End If
    End Sub

    Private Sub radEmailIndividual_CheckedChanged(sender As Object, e As EventArgs) Handles radEmailIndividual.CheckedChanged
        If radEmailIndividual.Checked = True Then
            SAP_Email_Indicator = 2
            Get_PhaseThree_Ind_Email_Suggestion()
        End If
    End Sub

    Private Sub txtAddEmail_KeyUp(sender As Object, e As KeyEventArgs) Handles txtAddEmail.KeyUp
        If e.KeyCode = Keys.Enter Then
            Select Case SAP_Email_Indicator
                Case 1
                    Get_PhaseThree_Additional_Email()
                Case 2
                    'If String.IsNullOrWhiteSpace(txtEmailList.Text) Then
                    '    txtEmailList.Text = txtAddEmail.Text
                    '    txtAddEmail.Clear()
                    'Else
                    '    txtEmailList.Text = txtEmailList.Text.TrimEnd() & "; " & txtAddEmail.Text
                    '    txtAddEmail.Clear()
                    'End If
                    Check_PhaseThree_Ind_Email()
            End Select
        End If
    End Sub

    Private Sub radCCgroup_CheckedChanged(sender As Object, e As EventArgs) Handles radCCgroup.CheckedChanged
        If radCCgroup.Checked = True Then
            SAP_CC_Indicator = 1
            Get_PhaseThree_Group_CC_Suggestion()
        End If
    End Sub

    Private Sub radCCindividual_CheckedChanged(sender As Object, e As EventArgs) Handles radCCindividual.CheckedChanged
        If radCCindividual.Checked = True Then
            SAP_CC_Indicator = 2
            Get_PhaseThree_Ind_CC_Suggestion()
        End If
    End Sub

    Private Sub txtCC_KeyUp(sender As Object, e As KeyEventArgs) Handles txtCC.KeyUp
        If e.KeyCode = Keys.Enter Then
            Select Case SAP_CC_Indicator
                Case 1
                    Get_PhaseThree_CC_Email()
                Case 2
                    'If String.IsNullOrWhiteSpace(txtCCList.Text) Then
                    '    txtCCList.Text = txtCC.Text
                    '    txtCC.Clear()
                    'Else
                    '    txtCCList.Text = txtCCList.Text.TrimEnd() & "; " & txtCC.Text
                    '    txtCC.Clear()
                    'End If
                    Check_PhaseThree_Ind_CC()
            End Select
        End If
    End Sub

    Private Sub txtBuyersEmail_Enter(sender As Object, e As EventArgs) Handles txtBuyersEmail.Enter
        Get_PhaseThree_Email_Suggestion()
    End Sub
End Class