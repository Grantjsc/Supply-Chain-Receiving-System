<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Main_Form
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Main_Form))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblfooter2 = New System.Windows.Forms.Label()
        Me.lblfooter1 = New System.Windows.Forms.Label()
        Me.Guna2CustomGradientPanel2 = New Guna.UI2.WinForms.Guna2CustomGradientPanel()
        Me.btnNoPO = New Guna.UI2.WinForms.Guna2Button()
        Me.btnLogistics = New Guna.UI2.WinForms.Guna2Button()
        Me.btnFinance = New Guna.UI2.WinForms.Guna2Button()
        Me.btnDownload = New Guna.UI2.WinForms.Guna2Button()
        Me.btnSummary = New Guna.UI2.WinForms.Guna2Button()
        Me.btnBuyesRes = New Guna.UI2.WinForms.Guna2Button()
        Me.btnSAP = New Guna.UI2.WinForms.Guna2Button()
        Me.btnPickUp = New Guna.UI2.WinForms.Guna2Button()
        Me.btnDelivery = New Guna.UI2.WinForms.Guna2Button()
        Me.btnLogOff = New Guna.UI2.WinForms.Guna2Button()
        Me.lblName = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.Panel = New System.Windows.Forms.Panel()
        Me.Guna2ContextMenuStrip1 = New Guna.UI2.WinForms.Guna2ContextMenuStrip()
        Me.AddUserToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AddSupplierToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditDataToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeliveryDataToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Panel1.SuspendLayout()
        Me.Guna2CustomGradientPanel2.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2ContextMenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.lblfooter2)
        Me.Panel1.Controls.Add(Me.lblfooter1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 821)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1084, 40)
        Me.Panel1.TabIndex = 10
        '
        'lblfooter2
        '
        Me.lblfooter2.AutoSize = True
        Me.lblfooter2.BackColor = System.Drawing.Color.Transparent
        Me.lblfooter2.Font = New System.Drawing.Font("Nirmala UI", 6.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblfooter2.ForeColor = System.Drawing.Color.Black
        Me.lblfooter2.Location = New System.Drawing.Point(7, 20)
        Me.lblfooter2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblfooter2.Name = "lblfooter2"
        Me.lblfooter2.Size = New System.Drawing.Size(168, 12)
        Me.lblfooter2.TabIndex = 119
        Me.lblfooter2.Text = "© LF Philippines - TSG 2025 (G.Catapang)"
        '
        'lblfooter1
        '
        Me.lblfooter1.AutoSize = True
        Me.lblfooter1.BackColor = System.Drawing.Color.Transparent
        Me.lblfooter1.Font = New System.Drawing.Font("Nirmala UI", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblfooter1.ForeColor = System.Drawing.Color.Black
        Me.lblfooter1.Location = New System.Drawing.Point(9, 9)
        Me.lblfooter1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblfooter1.Name = "lblfooter1"
        Me.lblfooter1.Size = New System.Drawing.Size(133, 12)
        Me.lblfooter1.TabIndex = 118
        Me.lblfooter1.Text = "LITTELFUSE PHILIPPINES INC." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Guna2CustomGradientPanel2
        '
        Me.Guna2CustomGradientPanel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.btnNoPO)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.btnLogistics)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.btnFinance)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.btnDownload)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.btnSummary)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.btnBuyesRes)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.btnSAP)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.btnPickUp)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.btnDelivery)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.btnLogOff)
        Me.Guna2CustomGradientPanel2.FillColor = System.Drawing.Color.FromArgb(CType(CType(85, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(196, Byte), Integer))
        Me.Guna2CustomGradientPanel2.FillColor2 = System.Drawing.Color.LimeGreen
        Me.Guna2CustomGradientPanel2.FillColor3 = System.Drawing.Color.DarkGreen
        Me.Guna2CustomGradientPanel2.FillColor4 = System.Drawing.Color.DarkGreen
        Me.Guna2CustomGradientPanel2.Location = New System.Drawing.Point(0, 54)
        Me.Guna2CustomGradientPanel2.Margin = New System.Windows.Forms.Padding(2)
        Me.Guna2CustomGradientPanel2.Name = "Guna2CustomGradientPanel2"
        Me.Guna2CustomGradientPanel2.Size = New System.Drawing.Size(1084, 38)
        Me.Guna2CustomGradientPanel2.TabIndex = 11
        '
        'btnNoPO
        '
        Me.btnNoPO.BackColor = System.Drawing.Color.Transparent
        Me.btnNoPO.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnNoPO.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnNoPO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnNoPO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnNoPO.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnNoPO.FillColor = System.Drawing.Color.Transparent
        Me.btnNoPO.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnNoPO.ForeColor = System.Drawing.Color.White
        Me.btnNoPO.HoverState.FillColor = System.Drawing.Color.Orange
        Me.btnNoPO.Location = New System.Drawing.Point(672, 0)
        Me.btnNoPO.Name = "btnNoPO"
        Me.btnNoPO.Size = New System.Drawing.Size(84, 38)
        Me.btnNoPO.TabIndex = 18
        Me.btnNoPO.Text = "No P.O"
        '
        'btnLogistics
        '
        Me.btnLogistics.BackColor = System.Drawing.Color.Transparent
        Me.btnLogistics.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnLogistics.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnLogistics.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnLogistics.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnLogistics.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnLogistics.FillColor = System.Drawing.Color.Transparent
        Me.btnLogistics.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnLogistics.ForeColor = System.Drawing.Color.White
        Me.btnLogistics.HoverState.FillColor = System.Drawing.Color.Orange
        Me.btnLogistics.Location = New System.Drawing.Point(588, 0)
        Me.btnLogistics.Name = "btnLogistics"
        Me.btnLogistics.Size = New System.Drawing.Size(84, 38)
        Me.btnLogistics.TabIndex = 17
        Me.btnLogistics.Text = "Logistic Docs"
        '
        'btnFinance
        '
        Me.btnFinance.BackColor = System.Drawing.Color.Transparent
        Me.btnFinance.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnFinance.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnFinance.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnFinance.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnFinance.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnFinance.FillColor = System.Drawing.Color.Transparent
        Me.btnFinance.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnFinance.ForeColor = System.Drawing.Color.White
        Me.btnFinance.HoverState.FillColor = System.Drawing.Color.Orange
        Me.btnFinance.Location = New System.Drawing.Point(504, 0)
        Me.btnFinance.Name = "btnFinance"
        Me.btnFinance.Size = New System.Drawing.Size(84, 38)
        Me.btnFinance.TabIndex = 16
        Me.btnFinance.Text = "Finance Docs"
        '
        'btnDownload
        '
        Me.btnDownload.BackColor = System.Drawing.Color.Transparent
        Me.btnDownload.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnDownload.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnDownload.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnDownload.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnDownload.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnDownload.FillColor = System.Drawing.Color.Transparent
        Me.btnDownload.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDownload.ForeColor = System.Drawing.Color.White
        Me.btnDownload.HoverState.FillColor = System.Drawing.Color.Orange
        Me.btnDownload.Location = New System.Drawing.Point(420, 0)
        Me.btnDownload.Name = "btnDownload"
        Me.btnDownload.Size = New System.Drawing.Size(84, 38)
        Me.btnDownload.TabIndex = 15
        Me.btnDownload.Text = "Download File"
        '
        'btnSummary
        '
        Me.btnSummary.BackColor = System.Drawing.Color.Transparent
        Me.btnSummary.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSummary.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSummary.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSummary.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSummary.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnSummary.FillColor = System.Drawing.Color.Transparent
        Me.btnSummary.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSummary.ForeColor = System.Drawing.Color.White
        Me.btnSummary.HoverState.FillColor = System.Drawing.Color.Orange
        Me.btnSummary.Location = New System.Drawing.Point(336, 0)
        Me.btnSummary.Name = "btnSummary"
        Me.btnSummary.Size = New System.Drawing.Size(84, 38)
        Me.btnSummary.TabIndex = 14
        Me.btnSummary.Text = "Summary"
        '
        'btnBuyesRes
        '
        Me.btnBuyesRes.BackColor = System.Drawing.Color.Transparent
        Me.btnBuyesRes.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnBuyesRes.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnBuyesRes.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnBuyesRes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnBuyesRes.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnBuyesRes.FillColor = System.Drawing.Color.Transparent
        Me.btnBuyesRes.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnBuyesRes.ForeColor = System.Drawing.Color.White
        Me.btnBuyesRes.HoverState.FillColor = System.Drawing.Color.Orange
        Me.btnBuyesRes.Location = New System.Drawing.Point(252, 0)
        Me.btnBuyesRes.Name = "btnBuyesRes"
        Me.btnBuyesRes.Size = New System.Drawing.Size(84, 38)
        Me.btnBuyesRes.TabIndex = 12
        Me.btnBuyesRes.Text = "Buyers Response"
        '
        'btnSAP
        '
        Me.btnSAP.BackColor = System.Drawing.Color.Transparent
        Me.btnSAP.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSAP.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSAP.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSAP.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSAP.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnSAP.FillColor = System.Drawing.Color.Transparent
        Me.btnSAP.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSAP.ForeColor = System.Drawing.Color.White
        Me.btnSAP.HoverState.FillColor = System.Drawing.Color.Orange
        Me.btnSAP.Location = New System.Drawing.Point(168, 0)
        Me.btnSAP.Name = "btnSAP"
        Me.btnSAP.Size = New System.Drawing.Size(84, 38)
        Me.btnSAP.TabIndex = 11
        Me.btnSAP.Text = "SAP Data Entry"
        '
        'btnPickUp
        '
        Me.btnPickUp.BackColor = System.Drawing.Color.Transparent
        Me.btnPickUp.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnPickUp.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnPickUp.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnPickUp.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnPickUp.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnPickUp.FillColor = System.Drawing.Color.Transparent
        Me.btnPickUp.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnPickUp.ForeColor = System.Drawing.Color.White
        Me.btnPickUp.HoverState.FillColor = System.Drawing.Color.Orange
        Me.btnPickUp.Location = New System.Drawing.Point(84, 0)
        Me.btnPickUp.Name = "btnPickUp"
        Me.btnPickUp.Size = New System.Drawing.Size(84, 38)
        Me.btnPickUp.TabIndex = 13
        Me.btnPickUp.Text = "Pick-up"
        '
        'btnDelivery
        '
        Me.btnDelivery.BackColor = System.Drawing.Color.Transparent
        Me.btnDelivery.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnDelivery.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnDelivery.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnDelivery.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnDelivery.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnDelivery.FillColor = System.Drawing.Color.Transparent
        Me.btnDelivery.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.btnDelivery.ForeColor = System.Drawing.Color.White
        Me.btnDelivery.HoverState.FillColor = System.Drawing.Color.Orange
        Me.btnDelivery.Location = New System.Drawing.Point(0, 0)
        Me.btnDelivery.Name = "btnDelivery"
        Me.btnDelivery.Size = New System.Drawing.Size(84, 38)
        Me.btnDelivery.TabIndex = 10
        Me.btnDelivery.Text = "Delivery Data Entry"
        '
        'btnLogOff
        '
        Me.btnLogOff.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.btnLogOff.BackColor = System.Drawing.Color.Transparent
        Me.btnLogOff.BorderColor = System.Drawing.Color.Transparent
        Me.btnLogOff.BorderRadius = 18
        Me.btnLogOff.BorderThickness = 3
        Me.btnLogOff.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogOff.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnLogOff.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnLogOff.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnLogOff.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnLogOff.FillColor = System.Drawing.Color.Transparent
        Me.btnLogOff.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogOff.ForeColor = System.Drawing.Color.White
        Me.btnLogOff.HoverState.BorderColor = System.Drawing.Color.Transparent
        Me.btnLogOff.HoverState.CustomBorderColor = System.Drawing.Color.Transparent
        Me.btnLogOff.HoverState.FillColor = System.Drawing.Color.Transparent
        Me.btnLogOff.HoverState.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnLogOff.HoverState.ForeColor = System.Drawing.Color.Red
        Me.btnLogOff.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnLogOff.Location = New System.Drawing.Point(988, 6)
        Me.btnLogOff.Margin = New System.Windows.Forms.Padding(2)
        Me.btnLogOff.Name = "btnLogOff"
        Me.btnLogOff.PressedColor = System.Drawing.Color.Transparent
        Me.btnLogOff.ShadowDecoration.BorderRadius = 0
        Me.btnLogOff.ShadowDecoration.Color = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnLogOff.ShadowDecoration.Depth = 0
        Me.btnLogOff.ShadowDecoration.Enabled = True
        Me.btnLogOff.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(8)
        Me.btnLogOff.Size = New System.Drawing.Size(93, 29)
        Me.btnLogOff.TabIndex = 1
        Me.btnLogOff.Text = "Log out"
        Me.btnLogOff.TextOffset = New System.Drawing.Point(0, -2)
        '
        'lblName
        '
        Me.lblName.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblName.BackColor = System.Drawing.Color.Transparent
        Me.lblName.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblName.ForeColor = System.Drawing.Color.SeaGreen
        Me.lblName.Location = New System.Drawing.Point(833, 32)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(248, 20)
        Me.lblName.TabIndex = 14
        Me.lblName.Text = "Hello, Grant Jonathan Catapang!"
        Me.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(4, 2)
        Me.PictureBox2.Margin = New System.Windows.Forms.Padding(2)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(158, 48)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 13
        Me.PictureBox2.TabStop = False
        '
        'lblTitle
        '
        Me.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Impact", 20.0!)
        Me.lblTitle.ForeColor = System.Drawing.Color.SeaGreen
        Me.lblTitle.Location = New System.Drawing.Point(246, 9)
        Me.lblTitle.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(582, 34)
        Me.lblTitle.TabIndex = 12
        Me.lblTitle.Text = "INBOUND DELIVERY RECEIVING ONLINE SYSTEM - LF PHL"
        '
        'Panel
        '
        Me.Panel.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel.AutoScroll = True
        Me.Panel.Location = New System.Drawing.Point(0, 90)
        Me.Panel.Name = "Panel"
        Me.Panel.Size = New System.Drawing.Size(1084, 731)
        Me.Panel.TabIndex = 15
        '
        'Guna2ContextMenuStrip1
        '
        Me.Guna2ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddUserToolStripMenuItem, Me.AddSupplierToolStripMenuItem, Me.EditDataToolStripMenuItem})
        Me.Guna2ContextMenuStrip1.Name = "Guna2ContextMenuStrip1"
        Me.Guna2ContextMenuStrip1.RenderStyle.ArrowColor = System.Drawing.Color.FromArgb(CType(CType(151, Byte), Integer), CType(CType(143, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Guna2ContextMenuStrip1.RenderStyle.BorderColor = System.Drawing.Color.Gainsboro
        Me.Guna2ContextMenuStrip1.RenderStyle.ColorTable = Nothing
        Me.Guna2ContextMenuStrip1.RenderStyle.RoundedEdges = True
        Me.Guna2ContextMenuStrip1.RenderStyle.SelectionArrowColor = System.Drawing.Color.White
        Me.Guna2ContextMenuStrip1.RenderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Guna2ContextMenuStrip1.RenderStyle.SelectionForeColor = System.Drawing.Color.White
        Me.Guna2ContextMenuStrip1.RenderStyle.SeparatorColor = System.Drawing.Color.Gainsboro
        Me.Guna2ContextMenuStrip1.RenderStyle.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.Guna2ContextMenuStrip1.Size = New System.Drawing.Size(143, 70)
        Me.Guna2ContextMenuStrip1.Text = "Add Supplier"
        '
        'AddUserToolStripMenuItem
        '
        Me.AddUserToolStripMenuItem.Name = "AddUserToolStripMenuItem"
        Me.AddUserToolStripMenuItem.Size = New System.Drawing.Size(142, 22)
        Me.AddUserToolStripMenuItem.Text = "Add User"
        Me.AddUserToolStripMenuItem.Visible = False
        '
        'AddSupplierToolStripMenuItem
        '
        Me.AddSupplierToolStripMenuItem.Name = "AddSupplierToolStripMenuItem"
        Me.AddSupplierToolStripMenuItem.Size = New System.Drawing.Size(142, 22)
        Me.AddSupplierToolStripMenuItem.Text = "Add Supplier"
        Me.AddSupplierToolStripMenuItem.Visible = False
        '
        'EditDataToolStripMenuItem
        '
        Me.EditDataToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DeliveryDataToolStripMenuItem})
        Me.EditDataToolStripMenuItem.Name = "EditDataToolStripMenuItem"
        Me.EditDataToolStripMenuItem.Size = New System.Drawing.Size(142, 22)
        Me.EditDataToolStripMenuItem.Text = "Edit Data"
        Me.EditDataToolStripMenuItem.Visible = False
        '
        'DeliveryDataToolStripMenuItem
        '
        Me.DeliveryDataToolStripMenuItem.Name = "DeliveryDataToolStripMenuItem"
        Me.DeliveryDataToolStripMenuItem.Size = New System.Drawing.Size(173, 22)
        Me.DeliveryDataToolStripMenuItem.Text = "Delivery Data Entry"
        '
        'Main_Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(1084, 861)
        Me.ContextMenuStrip = Me.Guna2ContextMenuStrip1
        Me.Controls.Add(Me.Panel)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.Guna2CustomGradientPanel2)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Main_Form"
        Me.Text = "Main_Form"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Guna2CustomGradientPanel2.ResumeLayout(False)
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2ContextMenuStrip1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblfooter2 As Label
    Friend WithEvents lblfooter1 As Label
    Friend WithEvents Guna2CustomGradientPanel2 As Guna.UI2.WinForms.Guna2CustomGradientPanel
    Friend WithEvents btnLogOff As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblName As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents Panel As Panel
    Friend WithEvents btnBuyesRes As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnSAP As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnDelivery As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnPickUp As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnSummary As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnDownload As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLogistics As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnFinance As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnNoPO As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2ContextMenuStrip1 As Guna.UI2.WinForms.Guna2ContextMenuStrip
    Friend WithEvents AddUserToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AddSupplierToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EditDataToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DeliveryDataToolStripMenuItem As ToolStripMenuItem
End Class
