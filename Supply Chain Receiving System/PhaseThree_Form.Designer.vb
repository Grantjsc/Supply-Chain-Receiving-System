<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PhaseThree_Form
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PhaseThree_Form))
        Me.GroupBoxTitle = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.btnClose = New Guna.UI2.WinForms.Guna2Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.lblDocNum = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtSAPDoc = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtCCList = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtPOnum = New Guna.UI2.WinForms.Guna2TextBox()
        Me.radCCindividual = New Guna.UI2.WinForms.Guna2RadioButton()
        Me.txtSAPrem = New Guna.UI2.WinForms.Guna2TextBox()
        Me.radCCgroup = New Guna.UI2.WinForms.Guna2RadioButton()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtCC = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnOkay = New Guna.UI2.WinForms.Guna2Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.cboHoldCode = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtEmailList = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtBuyersEmail = New Guna.UI2.WinForms.Guna2TextBox()
        Me.radEmailIndividual = New Guna.UI2.WinForms.Guna2RadioButton()
        Me.Guna2VSeparator1 = New Guna.UI2.WinForms.Guna2VSeparator()
        Me.radEmailGroup = New Guna.UI2.WinForms.Guna2RadioButton()
        Me.txtHC_rem = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtAddEmail = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.cboStatus = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtSupplierName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.GroupBoxTitle.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBoxTitle
        '
        Me.GroupBoxTitle.BackColor = System.Drawing.Color.Transparent
        Me.GroupBoxTitle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.GroupBoxTitle.BorderThickness = 5
        Me.GroupBoxTitle.Controls.Add(Me.btnClose)
        Me.GroupBoxTitle.Controls.Add(Me.Panel1)
        Me.GroupBoxTitle.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.GroupBoxTitle.CustomBorderThickness = New System.Windows.Forms.Padding(0, 35, 0, 0)
        Me.GroupBoxTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBoxTitle.FillColor = System.Drawing.Color.WhiteSmoke
        Me.GroupBoxTitle.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBoxTitle.ForeColor = System.Drawing.Color.White
        Me.GroupBoxTitle.Location = New System.Drawing.Point(0, 0)
        Me.GroupBoxTitle.Name = "GroupBoxTitle"
        Me.GroupBoxTitle.Size = New System.Drawing.Size(995, 755)
        Me.GroupBoxTitle.TabIndex = 22
        Me.GroupBoxTitle.Text = "SAP DATA ENTRY"
        Me.GroupBoxTitle.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.GroupBoxTitle.TextOffset = New System.Drawing.Point(0, -5)
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.BackColor = System.Drawing.Color.Transparent
        Me.btnClose.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnClose.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnClose.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnClose.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnClose.FillColor = System.Drawing.Color.Transparent
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnClose.ForeColor = System.Drawing.Color.White
        Me.btnClose.HoverState.Image = CType(resources.GetObject("resource.Image"), System.Drawing.Image)
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnClose.Location = New System.Drawing.Point(961, 1)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.PressedColor = System.Drawing.Color.DarkGray
        Me.btnClose.PressedDepth = 0
        Me.btnClose.Size = New System.Drawing.Size(30, 30)
        Me.btnClose.TabIndex = 83
        '
        'Panel1
        '
        Me.Panel1.AutoScroll = True
        Me.Panel1.AutoScrollMargin = New System.Drawing.Size(0, 70)
        Me.Panel1.Controls.Add(Me.txtSupplierName)
        Me.Panel1.Controls.Add(Me.Label15)
        Me.Panel1.Controls.Add(Me.Label13)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.Label11)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.Label19)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Controls.Add(Me.lblDocNum)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.txtSAPDoc)
        Me.Panel1.Controls.Add(Me.txtCCList)
        Me.Panel1.Controls.Add(Me.txtPOnum)
        Me.Panel1.Controls.Add(Me.radCCindividual)
        Me.Panel1.Controls.Add(Me.txtSAPrem)
        Me.Panel1.Controls.Add(Me.radCCgroup)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.txtCC)
        Me.Panel1.Controls.Add(Me.btnOkay)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.cboHoldCode)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.txtEmailList)
        Me.Panel1.Controls.Add(Me.txtBuyersEmail)
        Me.Panel1.Controls.Add(Me.radEmailIndividual)
        Me.Panel1.Controls.Add(Me.Guna2VSeparator1)
        Me.Panel1.Controls.Add(Me.radEmailGroup)
        Me.Panel1.Controls.Add(Me.txtHC_rem)
        Me.Panel1.Controls.Add(Me.txtAddEmail)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.cboStatus)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Location = New System.Drawing.Point(12, 40)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(971, 703)
        Me.Panel1.TabIndex = 214
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label13.ForeColor = System.Drawing.Color.Red
        Me.Label13.Location = New System.Drawing.Point(593, 233)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(17, 21)
        Me.Label13.TabIndex = 218
        Me.Label13.Text = "*"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label12.ForeColor = System.Drawing.Color.Red
        Me.Label12.Location = New System.Drawing.Point(624, 37)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(17, 21)
        Me.Label12.TabIndex = 217
        Me.Label12.Text = "*"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label11.ForeColor = System.Drawing.Color.Red
        Me.Label11.Location = New System.Drawing.Point(151, 405)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(17, 21)
        Me.Label11.TabIndex = 216
        Me.Label11.Text = "*"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label10.ForeColor = System.Drawing.Color.Red
        Me.Label10.Location = New System.Drawing.Point(145, 197)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(17, 21)
        Me.Label10.TabIndex = 215
        Me.Label10.Text = "*"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label19.ForeColor = System.Drawing.Color.Red
        Me.Label19.Location = New System.Drawing.Point(167, 111)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(17, 21)
        Me.Label19.TabIndex = 214
        Me.Label19.Text = "*"
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(507, 325)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(28, 27)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 213
        Me.PictureBox2.TabStop = False
        '
        'lblDocNum
        '
        Me.lblDocNum.ForeColor = System.Drawing.Color.Black
        Me.lblDocNum.Location = New System.Drawing.Point(3, 0)
        Me.lblDocNum.Name = "lblDocNum"
        Me.lblDocNum.Size = New System.Drawing.Size(293, 36)
        Me.lblDocNum.TabIndex = 84
        Me.lblDocNum.Text = "Doc #"
        Me.lblDocNum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.DimGray
        Me.Label9.Location = New System.Drawing.Point(541, 331)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(339, 15)
        Me.Label9.TabIndex = 212
        Me.Label9.Text = "Note: Please choose whether the CC is a group or an individual." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'txtSAPDoc
        '
        Me.txtSAPDoc.BackColor = System.Drawing.Color.Transparent
        Me.txtSAPDoc.BorderColor = System.Drawing.Color.Black
        Me.txtSAPDoc.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtSAPDoc.DefaultText = ""
        Me.txtSAPDoc.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtSAPDoc.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtSAPDoc.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSAPDoc.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSAPDoc.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSAPDoc.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSAPDoc.ForeColor = System.Drawing.Color.Black
        Me.txtSAPDoc.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSAPDoc.Location = New System.Drawing.Point(41, 138)
        Me.txtSAPDoc.Margin = New System.Windows.Forms.Padding(6)
        Me.txtSAPDoc.Name = "txtSAPDoc"
        Me.txtSAPDoc.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtSAPDoc.PlaceholderText = "SAP Document"
        Me.txtSAPDoc.SelectedText = ""
        Me.txtSAPDoc.ShadowDecoration.BorderRadius = 0
        Me.txtSAPDoc.ShadowDecoration.Depth = 15
        Me.txtSAPDoc.ShadowDecoration.Enabled = True
        Me.txtSAPDoc.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtSAPDoc.Size = New System.Drawing.Size(393, 36)
        Me.txtSAPDoc.TabIndex = 0
        '
        'txtCCList
        '
        Me.txtCCList.BackColor = System.Drawing.Color.Transparent
        Me.txtCCList.BorderColor = System.Drawing.Color.Black
        Me.txtCCList.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtCCList.DefaultText = ""
        Me.txtCCList.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtCCList.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtCCList.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCCList.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCCList.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCCList.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCCList.ForeColor = System.Drawing.Color.Black
        Me.txtCCList.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCCList.Location = New System.Drawing.Point(561, 458)
        Me.txtCCList.Margin = New System.Windows.Forms.Padding(6)
        Me.txtCCList.Multiline = True
        Me.txtCCList.Name = "txtCCList"
        Me.txtCCList.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtCCList.PlaceholderText = "List of email"
        Me.txtCCList.ReadOnly = True
        Me.txtCCList.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtCCList.SelectedText = ""
        Me.txtCCList.ShadowDecoration.BorderRadius = 0
        Me.txtCCList.ShadowDecoration.Depth = 15
        Me.txtCCList.ShadowDecoration.Enabled = True
        Me.txtCCList.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtCCList.Size = New System.Drawing.Size(378, 105)
        Me.txtCCList.TabIndex = 211
        '
        'txtPOnum
        '
        Me.txtPOnum.BackColor = System.Drawing.Color.Transparent
        Me.txtPOnum.BorderColor = System.Drawing.Color.Black
        Me.txtPOnum.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtPOnum.DefaultText = ""
        Me.txtPOnum.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtPOnum.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtPOnum.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPOnum.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPOnum.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPOnum.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPOnum.ForeColor = System.Drawing.Color.Black
        Me.txtPOnum.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPOnum.Location = New System.Drawing.Point(41, 224)
        Me.txtPOnum.Margin = New System.Windows.Forms.Padding(6)
        Me.txtPOnum.Name = "txtPOnum"
        Me.txtPOnum.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtPOnum.PlaceholderText = "PO number"
        Me.txtPOnum.SelectedText = ""
        Me.txtPOnum.ShadowDecoration.BorderRadius = 0
        Me.txtPOnum.ShadowDecoration.Depth = 15
        Me.txtPOnum.ShadowDecoration.Enabled = True
        Me.txtPOnum.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtPOnum.Size = New System.Drawing.Size(393, 36)
        Me.txtPOnum.TabIndex = 1
        '
        'radCCindividual
        '
        Me.radCCindividual.AutoSize = True
        Me.radCCindividual.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radCCindividual.CheckedState.BorderThickness = 0
        Me.radCCindividual.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radCCindividual.CheckedState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radCCindividual.CheckedState.InnerOffset = -4
        Me.radCCindividual.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.radCCindividual.ForeColor = System.Drawing.Color.Black
        Me.radCCindividual.Location = New System.Drawing.Point(655, 358)
        Me.radCCindividual.Name = "radCCindividual"
        Me.radCCindividual.Size = New System.Drawing.Size(119, 29)
        Me.radCCindividual.TabIndex = 210
        Me.radCCindividual.Text = "Individual"
        Me.radCCindividual.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.radCCindividual.UncheckedState.BorderThickness = 2
        Me.radCCindividual.UncheckedState.FillColor = System.Drawing.Color.Transparent
        Me.radCCindividual.UncheckedState.InnerColor = System.Drawing.Color.Transparent
        '
        'txtSAPrem
        '
        Me.txtSAPrem.BackColor = System.Drawing.Color.Transparent
        Me.txtSAPrem.BorderColor = System.Drawing.Color.Black
        Me.txtSAPrem.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtSAPrem.DefaultText = ""
        Me.txtSAPrem.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtSAPrem.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtSAPrem.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSAPrem.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSAPrem.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSAPrem.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSAPrem.ForeColor = System.Drawing.Color.Black
        Me.txtSAPrem.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSAPrem.Location = New System.Drawing.Point(41, 303)
        Me.txtSAPrem.Margin = New System.Windows.Forms.Padding(6)
        Me.txtSAPrem.Multiline = True
        Me.txtSAPrem.Name = "txtSAPrem"
        Me.txtSAPrem.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtSAPrem.PlaceholderText = "Type the remarks here..."
        Me.txtSAPrem.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtSAPrem.SelectedText = ""
        Me.txtSAPrem.ShadowDecoration.BorderRadius = 0
        Me.txtSAPrem.ShadowDecoration.Depth = 15
        Me.txtSAPrem.ShadowDecoration.Enabled = True
        Me.txtSAPrem.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtSAPrem.Size = New System.Drawing.Size(393, 80)
        Me.txtSAPrem.TabIndex = 2
        '
        'radCCgroup
        '
        Me.radCCgroup.AutoSize = True
        Me.radCCgroup.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radCCgroup.CheckedState.BorderThickness = 0
        Me.radCCgroup.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radCCgroup.CheckedState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radCCgroup.CheckedState.InnerOffset = -4
        Me.radCCgroup.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.radCCgroup.ForeColor = System.Drawing.Color.Black
        Me.radCCgroup.Location = New System.Drawing.Point(561, 358)
        Me.radCCgroup.Name = "radCCgroup"
        Me.radCCgroup.Size = New System.Drawing.Size(88, 29)
        Me.radCCgroup.TabIndex = 209
        Me.radCCgroup.Text = "Group"
        Me.radCCgroup.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.radCCgroup.UncheckedState.BorderThickness = 2
        Me.radCCgroup.UncheckedState.FillColor = System.Drawing.Color.Transparent
        Me.radCCgroup.UncheckedState.InnerColor = System.Drawing.Color.Transparent
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(41, 276)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(76, 21)
        Me.Label4.TabIndex = 75
        Me.Label4.Text = "Remarks:"
        '
        'txtCC
        '
        Me.txtCC.BackColor = System.Drawing.Color.Transparent
        Me.txtCC.BorderColor = System.Drawing.Color.Black
        Me.txtCC.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtCC.DefaultText = ""
        Me.txtCC.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtCC.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtCC.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCC.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCC.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCC.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCC.ForeColor = System.Drawing.Color.Black
        Me.txtCC.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCC.Location = New System.Drawing.Point(561, 396)
        Me.txtCC.Margin = New System.Windows.Forms.Padding(6)
        Me.txtCC.Name = "txtCC"
        Me.txtCC.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtCC.PlaceholderText = "CC"
        Me.txtCC.SelectedText = ""
        Me.txtCC.ShadowDecoration.BorderRadius = 0
        Me.txtCC.ShadowDecoration.Depth = 15
        Me.txtCC.ShadowDecoration.Enabled = True
        Me.txtCC.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtCC.Size = New System.Drawing.Size(378, 36)
        Me.txtCC.TabIndex = 208
        '
        'btnOkay
        '
        Me.btnOkay.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnOkay.BackColor = System.Drawing.Color.Transparent
        Me.btnOkay.BorderRadius = 10
        Me.btnOkay.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnOkay.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnOkay.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnOkay.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnOkay.Enabled = False
        Me.btnOkay.FillColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnOkay.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOkay.ForeColor = System.Drawing.Color.White
        Me.btnOkay.Location = New System.Drawing.Point(413, 734)
        Me.btnOkay.Name = "btnOkay"
        Me.btnOkay.Size = New System.Drawing.Size(131, 45)
        Me.btnOkay.TabIndex = 7
        Me.btnOkay.Text = "Okay"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(11, 491)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(28, 27)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 207
        Me.PictureBox1.TabStop = False
        '
        'cboHoldCode
        '
        Me.cboHoldCode.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboHoldCode.BackColor = System.Drawing.Color.Transparent
        Me.cboHoldCode.BorderColor = System.Drawing.Color.Black
        Me.cboHoldCode.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboHoldCode.DropDownHeight = 200
        Me.cboHoldCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboHoldCode.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboHoldCode.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboHoldCode.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cboHoldCode.ForeColor = System.Drawing.Color.Black
        Me.cboHoldCode.IntegralHeight = False
        Me.cboHoldCode.ItemHeight = 30
        Me.cboHoldCode.Location = New System.Drawing.Point(515, 61)
        Me.cboHoldCode.Name = "cboHoldCode"
        Me.cboHoldCode.ShadowDecoration.BorderRadius = 0
        Me.cboHoldCode.ShadowDecoration.Depth = 15
        Me.cboHoldCode.ShadowDecoration.Enabled = True
        Me.cboHoldCode.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.cboHoldCode.Size = New System.Drawing.Size(402, 36)
        Me.cboHoldCode.TabIndex = 3
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.DimGray
        Me.Label8.Location = New System.Drawing.Point(45, 497)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(425, 15)
        Me.Label8.TabIndex = 116
        Me.Label8.Text = "Note: Please choose whether the additional recipient is a group or an individual." &
    "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(532, 37)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(93, 21)
        Me.Label1.TabIndex = 76
        Me.Label1.Text = "Hold Code:"
        '
        'txtEmailList
        '
        Me.txtEmailList.BackColor = System.Drawing.Color.Transparent
        Me.txtEmailList.BorderColor = System.Drawing.Color.Black
        Me.txtEmailList.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEmailList.DefaultText = ""
        Me.txtEmailList.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEmailList.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEmailList.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEmailList.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEmailList.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEmailList.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmailList.ForeColor = System.Drawing.Color.Black
        Me.txtEmailList.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEmailList.Location = New System.Drawing.Point(65, 618)
        Me.txtEmailList.Margin = New System.Windows.Forms.Padding(6)
        Me.txtEmailList.Multiline = True
        Me.txtEmailList.Name = "txtEmailList"
        Me.txtEmailList.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtEmailList.PlaceholderText = "List of email"
        Me.txtEmailList.ReadOnly = True
        Me.txtEmailList.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtEmailList.SelectedText = ""
        Me.txtEmailList.ShadowDecoration.BorderRadius = 0
        Me.txtEmailList.ShadowDecoration.Depth = 15
        Me.txtEmailList.ShadowDecoration.Enabled = True
        Me.txtEmailList.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtEmailList.Size = New System.Drawing.Size(378, 80)
        Me.txtEmailList.TabIndex = 91
        '
        'txtBuyersEmail
        '
        Me.txtBuyersEmail.BackColor = System.Drawing.Color.Transparent
        Me.txtBuyersEmail.BorderColor = System.Drawing.Color.Black
        Me.txtBuyersEmail.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBuyersEmail.DefaultText = ""
        Me.txtBuyersEmail.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtBuyersEmail.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtBuyersEmail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtBuyersEmail.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtBuyersEmail.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtBuyersEmail.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBuyersEmail.ForeColor = System.Drawing.Color.Black
        Me.txtBuyersEmail.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtBuyersEmail.Location = New System.Drawing.Point(41, 432)
        Me.txtBuyersEmail.Margin = New System.Windows.Forms.Padding(6)
        Me.txtBuyersEmail.Name = "txtBuyersEmail"
        Me.txtBuyersEmail.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtBuyersEmail.PlaceholderText = "Buyers name"
        Me.txtBuyersEmail.SelectedText = ""
        Me.txtBuyersEmail.ShadowDecoration.BorderRadius = 0
        Me.txtBuyersEmail.ShadowDecoration.Depth = 15
        Me.txtBuyersEmail.ShadowDecoration.Enabled = True
        Me.txtBuyersEmail.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtBuyersEmail.Size = New System.Drawing.Size(402, 36)
        Me.txtBuyersEmail.TabIndex = 4
        '
        'radEmailIndividual
        '
        Me.radEmailIndividual.AutoSize = True
        Me.radEmailIndividual.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radEmailIndividual.CheckedState.BorderThickness = 0
        Me.radEmailIndividual.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radEmailIndividual.CheckedState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radEmailIndividual.CheckedState.InnerOffset = -4
        Me.radEmailIndividual.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.radEmailIndividual.ForeColor = System.Drawing.Color.Black
        Me.radEmailIndividual.Location = New System.Drawing.Point(159, 518)
        Me.radEmailIndividual.Name = "radEmailIndividual"
        Me.radEmailIndividual.Size = New System.Drawing.Size(119, 29)
        Me.radEmailIndividual.TabIndex = 90
        Me.radEmailIndividual.Text = "Individual"
        Me.radEmailIndividual.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.radEmailIndividual.UncheckedState.BorderThickness = 2
        Me.radEmailIndividual.UncheckedState.FillColor = System.Drawing.Color.Transparent
        Me.radEmailIndividual.UncheckedState.InnerColor = System.Drawing.Color.Transparent
        '
        'Guna2VSeparator1
        '
        Me.Guna2VSeparator1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Guna2VSeparator1.Location = New System.Drawing.Point(462, 33)
        Me.Guna2VSeparator1.Name = "Guna2VSeparator1"
        Me.Guna2VSeparator1.Size = New System.Drawing.Size(31, 665)
        Me.Guna2VSeparator1.TabIndex = 79
        '
        'radEmailGroup
        '
        Me.radEmailGroup.AutoSize = True
        Me.radEmailGroup.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radEmailGroup.CheckedState.BorderThickness = 0
        Me.radEmailGroup.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radEmailGroup.CheckedState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radEmailGroup.CheckedState.InnerOffset = -4
        Me.radEmailGroup.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.radEmailGroup.ForeColor = System.Drawing.Color.Black
        Me.radEmailGroup.Location = New System.Drawing.Point(65, 518)
        Me.radEmailGroup.Name = "radEmailGroup"
        Me.radEmailGroup.Size = New System.Drawing.Size(88, 29)
        Me.radEmailGroup.TabIndex = 89
        Me.radEmailGroup.Text = "Group"
        Me.radEmailGroup.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.radEmailGroup.UncheckedState.BorderThickness = 2
        Me.radEmailGroup.UncheckedState.FillColor = System.Drawing.Color.Transparent
        Me.radEmailGroup.UncheckedState.InnerColor = System.Drawing.Color.Transparent
        '
        'txtHC_rem
        '
        Me.txtHC_rem.BackColor = System.Drawing.Color.Transparent
        Me.txtHC_rem.BorderColor = System.Drawing.Color.Black
        Me.txtHC_rem.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtHC_rem.DefaultText = ""
        Me.txtHC_rem.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtHC_rem.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtHC_rem.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtHC_rem.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtHC_rem.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtHC_rem.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHC_rem.ForeColor = System.Drawing.Color.Black
        Me.txtHC_rem.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtHC_rem.Location = New System.Drawing.Point(536, 138)
        Me.txtHC_rem.Margin = New System.Windows.Forms.Padding(6)
        Me.txtHC_rem.Multiline = True
        Me.txtHC_rem.Name = "txtHC_rem"
        Me.txtHC_rem.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtHC_rem.PlaceholderText = "Type the remarks here..."
        Me.txtHC_rem.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtHC_rem.SelectedText = ""
        Me.txtHC_rem.ShadowDecoration.BorderRadius = 0
        Me.txtHC_rem.ShadowDecoration.Depth = 15
        Me.txtHC_rem.ShadowDecoration.Enabled = True
        Me.txtHC_rem.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtHC_rem.Size = New System.Drawing.Size(407, 80)
        Me.txtHC_rem.TabIndex = 5
        '
        'txtAddEmail
        '
        Me.txtAddEmail.BackColor = System.Drawing.Color.Transparent
        Me.txtAddEmail.BorderColor = System.Drawing.Color.Black
        Me.txtAddEmail.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAddEmail.DefaultText = ""
        Me.txtAddEmail.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAddEmail.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAddEmail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddEmail.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddEmail.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddEmail.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddEmail.ForeColor = System.Drawing.Color.Black
        Me.txtAddEmail.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddEmail.Location = New System.Drawing.Point(65, 556)
        Me.txtAddEmail.Margin = New System.Windows.Forms.Padding(6)
        Me.txtAddEmail.Name = "txtAddEmail"
        Me.txtAddEmail.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtAddEmail.PlaceholderText = "Type here  the additional recipient"
        Me.txtAddEmail.SelectedText = ""
        Me.txtAddEmail.ShadowDecoration.BorderRadius = 0
        Me.txtAddEmail.ShadowDecoration.Depth = 15
        Me.txtAddEmail.ShadowDecoration.Enabled = True
        Me.txtAddEmail.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtAddEmail.Size = New System.Drawing.Size(378, 36)
        Me.txtAddEmail.TabIndex = 88
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(536, 111)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(76, 21)
        Me.Label2.TabIndex = 81
        Me.Label2.Text = "Remarks:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(41, 405)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(112, 21)
        Me.Label6.TabIndex = 87
        Me.Label6.Text = "Buyers name:"
        '
        'cboStatus
        '
        Me.cboStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboStatus.BackColor = System.Drawing.Color.Transparent
        Me.cboStatus.BorderColor = System.Drawing.Color.Black
        Me.cboStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboStatus.DropDownHeight = 200
        Me.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStatus.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboStatus.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.cboStatus.ForeColor = System.Drawing.Color.Black
        Me.cboStatus.IntegralHeight = False
        Me.cboStatus.ItemHeight = 30
        Me.cboStatus.Items.AddRange(New Object() {"Complete", "Buyers response", "Hold GR"})
        Me.cboStatus.Location = New System.Drawing.Point(519, 257)
        Me.cboStatus.Name = "cboStatus"
        Me.cboStatus.ShadowDecoration.BorderRadius = 0
        Me.cboStatus.ShadowDecoration.Depth = 15
        Me.cboStatus.ShadowDecoration.Enabled = True
        Me.cboStatus.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.cboStatus.Size = New System.Drawing.Size(402, 36)
        Me.cboStatus.TabIndex = 6
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(41, 197)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(106, 21)
        Me.Label5.TabIndex = 86
        Me.Label5.Text = "P.O Number:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(536, 233)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(59, 21)
        Me.Label3.TabIndex = 82
        Me.Label3.Text = "Status:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(41, 111)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(128, 21)
        Me.Label7.TabIndex = 85
        Me.Label7.Text = "SAP Document:"
        '
        'txtSupplierName
        '
        Me.txtSupplierName.BackColor = System.Drawing.Color.Transparent
        Me.txtSupplierName.BorderColor = System.Drawing.Color.Black
        Me.txtSupplierName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtSupplierName.DefaultText = ""
        Me.txtSupplierName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtSupplierName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtSupplierName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSupplierName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSupplierName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSupplierName.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSupplierName.ForeColor = System.Drawing.Color.Black
        Me.txtSupplierName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSupplierName.Location = New System.Drawing.Point(41, 61)
        Me.txtSupplierName.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.txtSupplierName.Name = "txtSupplierName"
        Me.txtSupplierName.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtSupplierName.PlaceholderText = ""
        Me.txtSupplierName.ReadOnly = True
        Me.txtSupplierName.SelectedText = ""
        Me.txtSupplierName.ShadowDecoration.BorderRadius = 0
        Me.txtSupplierName.ShadowDecoration.Depth = 15
        Me.txtSupplierName.ShadowDecoration.Enabled = True
        Me.txtSupplierName.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtSupplierName.Size = New System.Drawing.Size(393, 36)
        Me.txtSupplierName.TabIndex = 219
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.Black
        Me.Label15.Location = New System.Drawing.Point(37, 37)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(128, 21)
        Me.Label15.TabIndex = 220
        Me.Label15.Text = "Supplier Name:"
        '
        'PhaseThree_Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(995, 755)
        Me.Controls.Add(Me.GroupBoxTitle)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "PhaseThree_Form"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "PhaseThree_Form"
        Me.GroupBoxTitle.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBoxTitle As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents btnOkay As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Label4 As Label
    Friend WithEvents txtSAPrem As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtPOnum As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtSAPDoc As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtBuyersEmail As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cboHoldCode As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtHC_rem As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2VSeparator1 As Guna.UI2.WinForms.Guna2VSeparator
    Friend WithEvents Label3 As Label
    Friend WithEvents cboStatus As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnClose As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblDocNum As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtAddEmail As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents radEmailGroup As Guna.UI2.WinForms.Guna2RadioButton
    Friend WithEvents radEmailIndividual As Guna.UI2.WinForms.Guna2RadioButton
    Friend WithEvents txtEmailList As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtCCList As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents radCCindividual As Guna.UI2.WinForms.Guna2RadioButton
    Friend WithEvents radCCgroup As Guna.UI2.WinForms.Guna2RadioButton
    Friend WithEvents txtCC As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label10 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents txtSupplierName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label15 As Label
End Class
