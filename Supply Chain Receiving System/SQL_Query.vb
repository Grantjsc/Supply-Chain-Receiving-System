Imports System.Data.SqlClient
Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel

Module Query_Module
    Public connString As String = "Data Source=BTMESSQLDEV03;Initial Catalog=LFPH_SupplyChain;Persist Security Info=True;User ID=mesph;Password=PHFuse;TrustServerCertificate=True"
    Public Dbconnection As New SqlConnection(connString)

    Sub ConOpen()
        If Dbconnection.State = ConnectionState.Closed Then
            Dbconnection.Open()
        End If
    End Sub
    Sub ConClose()
        If Dbconnection.State = ConnectionState.Open Then
            Dbconnection.Close()
        End If
    End Sub


    '=============================< LogIn_Form Code >=========================


    Sub Check_Account()
        Dim Username As String = LogIn_Form.txtUser.Text

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            ConOpen()

            ' Define the SQL query with a parameter placeholder
            MyData = "SELECT * From ReceivingSystem_User_tb WHERE Username LIKE @USERnm"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData

            ' Add the parameter value with wildcard characters
            cmd.Parameters.AddWithValue("@USERnm", "%" & Username & "%")

            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then
                Login()
            Else
                MsgBox("You currently do not have an account!", MsgBoxStyle.Critical)
                'Load_SignUpForm()
            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Public Firstname As String
    Public Lastname As String
    Public AccLevel As String
    Public LFEmail As String
    Public User_Section As String
    Public User_Department As String
    Public AddUser_AccLevel As String

    Sub getName()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            MyData = "SELECT * From ReceivingSystem_User_tb WHERE Username = '" & LogIn_Form.txtUser.Text & "'"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then
                'UserN = Data.Rows(0).Item("Username").ToString
                Firstname = Data.Rows(0).Item("Firstname").ToString
                Lastname = Data.Rows(0).Item("Lastname").ToString
                AccLevel = Data.Rows(0).Item("AccessLevel").ToString
                LFEmail = Data.Rows(0).Item("Email").ToString
                User_Section = Data.Rows(0).Item("Section").ToString

                User_Department = Data.Rows(0).Item("Department").ToString
                AddUser_AccLevel = Data.Rows(0).Item("AddUserAccess").ToString

            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Public User As String

    Sub Login()
        getName()
        User = Firstname & " " & Lastname

        Try

            Dim username As String
            'If useenvironment_check.Checked Then
            '    username = Environment.UserName.ToLower
            'Else
            username = LogIn_Form.txtUser.Text
            'End If

            Dim domain As String = Environment.UserDomainName
            Dim password As String = LogIn_Form.txtPass.Text
            If login_user.AuthenticateUser(username, domain, password) Then

                Main_Form.lblName.Text = "Hello, " & User

                Select Case AccLevel
                    Case "Phase1and3"

                        Load_MainForm()
                        Load_PhaseOne()

                        Main_Form.btnDelivery.Visible = True
                        Main_Form.btnPickUp.Visible = False
                        Main_Form.btnSAP.Visible = True
                        Main_Form.btnBuyesRes.Visible = False
                        Main_Form.btnSummary.Visible = True
                        Main_Form.btnDownload.Visible = True
                        Main_Form.btnFinance.Visible = False
                        Main_Form.btnLogistics.Visible = False
                        Main_Form.btnNoPO.Visible = True

                    Case "User"

                        Load_MainForm()
                        Load_PhaseTwo()

                        Main_Form.btnDelivery.Visible = False
                        Main_Form.btnPickUp.Visible = True
                        Main_Form.btnSAP.Visible = False
                        Main_Form.btnBuyesRes.Visible = False
                        Main_Form.btnSummary.Visible = True
                        Main_Form.btnDownload.Visible = False
                        Main_Form.btnFinance.Visible = False
                        Main_Form.btnLogistics.Visible = False
                        Main_Form.btnNoPO.Visible = False

                    Case "Phase4"

                        Load_MainForm()
                        Load_PhaseFour()

                        Main_Form.btnDelivery.Visible = False
                        Main_Form.btnPickUp.Visible = False
                        Main_Form.btnSAP.Visible = False
                        Main_Form.btnBuyesRes.Visible = True
                        Main_Form.btnSummary.Visible = True
                        Main_Form.btnDownload.Visible = True
                        Main_Form.btnFinance.Visible = False
                        Main_Form.btnLogistics.Visible = False
                        Main_Form.btnNoPO.Visible = False

                    Case "Project2"

                        Load_MainForm()

                        Main_Form.btnDelivery.Visible = False
                        Main_Form.btnPickUp.Visible = False
                        Main_Form.btnSAP.Visible = False
                        Main_Form.btnBuyesRes.Visible = False
                        Main_Form.btnSummary.Visible = True
                        Main_Form.btnDownload.Visible = True

                        Select Case User_Section
                            Case "Finance"

                                Project2_Trig = 1 ' Finance
                                Main_Form.btnFinance.Visible = True
                                Main_Form.btnLogistics.Visible = False

                            Case "Logistic"

                                Project2_Trig = 2 ' Logistic
                                Main_Form.btnFinance.Visible = False
                                Main_Form.btnLogistics.Visible = True

                        End Select

                        Main_Form.btnNoPO.Visible = False

                        Load_Project2Form()

                    Case "Admin"

                        Load_MainForm()
                        Load_PhaseOne()

                        Main_Form.btnDelivery.Visible = True
                        Main_Form.btnPickUp.Visible = True
                        Main_Form.btnSAP.Visible = True
                        Main_Form.btnBuyesRes.Visible = True
                        Main_Form.btnSummary.Visible = True
                        Main_Form.btnDownload.Visible = True
                        Main_Form.btnFinance.Visible = True
                        Main_Form.btnLogistics.Visible = True
                        Main_Form.btnNoPO.Visible = True

                End Select


                Select Case AddUser_AccLevel
                    Case "Admin"
                        Main_Form.AddUserToolStripMenuItem.Visible = True
                        Main_Form.AddSupplierToolStripMenuItem.Visible = True
                        Main_Form.EditDataToolStripMenuItem.Visible = True

                    Case "Co-Admin"
                        Main_Form.AddUserToolStripMenuItem.Visible = False
                        Main_Form.AddSupplierToolStripMenuItem.Visible = True
                        Main_Form.EditDataToolStripMenuItem.Visible = False

                End Select

                LogIn_Form.Close()

            Else
                MessageBox.Show("Wrong username or password", "Authentication Failure", MessageBoxButtons.OK, MessageBoxIcon.Error)

                LogIn_Form.txtPass.Clear()
                LogIn_Form.txtUser.Clear()

                LogIn_Form.txtUser.Focus()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MessageBoxIcon.Error)
        Finally

        End Try
    End Sub

    '=============================< PhaseOne_Form Code >=========================

    Sub PhaseOne_SaveAttacment()
        Dim PO As String = PhaseOne_Form.txtDocPO.Text
        Dim Invoice As String = PhaseOne_Form.txtInvoiceNum.Text
        Dim filePath As String = PhaseOne_Form.txtAttachment.Text
        Dim fileName As String = Path.GetFileName(filePath)
        Dim fileData As Byte() = File.ReadAllBytes(filePath)
        Try
            ConOpen()

            Using command As New SqlCommand("UPDATE ReceivingSystem_MasterList_tb SET P1_Attachment_Name = @FileName, P1_Attachment = @FileData 
                                                WHERE P1_DocPO = @po AND P1_InvoiceNum = @inv", Dbconnection)
                command.Parameters.AddWithValue("@FileName", fileName)
                command.Parameters.AddWithValue("@FileData", fileData)
                command.Parameters.AddWithValue("@po", PO)
                command.Parameters.AddWithValue("@inv", Invoice)
                command.ExecuteNonQuery()
            End Using
            ConClose()

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        End Try

    End Sub

    Public Email_List As String

    Sub Get_Emails(Sect As String)
        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            MyData = "SELECT Emails FROM ReceivingSystem_Emails_tb WHERE Section = '" & Sect & "'"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then

                'Email_List = Data.Rows(0).Item("Emails").ToString
                'Console.WriteLine(Email_List)

                If String.IsNullOrEmpty(Email_List) Then
                    Email_List = Data.Rows(0).Item("Emails").ToString
                Else
                    Dim NewList As String = Data.Rows(0).Item("Emails").ToString
                    Email_List = Email_List.TrimEnd() & "; " & NewList

                    Console.WriteLine(Email_List)
                End If

            Else
                MsgBox("There is no email list for this section.")
            End If

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Public Receiver_Fullname As String

    Sub getReceiver_FullName()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            MyData = "SELECT * From ReceivingSystem_User_tb WHERE Email = '" & PhaseOne_ReceiverEmailAdd & "'"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then
                Dim FN As String
                Dim LN As String
                FN = Data.Rows(0).Item("Firstname").ToString
                LN = Data.Rows(0).Item("Lastname").ToString

                Receiver_Fullname = FN & " " & LN

            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub


    Sub PhaseOne_Check_Invoice()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            MyData = "SELECT * From ReceivingSystem_MasterList_tb WHERE P1_InvoiceNum = '" & PhaseOne_Form.txtInvoiceNum.Text & "'"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then

                Dim result As DialogResult
                result = MessageBox.Show("Invoice entry already exists." & vbNewLine &
                                         "Invoive: " & PhaseOne_Form.txtInvoiceNum.Text & vbNewLine & vbNewLine &
                                         "Is this intended for multiple DR?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If result = DialogResult.Yes Then


                    If PhaseOne_Form.cboDeliveryType.Text = "User/MRO" And PhaseOne_Form.cboDocStatus.Text = "Received" Then

                        If String.IsNullOrEmpty(PhaseOne_Form.txtEndorseBy.Text) Then
                            MsgBox("Please enter the name of the person who endorsed the document.", MsgBoxStyle.Critical)
                            PhaseOne_Form.txtEndorseBy.Focus()
                        ElseIf String.IsNullOrEmpty(PhaseOne_Form.txtPickUp.Text) Then
                            MsgBox("Please enter the name of the person who pick-up the document.", MsgBoxStyle.Critical)
                            PhaseOne_Form.txtPickUp.Focus()
                        Else
                            PhaseOne_DocReceived_Save_Data()
                        End If

                    Else
                        PhaseOne_SendSave_Data()
                    End If

                Else
                    PhaseOne_ClearDetails()
                End If

            Else
                'send
                If PhaseOne_Form.cboDeliveryType.Text = "User/MRO" And PhaseOne_Form.cboDocStatus.Text = "Received" Then

                    If String.IsNullOrEmpty(PhaseOne_Form.txtEndorseBy.Text) Then
                        MsgBox("Please enter the name of the person who endorsed the document.", MsgBoxStyle.Critical)
                        PhaseOne_Form.txtEndorseBy.Focus()
                    ElseIf String.IsNullOrEmpty(PhaseOne_Form.txtPickUp.Text) Then
                        MsgBox("Please enter the name of the person who pick-up the document.", MsgBoxStyle.Critical)
                        PhaseOne_Form.txtPickUp.Focus()
                    Else
                        PhaseOne_DocReceived_Save_Data()
                    End If

                Else
                    PhaseOne_SendSave_Data()
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub PhaseOne_Check_DR()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            MyData = "SELECT * From ReceivingSystem_MasterList_tb WHERE P1_DRnum = '" & PhaseOne_Form.txtDRnumber.Text & "'"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then

                MsgBox("DR entry already exists.", MsgBoxStyle.Critical)

                PhaseOne_ClearDetails()

            Else
                'send

                If PhaseOne_Form.cboDeliveryType.Text = "User/MRO" And PhaseOne_Form.cboDocStatus.Text = "Received" Then

                    If String.IsNullOrEmpty(PhaseOne_Form.txtEndorseBy.Text) Then
                        MsgBox("Please enter the name of the person who endorsed the document.", MsgBoxStyle.Critical)
                        PhaseOne_Form.txtEndorseBy.Focus()
                    ElseIf String.IsNullOrEmpty(PhaseOne_Form.txtPickUp.Text) Then
                        MsgBox("Please enter the name of the person who pick-up the document.", MsgBoxStyle.Critical)
                        PhaseOne_Form.txtPickUp.Focus()
                    Else
                        PhaseOne_DocReceived_Save_Data()
                    End If

                Else
                    PhaseOne_SendSave_Data()
                End If

            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub PhaseOne_Check_AWB()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            MyData = "SELECT * From ReceivingSystem_MasterList_tb WHERE P1_AWBBL = '" & PhaseOne_Form.txtAWB.Text & "'"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then

                MsgBox("AWB/BL entry already exists.", MsgBoxStyle.Critical)

                PhaseOne_ClearDetails()

            Else
                'send

                If PhaseOne_Form.cboDeliveryType.Text = "User/MRO" And PhaseOne_Form.cboDocStatus.Text = "Received" Then

                    If String.IsNullOrEmpty(PhaseOne_Form.txtEndorseBy.Text) Then
                        MsgBox("Please enter the name of the person who endorsed the document.", MsgBoxStyle.Critical)
                        PhaseOne_Form.txtEndorseBy.Focus()
                    ElseIf String.IsNullOrEmpty(PhaseOne_Form.txtPickUp.Text) Then
                        MsgBox("Please enter the name of the person who pick-up the document.", MsgBoxStyle.Critical)
                        PhaseOne_Form.txtPickUp.Focus()
                    Else
                        PhaseOne_DocReceived_Save_Data()
                    End If

                Else
                    PhaseOne_SendSave_Data()
                End If

            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub


    Sub PhaseOne_SendSave_Data()

        getReceiver_FullName()

        Dim mycommand As String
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
        'Dim ReceiverEmail As String = PhaseOne_Form.txtRecEmail.Text
        Dim ReceiverEmail As String = Receiver_Fullname
        Dim RecBy As String = PhaseOne_Form.txtReceivedBy.Text
        Dim EnteredBy As String = PhaseOne_Form.txtEnteredBy.Text
        Dim Remarks As String = PhaseOne_Form.txtRemarks.Text

        Dim hasAttachment As Boolean = Not String.IsNullOrWhiteSpace(PhaseOne_Form.txtAttachment.Text) AndAlso File.Exists(PhaseOne_Form.txtAttachment.Text)
        Dim Attach As Byte() = Nothing

        If hasAttachment Then
            Attach = File.ReadAllBytes(PhaseOne_Form.txtAttachment.Text)
        End If

        Dim Org As String = PhaseOne_Form.cboOrigin.Text

        Dim Depart As String = PhaseOne_Form.txtDepartment.Text

        Dim FinLog_Status As String = "Pending Acknowledgment"

        Dim Status_Indicator As Integer = 0


        Try
            ConOpen()

            ' Adjust SQL based on whether attachment is present
            If hasAttachment Then
                mycommand = "INSERT INTO [ReceivingSystem_MasterList_tb] 
                        ([P1_DateTime], [P1_DelType], [P1_Supplier], [P1_Category], [P1_DocPO], [P1_InvoiceNum], 
                         [P1_DRnum], [P1_PEZA], [P1_AWBBL], [P1_ReceiverEmail], [Department], [P1_ReceivedBy], [P1_EnteredBy], 
                         [P1_Remarks], [P1_Attachment], [P1_Origin], [Pro2_Finance_Status], [Pro2_Logistics_Status], [Pro2_Finance_Indicator], [Pro2_Logistics_Indicator]) 
                         VALUES 
                        (@dt, @DelType, @Supplier, @Categ, @PO, @Invoice, @DR, @PEZA, @Awb, @RecEmail, @Dept, @RecBy, @EnteredBy, @Remarks, @Attach, @Origin, @FLstat, @FLstat, @Stat_Ind, @Stat_Ind)"
            Else
                mycommand = "INSERT INTO [ReceivingSystem_MasterList_tb] 
                        ([P1_DateTime], [P1_DelType], [P1_Supplier], [P1_Category], [P1_DocPO], [P1_InvoiceNum], 
                         [P1_DRnum], [P1_PEZA], [P1_AWBBL], [P1_ReceiverEmail], [Department], [P1_ReceivedBy], [P1_EnteredBy], 
                         [P1_Remarks], [P1_Origin], [Pro2_Finance_Status], [Pro2_Logistics_Status], [Pro2_Finance_Indicator], [Pro2_Logistics_Indicator]) 
                         VALUES 
                        (@dt, @DelType, @Supplier, @Categ, @PO, @Invoice, @DR, @PEZA, @Awb, @RecEmail, @Dept, @RecBy, @EnteredBy, @Remarks, @Origin, @FLstat, @FLstat, @Stat_Ind, @Stat_Ind)"
            End If

            Using command As New SqlCommand(mycommand, Dbconnection)
                command.Parameters.AddWithValue("@dt", dt)
                command.Parameters.AddWithValue("@DelType", DelType)
                command.Parameters.AddWithValue("@Supplier", Supplier)
                command.Parameters.AddWithValue("@Categ", Categ)
                command.Parameters.AddWithValue("@PO", PO)
                command.Parameters.AddWithValue("@Invoice", Invoice)
                command.Parameters.AddWithValue("@DR", DR)
                command.Parameters.AddWithValue("@PEZA", PEZA)
                command.Parameters.AddWithValue("@Awb", Awb)
                command.Parameters.AddWithValue("@RecEmail", ReceiverEmail)
                command.Parameters.AddWithValue("@Dept", Depart)
                command.Parameters.AddWithValue("@RecBy", RecBy)
                command.Parameters.AddWithValue("@EnteredBy", EnteredBy)
                command.Parameters.AddWithValue("@Remarks", Remarks)
                command.Parameters.AddWithValue("@FLstat", FinLog_Status)
                command.Parameters.AddWithValue("@Stat_Ind", Status_Indicator)
                command.Parameters.AddWithValue("@Origin", Org)

                If hasAttachment Then
                    command.Parameters.AddWithValue("@Attach", Attach)
                End If

                command.ExecuteNonQuery()
            End Using

            ConClose()

            Select Case PhaseOne_Form.cboDeliveryType.Text
                Case "Stockable"
                    'SendEmail_SAP_DataEntry()
                Case "User/MRO"
                    SendEmail_Pickup()
            End Select

            If hasAttachment Then
                PhaseOne_SaveAttacment()
            End If

            PhaseOne_ClearDetails()

            MsgBox("Done", MessageBoxIcon.Information)

        Catch ex As Exception
            MsgBox("Error saving data: " & ex.Message, vbCritical)
        End Try
    End Sub

    Sub PhaseOne_DocReceived_Save_Data()

        getReceiver_FullName()

        Dim mycommand As String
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
        'Dim ReceiverEmail As String = PhaseOne_Form.txtRecEmail.Text
        Dim ReceiverEmail As String = Receiver_Fullname
        Dim RecBy As String = PhaseOne_Form.txtReceivedBy.Text
        Dim EnteredBy As String = PhaseOne_Form.txtEnteredBy.Text
        Dim Remarks As String = PhaseOne_Form.txtRemarks.Text

        Dim hasAttachment As Boolean = Not String.IsNullOrWhiteSpace(PhaseOne_Form.txtAttachment.Text) AndAlso File.Exists(PhaseOne_Form.txtAttachment.Text)
        Dim Attach As Byte() = Nothing

        If hasAttachment Then
            Attach = File.ReadAllBytes(PhaseOne_Form.txtAttachment.Text)
        End If

        Dim Org As String = PhaseOne_Form.cboOrigin.Text

        Dim Depart As String = PhaseOne_Form.txtDepartment.Text

        Dim FinLog_Status As String = "Pending Acknowledgment"

        Dim Status_Indicator As Integer = 0

        Dim P2_Stat As String = "Complete"
        Dim EndorserName As String = PhaseOne_Form.txtEndorseBy.Text
        Dim Ttl_Time As Integer = 0
        Dim Pickby As String = PhaseOne_Form.txtPickUp.Text


        Try
            ConOpen()

            ' Adjust SQL based on whether attachment is present
            If hasAttachment Then
                mycommand = "INSERT INTO [ReceivingSystem_MasterList_tb] 
                        ([P1_DateTime], [P1_DelType], [P1_Supplier], [P1_Category], [P1_DocPO], [P1_InvoiceNum], 
                         [P1_DRnum], [P1_PEZA], [P1_AWBBL], [P1_ReceiverEmail], [Department], [P1_ReceivedBy], [P1_EnteredBy], 
                         [P1_Remarks], [P1_Attachment], [P1_Origin], [Pro2_Finance_Status], [Pro2_Logistics_Status], [Pro2_Finance_Indicator], [Pro2_Logistics_Indicator], 
                         [P2_DateTime], [P2_TotalTime], [P2_PickupBy], [P2_EndorseBy], [P2_Status]) 
                         VALUES 
                        (@dt, @DelType, @Supplier, @Categ, @PO, @Invoice, @DR, @PEZA, @Awb, @RecEmail, @Dept, @RecBy, @EnteredBy, @Remarks, @Attach, @Origin, @FLstat, @FLstat, @Stat_Ind, @Stat_Ind, 
                         @P2_dt, @P2_Total, @P2_PickBy, @P2_End, @P2_OrderStat)"
            Else
                mycommand = "INSERT INTO [ReceivingSystem_MasterList_tb] 
                        ([P1_DateTime], [P1_DelType], [P1_Supplier], [P1_Category], [P1_DocPO], [P1_InvoiceNum], 
                         [P1_DRnum], [P1_PEZA], [P1_AWBBL], [P1_ReceiverEmail], [Department], [P1_ReceivedBy], [P1_EnteredBy], 
                         [P1_Remarks], [P1_Origin], [Pro2_Finance_Status], [Pro2_Logistics_Status], [Pro2_Finance_Indicator], [Pro2_Logistics_Indicator], 
                         [P2_DateTime], [P2_TotalTime], [P2_PickupBy], [P2_EndorseBy], [P2_Status]) 
                         VALUES 
                        (@dt, @DelType, @Supplier, @Categ, @PO, @Invoice, @DR, @PEZA, @Awb, @RecEmail, @Dept, @RecBy, @EnteredBy, @Remarks, @Origin, @FLstat, @FLstat, @Stat_Ind, @Stat_Ind,
                        @P2_dt, @P2_Total, @P2_PickBy, @P2_End, @P2_OrderStat)"
            End If

            Using command As New SqlCommand(mycommand, Dbconnection)
                command.Parameters.AddWithValue("@dt", dt)
                command.Parameters.AddWithValue("@DelType", DelType)
                command.Parameters.AddWithValue("@Supplier", Supplier)
                command.Parameters.AddWithValue("@Categ", Categ)
                command.Parameters.AddWithValue("@PO", PO)
                command.Parameters.AddWithValue("@Invoice", Invoice)
                command.Parameters.AddWithValue("@DR", DR)
                command.Parameters.AddWithValue("@PEZA", PEZA)
                command.Parameters.AddWithValue("@Awb", Awb)
                command.Parameters.AddWithValue("@RecEmail", ReceiverEmail)
                command.Parameters.AddWithValue("@Dept", Depart)
                command.Parameters.AddWithValue("@RecBy", RecBy)
                command.Parameters.AddWithValue("@EnteredBy", EnteredBy)
                command.Parameters.AddWithValue("@Remarks", Remarks)
                command.Parameters.AddWithValue("@FLstat", FinLog_Status)
                command.Parameters.AddWithValue("@Stat_Ind", Status_Indicator)
                command.Parameters.AddWithValue("@Origin", Org)

                command.Parameters.AddWithValue("@P2_dt", dt)
                command.Parameters.AddWithValue("@P2_Total", Ttl_Time)
                command.Parameters.AddWithValue("@P2_PickBy", Pickby)
                command.Parameters.AddWithValue("@P2_End", EndorserName)
                command.Parameters.AddWithValue("@P2_OrderStat", P2_Stat)


                If hasAttachment Then
                    command.Parameters.AddWithValue("@Attach", Attach)
                End If

                command.ExecuteNonQuery()
            End Using

            ConClose()

            'SendEmail_SAP_DataEntry()

            If hasAttachment Then
                PhaseOne_SaveAttacment()
            End If

            PhaseOne_ClearDetails()

            MsgBox("Done", MessageBoxIcon.Information)

        Catch ex As Exception
            MsgBox("Error saving data: " & ex.Message, vbCritical)
        End Try
    End Sub


    Public PhaseOne_ReceiverEmailAdd As String
    Sub Get_PhaseOne_Email_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Firstname, Lastname FROM ReceivingSystem_User_tb ORDER BY Firstname ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Firstname").ToString() & " " & Data.Tables(0).Rows(i)("Lastname").ToString()
                column.Add(fullName)

            Next

            PhaseOne_Form.txtRecEmail.AutoCompleteSource = AutoCompleteSource.CustomSource
            PhaseOne_Form.txtRecEmail.AutoCompleteCustomSource = column
            PhaseOne_Form.txtRecEmail.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Get_PhaseOne_RvdBy_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Firstname, Lastname FROM ReceivingSystem_User_tb ORDER BY Firstname ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Firstname").ToString() & " " & Data.Tables(0).Rows(i)("Lastname").ToString()
                column.Add(fullName)

            Next

            PhaseOne_Form.txtReceivedBy.AutoCompleteSource = AutoCompleteSource.CustomSource
            PhaseOne_Form.txtReceivedBy.AutoCompleteCustomSource = column
            PhaseOne_Form.txtReceivedBy.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Get_PhaseOne_Additional_Email_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Firstname, Lastname FROM ReceivingSystem_User_tb ORDER BY Firstname ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Firstname").ToString() & " " & Data.Tables(0).Rows(i)("Lastname").ToString()
                column.Add(fullName)

            Next

            PhaseOne_Form.txtAddEmail.AutoCompleteSource = AutoCompleteSource.CustomSource
            PhaseOne_Form.txtAddEmail.AutoCompleteCustomSource = column
            PhaseOne_Form.txtAddEmail.AutoCompleteMode = AutoCompleteMode.Suggest
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Public DataEntry_Department As String

    Sub geDept()
        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            ' Match where Firstname + ' ' + Lastname = textbox value
            MyData = "SELECT * FROM ReceivingSystem_User_tb 
                      WHERE (RTRIM(LTRIM(Firstname)) + ' ' + RTRIM(LTRIM(Lastname))) = @FullName"

            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            cmd.Parameters.AddWithValue("@FullName", PhaseOne_Form.txtRecEmail.Text.Trim())

            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then
                PhaseOne_ReceiverEmailAdd = Data.Rows(0).Item("Email").ToString()
                DataEntry_Department = Data.Rows(0).Item("Department").ToString()

                Console.WriteLine("Email Add: " & PhaseOne_ReceiverEmailAdd)
                PhaseOne_Form.txtReceivedBy.Focus()
            Else
                MsgBox("Inbound Delivery Online System has no record of the receiver’s name." & vbNewLine &
                   "Please contact the system administrator to register the receiver's details.", MsgBoxStyle.Critical)
            End If

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub


    'Sub Get_Supplier()
    '    Try
    '        'ConOpen()
    '        'Dim df As String = "SELECT SupplierName FROM ReceivingSystem_Supplier_tb ORDER BY SupplierName ASC"
    '        'Dim cmd As New SqlCommand(df, Dbconnection)
    '        'Dim dr As SqlDataReader
    '        'dr = cmd.ExecuteReader

    '        '    While dr.Read
    '        '        PhaseOne_Form.cboSupplier.Items.Add(dr("SupplierName").ToString)
    '        '    End While

    '        '    ConClose()

    '        ConOpen()

    '        Dim df As String = "SELECT SupplierName, Vendor FROM ReceivingSystem_Supplier_tb ORDER BY SupplierName ASC"
    '        Dim cmd As New SqlCommand(df, Dbconnection)
    '        Dim dr As SqlDataReader = cmd.ExecuteReader()

    '        PhaseOne_Form.cboSupplier.Items.Clear() ' Optional: clear existing items

    '        While dr.Read
    '            Dim supplierName As String = dr("SupplierName").ToString()
    '            Dim supplierCode As String = dr("Vendor").ToString()

    '            ' Concatenate the values with spacing or separator
    '            Dim displayText As String = supplierName & " - " & supplierCode
    '            PhaseOne_Form.cboSupplier.Items.Add(displayText)
    '        End While

    '        ConClose()

    '    Catch ex As Exception
    '        MsgBox(ex.Message, vbCritical)

    '    End Try
    'End Sub

    Sub Get_PhaseOne_Supplier_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT SupplierName, Vendor FROM ReceivingSystem_Supplier_tb ORDER BY SupplierName ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("SupplierName").ToString() & " - " & Data.Tables(0).Rows(i)("Vendor").ToString()
                column.Add(fullName)

            Next

            PhaseOne_Form.cboSupplier.AutoCompleteSource = AutoCompleteSource.CustomSource
            PhaseOne_Form.cboSupplier.AutoCompleteCustomSource = column
            PhaseOne_Form.cboSupplier.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Check_PhaseOne_Add_Email()
        Dim Email_Ind As String

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            ConOpen()

            ' Match where Firstname + ' ' + Lastname = textbox value
            MyData = "SELECT * FROM ReceivingSystem_User_tb " &
                 "WHERE (RTRIM(LTRIM(Firstname)) + ' ' + RTRIM(LTRIM(Lastname))) = @FullName"

            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            cmd.Parameters.AddWithValue("@FullName", PhaseOne_Form.txtAddEmail.Text.Trim())

            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then
                Email_Ind = Data.Rows(0).Item("Email").ToString().Trim()

                ' Prevent duplicate emails
                Dim existingEmails As String = PhaseOne_Form.txtEmailList.Text
                If String.IsNullOrWhiteSpace(existingEmails) Then
                    PhaseOne_Form.txtEmailList.Text = Email_Ind
                Else
                    PhaseOne_Form.txtEmailList.Text = existingEmails.TrimEnd() & "; " & Email_Ind
                End If

                ' Clear the Add Email field
                PhaseOne_Form.txtAddEmail.Clear()

            Else
                MsgBox("Email does not exist!", MsgBoxStyle.Critical)
            End If

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Get_PhaseOne_PickUp_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Firstname, Lastname FROM ReceivingSystem_User_tb ORDER BY Firstname ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Firstname").ToString() & " " & Data.Tables(0).Rows(i)("Lastname").ToString()
                column.Add(fullName)

            Next

            PhaseOne_Form.txtPickUp.AutoCompleteSource = AutoCompleteSource.CustomSource
            PhaseOne_Form.txtPickUp.AutoCompleteCustomSource = column
            PhaseOne_Form.txtPickUp.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub


    '=============================< PhaseTwo_Form Code >=========================
    Sub Show_MyOrder()
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            ' Step 1: Split department list
            Dim departments As String() = User_Department.Split(","c).Select(Function(d) d.Trim()).ToArray()

            ' Step 2: Build dynamic WHERE clause with LIKEs
            Dim likeConditions As New List(Of String)
            For i As Integer = 0 To departments.Length - 1
                likeConditions.Add("Department LIKE @dep" & i)
            Next

            ' Step 3: Final query
            Dim query As String = "SELECT ID, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                              "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, P2_Status " &
                              "FROM ReceivingSystem_MasterList_tb " &
                              "WHERE (" & String.Join(" OR ", likeConditions) & ") AND " &
                              "P1_DelType <> 'Stockable' AND " &
                              "(P2_Status IS NULL OR P2_Status = 'Missing' OR P2_Status = 'Partial') " &
                              "ORDER BY P1_DateTime DESC"

            command.CommandText = query

            ' Step 4: Add LIKE parameters
            For i As Integer = 0 To departments.Length - 1
                command.Parameters.AddWithValue("@dep" & i, "%" & departments(i) & "%")
            Next

            ' Step 5: Load data
            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind to DataGridView
            PhaseTwo_Form.DataGridView1.DataSource = table

            ' Format grid
            For Each column As DataGridViewColumn In PhaseTwo_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With PhaseTwo_Form
                .DataGridView1.Columns("ID").Visible = False
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery type"
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice #"
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR #"
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver"
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Remarks"
                .DataGridView1.Columns("P2_Status").HeaderText = " Pick-up Status"

                .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
                .DataGridView1.Columns("P1_ReceiverEmail").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True

                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen
            End With
        End If

        ' Close connection
        ConClose()
    End Sub

    Public Sub Highlight_MyOrder()
        ' Ensure the DataGridView is refreshed
        PhaseTwo_Form.DataGridView1.Refresh()
        Application.DoEvents()

        ' Loop through each row
        For Each row As DataGridViewRow In PhaseTwo_Form.DataGridView1.Rows
            If Not row.IsNewRow Then
                Try
                    ' Check if P2_Status is not NULL
                    If Not IsDBNull(row.Cells("P2_Status").Value) Then
                        Dim p2Status As String = row.Cells("P2_Status").Value.ToString().Trim()

                        Select Case p2Status
                            Case "Missing"
                                row.DefaultCellStyle.BackColor = Color.Red
                                row.DefaultCellStyle.ForeColor = Color.White

                            Case "Partial"
                                row.DefaultCellStyle.BackColor = Color.Gold
                                row.DefaultCellStyle.ForeColor = Color.Black

                                'Case Else
                                '    ' Optional: Reset style if needed
                                '    row.DefaultCellStyle.BackColor = Color.White
                                '    row.DefaultCellStyle.ForeColor = Color.Black
                        End Select
                    End If
                Catch ex As Exception
                    MessageBox.Show("Error processing row: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        Next
    End Sub


    Public MyOrder_ID As Integer
    Public dt_Order_RecEmail As String
    Public MyOrder_DeliveryType As String
    Sub Order_ID()
        Try
            ' Check if a row is selected in the DataGridView
            If PhaseTwo_Form.DataGridView1.SelectedCells.Count > 0 Then
                Dim selectedRowIndex As Integer = PhaseTwo_Form.DataGridView1.SelectedCells(0).RowIndex

                ' Ensure the row index is valid
                If selectedRowIndex >= 0 Then
                    ' Assuming "Title" is in column index 1 (adjust if needed)
                    Dim titleColumnIndex As Integer = 0
                    Dim selectedRow As DataGridViewRow = PhaseTwo_Form.DataGridView1.Rows(selectedRowIndex)

                    ' Get the title value from the specific column
                    Dim val As String = selectedRow.Cells(titleColumnIndex).Value?.ToString()

                    ' Ensure the value is not null or empty
                    If Not String.IsNullOrEmpty(val) Then
                        Dim command As New SqlCommand
                        Dim data As New DataTable
                        Dim adap As New SqlDataAdapter

                        ' Open the database connection
                        ConOpen()

                        ' Use parameterized query to prevent SQL Injection
                        Dim mydata As String = "SELECT * FROM ReceivingSystem_MasterList_tb WHERE ID = @id"
                        command.Connection = Dbconnection
                        command.CommandText = mydata
                        command.Parameters.AddWithValue("@id", val)
                        adap.SelectCommand = command

                        ' Fill the DataTable with query results
                        adap.Fill(data)

                        ' If there is a matching record, populate the fields
                        If data.Rows.Count > 0 Then

                            MyOrder_ID = data.Rows(0).Item("ID")
                            MyOrder_DeliveryType = data.Rows(0).Item("P1_DelType")
                            dt_Order_RecEmail = data.Rows(0).Item("P1_DateTime")
                            Console.WriteLine("ID: " & MyOrder_ID & vbNewLine &
                                              "DateTime: " & dt_Order_RecEmail & vbNewLine &
                                              "Delivery Type: " & MyOrder_DeliveryType)

                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Close the database connection
            ConClose()
        End Try
    End Sub


    '=============================< PhaseTwoReceiving_Form Code >=========================

    Sub Get_PhaseTwo_EndorseBy_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Firstname, Lastname FROM ReceivingSystem_User_tb ORDER BY Firstname ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Firstname").ToString() & " " & Data.Tables(0).Rows(i)("Lastname").ToString()
                column.Add(fullName)

            Next

            PhaseTwoReceiving_Form.txtEndorseBy.AutoCompleteSource = AutoCompleteSource.CustomSource
            PhaseTwoReceiving_Form.txtEndorseBy.AutoCompleteCustomSource = column
            PhaseTwoReceiving_Form.txtEndorseBy.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Order_Received()
        Try
            ' Safely parse the starting date
            Dim startDate As DateTime
            If Not DateTime.TryParse(dt_Order_RecEmail, startDate) Then
                MsgBox("Failed to convert dt_Order_RecEmail to a valid DateTime." & vbCrLf & "Value: " & dt_Order_RecEmail, vbCritical)
                Exit Sub
            End If

            Dim endDate As DateTime = DateTime.Now
            Dim TotalHrs As Integer = CInt((endDate - startDate).TotalHours)

            Dim dt As String = endDate.ToString("MM/dd/yyyy hh:mm tt")

            Dim PickBy As String = PhaseTwoReceiving_Form.txtPickupBy.Text
            Dim EndorseBy As String = PhaseTwoReceiving_Form.txtEndorseBy.Text
            Dim Status As String = PhaseTwoReceiving_Form.cboStatus.Text
            Dim Remarks As String = PhaseTwoReceiving_Form.txtRemarks.Text

            Dim query As String = "UPDATE ReceivingSystem_MasterList_tb SET P2_DateTime = @dt, P2_TotalTime = @total, P2_PickupBy = @pick, " &
                              "P2_EndorseBy = @endorse, P2_Status = @stat, P2_Remarks = @rem " &
                              "WHERE ID = @id"

            Using command As New SqlCommand(query, Dbconnection)
                command.Parameters.AddWithValue("@dt", dt)
                command.Parameters.AddWithValue("@total", TotalHrs)
                command.Parameters.AddWithValue("@pick", PickBy)
                command.Parameters.AddWithValue("@endorse", EndorseBy)
                command.Parameters.AddWithValue("@stat", Status)
                command.Parameters.AddWithValue("@rem", Remarks)
                command.Parameters.AddWithValue("@id", MyOrder_ID)

                ConOpen()
                command.ExecuteNonQuery()
            End Using

            PhaseTwoReceiving_Form.txtPickupBy.Clear()
            PhaseTwoReceiving_Form.txtEndorseBy.Clear()
            PhaseTwoReceiving_Form.cboStatus.Text = Nothing
            PhaseTwoReceiving_Form.txtRemarks.Clear()

            PhaseTwoReceiving_Form.Close()

            Show_MyOrder()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub


    '=============================< PhaseThreeViewing_Form Code >=========================

    Public PhaseThree_Section_Ind As Integer '1 = Warehouse | 2 = Spare Parts | 3 = Spare Parts
    Dim PhaseThree_Section_Val As String

    Sub Show_dataFor_SAP_byCategory(P3_SAPDocNum As String, P3_POnum As String, P3_Remarks As String, P3_HoldCode As String, P3_HC_Remarks As String, P3_Status As String, P4_DateTime As String, P4_ReceivedDate As String, P4_POnum As String, P4_Response As String, P3_BuyersEmail As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            'Show All
            Select Case SAP_DocumentNum_ID
                Case 1
                    command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                   P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                  " & P4_DateTime & ", " & P4_ReceivedDate & ",  " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb 
                                WHERE P1_DocPO IS NOT NULL AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND P1_Category = @section AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 
                               ORDER BY P1_DateTime DESC"

                Case 2, 3
                    command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                   P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                  " & P4_DateTime & ", " & P4_ReceivedDate & ",  " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb  WHERE " & P3_SAPDocNum & " IS NOT NULL AND P1_DocPO IS NOT NULL AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND P1_Category = @section AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 

                               ORDER BY P1_DateTime DESC"

            End Select

            Select Case PhaseThree_Section_Ind
                Case 1 ' Warehouse

                    PhaseThree_Section_Val = "Warehouse"
                Case 2 ' Spare Parts
                    PhaseThree_Section_Val = "Spare Parts"
            End Select

            command.Parameters.AddWithValue("@section", PhaseThree_Section_Val)

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            PhaseThreeViewing_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In PhaseThreeViewing_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With PhaseThreeViewing_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery Type"
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice Number"
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR Number"
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver or User"
                .DataGridView1.Columns("P1_ReceivedBy").HeaderText = "WHS-Rcvd By"
                .DataGridView1.Columns("P1_EnteredBy").HeaderText = "Entered By"
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Remarks"
                .DataGridView1.Columns("P2_Status").HeaderText = " Pick-up Status"

                .DataGridView1.Columns(P3_SAPDocNum).HeaderText = "SAP Doc #"
                .DataGridView1.Columns(P3_POnum).HeaderText = "P.O-SAP"
                .DataGridView1.Columns(P3_Remarks).HeaderText = "Remarks"
                .DataGridView1.Columns(P3_HoldCode).HeaderText = "Hold Code"
                .DataGridView1.Columns(P3_HC_Remarks).HeaderText = "HC Remarks"
                .DataGridView1.Columns(P3_Status).HeaderText = "Status"

                '===============< Buyer's Response >==============

                .DataGridView1.Columns(P4_DateTime).HeaderText = "Date And time"
                .DataGridView1.Columns(P4_ReceivedDate).HeaderText = "Received Date"
                .DataGridView1.Columns(P4_POnum).HeaderText = "PO #"
                .DataGridView1.Columns(P4_Response).HeaderText = "Buyer's Response"
                .DataGridView1.Columns(P3_BuyersEmail).HeaderText = "Buyer's Name"

                .DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HoldCode).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HC_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P4_Response).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                .DataGridView1.Columns(P3_SAPDocNum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_POnum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HoldCode).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HC_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Status).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)

                .DataGridView1.Columns(P4_DateTime).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_ReceivedDate).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P3_BuyersEmail).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_POnum).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_Response).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Show_dataFor_SAP(P3_SAPDocNum As String, P3_POnum As String, P3_Remarks As String, P3_HoldCode As String, P3_HC_Remarks As String, P3_Status As String, P4_DateTime As String, P4_ReceivedDate As String, P4_POnum As String, P4_Response As String, P3_BuyersEmail As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            'command.CommandText = "SELECT ID, P1_DelType, P1_Supplier, P1_Category, P1_DocPO, P1_InvoiceNum, 
            '                       P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
            '                       P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
            '                      P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
            '                      " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P4_POnum & ",  " & P4_Response & " " &
            '                  "FROM ReceivingSystem_MasterList_tb WHERE 
            '                   (P3_SAPDocNum_1 IS NULL OR P3_SAPDocNum_2 IS NULL OR P3_SAPDocNum_2 IS NULL) 
            '                   ORDER BY P1_DateTime DESC"

            ''Show Only Stockable
            'Select Case SAP_DocumentNum_ID
            '    Case 1
            '        command.CommandText = "SELECT ID, P1_DelType, P1_Supplier, P1_Category, P1_DocPO, P1_InvoiceNum, 
            '                       P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
            '                       P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
            '                     P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
            '                      " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P4_POnum & ",  " & P4_Response & " " &
            '                 "FROM ReceivingSystem_MasterList_tb 
            '                    WHERE P1_DelType LIKE 'Stockable' AND P1_DocPO IS NOT NULL AND 
            '                   (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
            '                   (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
            '                   (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 
            '                   ORDER BY P1_DateTime DESC"

            '    Case 2, 3
            '        command.CommandText = "SELECT ID, P1_DelType, P1_Supplier, P1_Category, P1_DocPO, P1_InvoiceNum, 
            '                       P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
            '                       P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
            '                     P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
            '                      " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P4_POnum & ",  " & P4_Response & " " &
            '                 "FROM ReceivingSystem_MasterList_tb  WHERE " & P3_SAPDocNum & " IS NOT NULL AND P1_DelType LIKE 'Stockable' AND P1_DocPO IS NOT NULL AND 
            '                   (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
            '                   (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
            '                   (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 

            '                   ORDER BY P1_DateTime DESC"

            'End Select

            'Show All
            Select Case SAP_DocumentNum_ID
                Case 1
                    command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                   P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                  " & P4_DateTime & ", " & P4_ReceivedDate & ",  " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb 
                                WHERE P1_DocPO IS NOT NULL AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 
                               ORDER BY P1_DateTime DESC"

                Case 2, 3
                    command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                   P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                  " & P4_DateTime & ", " & P4_ReceivedDate & ",  " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb  WHERE " & P3_SAPDocNum & " IS NOT NULL AND P1_DocPO IS NOT NULL AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 

                               ORDER BY P1_DateTime DESC"

            End Select

            'command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_DocPO, P1_InvoiceNum, 
            '                       P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
            '                       P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
            '             P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
            '                      " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P4_POnum & ",  " & P4_Response & " " &
            '         "FROM ReceivingSystem_MasterList_tb 
            '                   ORDER BY P1_DateTime DESC"

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            PhaseThreeViewing_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In PhaseThreeViewing_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With PhaseThreeViewing_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery Type"
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice Number"
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR Number"
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver or User"
                .DataGridView1.Columns("P1_ReceivedBy").HeaderText = "WHS-Rcvd By"
                .DataGridView1.Columns("P1_EnteredBy").HeaderText = "Entered By"
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Remarks"
                .DataGridView1.Columns("P2_Status").HeaderText = " Pick-up Status"

                .DataGridView1.Columns(P3_SAPDocNum).HeaderText = "SAP Doc #"
                .DataGridView1.Columns(P3_POnum).HeaderText = "P.O-SAP"
                .DataGridView1.Columns(P3_Remarks).HeaderText = "Remarks"
                .DataGridView1.Columns(P3_HoldCode).HeaderText = "Hold Code"
                .DataGridView1.Columns(P3_HC_Remarks).HeaderText = "HC Remarks"
                .DataGridView1.Columns(P3_Status).HeaderText = "Status"

                '===============< Buyer's Response >==============

                .DataGridView1.Columns(P4_DateTime).HeaderText = "Date And time"
                .DataGridView1.Columns(P4_ReceivedDate).HeaderText = "Received Date"
                .DataGridView1.Columns(P4_POnum).HeaderText = "PO #"
                .DataGridView1.Columns(P4_Response).HeaderText = "Buyer's Response"
                .DataGridView1.Columns(P3_BuyersEmail).HeaderText = "Buyer's Name"

                .DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HoldCode).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HC_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P4_Response).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                .DataGridView1.Columns(P3_SAPDocNum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_POnum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HoldCode).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HC_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Status).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)

                .DataGridView1.Columns(P4_DateTime).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_ReceivedDate).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P3_BuyersEmail).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_POnum).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_Response).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

        End If

        ' Close connection
        ConClose()
    End Sub

    Public dataFor_SAPSAP_query As String

    Sub Show_dataFor_SAP_TextSearch(P3_SAPDocNum As String, P3_POnum As String, P3_Remarks As String, P3_HoldCode As String, P3_HC_Remarks As String, P3_Status As String, P4_DateTime As String, P4_ReceivedDate As String, P4_POnum As String, P4_Response As String, FilterColumn As String, P3_BuyersEmail As String)


        Try
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            If PhaseThreeViewing_Form.txtSearch.Text = "" Or PhaseThreeViewing_Form.txtSearch.Text = "Type here..." Then
                Select Case SAP_DocumentNum_ID
                    Case 1
                        dataFor_SAPSAP_query = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                 P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                 P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                 " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb 
                                WHERE P1_DocPO IS NOT NULL AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 
                               ORDER BY P1_DateTime DESC"

                    Case 2, 3
                        dataFor_SAPSAP_query = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                 P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                 P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                 " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb  WHERE " & P3_SAPDocNum & " IS NOT NULL AND P1_DocPO IS NOT NULL AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 

                               ORDER BY P1_DateTime DESC"
                End Select
            Else

                Select Case SAP_DocumentNum_ID
                    Case 1
                        dataFor_SAPSAP_query = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                 P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                 P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                 " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb 
                                WHERE P1_DocPO IS NOT NULL AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') AND " & FilterColumn & " LIKE @Search
                               ORDER BY P1_DateTime DESC"

                    Case 2, 3
                        dataFor_SAPSAP_query = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                 P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                 P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                 " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb  WHERE " & P3_SAPDocNum & " IS NOT NULL AND P1_DocPO IS NOT NULL AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') AND " & FilterColumn & " LIKE @Search

                               ORDER BY P1_DateTime DESC"
                End Select

            End If

            adap = New SqlDataAdapter(dataFor_SAPSAP_query, Dbconnection)

            If PhaseThreeViewing_Form.txtSearch.Text <> "" Then
                adap.SelectCommand.Parameters.AddWithValue("@Search", "%" & PhaseThreeViewing_Form.txtSearch.Text & "%")
            End If

            ConOpen()
            adap.Fill(Data)
            ConClose()

            PhaseThreeViewing_Form.DataGridView1.DataSource = Data

            ' Format DataGridView
            For Each column As DataGridViewColumn In PhaseThreeViewing_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With PhaseThreeViewing_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery Type"
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice Number"
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR Number"
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver or User"
                .DataGridView1.Columns("P1_ReceivedBy").HeaderText = "WHS-Rcvd By"
                .DataGridView1.Columns("P1_EnteredBy").HeaderText = "Entered By"
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Remarks"
                .DataGridView1.Columns("P2_Status").HeaderText = " Pick-up Status"

                .DataGridView1.Columns(P3_SAPDocNum).HeaderText = "SAP Doc #"
                .DataGridView1.Columns(P3_POnum).HeaderText = "P.O-SAP"
                .DataGridView1.Columns(P3_Remarks).HeaderText = "Remarks"
                .DataGridView1.Columns(P3_HoldCode).HeaderText = "Hold Code"
                .DataGridView1.Columns(P3_HC_Remarks).HeaderText = "HC Remarks"
                .DataGridView1.Columns(P3_Status).HeaderText = "Status"

                '===============< Buyer's Response >==============

                .DataGridView1.Columns(P4_DateTime).HeaderText = "Date And time"
                .DataGridView1.Columns(P4_ReceivedDate).HeaderText = "Received Date"
                .DataGridView1.Columns(P4_POnum).HeaderText = "PO #"
                .DataGridView1.Columns(P4_Response).HeaderText = "Buyer's Response"
                .DataGridView1.Columns(P3_BuyersEmail).HeaderText = "Buyer's Name"

                .DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HoldCode).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HC_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P4_Response).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                .DataGridView1.Columns(P3_SAPDocNum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_POnum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HoldCode).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HC_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Status).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)

                .DataGridView1.Columns(P4_DateTime).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_ReceivedDate).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P3_BuyersEmail).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_POnum).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_Response).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With


        Catch ex As Exception
            'MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub


    Sub Show_dataFor_SAP_TextSearch_byCategory(P3_SAPDocNum As String, P3_POnum As String, P3_Remarks As String, P3_HoldCode As String, P3_HC_Remarks As String, P3_Status As String, P4_DateTime As String, P4_ReceivedDate As String, P4_POnum As String, P4_Response As String, FilterColumn As String, P3_BuyersEmail As String)


        Try
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            If PhaseThreeViewing_Form.txtSearch.Text = "" Or PhaseThreeViewing_Form.txtSearch.Text = "Type here..." Then
                Select Case SAP_DocumentNum_ID
                    Case 1
                        dataFor_SAPSAP_query = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                 P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                 P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                 " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb 
                                WHERE P1_DocPO IS NOT NULL AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND P1_Category = @section AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 
                               ORDER BY P1_DateTime DESC"

                    Case 2, 3
                        dataFor_SAPSAP_query = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                 P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                 P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                 " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb  WHERE " & P3_SAPDocNum & " IS NOT NULL AND P1_DocPO IS NOT NULL AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND P1_Category = @section AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 

                               ORDER BY P1_DateTime DESC"
                End Select
            Else

                Select Case SAP_DocumentNum_ID
                    Case 1
                        dataFor_SAPSAP_query = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                 P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                 P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                 " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb 
                                WHERE P1_DocPO IS NOT NULL AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND P1_Category = @section AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') AND " & FilterColumn & " LIKE @Search
                               ORDER BY P1_DateTime DESC"

                    Case 2, 3
                        dataFor_SAPSAP_query = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                 P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                 P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                 " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb  WHERE " & P3_SAPDocNum & " IS NOT NULL AND P1_DocPO IS NOT NULL AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND P1_Category = @section AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') AND " & FilterColumn & " LIKE @Search

                               ORDER BY P1_DateTime DESC"
                End Select

            End If

            adap = New SqlDataAdapter(dataFor_SAPSAP_query, Dbconnection)

            If PhaseThreeViewing_Form.txtSearch.Text <> "" Then
                adap.SelectCommand.Parameters.AddWithValue("@Search", "%" & PhaseThreeViewing_Form.txtSearch.Text & "%")
            End If

            Select Case PhaseThree_Section_Ind
                Case 1 ' Warehouse

                    PhaseThree_Section_Val = "Warehouse"
                Case 2 ' Spare Parts
                    PhaseThree_Section_Val = "Spare Parts"
            End Select

            adap.SelectCommand.Parameters.AddWithValue("@section", PhaseThree_Section_Val)

            ConOpen()
            adap.Fill(Data)
            ConClose()

            PhaseThreeViewing_Form.DataGridView1.DataSource = Data

            ' Format DataGridView
            For Each column As DataGridViewColumn In PhaseThreeViewing_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With PhaseThreeViewing_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery Type"
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice Number"
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR Number"
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver or User"
                .DataGridView1.Columns("P1_ReceivedBy").HeaderText = "WHS-Rcvd By"
                .DataGridView1.Columns("P1_EnteredBy").HeaderText = "Entered By"
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Remarks"
                .DataGridView1.Columns("P2_Status").HeaderText = " Pick-up Status"

                .DataGridView1.Columns(P3_SAPDocNum).HeaderText = "SAP Doc #"
                .DataGridView1.Columns(P3_POnum).HeaderText = "P.O-SAP"
                .DataGridView1.Columns(P3_Remarks).HeaderText = "Remarks"
                .DataGridView1.Columns(P3_HoldCode).HeaderText = "Hold Code"
                .DataGridView1.Columns(P3_HC_Remarks).HeaderText = "HC Remarks"
                .DataGridView1.Columns(P3_Status).HeaderText = "Status"

                '===============< Buyer's Response >==============

                .DataGridView1.Columns(P4_DateTime).HeaderText = "Date And time"
                .DataGridView1.Columns(P4_ReceivedDate).HeaderText = "Received Date"
                .DataGridView1.Columns(P4_POnum).HeaderText = "PO #"
                .DataGridView1.Columns(P4_Response).HeaderText = "Buyer's Response"
                .DataGridView1.Columns(P3_BuyersEmail).HeaderText = "Buyer's Name"

                .DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HoldCode).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HC_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P4_Response).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                .DataGridView1.Columns(P3_SAPDocNum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_POnum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HoldCode).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HC_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Status).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)

                .DataGridView1.Columns(P4_DateTime).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_ReceivedDate).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P3_BuyersEmail).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_POnum).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_Response).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With


        Catch ex As Exception
            'MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    'Sub PhaseThree_Get_Supplie()
    '    Try
    '        'ConOpen()
    '        'Dim df As String = "SELECT SupplierName FROM ReceivingSystem_Supplier_tb ORDER BY SupplierName ASC"
    '        'Dim cmd As New SqlCommand(df, Dbconnection)
    '        'Dim dr As SqlDataReader
    '        'dr = cmd.ExecuteReader

    '        '    While dr.Read
    '        '        PhaseThreeViewing_Form.cboSupplier.Items.Add(dr("SupplierName").ToString)
    '        '    End While

    '        '    ConClose()

    '        ConOpen()

    '        Dim df As String = "SELECT SupplierName, Vendor FROM ReceivingSystem_Supplier_tb ORDER BY SupplierName ASC"
    '        Dim cmd As New SqlCommand(df, Dbconnection)
    '        Dim dr As SqlDataReader = cmd.ExecuteReader()

    '        PhaseThreeViewing_Form.cboSupplier.Items.Clear() ' Optional: clear existing items

    '        While dr.Read
    '            Dim supplierName As String = dr("SupplierName").ToString()
    '            Dim supplierCode As String = dr("Vendor").ToString()

    '            ' Concatenate the values with spacing or separator
    '            Dim displayText As String = supplierName & " - " & supplierCode
    '            PhaseThreeViewing_Form.cboSupplier.Items.Add(displayText)
    '        End While

    '        ConClose()

    '    Catch ex As Exception
    '        MsgBox(ex.Message, vbCritical)

    '    End Try
    'End Sub

    Sub Get_PhaseThree_Supplier_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT SupplierName, Vendor FROM ReceivingSystem_Supplier_tb ORDER BY SupplierName ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("SupplierName").ToString() & " - " & Data.Tables(0).Rows(i)("Vendor").ToString()
                column.Add(fullName)

            Next

            PhaseThreeViewing_Form.cboSupplier.AutoCompleteSource = AutoCompleteSource.CustomSource
            PhaseThreeViewing_Form.cboSupplier.AutoCompleteCustomSource = column
            PhaseThreeViewing_Form.cboSupplier.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Show_dataFor_SAP_DeptSearch(P3_SAPDocNum As String, P3_POnum As String, P3_Remarks As String, P3_HoldCode As String, P3_HC_Remarks As String, P3_Status As String, P4_DateTime As String, P4_ReceivedDate As String, P4_POnum As String, P4_Response As String, Suppl As String, P3_BuyersEmail As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            Select Case SAP_DocumentNum_ID
                Case 1
                    command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                   P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                  " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb 
                                WHERE P1_DocPO IS NOT NULL AND " & Suppl & " LIKE @dept AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 
                               ORDER BY P1_DateTime DESC"

                Case 2, 3
                    command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                   P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                  " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb  WHERE " & P3_SAPDocNum & " IS NOT NULL AND P1_DocPO IS NOT NULL AND 
                               " & Suppl & " LIKE @dept AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 

                               ORDER BY P1_DateTime DESC"

            End Select

            command.Parameters.AddWithValue("@dept", "%" & PhaseThreeViewing_Form.cboSupplier.Text & "%")

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            PhaseThreeViewing_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In PhaseThreeViewing_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With PhaseThreeViewing_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery Type"
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice Number"
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR Number"
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver or User"
                .DataGridView1.Columns("P1_ReceivedBy").HeaderText = "WHS-Rcvd By"
                .DataGridView1.Columns("P1_EnteredBy").HeaderText = "Entered By"
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Remarks"
                .DataGridView1.Columns("P2_Status").HeaderText = " Pick-up Status"

                .DataGridView1.Columns(P3_SAPDocNum).HeaderText = "SAP Doc #"
                .DataGridView1.Columns(P3_POnum).HeaderText = "P.O-SAP"
                .DataGridView1.Columns(P3_Remarks).HeaderText = "Remarks"
                .DataGridView1.Columns(P3_HoldCode).HeaderText = "Hold Code"
                .DataGridView1.Columns(P3_HC_Remarks).HeaderText = "HC Remarks"
                .DataGridView1.Columns(P3_Status).HeaderText = "Status"

                '===============< Buyer's Response >==============

                .DataGridView1.Columns(P4_DateTime).HeaderText = "Date And time"
                .DataGridView1.Columns(P4_ReceivedDate).HeaderText = "Received Date"
                .DataGridView1.Columns(P4_POnum).HeaderText = "PO #"
                .DataGridView1.Columns(P4_Response).HeaderText = "Buyer's Response"
                .DataGridView1.Columns(P3_BuyersEmail).HeaderText = "Buyer's Name"

                .DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HoldCode).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HC_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P4_Response).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                .DataGridView1.Columns(P3_SAPDocNum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_POnum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HoldCode).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HC_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Status).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)

                .DataGridView1.Columns(P4_DateTime).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_ReceivedDate).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P3_BuyersEmail).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_POnum).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_Response).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Show_dataFor_SAP_DeptSearch_byCategory(P3_SAPDocNum As String, P3_POnum As String, P3_Remarks As String, P3_HoldCode As String, P3_HC_Remarks As String, P3_Status As String, P4_DateTime As String, P4_ReceivedDate As String, P4_POnum As String, P4_Response As String, Suppl As String, P3_BuyersEmail As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            Select Case SAP_DocumentNum_ID
                Case 1
                    command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                   P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                  " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb 
                                WHERE P1_DocPO IS NOT NULL AND " & Suppl & " LIKE @dept AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND P1_Category = @section AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 
                               ORDER BY P1_DateTime DESC"

                Case 2, 3
                    command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, 
                                   P1_Remarks, P2_Status, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                  " & P4_DateTime & ", " & P4_ReceivedDate & ", " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                             "FROM ReceivingSystem_MasterList_tb  WHERE " & P3_SAPDocNum & " IS NOT NULL AND P1_DocPO IS NOT NULL AND 
                               " & Suppl & " LIKE @dept AND 
                               (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND P1_Category = @section AND 
                               (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                               (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 

                               ORDER BY P1_DateTime DESC"

            End Select

            Select Case PhaseThree_Section_Ind
                Case 1 ' Warehouse

                    PhaseThree_Section_Val = "Warehouse"
                Case 2 ' Spare Parts
                    PhaseThree_Section_Val = "Spare Parts"
            End Select

            command.Parameters.AddWithValue("@section", PhaseThree_Section_Val)

            command.Parameters.AddWithValue("@dept", "%" & PhaseThreeViewing_Form.cboSupplier.Text & "%")

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            PhaseThreeViewing_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In PhaseThreeViewing_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With PhaseThreeViewing_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery Type"
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice Number"
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR Number"
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver or User"
                .DataGridView1.Columns("P1_ReceivedBy").HeaderText = "WHS-Rcvd By"
                .DataGridView1.Columns("P1_EnteredBy").HeaderText = "Entered By"
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Remarks"
                .DataGridView1.Columns("P2_Status").HeaderText = " Pick-up Status"

                .DataGridView1.Columns(P3_SAPDocNum).HeaderText = "SAP Doc #"
                .DataGridView1.Columns(P3_POnum).HeaderText = "P.O-SAP"
                .DataGridView1.Columns(P3_Remarks).HeaderText = "Remarks"
                .DataGridView1.Columns(P3_HoldCode).HeaderText = "Hold Code"
                .DataGridView1.Columns(P3_HC_Remarks).HeaderText = "HC Remarks"
                .DataGridView1.Columns(P3_Status).HeaderText = "Status"

                '===============< Buyer's Response >==============

                .DataGridView1.Columns(P4_DateTime).HeaderText = "Date And time"
                .DataGridView1.Columns(P4_ReceivedDate).HeaderText = "Received Date"
                .DataGridView1.Columns(P4_POnum).HeaderText = "PO #"
                .DataGridView1.Columns(P4_Response).HeaderText = "Buyer's Response"
                .DataGridView1.Columns(P3_BuyersEmail).HeaderText = "Buyer's Name"

                .DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HoldCode).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HC_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P4_Response).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                .DataGridView1.Columns(P3_SAPDocNum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_POnum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HoldCode).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HC_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Status).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)

                .DataGridView1.Columns(P4_DateTime).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_ReceivedDate).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P3_BuyersEmail).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_POnum).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_Response).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Count_ForResponse_PhaseThreeViewing(P4_ReceivedDate As String, P4_DateTime As String, P3_Status As String)

        Dim statusQuery As String = ""

        Dim totalQuery As String = "SELECT COUNT(*) FROM ReceivingSystem_MasterList_tb 
                                    WHERE " & P3_Status & " IS NOT NULL AND 
                                   (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                                   (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                                   (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') "

        'Dim statusQuery As String =
        '"SELECT " &
        '"SUM(CASE WHEN " & P4_ReceivedDate & " IS NOT NULL AND " & P4_DateTime & " IS NOT NULL AND
        '                           (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
        '                           (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
        '                           (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') THEN 1 ELSE 0 END) AS WithRes, " &
        '"SUM(CASE WHEN " & P4_ReceivedDate & " IS NOT NULL AND 
        '                           (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
        '                           (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
        '                           (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') THEN 1 ELSE 0 END) AS NoRes " &
        '"FROM ReceivingSystem_MasterList_tb"

        Select Case PhaseThree_Section_Ind
            Case 1 ' Warehouse
                statusQuery = "SELECT " &
                            "SUM(CASE WHEN " & P4_ReceivedDate & " IS NOT NULL AND " & P4_DateTime & " IS NOT NULL AND
                                                        (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                                                        (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                                                        (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') THEN 1 ELSE 0 END) AS WithRes, " &
                            "SUM(CASE WHEN " & P4_ReceivedDate & " IS NOT NULL AND 
                                                        (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                                                        (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                                                        (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') THEN 1 ELSE 0 END) AS NoRes " &
                            "FROM ReceivingSystem_MasterList_tb WHERE P1_Category LIKE 'Warehouse'"
            Case 2 ' Spare Parts
                statusQuery = "SELECT " &
                           "SUM(CASE WHEN " & P4_ReceivedDate & " IS NOT NULL AND " & P4_DateTime & " IS NOT NULL AND
                                                        (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                                                        (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                                                        (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') THEN 1 ELSE 0 END) AS WithRes, " &
                           "SUM(CASE WHEN " & P4_ReceivedDate & " IS NOT NULL AND 
                                                        (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                                                        (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                                                        (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') THEN 1 ELSE 0 END) AS NoRes " &
                           "FROM ReceivingSystem_MasterList_tb WHERE P1_Category LIKE 'Spare Parts'"

            Case 3 'Load All
                statusQuery = "SELECT " &
                           "SUM(CASE WHEN " & P4_ReceivedDate & " IS NOT NULL AND " & P4_DateTime & " IS NOT NULL AND
                                                        (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                                                        (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                                                        (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') THEN 1 ELSE 0 END) AS WithRes, " &
                           "SUM(CASE WHEN " & P4_ReceivedDate & " IS NOT NULL AND 
                                                        (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                                                        (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                                                        (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') THEN 1 ELSE 0 END) AS NoRes " &
                           "FROM ReceivingSystem_MasterList_tb"
        End Select

        ConOpen()

        'Optional total count (uncomment if needed)
        'Using command As New SqlCommand(totalQuery, Dbconnection)
        '    Dim rowCount As Integer = CInt(command.ExecuteScalar())
        '    PhaseThreeViewing_Form.lblTotal.Text = rowCount.ToString()
        'End Using

        Using command As New SqlCommand(statusQuery, Dbconnection)
            Using reader As SqlDataReader = command.ExecuteReader()
                If reader.Read() Then
                    Dim WithResCount As Integer = reader("WithRes")
                    Dim NoResCount As Integer = reader("NoRes")
                    Console.WriteLine("With response: " & WithResCount & vbNewLine &
                                      "No Response: " & NoResCount)

                    WithResCount = NoResCount - WithResCount
                    PhaseThreeViewing_Form.lblTotal.Text = WithResCount '& " out of " & NoResCount
                End If
            End Using
        End Using

        ConClose()

    End Sub

    '=============================< PhaseThree_Form Code >=========================
    Public DataWithIssue_ID As Integer

    Public Phase4_BuyerRes_Doc1 As String
    Public Phase4_BuyerRes_Doc2 As String
    Public Phase4_BuyerRes_Doc3 As String

    Public Phase3_RecDate As String
    Public ForPhase3_Supplier As String
    Public ForPhase3_PO As String

    Public SendToBuyer_ID As Integer
    Sub PhaseThree_ID()
        Try
            ' Check if a row is selected in the DataGridView
            If PhaseThreeViewing_Form.DataGridView1.SelectedCells.Count > 0 Then
                Dim selectedRowIndex As Integer = PhaseThreeViewing_Form.DataGridView1.SelectedCells(0).RowIndex

                ' Ensure the row index is valid
                If selectedRowIndex >= 0 Then
                    ' Assuming "Title" is in column index 1 (adjust if needed)
                    Dim titleColumnIndex As Integer = 0
                    Dim selectedRow As DataGridViewRow = PhaseThreeViewing_Form.DataGridView1.Rows(selectedRowIndex)

                    ' Get the title value from the specific column
                    Dim val As String = selectedRow.Cells(titleColumnIndex).Value?.ToString()

                    ' Ensure the value is not null or empty
                    If Not String.IsNullOrEmpty(val) Then
                        Dim command As New SqlCommand
                        Dim data As New DataTable
                        Dim adap As New SqlDataAdapter

                        ' Open the database connection
                        ConOpen()

                        ' Use parameterized query to prevent SQL Injection
                        Dim mydata As String = "SELECT * FROM ReceivingSystem_MasterList_tb WHERE ID = @id"
                        command.Connection = Dbconnection
                        command.CommandText = mydata
                        command.Parameters.AddWithValue("@id", val)
                        adap.SelectCommand = command

                        ' Fill the DataTable with query results
                        adap.Fill(data)

                        ' If there is a matching record, populate the fields
                        If data.Rows.Count > 0 Then

                            DataWithIssue_ID = data.Rows(0).Item("ID")

                            Phase3_RecDate = data.Rows(0).Item("P1_DateTime")

                            ForPhase3_PO = data.Rows(0).Item("P1_DocPO")
                            ForPhase3_Supplier = data.Rows(0).Item("P1_Supplier")

                            Dim PO As String = data.Rows(0).Item("P1_DocPO").ToString

                            Phase4_BuyerRes_Doc1 = data.Rows(0).Item("P4_SAPDocNum_1").ToString
                            Phase4_BuyerRes_Doc2 = data.Rows(0).Item("P4_SAPDocNum_2").ToString
                            Phase4_BuyerRes_Doc3 = data.Rows(0).Item("P4_SAPDocNum_3").ToString

                            If String.IsNullOrEmpty(Phase4_BuyerRes_Doc1) And String.IsNullOrEmpty(Phase4_BuyerRes_Doc2) And String.IsNullOrEmpty(Phase4_BuyerRes_Doc3) Then
                                SendToBuyer_ID = 1
                                Console.WriteLine(SendToBuyer_ID)

                            ElseIf Not String.IsNullOrEmpty(Phase4_BuyerRes_Doc1) And String.IsNullOrEmpty(Phase4_BuyerRes_Doc2) And String.IsNullOrEmpty(Phase4_BuyerRes_Doc3) Then
                                SendToBuyer_ID = 2
                                Console.WriteLine(SendToBuyer_ID)

                            ElseIf Not String.IsNullOrEmpty(Phase4_BuyerRes_Doc1) And Not String.IsNullOrEmpty(Phase4_BuyerRes_Doc2) And String.IsNullOrEmpty(Phase4_BuyerRes_Doc3) Then
                                SendToBuyer_ID = 3
                                Console.WriteLine(SendToBuyer_ID)

                            ElseIf Not String.IsNullOrEmpty(Phase4_BuyerRes_Doc1) And Not String.IsNullOrEmpty(Phase4_BuyerRes_Doc2) And Not String.IsNullOrEmpty(Phase4_BuyerRes_Doc3) Then
                                MsgBox("This " & PO & " already enter 3 SAP data entry.", MsgBoxStyle.Critical)
                                PhaseThree_Form.Close()
                            End If

                            Console.WriteLine("SAP data entry ID: " & DataWithIssue_ID)

                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Close the database connection
            ConClose()
        End Try
    End Sub

    Sub PhaseThree_EnterSAPdata(P3_SAPDocNum As String, P3_POnum As String, P3_Remarks As String, P3_DateTime As String, P3_HoldCode As String, P3_BuyersEmail As String, P3_HC_Remarks As String, P3_Status As String, P3_SAP_Total_Hrs As String, P3_CompletedBy As String, P4_ReceivedDate As String)
        Try

            ' Safely parse the starting date
            Dim startDate As DateTime
            If Not DateTime.TryParse(Phase3_RecDate, startDate) Then
                MsgBox("Failed to convert P1_DateTime to a valid DateTime." & vbCrLf & "Value: " & Phase3_RecDate, vbCritical)
                Exit Sub
            End If

            Dim endDate As DateTime = DateTime.Now
            Dim TotalHrs As Integer = CInt((endDate - startDate).TotalHours)

            Dim dt As String = DateTime.Now.ToString("MM/dd/yyyy hh:mm tt")

            Dim SAP_doc As String = PhaseThree_Form.txtSAPDoc.Text
            Dim PO As String = PhaseThree_Form.txtPOnum.Text
            Dim SAPrem As String = PhaseThree_Form.txtSAPrem.Text
            Dim HC As String = PhaseThree_Form.cboHoldCode.Text
            Dim BuyersEmail As String = PhaseThree_Form.txtBuyersEmail.Text
            Dim HCrem As String = PhaseThree_Form.txtHC_rem.Text
            Dim stat As String = PhaseThree_Form.cboStatus.Text

            Dim query As String

            If PhaseThree_Form.cboStatus.Text = "Complete" Then
                query = "UPDATE ReceivingSystem_MasterList_tb SET " &
               P3_SAPDocNum & " = @doc, " &
               P3_POnum & " = @po, " &
               P3_Remarks & " = @sapRem, " &
               P3_DateTime & " = @dt, " &
               P3_HoldCode & " = @hc, " &
               P3_BuyersEmail & " = @email, " &
               P3_HC_Remarks & " = @hcRem, " &
               P3_Status & " = @status, " &
               P3_SAP_Total_Hrs & " = @total, " &
               P3_CompletedBy & " = @compby " &
               "WHERE ID = @id"

            Else
                query = "UPDATE ReceivingSystem_MasterList_tb SET " &
               P3_SAPDocNum & " = @doc, " &
               P3_POnum & " = @po, " &
               P3_Remarks & " = @sapRem, " &
               P3_DateTime & " = @dt, " &
               P3_HoldCode & " = @hc, " &
               P3_BuyersEmail & " = @email, " &
               P3_HC_Remarks & " = @hcRem, " &
               P3_Status & " = @status, " &
               P3_SAP_Total_Hrs & " = @total, " &
               P4_ReceivedDate & " = @dt " &
               "WHERE ID = @id"

            End If

            'Dim query As String = "UPDATE ReceivingSystem_MasterList_tb SET " &
            'P3_SAPDocNum & " = @doc, " &
            'P3_POnum & " = @po, " &
            'P3_Remarks & " = @sapRem, " &
            'P3_DateTime & " = @dt, " &
            'P3_HoldCode & " = @hc, " &
            'P3_BuyersEmail & " = @email, " &
            'P3_HC_Remarks & " = @hcRem, " &
            'P3_Status & " = @status, " &
            'P3_SAP_Total_Hrs & " = @total, " &
            ' P4_ReceivedDate & " = @dt " &
            '"WHERE ID = @id"

            Using command As New SqlCommand(query, Dbconnection)
                command.Parameters.AddWithValue("@doc", SAP_doc)
                command.Parameters.AddWithValue("@po", PO)
                command.Parameters.AddWithValue("@sapRem", SAPrem)
                command.Parameters.AddWithValue("@dt", dt)
                command.Parameters.AddWithValue("@hc", HC)
                command.Parameters.AddWithValue("@email", BuyersEmail)
                command.Parameters.AddWithValue("@hcRem", HCrem)
                command.Parameters.AddWithValue("@status", stat)
                command.Parameters.AddWithValue("@total", TotalHrs)
                command.Parameters.AddWithValue("@compby", User)
                command.Parameters.AddWithValue("@id", DataWithIssue_ID)

                ConOpen()
                command.ExecuteNonQuery()
            End Using

            If Not PhaseThree_Form.cboHoldCode.Text = "No Issue" Then
                SendEmail_Buyers_WithIssue()
            End If

            PhaseThreeClearDetails()

            PhaseThree_Form.Close()

            Select Case SAP_DocumentNum_ID
                Case 1
                    PhaseThree_DocOne_clicked()
                Case 2
                    PhaseThree_DocTwo_clicked()
                Case 3
                    PhaseThree_DocTwo_clicked()
            End Select

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub


    Public PhaseThree_ReceiverEmailAdd As String
    Sub Get_PhaseThree_Email_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            '"SELECT Email FROM ReceivingSystem_User_tb WHERE Section = 'Purchasing' ORDER BY Email ASC"

            MyData = "SELECT Firstname, Lastname FROM ReceivingSystem_User_tb ORDER BY Firstname ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Firstname").ToString() & " " & Data.Tables(0).Rows(i)("Lastname").ToString()
                column.Add(fullName)
            Next

            PhaseThree_Form.txtBuyersEmail.AutoCompleteSource = AutoCompleteSource.CustomSource
            PhaseThree_Form.txtBuyersEmail.AutoCompleteCustomSource = column
            PhaseThree_Form.txtBuyersEmail.AutoCompleteMode = AutoCompleteMode.Suggest
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub


    Sub Get_HoldCode()

        ConOpen()
        Dim df As String = "SELECT HoldCode FROM ReceivingSystem_HoldCode_tb ORDER BY ID ASC"
        Dim cmd As New SqlCommand(df, Dbconnection)
        Dim dr As SqlDataReader
        dr = cmd.ExecuteReader
        Try

            While dr.Read
                PhaseThree_Form.cboHoldCode.Items.Add(dr("HoldCode").ToString)
            End While

            ConClose()

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)

        End Try
    End Sub

    Sub PhaseThree_CheckEmail()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter


            ' Match where Firstname + ' ' + Lastname = textbox value
            MyData = "SELECT * FROM ReceivingSystem_User_tb 
           WHERE (RTRIM(LTRIM(Firstname)) + ' ' + RTRIM(LTRIM(Lastname))) = @FullName"

            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            cmd.Parameters.AddWithValue("@FullName", PhaseThree_Form.txtBuyersEmail.Text.Trim())

            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then
                PhaseThree_ReceiverEmailAdd = Data.Rows(0).Item("Email").ToString()
                Console.WriteLine("Email Add: " & PhaseThree_ReceiverEmailAdd)

            Else
                MsgBox("Inbound Delivery Online System has no record of the receiver’s email address." & vbNewLine &
                       "Please contact the system administrator to register the receiver's details.", MsgBoxStyle.Critical)
                PhaseThree_Form.txtBuyersEmail.Clear()
                PhaseThree_Form.txtBuyersEmail.Focus()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub


    Public SAP_Email_Indicator As Integer ' 1 = Group | 2 = Individual
    Sub Get_PhaseThree_GroupEmail_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Section FROM ReceivingSystem_Emails_tb ORDER BY Section ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                column.Add(Data.Tables(0).Rows(i)("Section"))
            Next

            PhaseThree_Form.txtAddEmail.AutoCompleteSource = AutoCompleteSource.CustomSource
            PhaseThree_Form.txtAddEmail.AutoCompleteCustomSource = column
            PhaseThree_Form.txtAddEmail.AutoCompleteMode = AutoCompleteMode.Suggest
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Get_PhaseThree_Ind_Email_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Firstname, Lastname FROM ReceivingSystem_User_tb ORDER BY Firstname ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Firstname").ToString() & " " & Data.Tables(0).Rows(i)("Lastname").ToString()
                column.Add(fullName)
            Next

            PhaseThree_Form.txtAddEmail.AutoCompleteSource = AutoCompleteSource.CustomSource
            PhaseThree_Form.txtAddEmail.AutoCompleteCustomSource = column
            PhaseThree_Form.txtAddEmail.AutoCompleteMode = AutoCompleteMode.Suggest
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Public PhaseThree_IndividualEmailAdd As String

    Sub Check_PhaseThree_Ind_Email()
        Dim Email_Ind As String = PhaseThree_Form.txtAddEmail.Text

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            ConOpen()

            ' Match where Firstname + ' ' + Lastname = textbox value
            MyData = "SELECT * FROM ReceivingSystem_User_tb 
                      WHERE (RTRIM(LTRIM(Firstname)) + ' ' + RTRIM(LTRIM(Lastname))) = @FullName"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            cmd.Parameters.AddWithValue("@FullName", PhaseThree_Form.txtAddEmail.Text.Trim())

            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then

                PhaseThree_IndividualEmailAdd = Data.Rows(0).Item("Email").ToString()
                Console.WriteLine("Individual Email Add: " & PhaseThree_IndividualEmailAdd)

                If String.IsNullOrWhiteSpace(PhaseThree_Form.txtEmailList.Text) Then
                    PhaseThree_Form.txtEmailList.Text = PhaseThree_IndividualEmailAdd
                    PhaseThree_Form.txtAddEmail.Clear()
                Else
                    PhaseThree_Form.txtEmailList.Text = PhaseThree_Form.txtEmailList.Text.TrimEnd() & "; " & PhaseThree_IndividualEmailAdd
                    PhaseThree_Form.txtAddEmail.Clear()
                End If
            Else
                MsgBox("Email does not exist!", MsgBoxStyle.Critical)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Get_PhaseThree_Additional_Email()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            MyData = "SELECT * From ReceivingSystem_Emails_tb WHERE Section = '" & PhaseThree_Form.txtAddEmail.Text & "'"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then

                If String.IsNullOrWhiteSpace(PhaseThree_Form.txtEmailList.Text) Then
                    PhaseThree_Form.txtEmailList.Text = Data.Rows(0).Item("Emails").ToString
                Else
                    PhaseThree_Form.txtEmailList.Text = PhaseThree_Form.txtEmailList.Text.TrimEnd() &
                        "; " & Data.Rows(0).Item("Emails").ToString
                End If

            End If

            PhaseThree_Form.txtAddEmail.Clear()

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub



    Public SAP_CC_Indicator As Integer ' 1 = Group | 2 = Individual
    Sub Get_PhaseThree_Group_CC_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Section FROM ReceivingSystem_Emails_tb ORDER BY Section ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                column.Add(Data.Tables(0).Rows(i)("Section"))
            Next

            PhaseThree_Form.txtCC.AutoCompleteSource = AutoCompleteSource.CustomSource
            PhaseThree_Form.txtCC.AutoCompleteCustomSource = column
            PhaseThree_Form.txtCC.AutoCompleteMode = AutoCompleteMode.Suggest
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Get_PhaseThree_Ind_CC_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Firstname, Lastname FROM ReceivingSystem_User_tb ORDER BY Firstname ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData

            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Firstname").ToString() & " " & Data.Tables(0).Rows(i)("Lastname").ToString()
                column.Add(fullName)
            Next

            PhaseThree_Form.txtCC.AutoCompleteSource = AutoCompleteSource.CustomSource
            PhaseThree_Form.txtCC.AutoCompleteCustomSource = column
            PhaseThree_Form.txtCC.AutoCompleteMode = AutoCompleteMode.Suggest
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Public PhaseThree_Individual_CC_Add As String

    Sub Check_PhaseThree_Ind_CC()
        Dim Email_Ind As String = PhaseThree_Form.txtCC.Text

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            ConOpen()

            ' Match where Firstname + ' ' + Lastname = textbox value
            MyData = "SELECT * FROM ReceivingSystem_User_tb 
                      WHERE (RTRIM(LTRIM(Firstname)) + ' ' + RTRIM(LTRIM(Lastname))) = @FullName"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            cmd.Parameters.AddWithValue("@FullName", PhaseThree_Form.txtCC.Text.Trim())

            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then
                PhaseThree_Individual_CC_Add = Data.Rows(0).Item("Email").ToString()
                Console.WriteLine("Individual CC Add: " & PhaseThree_Individual_CC_Add)

                If String.IsNullOrWhiteSpace(PhaseThree_Form.txtCCList.Text) Then
                    PhaseThree_Form.txtCCList.Text = PhaseThree_Individual_CC_Add
                    PhaseThree_Form.txtCC.Clear()
                Else
                    PhaseThree_Form.txtCCList.Text = PhaseThree_Form.txtCCList.Text.TrimEnd() & "; " & PhaseThree_Individual_CC_Add
                    PhaseThree_Form.txtCC.Clear()
                End If
            Else
                MsgBox("Email does not exist!", MsgBoxStyle.Critical)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Get_PhaseThree_CC_Email()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            MyData = "SELECT * From ReceivingSystem_Emails_tb WHERE Section = '" & PhaseThree_Form.txtCC.Text & "'"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then

                If String.IsNullOrWhiteSpace(PhaseThree_Form.txtCCList.Text) Then
                    PhaseThree_Form.txtCCList.Text = Data.Rows(0).Item("Emails").ToString
                Else
                    PhaseThree_Form.txtCCList.Text = PhaseThree_Form.txtCCList.Text.TrimEnd() &
                        "; " & Data.Rows(0).Item("Emails").ToString
                End If

            End If

            PhaseThree_Form.txtCC.Clear()

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    '=============================< PhaseFourViewing_Form Code >=========================
    Sub Show_dataFor_Buyers(P3_SAPDocNum As String, P3_POnum As String, P3_Remarks As String, P3_HoldCode As String, P3_HC_Remarks As String, P3_Status As String, P4_DateTime As String, P4_ReceivedDate As String, P4_POnum As String, P4_Response As String, P3_BuyersEmail As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection
            'command.CommandText = "SELECT ID, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
            '                      P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & " " &
            '                      "FROM ReceivingSystem_MasterList_tb WHERE " & P3_SAPDocNum & " IS NOT NULL " &
            '                      "ORDER BY P1_DateTime DESC"

            If String.IsNullOrEmpty(PhaseFourViewing_Form.cboSupplier.Text) And PhaseFourViewing_Form.cboBuyer.Text = "All" Then
                command.CommandText = "SELECT ID, P1_DateTime, P1_Supplier, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_AWBBL, P1_ReceiverEmail,  
                                   P1_Remarks, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                  P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                  " & P4_DateTime & ", " & P4_ReceivedDate & ",  " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                                  "FROM ReceivingSystem_MasterList_tb WHERE " & P3_SAPDocNum & " IS NOT NULL " &
                                  "AND 
                                   (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                                   (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                                   (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 
                                   ORDER BY P1_DateTime DESC"

            Else

                command.CommandText = "SELECT ID, P1_DateTime, P1_Supplier, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_AWBBL, P1_ReceiverEmail,  
                                   P1_Remarks, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                  " & P4_DateTime & ", " & P4_ReceivedDate & ",  " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                                 "FROM ReceivingSystem_MasterList_tb WHERE " & P3_SAPDocNum & " IS NOT NULL " &
                                 "AND P1_Supplier LIKE @supplier AND
                                   (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                                   (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                                   (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 
                                   ORDER BY P1_DateTime DESC"
            End If

            Dim supl As String = PhaseFourViewing_Form.cboSupplier.Text
            command.Parameters.AddWithValue("@supplier", supl)

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            PhaseFourViewing_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In PhaseFourViewing_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With PhaseFourViewing_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice Number"
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR Number"
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver or User"
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Remarks"

                '.DataGridView1.Columns("ID").Frozen = True
                '.DataGridView1.Columns("P1_DateTime").Frozen = True
                '.DataGridView1.Columns("P1_Supplier").Frozen = True
                '.DataGridView1.Columns("P1_DocPO").Frozen = True

                .DataGridView1.Columns(P3_SAPDocNum).HeaderText = "SAP Doc #"
                .DataGridView1.Columns(P3_POnum).HeaderText = "P.O-SAP"
                .DataGridView1.Columns(P3_Remarks).HeaderText = "Remarks"
                .DataGridView1.Columns(P3_HoldCode).HeaderText = "Hold Code"
                .DataGridView1.Columns(P3_HC_Remarks).HeaderText = "HC Remarks"
                .DataGridView1.Columns(P3_Status).HeaderText = "Status"

                '===============< Buyer's Response >==============

                .DataGridView1.Columns(P4_DateTime).HeaderText = "Date And time"
                .DataGridView1.Columns(P4_ReceivedDate).HeaderText = "Received Date"
                .DataGridView1.Columns(P4_POnum).HeaderText = "PO #"
                .DataGridView1.Columns(P4_Response).HeaderText = "Buyer's Response"
                .DataGridView1.Columns(P3_BuyersEmail).HeaderText = "Buyer's Name"

                .DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns("P1_DocPO").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HoldCode).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HC_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P4_Response).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                .DataGridView1.Columns(P3_SAPDocNum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_POnum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HoldCode).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HC_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Status).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)

                .DataGridView1.Columns(P4_DateTime).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_ReceivedDate).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_POnum).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_Response).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P3_BuyersEmail).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Show_dataFor_Buyers_FilterBuyer(P3_SAPDocNum As String, P3_POnum As String, P3_Remarks As String, P3_HoldCode As String, P3_HC_Remarks As String, P3_Status As String, P4_DateTime As String, P4_ReceivedDate As String, P4_POnum As String, P4_Response As String, P3_BuyersEmail As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection
            'command.CommandText = "SELECT ID, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
            '                      P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & " " &
            '                      "FROM ReceivingSystem_MasterList_tb WHERE " & P3_SAPDocNum & " IS NOT NULL " &
            '                      "ORDER BY P1_DateTime DESC"

            If String.IsNullOrEmpty(PhaseFourViewing_Form.cboSupplier.Text) Then
                command.CommandText = "SELECT ID, P1_DateTime, P1_Supplier, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_AWBBL, P1_ReceiverEmail,  
                                   P1_Remarks, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                  " & P4_DateTime & ", " & P4_ReceivedDate & ",  " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                                 "FROM ReceivingSystem_MasterList_tb WHERE " & P3_SAPDocNum & " IS NOT NULL " &
                                 "AND " & P3_BuyersEmail & " LIKE @Bemail AND
                                   (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                                   (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                                   (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 
                                   ORDER BY P1_DateTime DESC"
            Else

                command.CommandText = "SELECT ID, P1_DateTime, P1_Supplier, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_AWBBL, P1_ReceiverEmail,  
                                   P1_Remarks, " & P3_SAPDocNum & ", " & P3_POnum & ", " & P3_Remarks & ", " &
                                 P3_HoldCode & ", " & P3_HC_Remarks & ", " & P3_Status & ", 
                                  " & P4_DateTime & ", " & P4_ReceivedDate & ",  " & P3_BuyersEmail & ", " & P4_POnum & ",  " & P4_Response & " " &
                                 "FROM ReceivingSystem_MasterList_tb WHERE " & P3_SAPDocNum & " IS NOT NULL " &
                                 "AND " & P3_BuyersEmail & " LIKE @Bemail AND P1_Supplier LIKE @supplier AND
                                   (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                                   (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                                   (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') 
                                   ORDER BY P1_DateTime DESC"

            End If

            If Not String.IsNullOrEmpty(PhaseFourViewing_Form.cboSupplier.Text) Then
                Dim supl As String = PhaseFourViewing_Form.cboSupplier.Text
                command.Parameters.AddWithValue("@supplier", supl)
            End If

            Dim emails As String = PhaseFourViewing_Form.cboBuyer.Text
            command.Parameters.AddWithValue("@Bemail", emails)

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            PhaseFourViewing_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In PhaseFourViewing_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With PhaseFourViewing_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice Number"
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR Number"
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver or User"
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Remarks"

                '.DataGridView1.Columns("ID").Frozen = True
                '.DataGridView1.Columns("P1_DateTime").Frozen = True
                '.DataGridView1.Columns("P1_Supplier").Frozen = True
                '.DataGridView1.Columns("P1_DocPO").Frozen = True

                .DataGridView1.Columns(P3_SAPDocNum).HeaderText = "SAP Doc #"
                .DataGridView1.Columns(P3_POnum).HeaderText = "P.O-SAP"
                .DataGridView1.Columns(P3_Remarks).HeaderText = "Remarks"
                .DataGridView1.Columns(P3_HoldCode).HeaderText = "Hold Code"
                .DataGridView1.Columns(P3_HC_Remarks).HeaderText = "HC Remarks"
                .DataGridView1.Columns(P3_Status).HeaderText = "Status"

                '===============< Buyer's Response >==============

                .DataGridView1.Columns(P4_DateTime).HeaderText = "Date And time"
                .DataGridView1.Columns(P4_ReceivedDate).HeaderText = "Received Date"
                .DataGridView1.Columns(P4_POnum).HeaderText = "PO #"
                .DataGridView1.Columns(P4_Response).HeaderText = "Buyer's Response"
                .DataGridView1.Columns(P3_BuyersEmail).HeaderText = "Buyer's Name"

                .DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns("P1_DocPO").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HoldCode).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P3_HC_Remarks).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(P4_Response).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                .DataGridView1.Columns(P3_SAPDocNum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_POnum).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HoldCode).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_HC_Remarks).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
                .DataGridView1.Columns(P3_Status).HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)

                .DataGridView1.Columns(P4_DateTime).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_ReceivedDate).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_POnum).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P4_Response).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)
                .DataGridView1.Columns(P3_BuyersEmail).HeaderCell.Style.BackColor = Color.FromArgb(225, 112, 85)

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Check_Sent(P4_DateTime As String)

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            MyData = "SELECT * From ReceivingSystem_MasterList_tb WHERE ID = '" & PhaseFourID_Num & "'"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then
                'UserN = Data.Rows(0).Item("Username").ToString

                Dim CheckifNull As String = Data.Rows(0).Item(P4_DateTime).ToString

                If Not String.IsNullOrEmpty(CheckifNull) Then
                    MsgBox("You already sent a response for this concern", MsgBoxStyle.Information)
                    PhaseFour_Form.Close()
                Else
                    Select Case DocumentNum_ID
                        Case 1
                            PhaseFour_GetDoc_Details("P4_ReceivedDate_1", "P3_SAPDocNum_1", "P3_POnum_1", "P3_Remarks_1", "P1_Supplier", "P1_AWBBL")
                        Case 2
                            PhaseFour_GetDoc_Details("P4_ReceivedDate_2", "P3_SAPDocNum_2", "P3_POnum_2", "P3_Remarks_2", "P1_Supplier", "P1_AWBBL")
                        Case 3
                            PhaseFour_GetDoc_Details("P4_ReceivedDate_3", "P3_SAPDocNum_3", "P3_POnum_3", "P3_Remarks_3", "P1_Supplier", "P1_AWBBL")
                    End Select

                End If

            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Get_BuyersEmail()
        Try

            'ConOpen()

            'Dim df As String = "SELECT Email FROM ReceivingSystem_User_tb WHERE AccessLevel LIKE 'Phase4' ORDER BY Email ASC"
            'Dim cmd As New SqlCommand(df, Dbconnection)
            'Dim dr As SqlDataReader = cmd.ExecuteReader()

            'PhaseFourViewing_Form.cboBuyer.Items.Clear() ' Optional: clear existing items
            'PhaseFourViewing_Form.cboBuyer.Items.Add("All")

            'While dr.Read
            '    Dim Buyersemail As String = dr("Email").ToString()

            '    Dim displayText As String = Buyersemail
            '    PhaseFourViewing_Form.cboBuyer.Items.Add(displayText)
            'End While

            'ConClose()

            ConOpen()

            Dim df As String = "SELECT Firstname, Lastname FROM ReceivingSystem_User_tb WHERE AccessLevel LIKE 'Phase4' ORDER BY Email ASC"
            Dim cmd As New SqlCommand(df, Dbconnection)
            Dim dr As SqlDataReader = cmd.ExecuteReader()

            PhaseFourViewing_Form.cboBuyer.Items.Clear() ' Optional: clear existing items
            PhaseFourViewing_Form.cboBuyer.Items.Add("All")

            While dr.Read
                Dim FN As String = dr("Firstname").ToString()
                Dim LN As String = dr("Lastname").ToString()

                ' Concatenate the values with spacing or separator
                Dim displayText As String = FN & " " & LN
                PhaseFourViewing_Form.cboBuyer.Items.Add(displayText)
            End While

            ConClose()

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)

        End Try
    End Sub

    Sub Get_Supplier_Suggestion_Buyer()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT SupplierName, Vendor FROM ReceivingSystem_Supplier_tb ORDER BY SupplierName ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("SupplierName").ToString() & " - " & Data.Tables(0).Rows(i)("Vendor").ToString()
                column.Add(fullName)

            Next

            PhaseFourViewing_Form.cboSupplier.AutoCompleteSource = AutoCompleteSource.CustomSource
            PhaseFourViewing_Form.cboSupplier.AutoCompleteCustomSource = column
            PhaseFourViewing_Form.cboSupplier.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Count_ForResponse_Buyer(P4_ReceivedDate As String, P4_DateTime As String, P3_Status As String)

        Dim totalQuery As String = "SELECT COUNT(*) FROM ReceivingSystem_MasterList_tb 
                                    WHERE " & P3_Status & " IS NOT NULL AND 
                                   (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                                   (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                                   (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') "

        Dim statusQuery As String =
        "SELECT " &
        "SUM(CASE WHEN " & P4_ReceivedDate & " IS NOT NULL AND " & P4_DateTime & " IS NOT NULL AND
                                   (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                                   (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                                   (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') THEN 1 ELSE 0 END) AS WithRes, " &
        "SUM(CASE WHEN " & P4_ReceivedDate & " IS NOT NULL AND 
                                   (P3_Status_1 IS NULL OR P3_Status_1 <> 'Complete') AND 
                                   (P3_Status_2 IS NULL OR P3_Status_2 <> 'Complete') AND 
                                   (P3_Status_3 IS NULL OR P3_Status_3 <> 'Complete') THEN 1 ELSE 0 END) AS NoRes " &
        "FROM ReceivingSystem_MasterList_tb"

        ConOpen()

        'Optional total count (uncomment if needed)
        'Using command As New SqlCommand(totalQuery, Dbconnection)
        '    Dim rowCount As Integer = CInt(command.ExecuteScalar())
        '    PhaseFourViewing_Form.lblTotal.Text = rowCount.ToString()
        'End Using

        Using command As New SqlCommand(statusQuery, Dbconnection)
            Using reader As SqlDataReader = command.ExecuteReader()
                If reader.Read() Then
                    Dim WithResCount As Integer = reader("WithRes")
                    Dim NoResCount As Integer = reader("NoRes")
                    Console.WriteLine("With response: " & WithResCount & vbNewLine &
                                      "No Response: " & NoResCount)

                    WithResCount = NoResCount - WithResCount
                    PhaseFourViewing_Form.lblTotal.Text = WithResCount '& " out of " & NoResCount
                End If
            End Using
        End Using

        ConClose()

    End Sub


    '=============================< PhaseFour_Form Code >=========================

    Public PhaseFourID_Num As Integer
    Public PhaseFour_Response_Categ As String
    Public PhaseFour_SAP_RecDate As String

    Sub PhaseFour_ID()
        Try
            ' Check if a row is selected in the DataGridView
            If PhaseFourViewing_Form.DataGridView1.SelectedCells.Count > 0 Then
                Dim selectedRowIndex As Integer = PhaseFourViewing_Form.DataGridView1.SelectedCells(0).RowIndex

                ' Ensure the row index is valid
                If selectedRowIndex >= 0 Then
                    ' Assuming "Title" is in column index 1 (adjust if needed)
                    Dim titleColumnIndex As Integer = 0
                    Dim selectedRow As DataGridViewRow = PhaseFourViewing_Form.DataGridView1.Rows(selectedRowIndex)

                    ' Get the title value from the specific column
                    Dim val As String = selectedRow.Cells(titleColumnIndex).Value?.ToString()

                    ' Ensure the value is not null or empty
                    If Not String.IsNullOrEmpty(val) Then
                        Dim command As New SqlCommand
                        Dim data As New DataTable
                        Dim adap As New SqlDataAdapter

                        ' Open the database connection
                        ConOpen()

                        ' Use parameterized query to prevent SQL Injection
                        Dim mydata As String = "SELECT * FROM ReceivingSystem_MasterList_tb WHERE ID = @id"
                        command.Connection = Dbconnection
                        command.CommandText = mydata
                        command.Parameters.AddWithValue("@id", val)
                        adap.SelectCommand = command

                        ' Fill the DataTable with query results
                        adap.Fill(data)

                        ' If there is a matching record, populate the fields
                        If data.Rows.Count > 0 Then

                            PhaseFourID_Num = data.Rows(0).Item("ID")

                            PhaseFour_Response_Categ = data.Rows(0).Item("P1_Category").ToString

                            Select Case DocumentNum_ID
                                Case 1
                                    PhaseFour_SAP_RecDate = data.Rows(0).Item("P3_DateTime_1")
                                Case 2
                                    PhaseFour_SAP_RecDate = data.Rows(0).Item("P3_DateTime_2")
                                Case 3
                                    PhaseFour_SAP_RecDate = data.Rows(0).Item("P3_DateTime_3")

                            End Select


                            Console.WriteLine("Phase 4 ID: " & PhaseFourID_Num & vbNewLine &
                                              "Category: " & PhaseFour_Response_Categ)

                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Close the database connection
            ConClose()
        End Try
    End Sub

    Sub PhaseFour_GetDoc_Details(P4_ReceivedDate As String, P3_SAPDocNum As String, P3_POnum As String, P3_Remarks As String, Supplier As String, AWBBL As String)

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            MyData = "SELECT * From ReceivingSystem_MasterList_tb WHERE ID = " & PhaseFourID_Num & ""
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then

                'PhaseFour_Form.txtRecDate.Text = Data.Rows(0).Item(P4_ReceivedDate).ToString()

                Dim rawDate As Object = Data.Rows(0).Item(P4_ReceivedDate)

                If Not IsDBNull(rawDate) Then
                    Dim parsedDate As Date = Convert.ToDateTime(rawDate)
                    PhaseFour_Form.txtRecDate.Text = parsedDate.ToString("MM/dd/yyyy")
                Else
                    PhaseFour_Form.txtRecDate.Text = ""
                End If

                PhaseFour_Form.txtSAPdoc.Text = Data.Rows(0).Item(P3_SAPDocNum).ToString
                PhaseFour_Form.txtPOnum.Text = Data.Rows(0).Item(P3_POnum).ToString
                PhaseFour_Form.txtRemarks.Text = Data.Rows(0).Item(P3_Remarks).ToString

                PhaseFour_Form.txtSupplier.Text = Data.Rows(0).Item(Supplier).ToString
                PhaseFour_Form.txtAWB.Text = Data.Rows(0).Item(AWBBL).ToString

            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub


    Sub PhaseFour_SaveAttacment(P_Four_ID As Integer, ColumnFile As String, ColumnFileName As String)
        Dim id As String = P_Four_ID
        Dim filePath As String = PhaseFour_Form.txtAttach.Text
        Dim fileName As String = Path.GetFileName(filePath)
        Dim fileData As Byte() = File.ReadAllBytes(filePath)
        Try
            ConOpen()

            Using command As New SqlCommand("UPDATE ReceivingSystem_MasterList_tb SET " & ColumnFileName & " = @FileName, " & ColumnFile & " = @FileData 
                                                WHERE ID = @id", Dbconnection)
                command.Parameters.AddWithValue("@FileName", fileName)
                command.Parameters.AddWithValue("@FileData", fileData)
                command.Parameters.AddWithValue("@id", id)
                command.ExecuteNonQuery()
            End Using
            ConClose()

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        End Try

    End Sub

    Sub PhaseFour_Enter_BuyersResponse(P4_DateTime As String, P4_SAPDocNum As String, P4_POnum As String, P4_Remarks As String, P4_Supplier As String, P4_AWBBL As String, P4_Response As String, P4_Attacment_1 As String, P4_Response_Total_Hrs As String)
        Try

            ' Safely parse the starting date
            Dim startDate As DateTime
            If Not DateTime.TryParse(PhaseFour_SAP_RecDate, startDate) Then
                MsgBox("Failed to convert dt_Order_RecEmail to a valid DateTime." & vbCrLf & "Value: " & PhaseFour_SAP_RecDate, vbCritical)
                Exit Sub
            End If

            Dim endDate As DateTime = DateTime.Now
            Dim TotalHrs As Integer = CInt((endDate - startDate).TotalHours)

            Dim dt As String = DateTime.Now.ToString("MM/dd/yyyy hh:mm tt")

            Dim SAP_doc As String = PhaseFour_Form.txtSAPdoc.Text
            Dim PO As String = PhaseFour_Form.txtPOnum.Text
            Dim SAPrem As String = PhaseFour_Form.txtRemarks.Text
            Dim Sup As String = PhaseFour_Form.txtSupplier.Text
            Dim awb As String = PhaseFour_Form.txtAWB.Text
            Dim Response As String = PhaseFour_Form.txtResponse.Text

            Dim hasAttachment As Boolean = Not String.IsNullOrWhiteSpace(PhaseFour_Form.txtAttach.Text) AndAlso File.Exists(PhaseFour_Form.txtAttach.Text)
            Dim Attach As Byte() = Nothing
            If hasAttachment Then
                Attach = File.ReadAllBytes(PhaseFour_Form.txtAttach.Text)
            End If

            ' Build query conditionally
            Dim query As String = "UPDATE ReceivingSystem_MasterList_tb SET " &
            P4_DateTime & " = @dt, " &
            P4_SAPDocNum & " = @doc, " &
            P4_POnum & " = @po, " &
            P4_Remarks & " = @sapRem, " &
            P4_Supplier & " = @sup, " &
            P4_AWBBL & " = @awb, " &
            P4_Response & " = @res, " &
            P4_Response_Total_Hrs & " = @total "

            If hasAttachment Then
                query &= ", " & P4_Attacment_1 & " = @attach"
            End If

            query &= " WHERE ID = @id"

            Using command As New SqlCommand(query, Dbconnection)
                command.Parameters.AddWithValue("@dt", dt)
                command.Parameters.AddWithValue("@doc", SAP_doc)
                command.Parameters.AddWithValue("@po", PO)
                command.Parameters.AddWithValue("@sapRem", SAPrem)
                command.Parameters.AddWithValue("@sup", Sup)
                command.Parameters.AddWithValue("@awb", awb)
                command.Parameters.AddWithValue("@res", Response)
                command.Parameters.AddWithValue("@total", TotalHrs)
                If hasAttachment Then
                    command.Parameters.AddWithValue("@attach", Attach)
                End If
                command.Parameters.AddWithValue("@id", PhaseFourID_Num)

                ConOpen()
                command.ExecuteNonQuery()
            End Using

            SendEmail_Buyers_Response()

            If hasAttachment Then
                Select Case DocumentNum_ID
                    Case 1
                        PhaseFour_SaveAttacment(PhaseFourID_Num, "P4_Attacment_1", "P4_Attacment_1_Name")
                    Case 2
                        PhaseFour_SaveAttacment(PhaseFourID_Num, "P4_Attacment_2", "P4_Attacment_2_Name")
                    Case 3
                        PhaseFour_SaveAttacment(PhaseFourID_Num, "P4_Attacment_3", "P4_Attacment_3_Name")
                End Select
            End If

            PhaseFour_Form.txtResponse.Clear()
            PhaseFour_Form.txtAttach.Clear()
            PhaseFour_Form.Close()

            Select Case DocumentNum_ID
                Case 1
                    DocOne_clicked()
                Case 2
                    DocTwo_clicked()
                Case 3
                    DocThree_clicked()
            End Select

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    '=============================< Summary_Form Code >=========================

    Sub Summary_TableDesign()
        With Summary_Form
            '===============< Data Entry >==============

            ' Rename column headers
            .DataGridView1.Columns("ID").Visible = False
            .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"
            .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery Type"
            .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"
            .DataGridView1.Columns("P1_Category").HeaderText = "Category"
            .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"
            .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"

            .DataGridView1.Columns("ID").Width = 60
            .DataGridView1.Columns("P1_DateTime").Width = 130
            .DataGridView1.Columns("P1_DelType").Width = 120
            .DataGridView1.Columns("P1_Supplier").Width = 200
            .DataGridView1.Columns("P1_Category").Width = 100
            .DataGridView1.Columns("P1_Origin").Width = 80
            .DataGridView1.Columns("P1_DocPO").Width = 130

            .DataGridView1.Columns("ID").Frozen = True
            .DataGridView1.Columns("P1_DateTime").Frozen = True
            .DataGridView1.Columns("P1_DelType").Frozen = True
            .DataGridView1.Columns("P1_Supplier").Frozen = True
            .DataGridView1.Columns("P1_Category").Frozen = True
            .DataGridView1.Columns("P1_Origin").Frozen = True
            .DataGridView1.Columns("P1_DocPO").Frozen = True

            .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice Number"
            .DataGridView1.Columns("P1_DRnum").HeaderText = "DR Number"
            .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"
            .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"
            .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver/User"
            .DataGridView1.Columns("P1_ReceivedBy").HeaderText = "WHS-Rcvd By"
            .DataGridView1.Columns("P1_EnteredBy").HeaderText = "Entered By"
            .DataGridView1.Columns("P1_Remarks").HeaderText = "Remarks"

            '===============< Pick-up >==============

            .DataGridView1.Columns("P2_DateTime").HeaderText = "Pick-up Date"
            .DataGridView1.Columns("P2_TotalTime").HeaderText = "Total HRS in Storage Before Pick-Up"
            .DataGridView1.Columns("P2_PickupBy").HeaderText = "Pick-By"
            .DataGridView1.Columns("P2_EndorseBy").HeaderText = "Endorse By"
            .DataGridView1.Columns("P2_Status").HeaderText = " Pick-up Status"
            .DataGridView1.Columns("P2_Remarks").HeaderText = "Remarks"

            '===============< SAP Data Entry 1 >==============

            .DataGridView1.Columns("P3_SAPDocNum_1").HeaderText = "SAP Doc #"
            .DataGridView1.Columns("P3_POnum_1").HeaderText = "P.O-SAP"
            .DataGridView1.Columns("P3_Remarks_1").HeaderText = "SAP Remarks"
            .DataGridView1.Columns("P3_DateTime_1").HeaderText = "Date Posted"
            .DataGridView1.Columns("P3_HoldCode_1").HeaderText = "Hold Code"
            .DataGridView1.Columns("P3_BuyersEmail_1").HeaderText = "Buyer"
            .DataGridView1.Columns("P3_HC_Remarks_1").HeaderText = "HC Remarks"
            .DataGridView1.Columns("P3_Status_1").HeaderText = "Status"
            .DataGridView1.Columns("P3_SAP_Total_Hrs_1").HeaderText = "Received-to-SAP Entry Duration(hrs)"
            .DataGridView1.Columns("P3_CompletedBy_1").HeaderText = "Completed By"

            '===============< Buyer's Response 1 >==============

            .DataGridView1.Columns("P4_DateTime_1").HeaderText = "Date and time"
            .DataGridView1.Columns("P4_ReceivedDate_1").HeaderText = "Received Date"
            .DataGridView1.Columns("P4_POnum_1").HeaderText = "PO #"
            .DataGridView1.Columns("P4_Response_1").HeaderText = "Buyer's 1st Response"
            .DataGridView1.Columns("P4_Response_Total_Hrs_1").HeaderText = "SAP Entry-to-Buyers Response Duration(hrs)"

            '===============< SAP Data Entry 2 >==============

            .DataGridView1.Columns("P3_SAPDocNum_2").HeaderText = "SAP Doc #"
            .DataGridView1.Columns("P3_POnum_2").HeaderText = "P.O-SAP"
            .DataGridView1.Columns("P3_Remarks_2").HeaderText = "SAP Remarks"
            .DataGridView1.Columns("P3_DateTime_2").HeaderText = "Date Posted"
            .DataGridView1.Columns("P3_HoldCode_2").HeaderText = "Hold Code"
            .DataGridView1.Columns("P3_BuyersEmail_2").HeaderText = "Buyer"
            .DataGridView1.Columns("P3_HC_Remarks_2").HeaderText = "HC Remarks"
            .DataGridView1.Columns("P3_Status_2").HeaderText = "Status"
            .DataGridView1.Columns("P3_SAP_Total_Hrs_2").HeaderText = "Received-to-SAP Entry Duration(hrs)"
            .DataGridView1.Columns("P3_CompletedBy_2").HeaderText = "Completed By"

            '===============< Buyer's Response 2 >==============

            .DataGridView1.Columns("P4_DateTime_2").HeaderText = "Date and time"
            .DataGridView1.Columns("P4_ReceivedDate_2").HeaderText = "Received Date"
            .DataGridView1.Columns("P4_POnum_2").HeaderText = "PO #"
            .DataGridView1.Columns("P4_Response_2").HeaderText = "Buyer's 2nd Response"
            .DataGridView1.Columns("P4_Response_Total_Hrs_2").HeaderText = "SAP Entry-to-Buyers Response Duration(hrs)"

            '===============< SAP Data Entry 3 >==============


            .DataGridView1.Columns("P3_SAPDocNum_3").HeaderText = "SAP Doc #"
            .DataGridView1.Columns("P3_POnum_3").HeaderText = "P.O-SAP"
            .DataGridView1.Columns("P3_Remarks_3").HeaderText = "SAP Remarks"
            .DataGridView1.Columns("P3_DateTime_3").HeaderText = "Date Posted"
            .DataGridView1.Columns("P3_HoldCode_3").HeaderText = "Hold Code"
            .DataGridView1.Columns("P3_BuyersEmail_3").HeaderText = "Buyer"
            .DataGridView1.Columns("P3_HC_Remarks_3").HeaderText = "HC Remarks"
            .DataGridView1.Columns("P3_Status_3").HeaderText = "Status"
            .DataGridView1.Columns("P3_SAP_Total_Hrs_3").HeaderText = "Received-to-SAP Entry Duration(hrs)"
            .DataGridView1.Columns("P3_CompletedBy_3").HeaderText = "Completed By"

            '===============< Buyer's Response 3 >==============

            .DataGridView1.Columns("P4_DateTime_3").HeaderText = "Date and time"
            .DataGridView1.Columns("P4_ReceivedDate_3").HeaderText = "Received Date"
            .DataGridView1.Columns("P4_POnum_3").HeaderText = "PO #"
            .DataGridView1.Columns("P4_Response_3").HeaderText = "Buyer's 3rd Response"
            .DataGridView1.Columns("P4_Response_Total_Hrs_3").HeaderText = "SAP Entry-to-Buyers Response Duration(hrs)"

            '===============< Project 2 >==============

            .DataGridView1.Columns("Pro2_Finance_RecDate").HeaderText = "Finance Receive Date"
            .DataGridView1.Columns("Pro2_Finance_Total_Hrs").HeaderText = "Received-to-Finance Duration(hrs)"
            .DataGridView1.Columns("Pro2_Finance_Status").HeaderText = "Status"
            .DataGridView1.Columns("Pro2_Finance_Receiver").HeaderText = "Received By"
            .DataGridView1.Columns("Pro2_Finance_Remarks").HeaderText = "Receiving Remarks"

            .DataGridView1.Columns("Pro2_Logistics_RecDate").HeaderText = "Logistic Receive Date"
            .DataGridView1.Columns("Pro2_Logistics_Total_Hrs").HeaderText = "Received-to-Logistic Duration(hrs)"
            .DataGridView1.Columns("Pro2_Logistics_Status").HeaderText = "Status"
            .DataGridView1.Columns("Pro2_Logistics_Receiver").HeaderText = "Received By"
            .DataGridView1.Columns("Pro2_Logistics_Remarks").HeaderText = "Receiving Remarks"

            .DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnMode.AllCells

            .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .DataGridView1.Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .DataGridView1.Columns("P2_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True

            .DataGridView1.Columns("P3_Remarks_1").DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .DataGridView1.Columns("P3_HC_Remarks_1").DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .DataGridView1.Columns("P4_Response_1").DefaultCellStyle.WrapMode = DataGridViewTriState.True

            .DataGridView1.Columns("P3_Remarks_2").DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .DataGridView1.Columns("P3_HC_Remarks_2").DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .DataGridView1.Columns("P4_Response_2").DefaultCellStyle.WrapMode = DataGridViewTriState.True

            .DataGridView1.Columns("P3_Remarks_3").DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .DataGridView1.Columns("P3_HC_Remarks_3").DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .DataGridView1.Columns("P4_Response_3").DefaultCellStyle.WrapMode = DataGridViewTriState.True

            '.DataGridView1.Columns("P1_DateTime").HeaderCell.Style.BackColor = Color.FromArgb(0, 184, 148)
            '.DataGridView1.Columns("P1_DelType").HeaderCell.Style.BackColor = Color.FromArgb(0, 184, 148)
            '.DataGridView1.Columns("P1_Supplier").HeaderCell.Style.BackColor = Color.FromArgb(0, 184, 148)
            '.DataGridView1.Columns("P1_Category").HeaderCell.Style.BackColor = Color.FromArgb(0, 184, 148)
            '.DataGridView1.Columns("P1_DocPO").HeaderCell.Style.BackColor = Color.FromArgb(0, 184, 148)
            '.DataGridView1.Columns("P1_InvoiceNum").HeaderCell.Style.BackColor = Color.FromArgb(0, 184, 148)
            '.DataGridView1.Columns("P1_DRnum").HeaderCell.Style.BackColor = Color.FromArgb(0, 184, 148)
            '.DataGridView1.Columns("P1_PEZA").HeaderCell.Style.BackColor = Color.FromArgb(0, 184, 148)
            '.DataGridView1.Columns("P1_AWBBL").HeaderCell.Style.BackColor = Color.FromArgb(0, 184, 148)
            '.DataGridView1.Columns("P1_ReceiverEmail").HeaderCell.Style.BackColor = Color.FromArgb(0, 184, 148)
            '.DataGridView1.Columns("P1_ReceivedBy").HeaderCell.Style.BackColor = Color.FromArgb(0, 184, 148)
            '.DataGridView1.Columns("P1_EnteredBy").HeaderCell.Style.BackColor = Color.FromArgb(0, 184, 148)
            '.DataGridView1.Columns("P1_Remarks").HeaderCell.Style.BackColor = Color.FromArgb(0, 184, 148)

            .DataGridView1.Columns("P2_DateTime").HeaderCell.Style.BackColor = Color.FromArgb(241, 196, 15)
            .DataGridView1.Columns("P2_TotalTime").HeaderCell.Style.BackColor = Color.FromArgb(241, 196, 15)
            .DataGridView1.Columns("P2_PickupBy").HeaderCell.Style.BackColor = Color.FromArgb(241, 196, 15)
            .DataGridView1.Columns("P2_EndorseBy").HeaderCell.Style.BackColor = Color.FromArgb(241, 196, 15)
            .DataGridView1.Columns("P2_Status").HeaderCell.Style.BackColor = Color.FromArgb(241, 196, 15)
            .DataGridView1.Columns("P2_Remarks").HeaderCell.Style.BackColor = Color.FromArgb(241, 196, 15)

            .DataGridView1.Columns("P3_SAPDocNum_1").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_POnum_1").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_Remarks_1").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_DateTime_1").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_HoldCode_1").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_BuyersEmail_1").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_HC_Remarks_1").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_Status_1").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_SAP_Total_Hrs_1").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_CompletedBy_1").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)

            .DataGridView1.Columns("P4_DateTime_1").HeaderCell.Style.BackColor = Color.FromArgb(211, 84, 0)
            .DataGridView1.Columns("P4_ReceivedDate_1").HeaderCell.Style.BackColor = Color.FromArgb(211, 84, 0)
            .DataGridView1.Columns("P4_POnum_1").HeaderCell.Style.BackColor = Color.FromArgb(211, 84, 0)
            .DataGridView1.Columns("P4_Response_1").HeaderCell.Style.BackColor = Color.FromArgb(211, 84, 0)
            .DataGridView1.Columns("P4_Response_Total_Hrs_1").HeaderCell.Style.BackColor = Color.FromArgb(211, 84, 0)

            .DataGridView1.Columns("P3_SAPDocNum_2").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_POnum_2").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_Remarks_2").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_DateTime_2").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_HoldCode_2").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_BuyersEmail_2").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_HC_Remarks_2").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_Status_2").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_SAP_Total_Hrs_2").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_CompletedBy_2").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)

            .DataGridView1.Columns("P4_DateTime_2").HeaderCell.Style.BackColor = Color.FromArgb(211, 84, 0)
            .DataGridView1.Columns("P4_ReceivedDate_2").HeaderCell.Style.BackColor = Color.FromArgb(211, 84, 0)
            .DataGridView1.Columns("P4_POnum_2").HeaderCell.Style.BackColor = Color.FromArgb(211, 84, 0)
            .DataGridView1.Columns("P4_Response_2").HeaderCell.Style.BackColor = Color.FromArgb(211, 84, 0)
            .DataGridView1.Columns("P4_Response_Total_Hrs_2").HeaderCell.Style.BackColor = Color.FromArgb(211, 84, 0)

            .DataGridView1.Columns("P3_SAPDocNum_3").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_POnum_3").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_Remarks_3").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_DateTime_3").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_HoldCode_3").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_BuyersEmail_3").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_HC_Remarks_3").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_Status_3").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_SAP_Total_Hrs_3").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.Columns("P3_CompletedBy_3").HeaderCell.Style.BackColor = Color.FromArgb(9, 132, 227)

            .DataGridView1.Columns("P4_DateTime_3").HeaderCell.Style.BackColor = Color.FromArgb(211, 84, 0)
            .DataGridView1.Columns("P4_ReceivedDate_3").HeaderCell.Style.BackColor = Color.FromArgb(211, 84, 0)
            .DataGridView1.Columns("P4_POnum_3").HeaderCell.Style.BackColor = Color.FromArgb(211, 84, 0)
            .DataGridView1.Columns("P4_Response_3").HeaderCell.Style.BackColor = Color.FromArgb(211, 84, 0)
            .DataGridView1.Columns("P4_Response_Total_Hrs_3").HeaderCell.Style.BackColor = Color.FromArgb(211, 84, 0)

            '===============< Project 2 Header Color >==============
            .DataGridView1.Columns("Pro2_Finance_RecDate").HeaderCell.Style.BackColor = Color.FromArgb(142, 68, 173)
            .DataGridView1.Columns("Pro2_Finance_Total_Hrs").HeaderCell.Style.BackColor = Color.FromArgb(142, 68, 173)
            .DataGridView1.Columns("Pro2_Finance_Status").HeaderCell.Style.BackColor = Color.FromArgb(142, 68, 173)
            .DataGridView1.Columns("Pro2_Finance_Receiver").HeaderCell.Style.BackColor = Color.FromArgb(142, 68, 173)
            .DataGridView1.Columns("Pro2_Finance_Remarks").HeaderCell.Style.BackColor = Color.FromArgb(142, 68, 173)

            .DataGridView1.Columns("Pro2_Logistics_RecDate").HeaderCell.Style.BackColor = Color.FromArgb(44, 62, 80)
            .DataGridView1.Columns("Pro2_Logistics_Total_Hrs").HeaderCell.Style.BackColor = Color.FromArgb(44, 62, 80)
            .DataGridView1.Columns("Pro2_Logistics_Status").HeaderCell.Style.BackColor = Color.FromArgb(44, 62, 80)
            .DataGridView1.Columns("Pro2_Logistics_Receiver").HeaderCell.Style.BackColor = Color.FromArgb(44, 62, 80)
            .DataGridView1.Columns("Pro2_Logistics_Remarks").HeaderCell.Style.BackColor = Color.FromArgb(44, 62, 80)

            ' Style alternating row colors
            .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
            .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
            .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
            .DataGridView1.EnableHeadersVisualStyles = False
            .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen
            .DataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White

        End With
    End Sub

    Sub Show_Summary()
        Try
            Dim command As New SqlCommand("", Dbconnection)
            Dim table As New DataTable

            ' Open SQL connection
            ConOpen()

            If Dbconnection.State = ConnectionState.Open Then
                command.Connection = Dbconnection
                'command.CommandText = "SELECT 
                '                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                '                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                '                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                '                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                '                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                '                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P4_DateTime_1, P4_ReceivedDate_1,
                '                            P4_SAPDocNum_1, P4_POnum_1, P4_Remarks_1, P4_Supplier_1, P4_AWBBL_1,
                '                            P4_Response_1, P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                '                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P4_DateTime_2,
                '                            P4_ReceivedDate_2, P4_SAPDocNum_2, P4_POnum_2, P4_Remarks_2, P4_Supplier_2,
                '                            P4_AWBBL_2, P4_Response_2, P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                '                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3,
                '                            P4_DateTime_3, P4_ReceivedDate_3, P4_SAPDocNum_3, P4_POnum_3, P4_Remarks_3,
                '                            P4_Supplier_3, P4_AWBBL_3, P4_Response_3
                '                        FROM ReceivingSystem_MasterList_tb
                '                        ORDER BY P1_DateTime ASC"

                'command.CommandText = "SELECT 
                '                            ID, 
                '                            P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_DocPO, P1_InvoiceNum, 
                '                            P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, 
                '                            P2_DateTime, P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                '                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1, P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1 
                '                        FROM ReceivingSystem_MasterList_tb
                '                        ORDER BY P1_DateTime ASC"

                command.CommandText = "SELECT 
                                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P3_SAP_Total_Hrs_1, P3_CompletedBy_1, 
                                            P4_DateTime_1, P4_ReceivedDate_1, P4_POnum_1, P4_Response_1, P4_Response_Total_Hrs_1, 
                                            P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P3_SAP_Total_Hrs_2, P3_CompletedBy_2, 
                                            P4_DateTime_2, P4_ReceivedDate_2, P4_POnum_2, P4_Response_2, P4_Response_Total_Hrs_2, 
                                            P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3, P3_SAP_Total_Hrs_3, P3_CompletedBy_3, 
                                            P4_DateTime_3, P4_ReceivedDate_3, P4_POnum_3, P4_Response_3, P4_Response_Total_Hrs_3, 
                                            Pro2_Finance_RecDate, Pro2_Finance_Total_Hrs, Pro2_Finance_Status, Pro2_Finance_Receiver, Pro2_Finance_Remarks,
                                            Pro2_Logistics_RecDate, Pro2_Logistics_Total_Hrs, Pro2_Logistics_Status, Pro2_Logistics_Receiver, Pro2_Logistics_Remarks 
                                        FROM ReceivingSystem_MasterList_tb 
                                        ORDER BY P1_DateTime DESC"

                'P4_DateTime_1, P4_ReceivedDate_1, P4_SAPDocNum_1, P4_POnum_1, P4_Remarks_1, P4_Supplier_1, P4_AWBBL_1, P4_Response_1 

                Dim rdr As SqlDataReader = command.ExecuteReader()
                table.Load(rdr)

                ' Bind data to DataGridView
                Summary_Form.DataGridView1.DataSource = table

                ' Format DataGridView
                For Each column As DataGridViewColumn In Summary_Form.DataGridView1.Columns
                    column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 10, FontStyle.Bold)
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
                Next

                Summary_TableDesign()

            End If

            ' Close connection
            ConClose()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    'Sub Summary_Get_Supplier()
    '    Try
    '        'ConOpen()
    '        'Dim df As String = "SELECT SupplierName FROM ReceivingSystem_Supplier_tb ORDER BY SupplierName ASC"
    '        'Dim cmd As New SqlCommand(df, Dbconnection)
    '        'Dim dr As SqlDataReader
    '        'dr = cmd.ExecuteReader

    '        '    While dr.Read
    '        '        PhaseOne_Form.cboSupplier.Items.Add(dr("SupplierName").ToString)
    '        '    End While

    '        '    ConClose()

    '        ConOpen()

    '        Dim df As String = "SELECT SupplierName, Vendor FROM ReceivingSystem_Supplier_tb ORDER BY SupplierName ASC"
    '        Dim cmd As New SqlCommand(df, Dbconnection)
    '        Dim dr As SqlDataReader = cmd.ExecuteReader()

    '        Summary_Form.cboSupplier.Items.Clear() ' Optional: clear existing items

    '        While dr.Read
    '            Dim supplierName As String = dr("SupplierName").ToString()
    '            Dim supplierCode As String = dr("Vendor").ToString()

    '            ' Concatenate the values with spacing or separator
    '            Dim displayText As String = supplierName & " - " & supplierCode
    '            Summary_Form.cboSupplier.Items.Add(displayText)
    '        End While

    '        ConClose()

    '    Catch ex As Exception
    '        MsgBox(ex.Message, vbCritical)

    '    End Try
    'End Sub

    Sub Get_Summary_Supplier_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT SupplierName, Vendor FROM ReceivingSystem_Supplier_tb ORDER BY SupplierName ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("SupplierName").ToString() & " - " & Data.Tables(0).Rows(i)("Vendor").ToString()
                column.Add(fullName)

            Next

            Summary_Form.cboSupplier.AutoCompleteSource = AutoCompleteSource.CustomSource
            Summary_Form.cboSupplier.AutoCompleteCustomSource = column
            Summary_Form.cboSupplier.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Summary_Get_Receiver_Suggestion()
        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Firstname, Lastname FROM ReceivingSystem_User_tb ORDER BY Firstname ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Firstname").ToString() & " " & Data.Tables(0).Rows(i)("Lastname").ToString()
                column.Add(fullName)
            Next

            With Summary_Form.txtRecEmail
                .AutoCompleteSource = AutoCompleteSource.CustomSource
                .AutoCompleteCustomSource = column
                .AutoCompleteMode = AutoCompleteMode.Suggest
            End With

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub


    Sub Show_Summary_FilterbyDate()
        Try
            Dim command As New SqlCommand("", Dbconnection)
            Dim table As New DataTable

            ' Open SQL connection
            ConOpen()

            If Dbconnection.State = ConnectionState.Open Then
                command.Connection = Dbconnection

                Select Case RA_Summary_byCateg
                    Case 1

                        command.CommandText = "SELECT 
                                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P3_SAP_Total_Hrs_1, P3_CompletedBy_1, 
                                            P4_DateTime_1, P4_ReceivedDate_1, P4_POnum_1, P4_Response_1, P4_Response_Total_Hrs_1, 
                                            P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P3_SAP_Total_Hrs_2, P3_CompletedBy_2, 
                                            P4_DateTime_2, P4_ReceivedDate_2, P4_POnum_2, P4_Response_2, P4_Response_Total_Hrs_2, 
                                            P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3, P3_SAP_Total_Hrs_3, P3_CompletedBy_3, 
                                            P4_DateTime_3, P4_ReceivedDate_3, P4_POnum_3, P4_Response_3, P4_Response_Total_Hrs_3, 
                                            Pro2_Finance_RecDate, Pro2_Finance_Total_Hrs, Pro2_Finance_Status, Pro2_Finance_Receiver, Pro2_Finance_Remarks,
                                            Pro2_Logistics_RecDate, Pro2_Logistics_Total_Hrs, Pro2_Logistics_Status, Pro2_Logistics_Receiver, Pro2_Logistics_Remarks 
                                        FROM ReceivingSystem_MasterList_tb 
                                        WHERE P1_DateTime BETWEEN @StartDate AND @EndDate AND P1_Category LIKE 'Warehouse'
                                        ORDER BY P1_DateTime DESC"

                    Case 2

                        command.CommandText = "SELECT 
                                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P3_SAP_Total_Hrs_1, P3_CompletedBy_1, 
                                            P4_DateTime_1, P4_ReceivedDate_1, P4_POnum_1, P4_Response_1, P4_Response_Total_Hrs_1, 
                                            P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P3_SAP_Total_Hrs_2, P3_CompletedBy_2, 
                                            P4_DateTime_2, P4_ReceivedDate_2, P4_POnum_2, P4_Response_2, P4_Response_Total_Hrs_2, 
                                            P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3, P3_SAP_Total_Hrs_3, P3_CompletedBy_3, 
                                            P4_DateTime_3, P4_ReceivedDate_3, P4_POnum_3, P4_Response_3, P4_Response_Total_Hrs_3, 
                                            Pro2_Finance_RecDate, Pro2_Finance_Total_Hrs, Pro2_Finance_Status, Pro2_Finance_Receiver, Pro2_Finance_Remarks,
                                            Pro2_Logistics_RecDate, Pro2_Logistics_Total_Hrs, Pro2_Logistics_Status, Pro2_Logistics_Receiver, Pro2_Logistics_Remarks 
                                        FROM ReceivingSystem_MasterList_tb 
                                        WHERE P1_DateTime BETWEEN @StartDate AND @EndDate AND P1_Category LIKE 'Spare Parts'
                                        ORDER BY P1_DateTime DESC"

                    Case 3
                        command.CommandText = "SELECT 
                                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P3_SAP_Total_Hrs_1, P3_CompletedBy_1, 
                                            P4_DateTime_1, P4_ReceivedDate_1, P4_POnum_1, P4_Response_1, P4_Response_Total_Hrs_1, 
                                            P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P3_SAP_Total_Hrs_2, P3_CompletedBy_2, 
                                            P4_DateTime_2, P4_ReceivedDate_2, P4_POnum_2, P4_Response_2, P4_Response_Total_Hrs_2, 
                                            P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3, P3_SAP_Total_Hrs_3, P3_CompletedBy_3, 
                                            P4_DateTime_3, P4_ReceivedDate_3, P4_POnum_3, P4_Response_3, P4_Response_Total_Hrs_3, 
                                            Pro2_Finance_RecDate, Pro2_Finance_Total_Hrs, Pro2_Finance_Status, Pro2_Finance_Receiver, Pro2_Finance_Remarks,
                                            Pro2_Logistics_RecDate, Pro2_Logistics_Total_Hrs, Pro2_Logistics_Status, Pro2_Logistics_Receiver, Pro2_Logistics_Remarks 
                                        FROM ReceivingSystem_MasterList_tb 
                                        WHERE P1_DateTime BETWEEN @StartDate AND @EndDate 
                                        ORDER BY P1_DateTime DESC"

                End Select

                Dim startDate As DateTime = Summary_Form.dtpStartDate.Value.Date
                Dim endDate As DateTime = Summary_Form.dtpEndDate.Value.Date.AddDays(1)
                command.Parameters.AddWithValue("@StartDate", startDate)
                command.Parameters.AddWithValue("@EndDate", endDate)

                Dim rdr As SqlDataReader = command.ExecuteReader()
                table.Load(rdr)

                ' Bind data to DataGridView
                Summary_Form.DataGridView1.DataSource = table

                ' Format DataGridView
                For Each column As DataGridViewColumn In Summary_Form.DataGridView1.Columns
                    column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 10, FontStyle.Bold)
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
                Next

                Summary_TableDesign()

            End If

            ' Close connection
            ConClose()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    Sub Show_Summary_byCategory(Category As String)
        Try
            Dim command As New SqlCommand("", Dbconnection)
            Dim table As New DataTable

            ' Open SQL connection
            ConOpen()

            If Dbconnection.State = ConnectionState.Open Then
                command.Connection = Dbconnection

                command.CommandText = "SELECT 
                                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P3_SAP_Total_Hrs_1, P3_CompletedBy_1, 
                                            P4_DateTime_1, P4_ReceivedDate_1, P4_POnum_1, P4_Response_1, P4_Response_Total_Hrs_1, 
                                            P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P3_SAP_Total_Hrs_2, P3_CompletedBy_2, 
                                            P4_DateTime_2, P4_ReceivedDate_2, P4_POnum_2, P4_Response_2, P4_Response_Total_Hrs_2, 
                                            P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3, P3_SAP_Total_Hrs_3, P3_CompletedBy_3, 
                                            P4_DateTime_3, P4_ReceivedDate_3, P4_POnum_3, P4_Response_3, P4_Response_Total_Hrs_3, 
                                            Pro2_Finance_RecDate, Pro2_Finance_Total_Hrs, Pro2_Finance_Status, Pro2_Finance_Receiver, Pro2_Finance_Remarks,
                                            Pro2_Logistics_RecDate, Pro2_Logistics_Total_Hrs, Pro2_Logistics_Status, Pro2_Logistics_Receiver, Pro2_Logistics_Remarks 
                                        FROM ReceivingSystem_MasterList_tb WHERE P1_Category LIKE '" & Category & "' 
                                        ORDER BY P1_DateTime DESC"

                Dim rdr As SqlDataReader = command.ExecuteReader()
                table.Load(rdr)

                ' Bind data to DataGridView
                Summary_Form.DataGridView1.DataSource = table

                ' Format DataGridView
                For Each column As DataGridViewColumn In Summary_Form.DataGridView1.Columns
                    column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 10, FontStyle.Bold)
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
                Next

                Summary_TableDesign()

            End If

            ' Close connection
            ConClose()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    Sub Show_Summary_byCategory_withLIM(Category As String)
        Try
            Dim command As New SqlCommand("", Dbconnection)
            Dim table As New DataTable

            ' Open SQL connection
            ConOpen()

            If Dbconnection.State = ConnectionState.Open Then
                command.Connection = Dbconnection

                command.CommandText = "SELECT TOP 15
                                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P3_SAP_Total_Hrs_1, P3_CompletedBy_1, 
                                            P4_DateTime_1, P4_ReceivedDate_1, P4_POnum_1, P4_Response_1, P4_Response_Total_Hrs_1, 
                                            P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P3_SAP_Total_Hrs_2, P3_CompletedBy_2, 
                                            P4_DateTime_2, P4_ReceivedDate_2, P4_POnum_2, P4_Response_2, P4_Response_Total_Hrs_2, 
                                            P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3, P3_SAP_Total_Hrs_3, P3_CompletedBy_3, 
                                            P4_DateTime_3, P4_ReceivedDate_3, P4_POnum_3, P4_Response_3, P4_Response_Total_Hrs_3, 
                                            Pro2_Finance_RecDate, Pro2_Finance_Total_Hrs, Pro2_Finance_Status, Pro2_Finance_Receiver, Pro2_Finance_Remarks,
                                            Pro2_Logistics_RecDate, Pro2_Logistics_Total_Hrs, Pro2_Logistics_Status, Pro2_Logistics_Receiver, Pro2_Logistics_Remarks 
                                        FROM ReceivingSystem_MasterList_tb WHERE P1_Category LIKE '" & Category & "' 
                                        ORDER BY P1_DateTime DESC"

                Dim rdr As SqlDataReader = command.ExecuteReader()
                table.Load(rdr)

                ' Bind data to DataGridView
                Summary_Form.DataGridView1.DataSource = table

                ' Format DataGridView
                For Each column As DataGridViewColumn In Summary_Form.DataGridView1.Columns
                    column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 10, FontStyle.Bold)
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
                Next

                Summary_TableDesign()

            End If

            ' Close connection
            ConClose()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    Sub Summary_Search_byControls(DocNumColumn As String, WindowsControls As String)
        Try
            Dim command As New SqlCommand("", Dbconnection)
            Dim table As New DataTable

            ' Open SQL connection
            ConOpen()

            If Dbconnection.State = ConnectionState.Open Then
                command.Connection = Dbconnection

                Select Case RA_Summary_byCateg
                    Case 1 'WH
                        command.CommandText = "SELECT 
                                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P3_SAP_Total_Hrs_1, P3_CompletedBy_1, 
                                            P4_DateTime_1, P4_ReceivedDate_1, P4_POnum_1, P4_Response_1, P4_Response_Total_Hrs_1, 
                                            P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P3_SAP_Total_Hrs_2, P3_CompletedBy_2, 
                                            P4_DateTime_2, P4_ReceivedDate_2, P4_POnum_2, P4_Response_2, P4_Response_Total_Hrs_2, 
                                            P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3, P3_SAP_Total_Hrs_3, P3_CompletedBy_3, 
                                            P4_DateTime_3, P4_ReceivedDate_3, P4_POnum_3, P4_Response_3, P4_Response_Total_Hrs_3, 
                                            Pro2_Finance_RecDate, Pro2_Finance_Total_Hrs, Pro2_Finance_Status, Pro2_Finance_Receiver, Pro2_Finance_Remarks,
                                            Pro2_Logistics_RecDate, Pro2_Logistics_Total_Hrs, Pro2_Logistics_Status, Pro2_Logistics_Receiver, Pro2_Logistics_Remarks 
                                        FROM ReceivingSystem_MasterList_tb 
                                        WHERE P1_DateTime BETWEEN @StartDate AND @EndDate 
                                        AND " & DocNumColumn & " LIKE @Controls  AND P1_Category = 'Warehouse' 
                                        ORDER BY P1_DateTime DESC"

                    Case 2 'SP
                        command.CommandText = "SELECT 
                                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P3_SAP_Total_Hrs_1, P3_CompletedBy_1, 
                                            P4_DateTime_1, P4_ReceivedDate_1, P4_POnum_1, P4_Response_1, P4_Response_Total_Hrs_1, 
                                            P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P3_SAP_Total_Hrs_2, P3_CompletedBy_2, 
                                            P4_DateTime_2, P4_ReceivedDate_2, P4_POnum_2, P4_Response_2, P4_Response_Total_Hrs_2, 
                                            P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3, P3_SAP_Total_Hrs_3, P3_CompletedBy_3, 
                                            P4_DateTime_3, P4_ReceivedDate_3, P4_POnum_3, P4_Response_3, P4_Response_Total_Hrs_3, 
                                            Pro2_Finance_RecDate, Pro2_Finance_Total_Hrs, Pro2_Finance_Status, Pro2_Finance_Receiver, Pro2_Finance_Remarks,
                                            Pro2_Logistics_RecDate, Pro2_Logistics_Total_Hrs, Pro2_Logistics_Status, Pro2_Logistics_Receiver, Pro2_Logistics_Remarks 
                                        FROM ReceivingSystem_MasterList_tb 
                                        WHERE P1_DateTime BETWEEN @StartDate AND @EndDate 
                                        AND " & DocNumColumn & " LIKE @Controls  AND P1_Category = 'Spare Parts' 
                                        ORDER BY P1_DateTime ASC"

                    Case 3 'Load All
                        command.CommandText = "SELECT 
                                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P3_SAP_Total_Hrs_1, P3_CompletedBy_1, 
                                            P4_DateTime_1, P4_ReceivedDate_1, P4_POnum_1, P4_Response_1, P4_Response_Total_Hrs_1, 
                                            P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P3_SAP_Total_Hrs_2, P3_CompletedBy_2, 
                                            P4_DateTime_2, P4_ReceivedDate_2, P4_POnum_2, P4_Response_2, P4_Response_Total_Hrs_2, 
                                            P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3, P3_SAP_Total_Hrs_3, P3_CompletedBy_3, 
                                            P4_DateTime_3, P4_ReceivedDate_3, P4_POnum_3, P4_Response_3, P4_Response_Total_Hrs_3, 
                                            Pro2_Finance_RecDate, Pro2_Finance_Total_Hrs, Pro2_Finance_Status, Pro2_Finance_Receiver, Pro2_Finance_Remarks,
                                            Pro2_Logistics_RecDate, Pro2_Logistics_Total_Hrs, Pro2_Logistics_Status, Pro2_Logistics_Receiver, Pro2_Logistics_Remarks 
                                        FROM ReceivingSystem_MasterList_tb
                                        WHERE P1_DateTime BETWEEN @StartDate AND @EndDate 
                                        AND " & DocNumColumn & " LIKE @Controls 
                                        ORDER BY P1_DateTime ASC"
                End Select

                Dim startDate As DateTime = Summary_Form.dtpStartDate.Value.Date
                Dim endDate As DateTime = Summary_Form.dtpEndDate.Value.Date.AddDays(1)
                command.Parameters.AddWithValue("@StartDate", startDate)
                command.Parameters.AddWithValue("@EndDate", endDate)

                command.Parameters.AddWithValue("@Controls", WindowsControls)

                Dim rdr As SqlDataReader = command.ExecuteReader()
                table.Load(rdr)

                ' Bind data to DataGridView
                Summary_Form.DataGridView1.DataSource = table

                ' Format DataGridView
                For Each column As DataGridViewColumn In Summary_Form.DataGridView1.Columns
                    column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 10, FontStyle.Bold)
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
                Next

                Summary_TableDesign()

            End If

            ' Close connection
            ConClose()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    Sub Summary_Search_byTWO_Controls(DocNumColumn As String, WindowsControls As String, DocNumColumn2 As String, WindowsControls2 As String)
        Try
            Dim command As New SqlCommand("", Dbconnection)
            Dim table As New DataTable

            ' Open SQL connection
            ConOpen()

            If Dbconnection.State = ConnectionState.Open Then
                command.Connection = Dbconnection

                Select Case RA_Summary_byCateg
                    Case 1 'WH
                        command.CommandText = "SELECT 
                                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P3_SAP_Total_Hrs_1, P3_CompletedBy_1, 
                                            P4_DateTime_1, P4_ReceivedDate_1, P4_POnum_1, P4_Response_1, P4_Response_Total_Hrs_1, 
                                            P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P3_SAP_Total_Hrs_2, P3_CompletedBy_2, 
                                            P4_DateTime_2, P4_ReceivedDate_2, P4_POnum_2, P4_Response_2, P4_Response_Total_Hrs_2, 
                                            P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3, P3_SAP_Total_Hrs_3, P3_CompletedBy_3, 
                                            P4_DateTime_3, P4_ReceivedDate_3, P4_POnum_3, P4_Response_3, P4_Response_Total_Hrs_3, 
                                            Pro2_Finance_RecDate, Pro2_Finance_Total_Hrs, Pro2_Finance_Status, Pro2_Finance_Receiver, Pro2_Finance_Remarks,
                                            Pro2_Logistics_RecDate, Pro2_Logistics_Total_Hrs, Pro2_Logistics_Status, Pro2_Logistics_Receiver, Pro2_Logistics_Remarks 
                                        FROM ReceivingSystem_MasterList_tb 
                                        WHERE P1_DateTime BETWEEN @StartDate AND @EndDate 
                                        AND " & DocNumColumn & " LIKE @Controls  AND P1_Category = 'Warehouse' 
                                        AND " & DocNumColumn2 & " LIKE @Controls2 
                                        ORDER BY P1_DateTime DESC"

                    Case 2 'SP
                        command.CommandText = "SELECT 
                                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P3_SAP_Total_Hrs_1, P3_CompletedBy_1, 
                                            P4_DateTime_1, P4_ReceivedDate_1, P4_POnum_1, P4_Response_1, P4_Response_Total_Hrs_1, 
                                            P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P3_SAP_Total_Hrs_2, P3_CompletedBy_2, 
                                            P4_DateTime_2, P4_ReceivedDate_2, P4_POnum_2, P4_Response_2, P4_Response_Total_Hrs_2, 
                                            P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3, P3_SAP_Total_Hrs_3, P3_CompletedBy_3, 
                                            P4_DateTime_3, P4_ReceivedDate_3, P4_POnum_3, P4_Response_3, P4_Response_Total_Hrs_3, 
                                            Pro2_Finance_RecDate, Pro2_Finance_Total_Hrs, Pro2_Finance_Status, Pro2_Finance_Receiver, Pro2_Finance_Remarks,
                                            Pro2_Logistics_RecDate, Pro2_Logistics_Total_Hrs, Pro2_Logistics_Status, Pro2_Logistics_Receiver, Pro2_Logistics_Remarks 
                                        FROM ReceivingSystem_MasterList_tb 
                                        WHERE P1_DateTime BETWEEN @StartDate AND @EndDate 
                                        AND " & DocNumColumn & " LIKE @Controls  AND P1_Category = 'Spare Parts' 
                                        AND " & DocNumColumn2 & " LIKE @Controls2 
                                        ORDER BY P1_DateTime DESC"

                    Case 3 'Load All
                        command.CommandText = "SELECT 
                                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P3_SAP_Total_Hrs_1, P3_CompletedBy_1, 
                                            P4_DateTime_1, P4_ReceivedDate_1, P4_POnum_1, P4_Response_1, P4_Response_Total_Hrs_1, 
                                            P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P3_SAP_Total_Hrs_2, P3_CompletedBy_2, 
                                            P4_DateTime_2, P4_ReceivedDate_2, P4_POnum_2, P4_Response_2, P4_Response_Total_Hrs_2, 
                                            P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3, P3_SAP_Total_Hrs_3, P3_CompletedBy_3, 
                                            P4_DateTime_3, P4_ReceivedDate_3, P4_POnum_3, P4_Response_3, P4_Response_Total_Hrs_3, 
                                            Pro2_Finance_RecDate, Pro2_Finance_Total_Hrs, Pro2_Finance_Status, Pro2_Finance_Receiver, Pro2_Finance_Remarks,
                                            Pro2_Logistics_RecDate, Pro2_Logistics_Total_Hrs, Pro2_Logistics_Status, Pro2_Logistics_Receiver, Pro2_Logistics_Remarks 
                                        FROM ReceivingSystem_MasterList_tb 
                                        WHERE P1_DateTime BETWEEN @StartDate AND @EndDate 
                                        AND " & DocNumColumn & " LIKE @Controls 
                                        AND " & DocNumColumn2 & " LIKE @Controls2 
                                        ORDER BY P1_DateTime DESC"
                End Select

                Dim startDate As DateTime = Summary_Form.dtpStartDate.Value.Date
                Dim endDate As DateTime = Summary_Form.dtpEndDate.Value.Date.AddDays(1)
                command.Parameters.AddWithValue("@StartDate", startDate)
                command.Parameters.AddWithValue("@EndDate", endDate)

                command.Parameters.AddWithValue("@Controls", WindowsControls)
                command.Parameters.AddWithValue("@Controls2", WindowsControls2)

                Dim rdr As SqlDataReader = command.ExecuteReader()
                table.Load(rdr)

                ' Bind data to DataGridView
                Summary_Form.DataGridView1.DataSource = table

                ' Format DataGridView
                For Each column As DataGridViewColumn In Summary_Form.DataGridView1.Columns
                    column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 10, FontStyle.Bold)
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
                Next

                Summary_TableDesign()

            End If

            ' Close connection
            ConClose()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    Sub Summary_Search(DocNumColumn As String, TextForSearch As String, Receiver As String, Supplier As String)
        Try
            Dim command As New SqlCommand("", Dbconnection)
            Dim table As New DataTable

            ' Open SQL connection
            ConOpen()

            If Dbconnection.State = ConnectionState.Open Then
                command.Connection = Dbconnection

                Select Case RA_Summary_byCateg
                    Case 1 'WH

                        command.CommandText = "SELECT 
                                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P3_SAP_Total_Hrs_1, 
                                            P4_DateTime_1, P4_ReceivedDate_1, P4_POnum_1, P4_Response_1, P4_Response_Total_Hrs_1, 
                                            P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P3_SAP_Total_Hrs_2,
                                            P4_DateTime_2, P4_ReceivedDate_2, P4_POnum_2, P4_Response_2, P4_Response_Total_Hrs_2, 
                                            P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3, P3_SAP_Total_Hrs_3,
                                            P4_DateTime_3, P4_ReceivedDate_3, P4_POnum_3, P4_Response_3, P4_Response_Total_Hrs_3, 
                                            Pro2_Finance_RecDate, Pro2_Finance_Total_Hrs, Pro2_Finance_Status, Pro2_Finance_Receiver, Pro2_Finance_Remarks,
                                            Pro2_Logistics_RecDate, Pro2_Logistics_Total_Hrs, Pro2_Logistics_Status, Pro2_Logistics_Receiver, Pro2_Logistics_Remarks 
                                        FROM ReceivingSystem_MasterList_tb 
                                        WHERE P1_DateTime BETWEEN @StartDate AND @EndDate 
                                        AND " & DocNumColumn & " LIKE @TextForSearch 
                                        AND P1_ReceiverEmail LIKE @Receiver 
                                        AND P1_Supplier LIKE @Supplier AND P1_Category = 'Warehouse' 
                                        ORDER BY P1_DateTime DESC"

                    Case 2 'SP

                        command.CommandText = "SELECT 
                                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P3_SAP_Total_Hrs_1, 
                                            P4_DateTime_1, P4_ReceivedDate_1, P4_POnum_1, P4_Response_1, P4_Response_Total_Hrs_1, 
                                            P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P3_SAP_Total_Hrs_2,
                                            P4_DateTime_2, P4_ReceivedDate_2, P4_POnum_2, P4_Response_2, P4_Response_Total_Hrs_2, 
                                            P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3, P3_SAP_Total_Hrs_3,
                                            P4_DateTime_3, P4_ReceivedDate_3, P4_POnum_3, P4_Response_3, P4_Response_Total_Hrs_3, 
                                            Pro2_Finance_RecDate, Pro2_Finance_Total_Hrs, Pro2_Finance_Status, Pro2_Finance_Receiver, Pro2_Finance_Remarks,
                                            Pro2_Logistics_RecDate, Pro2_Logistics_Total_Hrs, Pro2_Logistics_Status, Pro2_Logistics_Receiver, Pro2_Logistics_Remarks 
                                        FROM ReceivingSystem_MasterList_tb 
                                        WHERE P1_DateTime BETWEEN @StartDate AND @EndDate 
                                        AND " & DocNumColumn & " LIKE @TextForSearch 
                                        AND P1_ReceiverEmail LIKE @Receiver 
                                        AND P1_Supplier LIKE @Supplier AND P1_Category = 'Spare Parts' 
                                        ORDER BY P1_DateTime DESC"
                    Case 3 'Load all

                        command.CommandText = "SELECT 
                                            ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, 
                                            P1_DocPO, P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL,
                                            P1_ReceiverEmail, P1_ReceivedBy, P1_EnteredBy, P1_Remarks, P2_DateTime,
                                            P2_TotalTime, P2_PickupBy, P2_EndorseBy, P2_Status, P2_Remarks,
                                            P3_SAPDocNum_1, P3_POnum_1, P3_Remarks_1, P3_DateTime_1, P3_HoldCode_1,
                                            P3_BuyersEmail_1, P3_HC_Remarks_1, P3_Status_1, P3_SAP_Total_Hrs_1, 
                                            P4_DateTime_1, P4_ReceivedDate_1, P4_POnum_1, P4_Response_1, P4_Response_Total_Hrs_1, 
                                            P3_SAPDocNum_2, P3_POnum_2, P3_Remarks_2, P3_DateTime_2,
                                            P3_HoldCode_2, P3_BuyersEmail_2, P3_HC_Remarks_2, P3_Status_2, P3_SAP_Total_Hrs_2,
                                            P4_DateTime_2, P4_ReceivedDate_2, P4_POnum_2, P4_Response_2, P4_Response_Total_Hrs_2, 
                                            P3_SAPDocNum_3, P3_POnum_3, P3_Remarks_3,
                                            P3_DateTime_3, P3_HoldCode_3, P3_BuyersEmail_3, P3_HC_Remarks_3, P3_Status_3, P3_SAP_Total_Hrs_3,
                                            P4_DateTime_3, P4_ReceivedDate_3, P4_POnum_3, P4_Response_3, P4_Response_Total_Hrs_3, 
                                            Pro2_Finance_RecDate, Pro2_Finance_Total_Hrs, Pro2_Finance_Status, Pro2_Finance_Receiver, Pro2_Finance_Remarks,
                                            Pro2_Logistics_RecDate, Pro2_Logistics_Total_Hrs, Pro2_Logistics_Status, Pro2_Logistics_Receiver, Pro2_Logistics_Remarks 
                                        FROM ReceivingSystem_MasterList_tb 
                                        WHERE P1_DateTime BETWEEN @StartDate AND @EndDate 
                                        AND " & DocNumColumn & " LIKE @TextForSearch 
                                        AND P1_ReceiverEmail LIKE @Receiver 
                                        AND P1_Supplier LIKE @Supplier 
                                        ORDER BY P1_DateTime DESC"

                End Select


                Dim startDate As DateTime = Summary_Form.dtpStartDate.Value.Date
                Dim endDate As DateTime = Summary_Form.dtpEndDate.Value.Date.AddDays(1)
                command.Parameters.AddWithValue("@StartDate", startDate)
                command.Parameters.AddWithValue("@EndDate", endDate)

                command.Parameters.AddWithValue("@TextForSearch", "%" & TextForSearch & "%")
                command.Parameters.AddWithValue("@Receiver", "%" & Receiver & "%")
                command.Parameters.AddWithValue("@Supplier", "%" & Supplier & "%")

                Dim rdr As SqlDataReader = command.ExecuteReader()
                table.Load(rdr)

                ' Bind data to DataGridView
                Summary_Form.DataGridView1.DataSource = table

                ' Format DataGridView
                For Each column As DataGridViewColumn In Summary_Form.DataGridView1.Columns
                    column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 10, FontStyle.Bold)
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
                Next

                Summary_TableDesign()

            End If

            ' Close connection
            ConClose()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub


    '=============================< DownloadFile_Form Code >=========================
    Sub Get_PO_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            ' Only get non-null, non-empty, non-whitespace P1_DocPO values
            MyData = "SELECT P1_DocPO FROM ReceivingSystem_MasterList_tb WHERE P1_DocPO IS NOT NULL AND LTRIM(RTRIM(P1_DocPO)) <> ''"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim po As String = Data.Tables(0).Rows(i)("P1_DocPO").ToString().Trim()
                If po <> "" Then
                    column.Add(po)
                End If
            Next

            With DownloadFile_Form.txtSearch
                .AutoCompleteSource = AutoCompleteSource.CustomSource
                .AutoCompleteCustomSource = column
                .AutoCompleteMode = AutoCompleteMode.Suggest
            End With

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try

    End Sub


    Public Attachment_Number As Integer
    Public PhaseOne_Attachment As Boolean = False
    Public PhaseFour1_Attachment As Boolean = False
    Public PhaseFour2_Attachment As Boolean = False
    Public PhaseFour3_Attachment As Boolean = False

    Public Download_ID As String

    Public DocTitle_1 As String
    Public DocTitle_2 As String
    Public DocTitle_3 As String
    Public DocTitle_4 As String
    Sub getPO_Files()
        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            MyData = "SELECT * FROM ReceivingSystem_MasterList_tb WHERE P1_DocPO = @PONum"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            cmd.Parameters.AddWithValue("@PONum", DownloadFile_Form.txtSearch.Text)

            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then
                Dim row As DataRow = Data.Rows(0)

                Download_ID = Data.Rows(0).Item("ID").ToString

                DocTitle_1 = Data.Rows(0).Item("P1_Attachment_Name").ToString
                DocTitle_2 = Data.Rows(0).Item("P4_Attacment_1_Name").ToString
                DocTitle_3 = Data.Rows(0).Item("P4_Attacment_2_Name").ToString
                DocTitle_4 = Data.Rows(0).Item("P4_Attacment_3_Name").ToString

                If Not IsDBNull(row("P1_Attachment")) AndAlso CType(row("P1_Attachment"), Byte()).Length > 0 Then
                    'Attachment_Number = 1
                    PhaseOne_Attachment = True
                    DownloadFile_Form.radDelfile.Enabled = True
                    DownloadFile_Form.lblNofile1.Visible = False
                Else
                    PhaseOne_Attachment = False
                    DownloadFile_Form.radDelfile.Enabled = False
                    DownloadFile_Form.lblNofile1.Visible = True
                End If

                If Not IsDBNull(row("P4_Attacment_1")) AndAlso CType(row("P4_Attacment_1"), Byte()).Length > 0 Then
                    'Attachment_Number = 2
                    PhaseFour1_Attachment = True
                    DownloadFile_Form.radBuyerRes1.Enabled = True
                    DownloadFile_Form.lblNofile2.Visible = False
                Else
                    PhaseFour1_Attachment = False
                    DownloadFile_Form.radBuyerRes1.Enabled = False
                    DownloadFile_Form.lblNofile2.Visible = True
                End If

                If Not IsDBNull(row("P4_Attacment_2")) AndAlso CType(row("P4_Attacment_2"), Byte()).Length > 0 Then
                    'Attachment_Number = 3
                    PhaseFour2_Attachment = True
                    DownloadFile_Form.radBuyerRes2.Enabled = True
                    DownloadFile_Form.lblNofile3.Visible = False
                Else
                    PhaseFour2_Attachment = False
                    DownloadFile_Form.radBuyerRes2.Enabled = False
                    DownloadFile_Form.lblNofile3.Visible = True
                End If

                If Not IsDBNull(row("P4_Attacment_3")) AndAlso CType(row("P4_Attacment_3"), Byte()).Length > 0 Then
                    'Attachment_Number = 4
                    PhaseFour3_Attachment = True
                    DownloadFile_Form.radBuyerRes3.Enabled = True
                    DownloadFile_Form.lblNofile4.Visible = False
                Else
                    PhaseFour3_Attachment = False
                    DownloadFile_Form.radBuyerRes3.Enabled = False
                    DownloadFile_Form.lblNofile4.Visible = True
                End If

                DownloadFile_Form.radDelfile.Checked = False
                DownloadFile_Form.radBuyerRes1.Checked = False
                DownloadFile_Form.radBuyerRes2.Checked = False
                DownloadFile_Form.radBuyerRes3.Checked = False

            Else
                MsgBox("No record found for this PO.", MsgBoxStyle.Exclamation)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Download_File_Attachment(Doc_Title As String, ColumnFile As String, ColumnFileName As String)
        Dim outputFilePath As String = DownloadFile_Form.txtLocation.Text

        Try

            ConOpen()

            Using command As New SqlCommand("SELECT " & ColumnFile & ", " & ColumnFileName & " FROM ReceivingSystem_MasterList_tb WHERE " & ColumnFileName & " = @title", Dbconnection)
                command.Parameters.AddWithValue("@title", Doc_Title) ' Change the ID to the appropriate value
                Using reader As SqlDataReader = command.ExecuteReader()
                    If reader.Read() Then
                        Dim fileName As String = reader(ColumnFileName).ToString()
                        Dim fileData As Byte() = CType(reader(ColumnFile), Byte())

                        File.WriteAllBytes(Path.Combine(outputFilePath, fileName), fileData)
                    End If
                End Using
            End Using

            ConClose()

            MsgBox("File has been downloaded successfully!")

            DownloadFile_Form.radDelfile.Checked = False
            DownloadFile_Form.radBuyerRes1.Checked = False
            DownloadFile_Form.radBuyerRes2.Checked = False
            DownloadFile_Form.radBuyerRes3.Checked = False
            DownloadFile_Form.txtLocation.Clear()
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        End Try

    End Sub

    '=============================< Project2_Form Code >=========================

    Sub Show_Project2_All(StatusColumn As String, RemarksColumn As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            'command.CommandText = "SELECT ID, P1_DateTime, " & StatusColumn & ", P1_DelType, P1_Supplier, P1_Category, P1_DocPO, P1_InvoiceNum, 
            '                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks " &
            '                  "FROM ReceivingSystem_MasterList_tb WHERE " & StatusColumn & " = 0 
            '                   AND 
            '                       (P3_Status_1 = 'Complete') OR 
            '                       (P3_Status_2 = 'Complete') OR 
            '                       (P3_Status_3 = 'Complete') 
            '                   ORDER BY P1_DateTime DESC"

            Dim SectionName As String = ""

            Select Case Project2_Categ_ID
                Case 1 ' Warehouse

                    SectionName = "Warehouse"

                    command.CommandText = "SELECT ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                   "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & " " &
                                   "FROM ReceivingSystem_MasterList_tb " &
                                   "WHERE " & StatusColumn & " = 0 AND P1_Category = @section AND " &
                                   "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                   "ORDER BY P1_DateTime DESC"

                Case 2 ' Spare Parts

                    SectionName = "Spare Parts"

                    command.CommandText = "SELECT ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                   "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & " " &
                                   "FROM ReceivingSystem_MasterList_tb " &
                                   "WHERE " & StatusColumn & " = 0 AND P1_Category = @section AND " &
                                   "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                   "ORDER BY P1_DateTime DESC"

                Case 3 'All
                    command.CommandText = "SELECT ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                   "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & " " &
                                   "FROM ReceivingSystem_MasterList_tb " &
                                   "WHERE " & StatusColumn & " = 0 AND " &
                                   "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                   "ORDER BY P1_DateTime DESC"

            End Select

            command.Parameters.AddWithValue("@section", SectionName)

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            Project2_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In Project2_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With Project2_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P1_DateTime").Visible = False
                .DataGridView1.Columns(StatusColumn).HeaderText = "Receive"
                .DataGridView1.Columns(StatusColumn).AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                '.DataGridView1.Columns("P1_DelType").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False

                .DataGridView1.Columns("P1_DateTime").ReadOnly = True
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"

                .DataGridView1.Columns("P1_DelType").ReadOnly = True
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery type"

                .DataGridView1.Columns("P1_Supplier").ReadOnly = True
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"

                .DataGridView1.Columns("P1_Category").ReadOnly = True
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"

                .DataGridView1.Columns("P1_Origin").ReadOnly = True
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"

                .DataGridView1.Columns("P1_DocPO").ReadOnly = True
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"

                .DataGridView1.Columns("P1_InvoiceNum").ReadOnly = True
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice #"

                .DataGridView1.Columns("P1_DRnum").ReadOnly = True
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR #"

                .DataGridView1.Columns("P1_PEZA").ReadOnly = True
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"

                .DataGridView1.Columns("P1_AWBBL").ReadOnly = True
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"

                .DataGridView1.Columns("P1_ReceiverEmail").ReadOnly = True
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver"

                .DataGridView1.Columns("P1_Remarks").ReadOnly = True
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Delivery Remarks"

                .DataGridView1.Columns(RemarksColumn).ReadOnly = True
                .DataGridView1.Columns(RemarksColumn).HeaderText = "Receiving Remarks"

                .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(RemarksColumn).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Show_Project2(StatusColumn As String, RemarksColumn As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            'command.CommandText = "SELECT ID, P1_DateTime, " & StatusColumn & ", P1_DelType, P1_Supplier, P1_Category, P1_DocPO, P1_InvoiceNum, 
            '                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks " &
            '                  "FROM ReceivingSystem_MasterList_tb WHERE " & StatusColumn & " = 0 
            '                   AND 
            '                       (P3_Status_1 = 'Complete') OR 
            '                       (P3_Status_2 = 'Complete') OR 
            '                       (P3_Status_3 = 'Complete') 
            '                   ORDER BY P1_DateTime DESC"

            Dim SectionName As String = ""

            Select Case Project2_Categ_ID
                Case 1 ' Warehouse

                    SectionName = "Warehouse"

                    command.CommandText = "SELECT TOP 20 ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                    "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & "  " &
                                    "FROM ReceivingSystem_MasterList_tb " &
                                    "WHERE " & StatusColumn & " = 0 AND P1_Category = @section AND " &
                                    "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                    "ORDER BY P1_DateTime DESC"

                Case 2 ' Spare Parts
                    SectionName = "Spare Parts"

                    command.CommandText = "SELECT TOP 20 ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                    "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & "  " &
                                    "FROM ReceivingSystem_MasterList_tb " &
                                    "WHERE " & StatusColumn & " = 0 AND P1_Category = @section AND " &
                                    "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                    "ORDER BY P1_DateTime DESC"

                Case 3 ' all

                    command.CommandText = "SELECT TOP 20 ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                   "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & "  " &
                                   "FROM ReceivingSystem_MasterList_tb " &
                                   "WHERE " & StatusColumn & " = 0 AND " &
                                   "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                   "ORDER BY P1_DateTime DESC"

            End Select

            command.Parameters.AddWithValue("@section", SectionName)

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            Project2_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In Project2_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With Project2_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P1_DateTime").Visible = False
                .DataGridView1.Columns(StatusColumn).HeaderText = "Receive"
                .DataGridView1.Columns(StatusColumn).AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                '.DataGridView1.Columns("P1_DelType").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False

                .DataGridView1.Columns("P1_DateTime").ReadOnly = True
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"

                .DataGridView1.Columns("P1_DelType").ReadOnly = True
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery type"

                .DataGridView1.Columns("P1_Supplier").ReadOnly = True
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"

                .DataGridView1.Columns("P1_Category").ReadOnly = True
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"

                .DataGridView1.Columns("P1_Origin").ReadOnly = True
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"

                .DataGridView1.Columns("P1_DocPO").ReadOnly = True
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"

                .DataGridView1.Columns("P1_InvoiceNum").ReadOnly = True
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice #"

                .DataGridView1.Columns("P1_DRnum").ReadOnly = True
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR #"

                .DataGridView1.Columns("P1_PEZA").ReadOnly = True
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"

                .DataGridView1.Columns("P1_AWBBL").ReadOnly = True
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"

                .DataGridView1.Columns("P1_ReceiverEmail").ReadOnly = True
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver"

                .DataGridView1.Columns("P1_Remarks").ReadOnly = True
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Delivery Remarks"

                .DataGridView1.Columns(RemarksColumn).ReadOnly = True
                .DataGridView1.Columns(RemarksColumn).HeaderText = "Receiving Remarks"

                .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(RemarksColumn).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Show_Project2_DeptSearch(StatusColumn As String, Suppl As String, RemarksColumn As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            'command.CommandText = "SELECT ID, P1_DateTime, " & StatusColumn & ", P1_DelType, P1_Supplier, P1_Category, P1_DocPO, P1_InvoiceNum, 
            '                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks " &
            '                  "FROM ReceivingSystem_MasterList_tb WHERE " & StatusColumn & " = 0 
            '                   AND 
            '                       (P3_Status_1 = 'Complete') OR 
            '                       (P3_Status_2 = 'Complete') OR 
            '                       (P3_Status_3 = 'Complete') 
            '                   ORDER BY P1_DateTime DESC"

            Dim SectionName As String = ""

            Select Case Project2_Categ_ID
                Case 1 ' Warehouse

                    SectionName = "Warehouse"

                    command.CommandText = "SELECT ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                   "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & "  " &
                                   "FROM ReceivingSystem_MasterList_tb " &
                                   "WHERE " & StatusColumn & " = 0 AND " & Suppl & " LIKE @dept AND P1_Category = @section AND " &
                                   "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                   "ORDER BY P1_DateTime DESC"

                Case 2 ' Spare Parts
                    SectionName = "Spare Parts"

                    command.CommandText = "SELECT ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                   "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & "  " &
                                   "FROM ReceivingSystem_MasterList_tb " &
                                   "WHERE " & StatusColumn & " = 0 AND " & Suppl & " LIKE @dept AND P1_Category = @section AND " &
                                   "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                   "ORDER BY P1_DateTime DESC"

                Case 3 'All
                    command.CommandText = "SELECT ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                   "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & "  " &
                                   "FROM ReceivingSystem_MasterList_tb " &
                                   "WHERE " & StatusColumn & " = 0 AND " & Suppl & " LIKE @dept AND " &
                                   "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                   "ORDER BY P1_DateTime DESC"
            End Select


            command.Parameters.AddWithValue("@section", SectionName)
            command.Parameters.AddWithValue("@dept", "%" & Project2_Form.cboSupplier.Text & "%")

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            Project2_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In Project2_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With Project2_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P1_DateTime").Visible = False
                .DataGridView1.Columns(StatusColumn).HeaderText = "Receive"
                .DataGridView1.Columns(StatusColumn).AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                '.DataGridView1.Columns("P1_DelType").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False

                .DataGridView1.Columns("P1_DateTime").ReadOnly = True
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"

                .DataGridView1.Columns("P1_DelType").ReadOnly = True
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery type"

                .DataGridView1.Columns("P1_Supplier").ReadOnly = True
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"

                .DataGridView1.Columns("P1_Category").ReadOnly = True
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"

                .DataGridView1.Columns("P1_Origin").ReadOnly = True
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"

                .DataGridView1.Columns("P1_DocPO").ReadOnly = True
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"

                .DataGridView1.Columns("P1_InvoiceNum").ReadOnly = True
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice #"

                .DataGridView1.Columns("P1_DRnum").ReadOnly = True
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR #"

                .DataGridView1.Columns("P1_PEZA").ReadOnly = True
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"

                .DataGridView1.Columns("P1_AWBBL").ReadOnly = True
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"

                .DataGridView1.Columns("P1_ReceiverEmail").ReadOnly = True
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver"

                .DataGridView1.Columns("P1_Remarks").ReadOnly = True
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Delivery Remarks"

                .DataGridView1.Columns(RemarksColumn).ReadOnly = True
                .DataGridView1.Columns(RemarksColumn).HeaderText = "Receiving Remarks"

                .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(RemarksColumn).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

        End If

        ' Close connection
        ConClose()
    End Sub

    'Sub UpdateCheckedRows(Pro2_Status As String, Pro2_Indicator As String)
    '    Try
    '        ' Collect all checked row IDs
    '        Dim checkedIds As New List(Of String)

    '        For Each row As DataGridViewRow In Project2_Form.DataGridView1.Rows
    '            If Not row.IsNewRow AndAlso Convert.ToBoolean(row.Cells(Pro2_Indicator).Value) = True Then
    '                checkedIds.Add(row.Cells("ID").Value.ToString())
    '            End If
    '        Next

    '        If checkedIds.Count = 0 Then
    '            MessageBox.Show("No rows selected.")
    '            Exit Sub
    '        End If

    '        ' Build SQL with IN clause
    '        Dim idList As String = String.Join(",", checkedIds.Select(Function(id) "'" & id.Replace("'", "''") & "'"))

    '        Dim sql As String = "UPDATE ReceivingSystem_MasterList_tb " &
    '                        "SET " & Pro2_Indicator & " = 1, " & Pro2_Status & " = 'Received' " &
    '                        "WHERE ID IN (" & idList & ")"

    '        ' Execute the update
    '        ConOpen()
    '        Using cmd As New SqlCommand(sql, Dbconnection)
    '            Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
    '            'MessageBox.Show(rowsAffected & " rows updated successfully.")
    '            MsgBox("All documents have been successfully received.", MsgBoxStyle.Information)
    '        End Using
    '        ConClose()

    '        Select Case Project2_Trig
    '            Case 1
    '                Show_Project2("Pro2_Finance_Indicator")
    '            Case 2
    '                Show_Project2("Pro2_Logistics_Indicator")
    '        End Select

    '    Catch ex As Exception
    '        MessageBox.Show("Error: " & ex.Message)
    '        ConClose()
    '    End Try
    'End Sub

    Sub UpdateCheckedRows(Pro2_Status As String, Pro2_Indicator As String, Pro2_Total_Hrs As String, Pro2_RecDate As String, Pro2_Receiver As String)
        Try
            Dim anyRowUpdated As Boolean = False

            ConOpen()

            For Each row As DataGridViewRow In Project2_Form.DataGridView1.Rows
                If Not row.IsNewRow AndAlso Convert.ToBoolean(row.Cells(Pro2_Indicator).Value) = True Then
                    Dim rowId As String = row.Cells("ID").Value.ToString()

                    ' 🔧 Replace this with your actual datetime column name
                    Dim rawDateValue As Object = row.Cells("P1_DateTime").Value

                    If rawDateValue Is Nothing OrElse String.IsNullOrWhiteSpace(rawDateValue.ToString()) Then
                        MsgBox("Date value is missing for ID: " & rowId, vbExclamation)
                        Continue For
                    End If

                    Dim startDate As DateTime
                    If Not DateTime.TryParse(rawDateValue.ToString(), startDate) Then
                        MsgBox("Invalid date format for ID: " & rowId & vbCrLf & "Value: " & rawDateValue.ToString(), vbCritical)
                        Continue For
                    End If

                    Dim endDate As DateTime = DateTime.Now
                    Dim TotalHrs As Integer = CInt((endDate - startDate).TotalHours)
                    Dim dt As String = endDate.ToString("MM/dd/yyyy hh:mm tt")

                    ' SQL per-row with parameters
                    Dim sql As String = "UPDATE ReceivingSystem_MasterList_tb SET " &
                                    Pro2_Indicator & " = 1, " &
                                    Pro2_Status & " = 'Received', " &
                                    Pro2_Total_Hrs & " = @total, " &
                                    Pro2_RecDate & " = @dt, " &
                                    Pro2_Receiver & " = @rec " &
                                    "WHERE ID = @id"

                    Using cmd As New SqlCommand(sql, Dbconnection)
                        cmd.Parameters.AddWithValue("@total", TotalHrs)
                        cmd.Parameters.AddWithValue("@dt", dt)
                        cmd.Parameters.AddWithValue("@rec", User)
                        cmd.Parameters.AddWithValue("@id", rowId)

                        cmd.ExecuteNonQuery()
                        anyRowUpdated = True
                    End Using
                End If
            Next

            ConClose()

            If anyRowUpdated Then
                MsgBox("All documents have been successfully received.", MsgBoxStyle.Information)
                Project2_Form.CheckBox_RecAll.Checked = False
            Else
                MsgBox("No rows selected or all have invalid dates.", MsgBoxStyle.Information)
            End If

            ' Refresh based on trigger
            Select Case Project2_Trig
                Case 1
                    Show_Project2("Pro2_Finance_Indicator", "Pro2_Finance_Remarks")
                Case 2
                    Show_Project2("Pro2_Logistics_Indicator", "Pro2_Logistics_Remarks")
            End Select

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ConClose()
        End Try
    End Sub

    Dim Project2_TextQuery As String

    Sub Show_Project2_TextSearch(StatusColumn As String, FilterColumn As String, RemarksColumn As String)

        Dim SectionName As String = ""

        Try
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter
            'Dim query As String

            If Project2_Form.txtSearch.Text = "" Or Project2_Form.txtSearch.Text = "Type here..." Then
                '    query = "SELECT NMR, ProductionLotNumber, EQPDescription, TrackOutTime, ReedType, FORMAT(Qty, 'N0') as Qty, Description, LotCode 
                '                     FROM WIPM_Data_tb WHERE EQPDescription Like '%ANNEAL%' Order by TrackOutTime ASC"
                'Else
                '    query = "SELECT NMR, ProductionLotNumber, EQPDescription, TrackOutTime, ReedType, FORMAT(Qty, 'N0') as Qty, Description, LotCode 
                '           FROM WIPM_Data_tb 
                '           WHERE EQPDescription LIKE '%ANNEAL%' AND ProductionLotNumber LIKE @Search Order by TrackOutTime ASC"

                Select Case Project2_Categ_ID
                    Case 1 ' Warehouse

                        SectionName = "Warehouse"

                        Project2_TextQuery = "SELECT TOP 20 ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                   "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & "  " &
                                   "FROM ReceivingSystem_MasterList_tb " &
                                   "WHERE " & StatusColumn & " = 0 AND P1_Category = @section AND " &
                                   "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                   "ORDER BY P1_DateTime DESC"

                    Case 2 ' Spare Parts
                        SectionName = "Spare Parts"

                        Project2_TextQuery = "SELECT TOP 20 ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                    "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & "  " &
                                    "FROM ReceivingSystem_MasterList_tb " &
                                    "WHERE " & StatusColumn & " = 0 AND P1_Category = @section AND " &
                                    "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                    "ORDER BY P1_DateTime DESC"

                    Case 3 'All
                        Project2_TextQuery = "SELECT TOP 20 ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                   "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & "  " &
                                   "FROM ReceivingSystem_MasterList_tb " &
                                   "WHERE " & StatusColumn & " = 0 AND " &
                                   "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                   "ORDER BY P1_DateTime DESC"
                End Select

            Else

                Select Case Project2_Categ_ID
                    Case 1 ' Warehouse

                        SectionName = "Warehouse"


                        Project2_TextQuery = "SELECT TOP 20 ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                            "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & "  " &
                                            "FROM ReceivingSystem_MasterList_tb " &
                                            "WHERE " & StatusColumn & " = 0 AND " & FilterColumn & " LIKE @Search AND P1_Category = @section AND " &
                                            "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                            "ORDER BY P1_DateTime DESC"

                    Case 2 ' Spare Parts

                        SectionName = "Spare Parts"


                        Project2_TextQuery = "SELECT TOP 20 ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                            "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & "  " &
                                            "FROM ReceivingSystem_MasterList_tb " &
                                            "WHERE " & StatusColumn & " = 0 AND " & FilterColumn & " LIKE @Search AND P1_Category = @section AND " &
                                            "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                            "ORDER BY P1_DateTime DESC"

                    Case 3 'All

                        Project2_TextQuery = "SELECT TOP 20 ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                            "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & "  " &
                                            "FROM ReceivingSystem_MasterList_tb " &
                                            "WHERE " & StatusColumn & " = 0 AND " & FilterColumn & " LIKE @Search AND " &
                                            "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                            "ORDER BY P1_DateTime DESC"

                End Select

            End If

            adap = New SqlDataAdapter(Project2_TextQuery, Dbconnection)

            adap.SelectCommand.Parameters.AddWithValue("@section", SectionName)

            If Project2_Form.txtSearch.Text <> "" Then
                adap.SelectCommand.Parameters.AddWithValue("@Search", "%" & Project2_Form.txtSearch.Text & "%")
            End If

            ConOpen()
            adap.Fill(Data)
            ConClose()

            Project2_Form.DataGridView1.DataSource = Data

            ' Bold the header cells
            For Each column As DataGridViewColumn In Project2_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 9, FontStyle.Bold)
                column.HeaderCell.Style.ForeColor = Color.White
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 8)
            Next

            With Project2_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P1_DateTime").Visible = False
                .DataGridView1.Columns(StatusColumn).HeaderText = "Receive"
                .DataGridView1.Columns(StatusColumn).AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                '.DataGridView1.Columns("P1_DelType").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False

                .DataGridView1.Columns("P1_DateTime").ReadOnly = True
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"

                .DataGridView1.Columns("P1_DelType").ReadOnly = True
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery type"

                .DataGridView1.Columns("P1_Supplier").ReadOnly = True
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"

                .DataGridView1.Columns("P1_Category").ReadOnly = True
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"

                .DataGridView1.Columns("P1_Origin").ReadOnly = True
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"

                .DataGridView1.Columns("P1_DocPO").ReadOnly = True
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"

                .DataGridView1.Columns("P1_InvoiceNum").ReadOnly = True
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice #"

                .DataGridView1.Columns("P1_DRnum").ReadOnly = True
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR #"

                .DataGridView1.Columns("P1_PEZA").ReadOnly = True
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"

                .DataGridView1.Columns("P1_AWBBL").ReadOnly = True
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"

                .DataGridView1.Columns("P1_ReceiverEmail").ReadOnly = True
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver"

                .DataGridView1.Columns("P1_Remarks").ReadOnly = True
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Delivery Remarks"

                .DataGridView1.Columns(RemarksColumn).ReadOnly = True
                .DataGridView1.Columns(RemarksColumn).HeaderText = "Receiving Remarks"

                .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(RemarksColumn).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With


        Catch ex As Exception
            'MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Get_Project2_Supplier_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT SupplierName, Vendor FROM ReceivingSystem_Supplier_tb ORDER BY SupplierName ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("SupplierName").ToString() & " - " & Data.Tables(0).Rows(i)("Vendor").ToString()
                column.Add(fullName)

            Next

            Project2_Form.cboSupplier.AutoCompleteSource = AutoCompleteSource.CustomSource
            Project2_Form.cboSupplier.AutoCompleteCustomSource = column
            Project2_Form.cboSupplier.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    '-- by category

    Sub Show_Project2_byCategory(StatusColumn As String, RemarksColumn As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            'command.CommandText = "SELECT ID, P1_DateTime, " & StatusColumn & ", P1_DelType, P1_Supplier, P1_Category, P1_DocPO, P1_InvoiceNum, 
            '                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks " &
            '                  "FROM ReceivingSystem_MasterList_tb WHERE " & StatusColumn & " = 0 
            '                   AND 
            '                       (P3_Status_1 = 'Complete') OR 
            '                       (P3_Status_2 = 'Complete') OR 
            '                       (P3_Status_3 = 'Complete') 
            '                   ORDER BY P1_DateTime DESC"

            command.CommandText = "SELECT TOP 20 ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                    "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & "  " &
                                    "FROM ReceivingSystem_MasterList_tb " &
                                    "WHERE " & StatusColumn & " = 0 AND " &
                                    "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                    "ORDER BY P1_DateTime DESC"

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            Project2_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In Project2_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With Project2_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P1_DateTime").Visible = False
                .DataGridView1.Columns(StatusColumn).HeaderText = "Receive"
                .DataGridView1.Columns(StatusColumn).AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                '.DataGridView1.Columns("P1_DelType").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False

                .DataGridView1.Columns("P1_DateTime").ReadOnly = True
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"

                .DataGridView1.Columns("P1_DelType").ReadOnly = True
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery type"

                .DataGridView1.Columns("P1_Supplier").ReadOnly = True
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"

                .DataGridView1.Columns("P1_Category").ReadOnly = True
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"

                .DataGridView1.Columns("P1_Origin").ReadOnly = True
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"

                .DataGridView1.Columns("P1_DocPO").ReadOnly = True
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"

                .DataGridView1.Columns("P1_InvoiceNum").ReadOnly = True
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice #"

                .DataGridView1.Columns("P1_DRnum").ReadOnly = True
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR #"

                .DataGridView1.Columns("P1_PEZA").ReadOnly = True
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"

                .DataGridView1.Columns("P1_AWBBL").ReadOnly = True
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"

                .DataGridView1.Columns("P1_ReceiverEmail").ReadOnly = True
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver"

                .DataGridView1.Columns("P1_Remarks").ReadOnly = True
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Delivery Remarks"

                .DataGridView1.Columns(RemarksColumn).ReadOnly = True
                .DataGridView1.Columns(RemarksColumn).HeaderText = "Receiving Remarks"

                .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(RemarksColumn).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Show_Project2_DeptSearch_byCategory(StatusColumn As String, Suppl As String, RemarksColumn As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            'command.CommandText = "SELECT ID, P1_DateTime, " & StatusColumn & ", P1_DelType, P1_Supplier, P1_Category, P1_DocPO, P1_InvoiceNum, 
            '                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks " &
            '                  "FROM ReceivingSystem_MasterList_tb WHERE " & StatusColumn & " = 0 
            '                   AND 
            '                       (P3_Status_1 = 'Complete') OR 
            '                       (P3_Status_2 = 'Complete') OR 
            '                       (P3_Status_3 = 'Complete') 
            '                   ORDER BY P1_DateTime DESC"

            command.CommandText = "SELECT ID, " & StatusColumn & ", P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                    "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " & RemarksColumn & "  " &
                                    "FROM ReceivingSystem_MasterList_tb " &
                                    "WHERE " & StatusColumn & " = 0 AND " & Suppl & " LIKE @dept AND " &
                                    "(P3_Status_1 = 'Complete' OR P3_Status_2 = 'Complete' OR P3_Status_3 = 'Complete') " &
                                    "ORDER BY P1_DateTime DESC"

            command.Parameters.AddWithValue("@dept", "%" & Project2_Form.cboSupplier.Text & "%")

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            Project2_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In Project2_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With Project2_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P1_DateTime").Visible = False
                .DataGridView1.Columns(StatusColumn).HeaderText = "Receive"
                .DataGridView1.Columns(StatusColumn).AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                '.DataGridView1.Columns("P1_DelType").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False

                .DataGridView1.Columns("P1_DateTime").ReadOnly = True
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"

                .DataGridView1.Columns("P1_DelType").ReadOnly = True
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery type"

                .DataGridView1.Columns("P1_Supplier").ReadOnly = True
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"

                .DataGridView1.Columns("P1_Category").ReadOnly = True
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"

                .DataGridView1.Columns("P1_Origin").ReadOnly = True
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"

                .DataGridView1.Columns("P1_DocPO").ReadOnly = True
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"

                .DataGridView1.Columns("P1_InvoiceNum").ReadOnly = True
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice #"

                .DataGridView1.Columns("P1_DRnum").ReadOnly = True
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR #"

                .DataGridView1.Columns("P1_PEZA").ReadOnly = True
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"

                .DataGridView1.Columns("P1_AWBBL").ReadOnly = True
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"

                .DataGridView1.Columns("P1_ReceiverEmail").ReadOnly = True
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver"

                .DataGridView1.Columns("P1_Remarks").ReadOnly = True
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Delivery Remarks"

                .DataGridView1.Columns(RemarksColumn).ReadOnly = True
                .DataGridView1.Columns(RemarksColumn).HeaderText = "Receiving Remarks"

                .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(RemarksColumn).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

        End If

        ' Close connection
        ConClose()
    End Sub


    '=============================< Project2Receiving_Form Code >=========================
    Public Project2_ID As Integer
    Public Project2_RcvDate As String
    Sub Project2_Get_ID()
        Try
            ' Check if a row is selected in the DataGridView
            If Project2_Form.DataGridView1.SelectedCells.Count > 0 Then
                Dim selectedRowIndex As Integer = Project2_Form.DataGridView1.SelectedCells(0).RowIndex

                ' Ensure the row index is valid
                If selectedRowIndex >= 0 Then
                    ' Assuming "Title" is in column index 1 (adjust if needed)
                    Dim titleColumnIndex As Integer = 0
                    Dim selectedRow As DataGridViewRow = Project2_Form.DataGridView1.Rows(selectedRowIndex)

                    ' Get the title value from the specific column
                    Dim val As String = selectedRow.Cells(titleColumnIndex).Value?.ToString()

                    ' Ensure the value is not null or empty
                    If Not String.IsNullOrEmpty(val) Then
                        Dim command As New SqlCommand
                        Dim data As New DataTable
                        Dim adap As New SqlDataAdapter

                        ' Open the database connection
                        ConOpen()

                        ' Use parameterized query to prevent SQL Injection
                        Dim mydata As String = "SELECT * FROM ReceivingSystem_MasterList_tb WHERE ID = @id"
                        command.Connection = Dbconnection
                        command.CommandText = mydata
                        command.Parameters.AddWithValue("@id", val)
                        adap.SelectCommand = command

                        ' Fill the DataTable with query results
                        adap.Fill(data)

                        ' If there is a matching record, populate the fields
                        If data.Rows.Count > 0 Then

                            Project2_ID = data.Rows(0).Item("ID")
                            Project2_RcvDate = data.Rows(0).Item("P1_DateTime")

                            Console.WriteLine("Project 2 ID: " & Project2_ID)

                            Project2Receiving_Form.txtPO.Text = data.Rows(0).Item("P1_DocPO").ToString
                            Project2Receiving_Form.txtInv.Text = data.Rows(0).Item("P1_InvoiceNum").ToString
                            Project2Receiving_Form.txtDR.Text = data.Rows(0).Item("P1_DRnum").ToString

                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Close the database connection
            ConClose()
        End Try
    End Sub

    Sub Project2_Received(Pro2_RecDate As String, Pro2_Total_Hrs As String, Pro2_Status As String)
        Try
            ' Safely parse the starting date
            Dim startDate As DateTime
            If Not DateTime.TryParse(Project2_RcvDate, startDate) Then
                MsgBox("Failed to convert dt_Order_RecEmail to a valid DateTime." & vbCrLf & "Value: " & Project2_RcvDate, vbCritical)
                Exit Sub
            End If

            Dim endDate As DateTime = DateTime.Now
            Dim TotalHrs As Integer = CInt((endDate - startDate).TotalHours)

            Dim dt As String = endDate.ToString("MM/dd/yyyy hh:mm tt")

            Dim Status As String = "Received"

            Dim query As String = "UPDATE ReceivingSystem_MasterList_tb SET  " & Pro2_RecDate & " = @dt,  " & Pro2_Total_Hrs & " = @total,  " & Pro2_Status & " = @rcvd " &
                              "WHERE ID = @id"

            Using command As New SqlCommand(query, Dbconnection)
                command.Parameters.AddWithValue("@dt", dt)
                command.Parameters.AddWithValue("@total", TotalHrs)
                command.Parameters.AddWithValue("@rcvd", Status)
                command.Parameters.AddWithValue("@id", Project2_ID)

                ConOpen()
                command.ExecuteNonQuery()
            End Using

            Select Case Project2_Trig
                Case 1
                    Show_Project2("Pro2_Finance_Status", "Pro2_Finance_Remarks")
                Case 2
                    Show_Project2("Pro2_Logistics_Status", "Pro2_Logistics_Remarks")
            End Select

            Project2Receiving_Form.txtPO.Clear()
            Project2Receiving_Form.txtInv.Clear()
            Project2Receiving_Form.txtDR.Clear()

            Project2Receiving_Form.Close()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    '=============================< Project2RecRemarks_Form Code >=========================

    Sub Project2_AddRemarks(Pro2_Remarks As String)
        Try

            Dim Remrks As String = Project2RecRemarks_Form.txtRemarks.Text

            Dim query As String = "UPDATE ReceivingSystem_MasterList_tb SET  " & Pro2_Remarks & " = @remarks " &
                              "WHERE ID = @id"

            Using command As New SqlCommand(query, Dbconnection)
                command.Parameters.AddWithValue("@remarks", Remrks)
                command.Parameters.AddWithValue("@id", Project2_ID)

                ConOpen()
                command.ExecuteNonQuery()
            End Using

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        Finally

            If Not String.IsNullOrEmpty(Project2_Form.cboSupplier.Text) And String.IsNullOrEmpty(Project2_Form.txtSearch.Text) Then
                Select Case Project2_Trig
                    Case 1
                        Show_Project2_DeptSearch("Pro2_Finance_Indicator", "P1_Supplier", "Pro2_Finance_Remarks")
                    Case 2
                        Show_Project2_DeptSearch("Pro2_Logistics_Indicator", "P1_Supplier", "Pro2_Finance_Remarks")
                End Select

            ElseIf String.IsNullOrEmpty(Project2_Form.cboSupplier.Text) And Not String.IsNullOrEmpty(Project2_Form.txtSearch.Text) Then

                Select Case Project2_Trig
                    Case 1 ' 1 = Finance

                        Select Case Project2_Form.cboSearch.Text

                            Case "Invoice #"
                                Show_Project2_TextSearch("Pro2_Finance_Indicator", "P1_InvoiceNum", "Pro2_Finance_Remarks")
                            Case "DR #"
                                Show_Project2_TextSearch("Pro2_Finance_Indicator", "P1_DRnum", "Pro2_Finance_Remarks")
                            Case "AWB/BL"
                                Show_Project2_TextSearch("Pro2_Finance_Indicator", "P1_AWBBL", "Pro2_Finance_Remarks")

                        End Select

                    Case 2 ' 2 = Logistics

                        Select Case Project2_Form.cboSearch.Text

                            Case "Invoice #"
                                Show_Project2_TextSearch("Pro2_Logistics_Indicator", "P1_InvoiceNum", "Pro2_Logistics_Remarks")
                            Case "DR #"
                                Show_Project2_TextSearch("Pro2_Logistics_Indicator", "P1_DRnum", "Pro2_Logistics_Remarks")
                            Case "AWB/BL"
                                Show_Project2_TextSearch("Pro2_Logistics_Indicator", "P1_AWBBL", "Pro2_Logistics_Remarks")

                        End Select

                End Select

            Else
                Select Case Project2_Trig
                    Case 1
                        Show_Project2("Pro2_Finance_Indicator", "Pro2_Finance_Remarks")
                    Case 2
                        Show_Project2("Pro2_Logistics_Indicator", "Pro2_Logistics_Remarks")
                End Select
            End If

            Project2RecRemarks_Form.txtRemarks.Clear()

            Project2RecRemarks_Form.Close()

        End Try
    End Sub

    '=============================< Project2ReceivedDocs_Form Code >=========================

    Sub Show_Project2_RcvdDocs(StatusColumn As String, DocsStatus As String, RcvdDate As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            command.CommandText = "SELECT TOP 100 ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                               P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " &
                               "" & DocsStatus & ", " & RcvdDate & " " &
                              "FROM ReceivingSystem_MasterList_tb WHERE " & StatusColumn & " = 1 
                               ORDER BY " & RcvdDate & " DESC"

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            Project2ReceivedDocs_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In Project2ReceivedDocs_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With Project2ReceivedDocs_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                .DataGridView1.Columns("P1_DateTime").Visible = False
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery type"
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice #"
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR #"
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver"
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Remarks"

                .DataGridView1.Columns(DocsStatus).HeaderText = "Document Status"
                .DataGridView1.Columns(RcvdDate).HeaderText = "Received Date"



                .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Show_Project2_RcvdDocs_ByDate(StatusColumn As String, DocsStatus As String, RcvdDate As String, Receiver As String, RemarksColumn As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            Dim SectionName As String = ""

            Select Case Project2_RecDocsCateg_ID
                Case 1 ' Warehouse

                    SectionName = "Warehouse"

                    command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                               P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " &
                              "" & DocsStatus & ", " & RcvdDate & ", " & Receiver & ", " & RemarksColumn & "  " &
                             "FROM ReceivingSystem_MasterList_tb WHERE " & StatusColumn & " = 1 AND P1_Category = @section 
                               AND " & RcvdDate & "  BETWEEN @StartDate AND @EndDate 
                               ORDER BY " & RcvdDate & " DESC"

                Case 2 ' Spare Parts
                    SectionName = "Spare Parts"

                    command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                               P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " &
                                "" & DocsStatus & ", " & RcvdDate & ", " & Receiver & ", " & RemarksColumn & "  " &
                               "FROM ReceivingSystem_MasterList_tb WHERE " & StatusColumn & " = 1 AND P1_Category = @section 
                               AND " & RcvdDate & "  BETWEEN @StartDate AND @EndDate 
                               ORDER BY " & RcvdDate & " DESC"


                Case 3 ' all

                    command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                               P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " &
                              "" & DocsStatus & ", " & RcvdDate & ", " & Receiver & ", " & RemarksColumn & "  " &
                             "FROM ReceivingSystem_MasterList_tb WHERE " & StatusColumn & " = 1 
                               AND " & RcvdDate & "  BETWEEN @StartDate AND @EndDate 
                               ORDER BY " & RcvdDate & " DESC"

            End Select

            Dim startDate As DateTime = Project2ReceivedDocs_Form.dtpStartDate.Value.Date
            Dim endDate As DateTime = Project2ReceivedDocs_Form.dtpEndDate.Value.Date.AddDays(1)
            command.Parameters.AddWithValue("@StartDate", startDate)
            command.Parameters.AddWithValue("@EndDate", endDate)
            command.Parameters.AddWithValue("@section", SectionName)


            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            Project2ReceivedDocs_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In Project2ReceivedDocs_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With Project2ReceivedDocs_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                .DataGridView1.Columns("P1_DateTime").Visible = False
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery type"
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice #"
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR #"
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver"
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Delivery Remarks"

                .DataGridView1.Columns(DocsStatus).HeaderText = "Document Status"
                .DataGridView1.Columns(RcvdDate).HeaderText = "Received Date"
                .DataGridView1.Columns(Receiver).HeaderText = "Received By"
                .DataGridView1.Columns(RemarksColumn).HeaderText = "Receiving Remarks"


                .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(Receiver).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(RemarksColumn).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Show_Project2_RcvdDocs_TextSearch(StatusColumn As String, DocsStatus As String, RcvdDate As String, FilterColumn As String, Receiver As String, RemarksColumn As String)

        Dim SectionName As String = ""

        Try
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter
            Dim query As String = ""

            If Project2ReceivedDocs_Form.txtSearch.Text = "" Or Project2ReceivedDocs_Form.txtSearch.Text = "Type here..." Then


                Select Case Project2_RecDocsCateg_ID
                    Case 1 ' Warehouse

                        SectionName = "Warehouse"

                        query = "SELECT TOP 20 ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                               P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " &
                               "" & DocsStatus & ", " & RcvdDate & ", " & Receiver & "," & RemarksColumn & "  " &
                               "FROM ReceivingSystem_MasterList_tb " &
                               "WHERE " & StatusColumn & " = 1 AND P1_Category = @section ORDER BY " & RcvdDate & "  DESC"

                    Case 2 ' Spare Parts
                        SectionName = "Spare Parts"

                        query = "SELECT TOP 20 ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                               P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " &
                               "" & DocsStatus & ", " & RcvdDate & ", " & Receiver & "," & RemarksColumn & "  " &
                               "FROM ReceivingSystem_MasterList_tb " &
                               "WHERE " & StatusColumn & " = 1 AND P1_Category = @section ORDER BY " & RcvdDate & "  DESC"


                    Case 3 ' all

                        query = "SELECT TOP 20 ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                               P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " &
                               "" & DocsStatus & ", " & RcvdDate & ", " & Receiver & "," & RemarksColumn & "  " &
                               "FROM ReceivingSystem_MasterList_tb " &
                               "WHERE " & StatusColumn & " = 1 ORDER BY " & RcvdDate & "  DESC"

                End Select

            Else

                Select Case Project2_Categ_ID
                    Case 1 ' Warehouse

                        SectionName = "Warehouse"

                        query = "SELECT TOP 20 ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                               P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " &
                               "" & DocsStatus & ", " & RcvdDate & ", " & Receiver & "," & RemarksColumn & "  " &
                              "FROM ReceivingSystem_MasterList_tb 
                              WHERE " & StatusColumn & " = 1 AND " & FilterColumn & " LIKE @Search AND P1_Category = @section 
                              ORDER BY " & RcvdDate & " DESC"

                    Case 2 ' Spare Parts
                        SectionName = "Spare Parts"

                        query = "SELECT TOP 20 ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                               P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " &
                               "" & DocsStatus & ", " & RcvdDate & ", " & Receiver & "," & RemarksColumn & "  " &
                              "FROM ReceivingSystem_MasterList_tb 
                              WHERE " & StatusColumn & " = 1 AND " & FilterColumn & " LIKE @Search AND P1_Category = @section 
                              ORDER BY " & RcvdDate & " DESC"

                    Case 3 ' all

                        query = "SELECT TOP 20 ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                               P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks, " &
                               "" & DocsStatus & ", " & RcvdDate & ", " & Receiver & "," & RemarksColumn & "  " &
                              "FROM ReceivingSystem_MasterList_tb 
                              WHERE " & StatusColumn & " = 1 AND " & FilterColumn & " LIKE @Search 
                              ORDER BY " & RcvdDate & " DESC"

                End Select


            End If

            adap = New SqlDataAdapter(query, Dbconnection)

            adap.SelectCommand.Parameters.AddWithValue("@section", SectionName)

            If Project2ReceivedDocs_Form.txtSearch.Text <> "" Then
                adap.SelectCommand.Parameters.AddWithValue("@Search", "%" & Project2ReceivedDocs_Form.txtSearch.Text & "%")
            End If

            ConOpen()
            adap.Fill(Data)
            ConClose()

            Project2ReceivedDocs_Form.DataGridView1.DataSource = Data

            ' Bold the header cells
            For Each column As DataGridViewColumn In Project2ReceivedDocs_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 9, FontStyle.Bold)
                column.HeaderCell.Style.ForeColor = Color.White
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 8)
            Next

            With Project2ReceivedDocs_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                .DataGridView1.Columns("P1_DateTime").Visible = False
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery type"
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice #"
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR #"
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver"
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Delivery Remarks"

                .DataGridView1.Columns(DocsStatus).HeaderText = "Document Status"
                .DataGridView1.Columns(RcvdDate).HeaderText = "Received Date"
                .DataGridView1.Columns(Receiver).HeaderText = "Received By"
                .DataGridView1.Columns(RemarksColumn).HeaderText = "Receiving Remarks"



                .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(Receiver).DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns(RemarksColumn).DefaultCellStyle.WrapMode = DataGridViewTriState.True

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With


        Catch ex As Exception
            'MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    '=============================< NoPO_Form Code >=========================
    Sub Show_NoPO()
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection


            Dim SectionName As String = ""

            Select Case NoPO_Categ_ID
                Case 1 ' Warehouse

                    SectionName = "Warehouse"

                    command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                         P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks 
                         FROM ReceivingSystem_MasterList_tb 
                         WHERE P1_DocPO IS NULL OR LTRIM(RTRIM(P1_DocPO)) = '' AND P1_Category = @section"

                Case 2 ' Spare Parts
                    SectionName = "Spare Parts"

                    command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks 
                                   FROM ReceivingSystem_MasterList_tb 
                                   WHERE P1_DocPO IS NULL OR LTRIM(RTRIM(P1_DocPO)) = '' AND P1_Category = @section"

                Case 3 ' all

                    command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks 
                                   FROM ReceivingSystem_MasterList_tb 
                                   WHERE P1_DocPO IS NULL OR LTRIM(RTRIM(P1_DocPO)) = ''"

            End Select

            command.Parameters.AddWithValue("@section", SectionName)

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            NoPO_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In NoPO_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With NoPO_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P1_DateTime").Visible = False
                '.DataGridView1.Columns("P1_DelType").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery type"
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice #"
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR #"
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver"
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Remarks"

                .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Show_NoPO_withLIM()
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection


            Dim SectionName As String = ""

            Select Case NoPO_Categ_ID
                Case 1 ' Warehouse

                    SectionName = "Warehouse"

                    command.CommandText = "SELECT TOP 50 ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                         P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks 
                         FROM ReceivingSystem_MasterList_tb 
                         WHERE P1_DocPO IS NULL OR LTRIM(RTRIM(P1_DocPO)) = '' AND P1_Category = @section"

                Case 2 ' Spare Parts
                    SectionName = "Spare Parts"

                    command.CommandText = "SELECT TOP 50 ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks 
                                   FROM ReceivingSystem_MasterList_tb 
                                   WHERE P1_DocPO IS NULL OR LTRIM(RTRIM(P1_DocPO)) = '' AND P1_Category = @section"

                Case 3 ' all

                    command.CommandText = "SELECT TOP 50 ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, 
                                   P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, P1_Remarks 
                                   FROM ReceivingSystem_MasterList_tb 
                                   WHERE P1_DocPO IS NULL OR LTRIM(RTRIM(P1_DocPO)) = ''"

            End Select

            command.Parameters.AddWithValue("@section", SectionName)

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            NoPO_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In NoPO_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With NoPO_Form

                ' Rename column headers
                .DataGridView1.Columns("ID").Visible = False
                '.DataGridView1.Columns("P1_DateTime").Visible = False
                '.DataGridView1.Columns("P1_DelType").Visible = False
                '.DataGridView1.Columns("P2_Status").Visible = False
                .DataGridView1.Columns("P1_DateTime").HeaderText = "Rcv. Date"
                .DataGridView1.Columns("P1_DelType").HeaderText = "Delivery type"
                .DataGridView1.Columns("P1_Supplier").HeaderText = "Supplier"
                .DataGridView1.Columns("P1_Category").HeaderText = "Category"
                .DataGridView1.Columns("P1_Origin").HeaderText = "Origin"
                .DataGridView1.Columns("P1_DocPO").HeaderText = "Document P.O"
                .DataGridView1.Columns("P1_InvoiceNum").HeaderText = "Invoice #"
                .DataGridView1.Columns("P1_DRnum").HeaderText = "DR #"
                .DataGridView1.Columns("P1_PEZA").HeaderText = "PEZA"
                .DataGridView1.Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .DataGridView1.Columns("P1_ReceiverEmail").HeaderText = "Receiver"
                .DataGridView1.Columns("P1_Remarks").HeaderText = "Remarks"

                .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

                .DataGridView1.Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .DataGridView1.Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

        End If

        ' Close connection
        ConClose()
    End Sub

    '=============================< NoPO_Insert_Form Code >=========================

    Public NoPurchase_Order_ID As Integer
    Sub NoPO_ID()
        Try
            ' Check if a row is selected in the DataGridView
            If NoPO_Form.DataGridView1.SelectedCells.Count > 0 Then
                Dim selectedRowIndex As Integer = NoPO_Form.DataGridView1.SelectedCells(0).RowIndex

                ' Ensure the row index is valid
                If selectedRowIndex >= 0 Then
                    ' Assuming "Title" is in column index 1 (adjust if needed)
                    Dim titleColumnIndex As Integer = 0
                    Dim selectedRow As DataGridViewRow = NoPO_Form.DataGridView1.Rows(selectedRowIndex)

                    ' Get the title value from the specific column
                    Dim val As String = selectedRow.Cells(titleColumnIndex).Value?.ToString()

                    ' Ensure the value is not null or empty
                    If Not String.IsNullOrEmpty(val) Then
                        Dim command As New SqlCommand
                        Dim data As New DataTable
                        Dim adap As New SqlDataAdapter

                        ' Open the database connection
                        ConOpen()

                        ' Use parameterized query to prevent SQL Injection
                        Dim mydata As String = "SELECT * FROM ReceivingSystem_MasterList_tb WHERE ID = @id"
                        command.Connection = Dbconnection
                        command.CommandText = mydata
                        command.Parameters.AddWithValue("@id", val)
                        adap.SelectCommand = command

                        ' Fill the DataTable with query results
                        adap.Fill(data)

                        ' If there is a matching record, populate the fields
                        If data.Rows.Count > 0 Then

                            NoPurchase_Order_ID = data.Rows(0).Item("ID")

                            Console.WriteLine("No Purchase Order ID: " & NoPurchase_Order_ID)

                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Close the database connection
            ConClose()
        End Try
    End Sub

    Sub UpdateData_Without_PO()
        Try

            Dim PO As String = NoPO_Insert_Form.txtPOnum.Text

            Dim query As String = "UPDATE ReceivingSystem_MasterList_tb SET P1_DocPO = @POnum WHERE ID = @id"

            Using command As New SqlCommand(query, Dbconnection)

                command.Parameters.AddWithValue("@POnum", PO)
                command.Parameters.AddWithValue("@id", NoPurchase_Order_ID)

                ConOpen()
                command.ExecuteNonQuery()
            End Using

            ConClose()

            NoPO_Insert_Form.txtPOnum.Clear()

            NoPO_Insert_Form.Close()

            Show_NoPO()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub


    '=============================< AddUser_Form Code >=========================

    Sub Check_UserName_Duplicate()
        Dim Username As String = AddUser_Form.txtLFEmail.Text

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter
            'SQLDbconnection.Open()
            ConOpen()

            ' Define the SQL query with a parameter placeholder
            MyData = "SELECT * From ReceivingSystem_User_tb WHERE Email LIKE @USERnm"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData

            ' Add the parameter value with wildcard characters
            cmd.Parameters.AddWithValue("@USERnm", "%" & Username & "%")

            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then
                MsgBox("This person is already have an account!", MsgBoxStyle.Critical)

                AddUser_Form.txtFirstName.Clear()
                AddUser_Form.txtLastName.Clear()
                AddUser_Form.txtLFEmail.Clear()
                AddUser_Form.txtManagersEmail.Clear()
                AddUser_Form.cboDepartments.Text = Nothing

            Else

                Dim Init_Email As String = "littelfuse.com" ' it's better to make this lowercase for case-insensitive comparison
                If Not AddUser_Form.txtLFEmail.Text.ToLower().Contains(Init_Email.ToLower()) Then
                    MessageBox.Show("Kindly provide a valid Littelfuse email address for the user." &
                                    vbNewLine & vbNewLine &
                                    "Example: SampleName@littelfuse.com", "Invalid email address", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    AddUser_Form.txtLFEmail.Clear()
                    AddUser_Form.txtLFEmail.Focus()

                ElseIf Not AddUser_Form.txtManagersEmail.Text.ToLower().Contains(Init_Email.ToLower()) Then
                    MessageBox.Show("Kindly provide a valid Littelfuse email address for the manager." &
                                    vbNewLine & vbNewLine &
                                    "Example: SampleName@littelfuse.com", "Invalid email address", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    AddUser_Form.txtManagersEmail.Clear()
                    AddUser_Form.txtManagersEmail.Focus()

                Else
                    Save_NewUser()
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            'SQLDbconnection.Close()
            ConClose()
        End Try
    End Sub

    Sub Save_NewUser()
        Dim mycommand As String

        Dim Fname As String = AddUser_Form.txtFirstName.Text
        Fname = Fname.Trim()

        Dim Lname As String = AddUser_Form.txtLastName.Text
        Lname = Lname.Trim

        Dim LFEmail As String = AddUser_Form.txtLFEmail.Text
        LFEmail = LFEmail.Trim

        Dim Managers_Email As String = AddUser_Form.txtManagersEmail.Text
        Managers_Email = Managers_Email.Trim

        Dim Dept As String = AddUser_Form.cboDepartments.Text

        Dim cleanedEmail As String = LFEmail.Replace("@littelfuse.com", "").Replace("@Littelfuse.com", "")

        Dim Uname As String = cleanedEmail
        Dim AccessLVL As String = "User"

        Try

            ConOpen()
            mycommand = "INSERT INTO [ReceivingSystem_User_tb] ([Username],[Firstname], [Lastname], [Email], [Section], 
                         [AccessLevel], [Department], [ManagersEmail]) 
                         VALUES (@Uname, @Fname, @Lname, @LFemail, @sec, @Acclvl, @Dep, @ManEmail)"
            Using command As New SqlCommand(mycommand, Dbconnection)
                command.Parameters.AddWithValue("@Uname", Uname)
                command.Parameters.AddWithValue("@Fname", Fname)
                command.Parameters.AddWithValue("@Lname", Lname)
                command.Parameters.AddWithValue("@LFemail", LFEmail)
                command.Parameters.AddWithValue("@sec", AccessLVL)
                command.Parameters.AddWithValue("@Acclvl", AccessLVL)
                command.Parameters.AddWithValue("@Dep", Dept)
                command.Parameters.AddWithValue("@ManEmail", Managers_Email)
                command.ExecuteNonQuery()
            End Using

            ConClose()

            MsgBox("User added successfully.")

            AddUser_Form.txtFirstName.Clear()
            AddUser_Form.txtLastName.Clear()
            AddUser_Form.txtLFEmail.Clear()
            AddUser_Form.txtManagersEmail.Clear()
            AddUser_Form.cboDepartments.Text = Nothing

            Show_TeamMember()

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        End Try

    End Sub

    Sub Get_Deparment_AddUser()
        Try

            ConOpen()

            Dim df As String = "SELECT Department FROM ReceivingSystem_DeptList_tb ORDER BY Department ASC"
            Dim cmd As New SqlCommand(df, Dbconnection)
            Dim dr As SqlDataReader = cmd.ExecuteReader()

            AddUser_Form.cboDepartments.Items.Clear() ' Optional: clear existing items

            While dr.Read
                Dim dept As String = dr("Department").ToString()

                AddUser_Form.cboDepartments.Items.Add(dept)
            End While

            ConClose()

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)

        End Try
    End Sub

    Public AddUser_Department As String
    Sub Get_Name_Suggestion_AddUser()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Firstname, Lastname FROM ReceivingSystem_User_tb ORDER BY Firstname ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Firstname").ToString() & " " & Data.Tables(0).Rows(i)("Lastname").ToString()
                column.Add(fullName)

            Next

            AddUser_Form.txtSearch.AutoCompleteSource = AutoCompleteSource.CustomSource
            AddUser_Form.txtSearch.AutoCompleteCustomSource = column
            AddUser_Form.txtSearch.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Get_Department_AddUser()
        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            ' Match where Firstname + ' ' + Lastname = textbox value
            MyData = "SELECT * FROM ReceivingSystem_User_tb 
                   WHERE (RTRIM(LTRIM(Firstname)) + ' ' + RTRIM(LTRIM(Lastname))) = @FullName"

            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            cmd.Parameters.AddWithValue("@FullName", AddUser_Form.txtSearch.Text.Trim())

            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then

                AddUser_Department = Data.Rows(0).Item("Department").ToString()

                Console.WriteLine("Department: " & AddUser_Department)
                AddUser_Form.txtSearch.Focus()

                Show_TeamMember()

            Else
                MsgBox("Inbound Delivery Online System has no record of the receiver’s name." & vbNewLine &
                "Please contact the system administrator to register the receiver's details.", MsgBoxStyle.Critical)
            End If

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Show_TeamMember()
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection


            command.CommandText = "SELECT Firstname, Lastname, Department, ManagersEmail
                                   FROM ReceivingSystem_User_tb 
                                   WHERE Department LIKE @dept"

            command.Parameters.AddWithValue("@dept", "%" & AddUser_Department & "%")

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            AddUser_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In AddUser_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
            Next

            With AddUser_Form
                .DataGridView1.Columns("Firstname").HeaderText = "First Name"
                .DataGridView1.Columns("Lastname").HeaderText = "Last Name"
                .DataGridView1.Columns("Department").HeaderText = "Department"
                .DataGridView1.Columns("ManagersEmail").HeaderText = "Managers Email"

                ' Style alternating row colors
                .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
                .DataGridView1.EnableHeadersVisualStyles = False
                .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen

            End With

            For Each col As DataGridViewColumn In AddUser_Form.DataGridView1.Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next

        End If

        ' Close connection
        ConClose()
    End Sub

    '=============================< AddSupplier_Form Code >=========================
    Sub Save_NewSupplier()
        Dim mycommand As String

        Dim Vendor As Integer
        If String.IsNullOrEmpty(AddSupplier_Form.txtVcode.Text) Then
            Vendor = 0
        Else
            Vendor = CInt(AddSupplier_Form.txtVcode.Text)
        End If

        Dim Supplier As String = AddSupplier_Form.txtSupplierName.Text

        Supplier = Supplier.Trim

        Try

            ConOpen()
            mycommand = "INSERT INTO [ReceivingSystem_Supplier_tb] ([Vendor],[SupplierName]) 
                         VALUES (@Vcode, @Sname)"
            Using command As New SqlCommand(mycommand, Dbconnection)
                command.Parameters.AddWithValue("@Vcode", Vendor)
                command.Parameters.AddWithValue("@Sname", Supplier)

                command.ExecuteNonQuery()
            End Using

            ConClose()

            MsgBox("Supplier added successfully.")

            AddSupplier_Form.txtVcode.Clear()
            AddSupplier_Form.txtSupplierName.Clear()

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        End Try

    End Sub



    '=============================< EditPhaseOneView_Form Code >=========================

    Public Delete_ID As String

    Public Edit_ID As String
    Public Edit_P1_DelType As String
    Public Edit_P1_Supplier As String
    Public Edit_P1_Category As String
    Public Edit_P1_Origin As String
    Public Edit_P1_DocPO As String
    Public Edit_P1_InvoiceNum As String
    Public Edit_P1_DRnum As String
    Public Edit_P1_PEZA As String
    Public Edit_P1_AWBBL As String
    Public Edit_P1_ReceiverEmail As String
    Public Edit_Department As String
    Public Edit_P1_ReceivedBy As String
    Public Edit_P1_EnteredBy As String
    Public Edit_P1_Remarks As String

    Sub Edit_Data_Show()
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection
            command.CommandText = "SELECT TOP 50 ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                  "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, Department, P1_ReceivedBy, P1_EnteredBy, P1_Remarks " &
                                  "FROM ReceivingSystem_MasterList_tb " &
                                  "ORDER BY P1_DateTime DESC"

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            With EditPhaseOneView_Form.DataGridView1
                .DataSource = table

                ' Prevent adding duplicate Edit column
                If .Columns("EditButton") Is Nothing Then
                    Dim editColumn As New DataGridViewButtonColumn()
                    editColumn.Name = "EditButton"
                    editColumn.HeaderText = "Edit"
                    editColumn.Text = "Edit"
                    editColumn.UseColumnTextForButtonValue = True
                    .Columns.Add(editColumn)
                End If

                ' Prevent adding duplicate Edit column
                If .Columns("DeleteButton") Is Nothing Then
                    Dim deleteColumn As New DataGridViewButtonColumn()
                    deleteColumn.Name = "DeleteButton"
                    deleteColumn.HeaderText = "Delete"
                    deleteColumn.Text = "Delete"
                    deleteColumn.UseColumnTextForButtonValue = True
                    .Columns.Add(deleteColumn)
                End If

                ' Format DataGridView
                For Each column As DataGridViewColumn In .Columns
                    column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
                Next

                ' Rename column headers
                .Columns("ID").Visible = False
                .Columns("P1_DateTime").HeaderText = "Rcv. Date"
                .Columns("P1_DelType").HeaderText = "Delivery Type"
                .Columns("P1_Supplier").HeaderText = "Supplier"
                .Columns("P1_Category").HeaderText = "Category"
                .Columns("P1_Origin").HeaderText = "Origin"
                .Columns("P1_DocPO").HeaderText = "Document P.O"
                .Columns("P1_InvoiceNum").HeaderText = "Invoice Number"
                .Columns("P1_DRnum").HeaderText = "DR Number"
                .Columns("P1_PEZA").HeaderText = "PEZA"
                .Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .Columns("P1_ReceiverEmail").HeaderText = "Receiver or User"
                .Columns("Department").Visible = False
                .Columns("P1_ReceivedBy").HeaderText = "WHS-Rcvd By"
                .Columns("P1_EnteredBy").HeaderText = "Entered By"
                .Columns("P1_Remarks").HeaderText = "Remarks"

                .Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Columns("P1_ReceiverEmail").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Columns("P1_ReceivedBy").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Columns("P1_EnteredBy").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True

                ' Style alternating row colors
                .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DefaultCellStyle.SelectionForeColor = Color.White
                .EnableHeadersVisualStyles = False
                .ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen
            End With
        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Edit_Data_Show_BySupplier()
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection
            command.CommandText = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                                  "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, Department, P1_ReceivedBy, P1_EnteredBy, P1_Remarks " &
                                  "FROM ReceivingSystem_MasterList_tb WHERE P1_Supplier LIKE @dept " &
                                  "ORDER BY P1_DateTime DESC"

            command.Parameters.AddWithValue("@dept", "%" & EditPhaseOneView_Form.cboSupplier.Text & "%")

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            With EditPhaseOneView_Form.DataGridView1
                .DataSource = table

                ' Prevent adding duplicate Edit column
                If .Columns("EditButton") Is Nothing Then
                    Dim editColumn As New DataGridViewButtonColumn()
                    editColumn.Name = "EditButton"
                    editColumn.HeaderText = "Edit"
                    editColumn.Text = "Edit"
                    editColumn.UseColumnTextForButtonValue = True
                    .Columns.Add(editColumn)
                End If

                ' Prevent adding duplicate Edit column
                If .Columns("DeleteButton") Is Nothing Then
                    Dim deleteColumn As New DataGridViewButtonColumn()
                    deleteColumn.Name = "DeleteButton"
                    deleteColumn.HeaderText = "Delete"
                    deleteColumn.Text = "Delete"
                    deleteColumn.UseColumnTextForButtonValue = True
                    .Columns.Add(deleteColumn)
                End If

                ' Format DataGridView
                For Each column As DataGridViewColumn In .Columns
                    column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
                Next

                ' Rename column headers
                .Columns("ID").Visible = False
                .Columns("P1_DateTime").HeaderText = "Rcv. Date"
                .Columns("P1_DelType").HeaderText = "Delivery Type"
                .Columns("P1_Supplier").HeaderText = "Supplier"
                .Columns("P1_Category").HeaderText = "Category"
                .Columns("P1_Origin").HeaderText = "Origin"
                .Columns("P1_DocPO").HeaderText = "Document P.O"
                .Columns("P1_InvoiceNum").HeaderText = "Invoice Number"
                .Columns("P1_DRnum").HeaderText = "DR Number"
                .Columns("P1_PEZA").HeaderText = "PEZA"
                .Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .Columns("P1_ReceiverEmail").HeaderText = "Receiver or User"
                .Columns("Department").Visible = False
                .Columns("P1_ReceivedBy").HeaderText = "WHS-Rcvd By"
                .Columns("P1_EnteredBy").HeaderText = "Entered By"
                .Columns("P1_Remarks").HeaderText = "Remarks"

                .Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Columns("P1_ReceiverEmail").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Columns("P1_ReceivedBy").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Columns("P1_EnteredBy").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True

                ' Style alternating row colors
                .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DefaultCellStyle.SelectionForeColor = Color.White
                .EnableHeadersVisualStyles = False
                .ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen
            End With
        End If

        ' Close connection
        ConClose()
    End Sub

    Dim query_Edit_Data_Show_TextSearch As String

    Sub Edit_Data_Show_TextSearch(FilterColumn As String)
        Try
            Dim Data As New DataTable
            Dim adap As SqlDataAdapter
            Dim query As String

            ' Build query
            If String.IsNullOrEmpty(EditPhaseOneView_Form.txtSearch.Text) Then
                query = "SELECT TOP 100 ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, P1_InvoiceNum, " &
                        "P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, Department, P1_ReceivedBy, P1_EnteredBy, P1_Remarks " &
                        "FROM ReceivingSystem_MasterList_tb " &
                        "ORDER BY P1_DateTime DESC"
            Else
                query = "SELECT ID, P1_DateTime, P1_DelType, P1_Supplier, P1_Category, P1_Origin, P1_DocPO, " &
                        "P1_InvoiceNum, P1_DRnum, P1_PEZA, P1_AWBBL, P1_ReceiverEmail, Department, " &
                        "P1_ReceivedBy, P1_EnteredBy, P1_Remarks " &
                        "FROM ReceivingSystem_MasterList_tb " &
                        "WHERE " & FilterColumn & " LIKE @Search " &
                        "ORDER BY P1_DateTime DESC"
            End If

            adap = New SqlDataAdapter(query, Dbconnection)

            ' Add parameter only if needed
            If Not (EditPhaseOneView_Form.txtSearch.Text = "" OrElse EditPhaseOneView_Form.txtSearch.Text = "Type here...") Then
                adap.SelectCommand.Parameters.AddWithValue("@Search", "%" & EditPhaseOneView_Form.txtSearch.Text & "%")
            End If

            ConOpen()
            adap.Fill(Data)
            ConClose()

            ' Bind to DataGridView
            With EditPhaseOneView_Form.DataGridView1
                .DataSource = Data

                ' Add Edit button column if missing
                If Not .Columns.Contains("EditButton") Then
                    Dim editColumn As New DataGridViewButtonColumn()
                    editColumn.Name = "EditButton"
                    editColumn.HeaderText = "Edit"
                    editColumn.Text = "Edit"
                    editColumn.UseColumnTextForButtonValue = True
                    .Columns.Add(editColumn)
                End If

                ' Prevent adding duplicate Edit column
                If .Columns("DeleteButton") Is Nothing Then
                    Dim deleteColumn As New DataGridViewButtonColumn()
                    deleteColumn.Name = "DeleteButton"
                    deleteColumn.HeaderText = "Delete"
                    deleteColumn.Text = "Delete"
                    deleteColumn.UseColumnTextForButtonValue = True
                    .Columns.Add(deleteColumn)
                End If

                ' Format headers
                For Each column As DataGridViewColumn In .Columns
                    column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 9)
                Next

                ' Rename column headers
                .Columns("ID").Visible = False
                .Columns("P1_DateTime").HeaderText = "Rcv. Date"
                .Columns("P1_DelType").HeaderText = "Delivery Type"
                .Columns("P1_Supplier").HeaderText = "Supplier"
                .Columns("P1_Category").HeaderText = "Category"
                .Columns("P1_Origin").HeaderText = "Origin"
                .Columns("P1_DocPO").HeaderText = "Document P.O"
                .Columns("P1_InvoiceNum").HeaderText = "Invoice Number"
                .Columns("P1_DRnum").HeaderText = "DR Number"
                .Columns("P1_PEZA").HeaderText = "PEZA"
                .Columns("P1_AWBBL").HeaderText = "AWB/BL"
                .Columns("P1_ReceiverEmail").HeaderText = "Receiver or User"
                .Columns("Department").Visible = False
                .Columns("P1_ReceivedBy").HeaderText = "WHS-Rcvd By"
                .Columns("P1_EnteredBy").HeaderText = "Entered By"
                .Columns("P1_Remarks").HeaderText = "Remarks"

                .Columns("P1_Supplier").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Columns("P1_ReceiverEmail").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Columns("P1_ReceivedBy").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Columns("P1_EnteredBy").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .Columns("P1_Remarks").DefaultCellStyle.WrapMode = DataGridViewTriState.True

                ' Style alternating rows
                .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
                .DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen
                .DefaultCellStyle.SelectionForeColor = Color.White
                .EnableHeadersVisualStyles = False
                .ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen
            End With

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub


    Sub Get_Edit_P1_View_Supplier_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT SupplierName, Vendor FROM ReceivingSystem_Supplier_tb ORDER BY SupplierName ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("SupplierName").ToString() & " - " & Data.Tables(0).Rows(i)("Vendor").ToString()
                column.Add(fullName)

            Next

            EditPhaseOneView_Form.cboSupplier.AutoCompleteSource = AutoCompleteSource.CustomSource
            EditPhaseOneView_Form.cboSupplier.AutoCompleteCustomSource = column
            EditPhaseOneView_Form.cboSupplier.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub DeletePhaseOne_DataEntry()
        Try
            Dim query As String = "DELETE FROM ReceivingSystem_MasterList_tb WHERE ID = @id"

            Using command As New SqlCommand(query, Dbconnection)
                command.Parameters.Add("@id", SqlDbType.Int).Value = Delete_ID

                ConOpen()
                command.ExecuteNonQuery()
            End Using

            MsgBox("The delivery data entry has been deleted successfully.", MsgBoxStyle.Information)

            EditPhaseOneView_Form.btnReload.PerformClick()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)

        Finally
            ConClose()
        End Try
    End Sub


    '=============================< EditPhaseOne_Form Code >=========================

    Sub Get_EditData_Supplier_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT SupplierName, Vendor FROM ReceivingSystem_Supplier_tb ORDER BY SupplierName ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("SupplierName").ToString() & " - " & Data.Tables(0).Rows(i)("Vendor").ToString()
                column.Add(fullName)

            Next

            EditPhaseOne_Form.cboSupplier.AutoCompleteSource = AutoCompleteSource.CustomSource
            EditPhaseOne_Form.cboSupplier.AutoCompleteCustomSource = column
            EditPhaseOne_Form.cboSupplier.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Get_EditData_Email_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Firstname, Lastname FROM ReceivingSystem_User_tb ORDER BY Firstname ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Firstname").ToString() & " " & Data.Tables(0).Rows(i)("Lastname").ToString()
                column.Add(fullName)

            Next

            EditPhaseOne_Form.txtRecEmail.AutoCompleteSource = AutoCompleteSource.CustomSource
            EditPhaseOne_Form.txtRecEmail.AutoCompleteCustomSource = column
            EditPhaseOne_Form.txtRecEmail.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub geDept_EditPhaseOne_Form()
        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            ' Match where Firstname + ' ' + Lastname = textbox value
            MyData = "SELECT * FROM ReceivingSystem_User_tb 
                      WHERE (RTRIM(LTRIM(Firstname)) + ' ' + RTRIM(LTRIM(Lastname))) = @FullName"

            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            cmd.Parameters.AddWithValue("@FullName", EditPhaseOne_Form.txtRecEmail.Text.Trim())

            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then

                EditPhaseOne_Form.txtDepartment.Text = Data.Rows(0).Item("Department").ToString()

            Else
                MsgBox("Inbound Delivery Online System has no record of the receiver’s name." & vbNewLine &
                   "Please contact the system administrator to register the receiver's details.", MsgBoxStyle.Critical)
            End If

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub EditPhaseOne_Edit_done()
        Try

            Dim DelType As String = EditPhaseOne_Form.cboDeliveryType.Text
            Dim Supplier As String = EditPhaseOne_Form.cboSupplier.Text
            Dim Category As String = EditPhaseOne_Form.cboCategory.Text
            Dim Origin As String = EditPhaseOne_Form.cboOrigin.Text
            Dim DocPO As String = EditPhaseOne_Form.txtDocPO.Text
            Dim InvoiceNum As String = EditPhaseOne_Form.txtInvoiceNum.Text
            Dim DRnum As String = EditPhaseOne_Form.txtDRnumber.Text
            Dim PEZA As String = EditPhaseOne_Form.txtPEZA.Text
            Dim AWBBL As String = EditPhaseOne_Form.txtAWB.Text
            Dim ReceiverEmail As String = EditPhaseOne_Form.txtRecEmail.Text
            Dim Department As String = EditPhaseOne_Form.txtDepartment.Text
            Dim ReceivedBy As String = EditPhaseOne_Form.txtReceivedBy.Text
            Dim EnteredBy As String = EditPhaseOne_Form.txtEnteredBy.Text
            Dim Remarks As String = EditPhaseOne_Form.txtRemarks.Text

            Dim query As String = "UPDATE ReceivingSystem_MasterList_tb SET P1_DelType = @del, P1_Supplier = @supplr, 
                                   P1_Category = @categ, P1_Origin = @orig, P1_DocPO = @ponum, P1_InvoiceNum = @inv,  " &
                                  "P1_DRnum = @dr, P1_PEZA = @peza, P1_AWBBL = @awb,  P1_ReceiverEmail = @recEmail, " &
                                  "Department = @dept, P1_ReceivedBy = @recBy, P1_EnteredBy = @enter,  P1_Remarks = @rem " &
                                  "WHERE ID = @id"

            Using command As New SqlCommand(query, Dbconnection)
                command.Parameters.AddWithValue("@del", DelType)
                command.Parameters.AddWithValue("@supplr", Supplier)
                command.Parameters.AddWithValue("@categ", Category)
                command.Parameters.AddWithValue("@orig", Origin)
                command.Parameters.AddWithValue("@ponum", DocPO)
                command.Parameters.AddWithValue("@inv", InvoiceNum)
                command.Parameters.AddWithValue("@dr", DRnum)
                command.Parameters.AddWithValue("@peza", PEZA)
                command.Parameters.AddWithValue("@awb", AWBBL)
                command.Parameters.AddWithValue("@recEmail", ReceiverEmail)
                command.Parameters.AddWithValue("@dept", Department)
                command.Parameters.AddWithValue("@recBy", ReceivedBy)
                command.Parameters.AddWithValue("@enter", EnteredBy)
                command.Parameters.AddWithValue("@rem", Remarks)
                command.Parameters.AddWithValue("@id", Edit_ID)

                ConOpen()
                command.ExecuteNonQuery()
            End Using

            MsgBox("Update complete.", MsgBoxStyle.Information)

            EditPhaseOneView_Form.btnReload.PerformClick()

            EditPhaseOne_Form.btnCancel.PerformClick()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    Sub EditPhaseOne_Check_Invoice()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            MyData = "SELECT * From ReceivingSystem_MasterList_tb WHERE P1_InvoiceNum = '" & EditPhaseOne_Form.txtInvoiceNum.Text & "'"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then

                Dim result As DialogResult
                result = MessageBox.Show("Invoice entry already exists." & vbNewLine &
                                         "Invoive: " & EditPhaseOne_Form.txtInvoiceNum.Text & vbNewLine & vbNewLine &
                                         "Is this intended for multiple DR?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If result = DialogResult.Yes Then

                    'Edit data

                Else

                    EditPhaseOne_Form.btnCancel.PerformClick()

                End If

            Else
                'Edit data

            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub EditPhaseOne_Check_DR()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            MyData = "SELECT * From ReceivingSystem_MasterList_tb WHERE P1_DRnum = '" & EditPhaseOne_Form.txtDRnumber.Text & "'"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then

                MsgBox("DR entry already exists.", MsgBoxStyle.Critical)

                EditPhaseOne_Form.btnCancel.PerformClick()

            Else
                'Edit data
            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub EditPhaseOne_Check_AWB()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            MyData = "SELECT * From ReceivingSystem_MasterList_tb WHERE P1_AWBBL = '" & EditPhaseOne_Form.txtAWB.Text & "'"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd
            adap.Fill(Data)

            If Data.Rows.Count > 0 Then

                MsgBox("AWB/BL entry already exists.", MsgBoxStyle.Critical)

                EditPhaseOne_Form.btnCancel.PerformClick()

            Else
                'Edit data

            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

End Module