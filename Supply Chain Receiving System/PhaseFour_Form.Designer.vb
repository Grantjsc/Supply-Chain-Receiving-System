<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PhaseFour_Form
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PhaseFour_Form))
        Me.GroupBoxTitle = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.btnClose = New Guna.UI2.WinForms.Guna2Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtRecDate = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtAWB = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtSupplier = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnBrowse = New Guna.UI2.WinForms.Guna2Button()
        Me.txtAttach = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtResponse = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnOkay = New Guna.UI2.WinForms.Guna2Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtRemarks = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtPOnum = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtSAPdoc = New Guna.UI2.WinForms.Guna2TextBox()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.GroupBoxTitle.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBoxTitle
        '
        Me.GroupBoxTitle.BackColor = System.Drawing.Color.Transparent
        Me.GroupBoxTitle.BorderColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.GroupBoxTitle.BorderThickness = 5
        Me.GroupBoxTitle.Controls.Add(Me.Label11)
        Me.GroupBoxTitle.Controls.Add(Me.btnClose)
        Me.GroupBoxTitle.Controls.Add(Me.Label7)
        Me.GroupBoxTitle.Controls.Add(Me.txtRecDate)
        Me.GroupBoxTitle.Controls.Add(Me.Label6)
        Me.GroupBoxTitle.Controls.Add(Me.Label5)
        Me.GroupBoxTitle.Controls.Add(Me.Label3)
        Me.GroupBoxTitle.Controls.Add(Me.txtAWB)
        Me.GroupBoxTitle.Controls.Add(Me.Label2)
        Me.GroupBoxTitle.Controls.Add(Me.txtSupplier)
        Me.GroupBoxTitle.Controls.Add(Me.btnBrowse)
        Me.GroupBoxTitle.Controls.Add(Me.txtAttach)
        Me.GroupBoxTitle.Controls.Add(Me.Label1)
        Me.GroupBoxTitle.Controls.Add(Me.txtResponse)
        Me.GroupBoxTitle.Controls.Add(Me.btnOkay)
        Me.GroupBoxTitle.Controls.Add(Me.Label4)
        Me.GroupBoxTitle.Controls.Add(Me.txtRemarks)
        Me.GroupBoxTitle.Controls.Add(Me.txtPOnum)
        Me.GroupBoxTitle.Controls.Add(Me.txtSAPdoc)
        Me.GroupBoxTitle.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.GroupBoxTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBoxTitle.FillColor = System.Drawing.Color.WhiteSmoke
        Me.GroupBoxTitle.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBoxTitle.ForeColor = System.Drawing.Color.White
        Me.GroupBoxTitle.Location = New System.Drawing.Point(0, 0)
        Me.GroupBoxTitle.Name = "GroupBoxTitle"
        Me.GroupBoxTitle.Size = New System.Drawing.Size(508, 498)
        Me.GroupBoxTitle.TabIndex = 23
        Me.GroupBoxTitle.Text = "Buyers Response"
        Me.GroupBoxTitle.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.DimGray
        Me.Label11.Location = New System.Drawing.Point(58, 292)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(194, 17)
        Me.Label11.TabIndex = 78
        Me.Label11.Text = "Note: (File size maximum: 2.5MB)"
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
        Me.btnClose.Location = New System.Drawing.Point(472, 4)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.PressedColor = System.Drawing.Color.DarkGray
        Me.btnClose.PressedDepth = 0
        Me.btnClose.Size = New System.Drawing.Size(30, 30)
        Me.btnClose.TabIndex = 92
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(481, 40)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(109, 21)
        Me.Label7.TabIndex = 91
        Me.Label7.Text = "Receive Date:"
        Me.Label7.Visible = False
        '
        'txtRecDate
        '
        Me.txtRecDate.BackColor = System.Drawing.Color.Transparent
        Me.txtRecDate.BorderColor = System.Drawing.Color.Black
        Me.txtRecDate.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtRecDate.DefaultText = ""
        Me.txtRecDate.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtRecDate.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtRecDate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRecDate.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRecDate.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRecDate.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRecDate.ForeColor = System.Drawing.Color.Black
        Me.txtRecDate.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRecDate.Location = New System.Drawing.Point(481, 67)
        Me.txtRecDate.Margin = New System.Windows.Forms.Padding(6)
        Me.txtRecDate.Name = "txtRecDate"
        Me.txtRecDate.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtRecDate.PlaceholderText = "Receive Date"
        Me.txtRecDate.ReadOnly = True
        Me.txtRecDate.SelectedText = ""
        Me.txtRecDate.ShadowDecoration.BorderRadius = 0
        Me.txtRecDate.ShadowDecoration.Depth = 15
        Me.txtRecDate.ShadowDecoration.Enabled = True
        Me.txtRecDate.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtRecDate.Size = New System.Drawing.Size(393, 36)
        Me.txtRecDate.TabIndex = 0
        Me.txtRecDate.Visible = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(57, 82)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(97, 21)
        Me.Label6.TabIndex = 89
        Me.Label6.Text = "PO number:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(481, 118)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(123, 21)
        Me.Label5.TabIndex = 88
        Me.Label5.Text = "SAP Document:"
        Me.Label5.Visible = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(481, 274)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(74, 21)
        Me.Label3.TabIndex = 87
        Me.Label3.Text = "AWB/BL:"
        Me.Label3.Visible = False
        '
        'txtAWB
        '
        Me.txtAWB.BackColor = System.Drawing.Color.Transparent
        Me.txtAWB.BorderColor = System.Drawing.Color.Black
        Me.txtAWB.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAWB.DefaultText = ""
        Me.txtAWB.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAWB.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAWB.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAWB.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAWB.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAWB.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAWB.ForeColor = System.Drawing.Color.Black
        Me.txtAWB.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAWB.Location = New System.Drawing.Point(481, 301)
        Me.txtAWB.Margin = New System.Windows.Forms.Padding(6)
        Me.txtAWB.Name = "txtAWB"
        Me.txtAWB.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtAWB.PlaceholderText = "AWB/BL"
        Me.txtAWB.ReadOnly = True
        Me.txtAWB.SelectedText = ""
        Me.txtAWB.ShadowDecoration.BorderRadius = 0
        Me.txtAWB.ShadowDecoration.Depth = 15
        Me.txtAWB.ShadowDecoration.Enabled = True
        Me.txtAWB.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtAWB.Size = New System.Drawing.Size(393, 36)
        Me.txtAWB.TabIndex = 5
        Me.txtAWB.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(481, 196)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(122, 21)
        Me.Label2.TabIndex = 85
        Me.Label2.Text = "Supplier Name:"
        Me.Label2.Visible = False
        '
        'txtSupplier
        '
        Me.txtSupplier.BackColor = System.Drawing.Color.Transparent
        Me.txtSupplier.BorderColor = System.Drawing.Color.Black
        Me.txtSupplier.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtSupplier.DefaultText = ""
        Me.txtSupplier.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtSupplier.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtSupplier.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSupplier.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSupplier.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSupplier.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSupplier.ForeColor = System.Drawing.Color.Black
        Me.txtSupplier.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSupplier.Location = New System.Drawing.Point(481, 223)
        Me.txtSupplier.Margin = New System.Windows.Forms.Padding(6)
        Me.txtSupplier.Name = "txtSupplier"
        Me.txtSupplier.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtSupplier.PlaceholderText = "Supplier Name"
        Me.txtSupplier.ReadOnly = True
        Me.txtSupplier.SelectedText = ""
        Me.txtSupplier.ShadowDecoration.BorderRadius = 0
        Me.txtSupplier.ShadowDecoration.Depth = 15
        Me.txtSupplier.ShadowDecoration.Enabled = True
        Me.txtSupplier.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtSupplier.Size = New System.Drawing.Size(393, 36)
        Me.txtSupplier.TabIndex = 4
        Me.txtSupplier.Visible = False
        '
        'btnBrowse
        '
        Me.btnBrowse.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnBrowse.BackColor = System.Drawing.Color.Transparent
        Me.btnBrowse.BorderRadius = 5
        Me.btnBrowse.BorderThickness = 1
        Me.btnBrowse.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnBrowse.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnBrowse.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnBrowse.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnBrowse.FillColor = System.Drawing.SystemColors.Control
        Me.btnBrowse.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBrowse.ForeColor = System.Drawing.Color.Black
        Me.btnBrowse.Location = New System.Drawing.Point(370, 315)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(80, 36)
        Me.btnBrowse.TabIndex = 7
        Me.btnBrowse.Text = "Browse"
        '
        'txtAttach
        '
        Me.txtAttach.AllowDrop = True
        Me.txtAttach.BackColor = System.Drawing.Color.Transparent
        Me.txtAttach.BorderColor = System.Drawing.Color.Black
        Me.txtAttach.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAttach.DefaultText = ""
        Me.txtAttach.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAttach.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAttach.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAttach.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAttach.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAttach.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAttach.ForeColor = System.Drawing.Color.Black
        Me.txtAttach.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAttach.Location = New System.Drawing.Point(57, 315)
        Me.txtAttach.Margin = New System.Windows.Forms.Padding(6)
        Me.txtAttach.Name = "txtAttach"
        Me.txtAttach.PlaceholderForeColor = System.Drawing.Color.Gray
        Me.txtAttach.PlaceholderText = "Drop or browse attachment (if any)"
        Me.txtAttach.ReadOnly = True
        Me.txtAttach.SelectedText = ""
        Me.txtAttach.ShadowDecoration.BorderRadius = 0
        Me.txtAttach.ShadowDecoration.Depth = 15
        Me.txtAttach.ShadowDecoration.Enabled = True
        Me.txtAttach.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtAttach.Size = New System.Drawing.Size(291, 36)
        Me.txtAttach.TabIndex = 82
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(57, 166)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(85, 21)
        Me.Label1.TabIndex = 80
        Me.Label1.Text = "Response:"
        '
        'txtResponse
        '
        Me.txtResponse.BackColor = System.Drawing.Color.Transparent
        Me.txtResponse.BorderColor = System.Drawing.Color.Black
        Me.txtResponse.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtResponse.DefaultText = ""
        Me.txtResponse.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtResponse.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtResponse.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtResponse.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtResponse.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtResponse.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtResponse.ForeColor = System.Drawing.Color.Black
        Me.txtResponse.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtResponse.Location = New System.Drawing.Point(57, 195)
        Me.txtResponse.Margin = New System.Windows.Forms.Padding(6)
        Me.txtResponse.Multiline = True
        Me.txtResponse.Name = "txtResponse"
        Me.txtResponse.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtResponse.PlaceholderText = "Type the response here..."
        Me.txtResponse.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtResponse.SelectedText = ""
        Me.txtResponse.ShadowDecoration.BorderRadius = 0
        Me.txtResponse.ShadowDecoration.Depth = 15
        Me.txtResponse.ShadowDecoration.Enabled = True
        Me.txtResponse.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtResponse.Size = New System.Drawing.Size(393, 79)
        Me.txtResponse.TabIndex = 6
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
        Me.btnOkay.FillColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnOkay.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOkay.ForeColor = System.Drawing.Color.White
        Me.btnOkay.Location = New System.Drawing.Point(187, 408)
        Me.btnOkay.Name = "btnOkay"
        Me.btnOkay.Size = New System.Drawing.Size(131, 45)
        Me.btnOkay.TabIndex = 8
        Me.btnOkay.Text = "Okay"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(477, 356)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(76, 21)
        Me.Label4.TabIndex = 75
        Me.Label4.Text = "Remarks:"
        Me.Label4.Visible = False
        '
        'txtRemarks
        '
        Me.txtRemarks.BackColor = System.Drawing.Color.Transparent
        Me.txtRemarks.BorderColor = System.Drawing.Color.Black
        Me.txtRemarks.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtRemarks.DefaultText = ""
        Me.txtRemarks.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtRemarks.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtRemarks.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRemarks.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRemarks.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRemarks.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemarks.ForeColor = System.Drawing.Color.Black
        Me.txtRemarks.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRemarks.Location = New System.Drawing.Point(481, 383)
        Me.txtRemarks.Margin = New System.Windows.Forms.Padding(6)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtRemarks.PlaceholderText = ""
        Me.txtRemarks.ReadOnly = True
        Me.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtRemarks.SelectedText = ""
        Me.txtRemarks.ShadowDecoration.BorderRadius = 0
        Me.txtRemarks.ShadowDecoration.Depth = 15
        Me.txtRemarks.ShadowDecoration.Enabled = True
        Me.txtRemarks.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtRemarks.Size = New System.Drawing.Size(393, 79)
        Me.txtRemarks.TabIndex = 3
        Me.txtRemarks.Visible = False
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
        Me.txtPOnum.Location = New System.Drawing.Point(57, 109)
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
        Me.txtPOnum.TabIndex = 2
        '
        'txtSAPdoc
        '
        Me.txtSAPdoc.BackColor = System.Drawing.Color.Transparent
        Me.txtSAPdoc.BorderColor = System.Drawing.Color.Black
        Me.txtSAPdoc.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtSAPdoc.DefaultText = ""
        Me.txtSAPdoc.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtSAPdoc.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtSAPdoc.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSAPdoc.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSAPdoc.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSAPdoc.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSAPdoc.ForeColor = System.Drawing.Color.Black
        Me.txtSAPdoc.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSAPdoc.Location = New System.Drawing.Point(481, 145)
        Me.txtSAPdoc.Margin = New System.Windows.Forms.Padding(6)
        Me.txtSAPdoc.Name = "txtSAPdoc"
        Me.txtSAPdoc.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtSAPdoc.PlaceholderText = "SAP Document"
        Me.txtSAPdoc.ReadOnly = True
        Me.txtSAPdoc.SelectedText = ""
        Me.txtSAPdoc.ShadowDecoration.BorderRadius = 0
        Me.txtSAPdoc.ShadowDecoration.Depth = 15
        Me.txtSAPdoc.ShadowDecoration.Enabled = True
        Me.txtSAPdoc.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtSAPdoc.Size = New System.Drawing.Size(393, 36)
        Me.txtSAPdoc.TabIndex = 1
        Me.txtSAPdoc.Visible = False
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'PhaseFour_Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(508, 498)
        Me.Controls.Add(Me.GroupBoxTitle)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "PhaseFour_Form"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "PhaseFour_Form"
        Me.GroupBoxTitle.ResumeLayout(False)
        Me.GroupBoxTitle.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBoxTitle As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents btnOkay As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Label4 As Label
    Friend WithEvents txtRemarks As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtPOnum As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtSAPdoc As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnBrowse As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtAttach As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtResponse As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtRecDate As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtAWB As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtSupplier As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents btnClose As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Label11 As Label
End Class
