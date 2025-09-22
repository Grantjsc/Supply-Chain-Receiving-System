Imports System.IO
Imports System.Runtime.Remoting
Imports Guna.UI2.Native.WinApi

Public Class PhaseOne_Form

    Private Sub PhaseOne_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        Get_PhaseOne_Email_Suggestion()
        Control.CheckForIllegalCrossThreadCalls = False
        Get_PhaseOne_Additional_Email_Suggestion()
        Get_PhaseOne_PickUp_Suggestion()

        Get_PhaseOne_RvdBy_Suggestion()

        Get_PhaseOne_Supplier_Suggestion()

        txtEnteredBy.Text = User

        Select Case User_Section
            Case "Warehouse"
                cboCategory.SelectedItem = "Warehouse"
            Case "Spare Parts"
                cboCategory.SelectedItem = "Spare Parts"
        End Select
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If {cboDeliveryType.Text, cboSupplier.Text, cboCategory.Text, txtRecEmail.Text, txtReceivedBy.Text, txtEnteredBy.Text, cboOrigin.Text, cboDocStatus.Text}.Any(Function(s) String.IsNullOrWhiteSpace(s)) Then
            MsgBox("Please complete all fields.", MsgBoxStyle.Critical)
        Else
            If String.IsNullOrEmpty(txtDepartment.Text) Then
                MsgBox("Please press the Enter key after entering the receiver's email.", MsgBoxStyle.Critical)
            Else
                If cboOrigin.Text = "Imported" And String.IsNullOrEmpty(txtAWB.Text) Then
                    MsgBox("Please enter the AWB/BL!", MsgBoxStyle.Critical)
                    txtAWB.Focus()

                    'ElseIf cboOrigin.Text = "Local" And String.IsNullOrEmpty(txtDRnumber.Text) Then
                    '    MsgBox("Please enter the DR numver!", MsgBoxStyle.Critical)
                    '    txtDRnumber.Focus()

                ElseIf cboOrigin.Text = "Local" And String.IsNullOrEmpty(txtDRnumber.Text) And String.IsNullOrEmpty(txtInvoiceNum.Text) Then
                    MsgBox("Invoice or DR fields cannot be empty.", MsgBoxStyle.Critical)

                ElseIf cboOrigin.Text = "Local" And String.IsNullOrEmpty(txtInvoiceNum.Text) Then

                    PhaseOne_Check_DR()

                ElseIf cboOrigin.Text = "Local" And String.IsNullOrEmpty(txtDRnumber.Text) Then
                    PhaseOne_Check_Invoice()

                ElseIf cboOrigin.Text = "Local" And Not String.IsNullOrEmpty(txtInvoiceNum.Text) And Not String.IsNullOrEmpty(txtDRnumber.Text) Then
                    PhaseOne_Check_Invoice()

                Else
                    'If cboDeliveryType.Text = "User/MRO" And cboDocStatus.Text = "Received" Then

                    '    If String.IsNullOrEmpty(txtEndorseBy.Text) Then
                    '        MsgBox("Please enter the name of the person who endorsed the document.", MsgBoxStyle.Critical)
                    '        txtEndorseBy.Focus()
                    '    ElseIf String.IsNullOrEmpty(txtPickUp.Text) Then
                    '        MsgBox("Please enter the name of the person who pick-up the document.", MsgBoxStyle.Critical)
                    '        txtPickUp.Focus()
                    '    Else
                    '        PhaseOne_DocReceived_Save_Data()
                    '    End If

                    'Else
                    '    PhaseOne_SendSave_Data()
                    'End If

                    PhaseOne_Check_AWB()

                End If
                End If
            End If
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

                txtAttachment.Text = filePath
            End If
        End If
    End Sub

    Private Sub txtRecEmail_KeyUp(sender As Object, e As KeyEventArgs) Handles txtRecEmail.KeyUp
        If e.KeyCode = Keys.Enter Then
            geDept()
            txtDepartment.Text = DataEntry_Department
        End If
    End Sub

    'Private Sub cboSupplier_MouseClick(sender As Object, e As MouseEventArgs)
    '    cboSupplier.Items.Clear()
    '    Get_Supplier()
    'End Sub

    Private Sub txtAttachment_DragDrop(sender As Object, e As DragEventArgs) Handles txtAttachment.DragDrop
        Dim files() As String = CType(e.Data.GetData(DataFormats.FileDrop), String())

        If files.Length > 0 Then
            Dim filePath As String = files(0)
            Dim fileInfo As New IO.FileInfo(filePath)

            Dim maxSizeBytes As Long = 2.5 * 1024 * 1024 ' 2.5 MB

            If fileInfo.Length <= maxSizeBytes Then
                txtAttachment.Text = filePath
            Else
                MessageBox.Show("File exceeds 2.5 MB limit.", "File Too Large", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If
    End Sub

    Private Sub txtAttachment_DragEnter(sender As Object, e As DragEventArgs) Handles txtAttachment.DragEnter
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then
            e.Effect = DragDropEffects.Copy
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Sub txtAddEmail_KeyUp(sender As Object, e As KeyEventArgs) Handles txtAddEmail.KeyUp
        If e.KeyCode = Keys.Enter Then
            Check_PhaseOne_Add_Email()
        End If
    End Sub

    Private Sub cboDeliveryType_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboDeliveryType.SelectedValueChanged

        '        SERVICES/AFE
        '        Return/REPLACEMENT
        '        Sample
        '        Pick-up

        Select Case cboDeliveryType.Text
            Case "SERVICES/AFE"
                MsgBox("This delivery type is still in progress (software development). Kindly select another delivery option.", MsgBoxStyle.Critical)
                cboDeliveryType.Text = Nothing

            Case "RETURN/REPLACEMENT"
                MsgBox("This delivery type is still in progress (software development). Kindly select another delivery option.", MsgBoxStyle.Critical)
                cboDeliveryType.Text = Nothing

            Case "Sample"
                MsgBox("This delivery type is still in progress (software development). Kindly select another delivery option.", MsgBoxStyle.Critical)
                cboDeliveryType.Text = Nothing

            Case "Pick-up"
                MsgBox("This delivery type is still in progress (software development). Kindly select another delivery option.", MsgBoxStyle.Critical)
                cboDeliveryType.Text = Nothing
        End Select
    End Sub


    Private Sub cboOrigin_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboOrigin.SelectedValueChanged
        'If cboOrigin.Text = "Imported" Then
        '    lblAWB_ReqID.Visible = True
        '    lblDR_ReqID.Visible = False

        'ElseIf cboOrigin.Text = "Local" Then
        '    lblAWB_ReqID.Visible = False
        '    lblDR_ReqID.Visible = True

        'ElseIf String.IsNullOrEmpty(cboOrigin.Text) Then
        '    lblAWB_ReqID.Visible = False
        '    lblDR_ReqID.Visible = False
        'End If

        If cboOrigin.Text = "Imported" Then
            lblAWB_ReqID.Visible = True
            lblDR_ReqID.Visible = False

        Else String.IsNullOrEmpty(cboOrigin.Text)
            lblAWB_ReqID.Visible = False
            lblDR_ReqID.Visible = False

        End If
    End Sub

    Public cboDel_Once As Boolean = False
    Private Sub cboDeliveryType_DropDown(sender As Object, e As EventArgs) Handles cboDeliveryType.DropDown
        If cboDel_Once = False Then
            MsgBox("The current available for delivery type is:" & vbNewLine &
              "- Stockable " & vbNewLine & "- User/MRO")

            cboDel_Once = True
        End If
    End Sub

    Private Sub txtRecEmail_Enter(sender As Object, e As EventArgs) Handles txtRecEmail.Enter
        Get_PhaseOne_Email_Suggestion()
    End Sub

    Private Sub txtAddEmail_Enter(sender As Object, e As EventArgs) Handles txtAddEmail.Enter
        Get_PhaseOne_Additional_Email_Suggestion()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        PhaseOne_ClearDetails()
        cboDeliveryType.Focus()
    End Sub

    Private Sub cboDocStatus_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboDocStatus.SelectedValueChanged
        If cboDeliveryType.Text = "User/MRO" And cboDocStatus.Text = "Received" Then

            lblEndorse.Visible = True
            lblEndorse_ReqID.Visible = True
            txtEndorseBy.Visible = True

            lblPickUp.Visible = True
            lblPickUp_ReqID.Visible = True
            txtPickUp.Visible = True

        Else

            lblEndorse.Visible = False
            lblEndorse_ReqID.Visible = False
            txtEndorseBy.Visible = False

            lblPickUp.Visible = False
            lblPickUp_ReqID.Visible = False
            txtPickUp.Visible = False

        End If
    End Sub

    Private Sub txtPickUp_Enter(sender As Object, e As EventArgs) Handles txtPickUp.Enter
        Get_PhaseOne_PickUp_Suggestion()
    End Sub

    Private Sub cboSupplier_Enter(sender As Object, e As EventArgs) Handles cboSupplier.Enter
        Get_PhaseOne_Supplier_Suggestion()
    End Sub

    Private Sub cboSupplier_KeyUp(sender As Object, e As KeyEventArgs) Handles cboSupplier.KeyUp
        If e.KeyCode = Keys.Enter Then
            cboSupplier.ReadOnly = True
        End If
    End Sub

    Private Sub txtReceivedBy_Enter(sender As Object, e As EventArgs) Handles txtReceivedBy.Enter
        Get_PhaseOne_RvdBy_Suggestion()
    End Sub
End Class