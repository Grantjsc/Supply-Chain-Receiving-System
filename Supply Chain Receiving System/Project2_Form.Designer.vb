<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Project2_Form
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Project2_Form))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Guna2GroupBox1 = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.btnExport = New Guna.UI2.WinForms.Guna2Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnAll = New Guna.UI2.WinForms.Guna2Button()
        Me.btnSP = New Guna.UI2.WinForms.Guna2Button()
        Me.btnWH = New Guna.UI2.WinForms.Guna2Button()
        Me.btnReload = New System.Windows.Forms.Button()
        Me.cboSupplier = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.cboSearch = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnViewRcvdDocs = New Guna.UI2.WinForms.Guna2Button()
        Me.txtSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnReceive = New Guna.UI2.WinForms.Guna2Button()
        Me.CheckBox_RecAll = New Guna.UI2.WinForms.Guna2CheckBox()
        Me.lblNote = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.Guna2GroupBox1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Guna2GroupBox1
        '
        Me.Guna2GroupBox1.AutoScroll = True
        Me.Guna2GroupBox1.AutoScrollMargin = New System.Drawing.Size(0, 50)
        Me.Guna2GroupBox1.BorderColor = System.Drawing.Color.Orange
        Me.Guna2GroupBox1.BorderRadius = 10
        Me.Guna2GroupBox1.BorderThickness = 0
        Me.Guna2GroupBox1.Controls.Add(Me.btnExport)
        Me.Guna2GroupBox1.Controls.Add(Me.Panel1)
        Me.Guna2GroupBox1.Controls.Add(Me.cboSupplier)
        Me.Guna2GroupBox1.Controls.Add(Me.Label3)
        Me.Guna2GroupBox1.Controls.Add(Me.Label9)
        Me.Guna2GroupBox1.Controls.Add(Me.cboSearch)
        Me.Guna2GroupBox1.Controls.Add(Me.btnViewRcvdDocs)
        Me.Guna2GroupBox1.Controls.Add(Me.txtSearch)
        Me.Guna2GroupBox1.Controls.Add(Me.btnReceive)
        Me.Guna2GroupBox1.Controls.Add(Me.CheckBox_RecAll)
        Me.Guna2GroupBox1.Controls.Add(Me.lblNote)
        Me.Guna2GroupBox1.Controls.Add(Me.lblTitle)
        Me.Guna2GroupBox1.Controls.Add(Me.Panel2)
        Me.Guna2GroupBox1.CustomBorderColor = System.Drawing.Color.SeaGreen
        Me.Guna2GroupBox1.CustomBorderThickness = New System.Windows.Forms.Padding(0)
        Me.Guna2GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Guna2GroupBox1.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GroupBox1.ForeColor = System.Drawing.Color.White
        Me.Guna2GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.Guna2GroupBox1.Name = "Guna2GroupBox1"
        Me.Guna2GroupBox1.ShadowDecoration.BorderRadius = 20
        Me.Guna2GroupBox1.Size = New System.Drawing.Size(1084, 961)
        Me.Guna2GroupBox1.TabIndex = 11
        Me.Guna2GroupBox1.Text = "ITEM FOR PICK-UP"
        Me.Guna2GroupBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnExport
        '
        Me.btnExport.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExport.BackColor = System.Drawing.Color.Transparent
        Me.btnExport.BorderRadius = 5
        Me.btnExport.BorderThickness = 2
        Me.btnExport.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnExport.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnExport.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnExport.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnExport.FillColor = System.Drawing.SystemColors.Control
        Me.btnExport.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExport.ForeColor = System.Drawing.Color.Black
        Me.btnExport.HoverState.ForeColor = System.Drawing.Color.Green
        Me.btnExport.HoverState.Image = CType(resources.GetObject("resource.Image"), System.Drawing.Image)
        Me.btnExport.Image = CType(resources.GetObject("btnExport.Image"), System.Drawing.Image)
        Me.btnExport.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnExport.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnExport.Location = New System.Drawing.Point(933, 106)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(141, 33)
        Me.btnExport.TabIndex = 228
        Me.btnExport.Text = "Export"
        Me.btnExport.TextOffset = New System.Drawing.Point(5, 0)
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.Controls.Add(Me.btnAll)
        Me.Panel1.Controls.Add(Me.btnSP)
        Me.Panel1.Controls.Add(Me.btnWH)
        Me.Panel1.Controls.Add(Me.btnReload)
        Me.Panel1.Location = New System.Drawing.Point(12, 145)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1062, 28)
        Me.Panel1.TabIndex = 227
        '
        'btnAll
        '
        Me.btnAll.BackColor = System.Drawing.Color.Transparent
        Me.btnAll.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAll.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAll.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAll.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAll.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnAll.FillColor = System.Drawing.Color.Transparent
        Me.btnAll.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAll.ForeColor = System.Drawing.Color.Black
        Me.btnAll.HoverState.FillColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnAll.HoverState.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAll.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnAll.Location = New System.Drawing.Point(260, 0)
        Me.btnAll.Name = "btnAll"
        Me.btnAll.Size = New System.Drawing.Size(109, 28)
        Me.btnAll.TabIndex = 118
        Me.btnAll.Text = "All"
        '
        'btnSP
        '
        Me.btnSP.BackColor = System.Drawing.Color.Transparent
        Me.btnSP.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSP.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSP.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSP.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSP.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnSP.FillColor = System.Drawing.Color.Transparent
        Me.btnSP.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSP.ForeColor = System.Drawing.Color.Black
        Me.btnSP.HoverState.FillColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnSP.HoverState.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSP.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnSP.Location = New System.Drawing.Point(130, 0)
        Me.btnSP.Name = "btnSP"
        Me.btnSP.Size = New System.Drawing.Size(130, 28)
        Me.btnSP.TabIndex = 1
        Me.btnSP.Text = "Spare Parts"
        '
        'btnWH
        '
        Me.btnWH.BackColor = System.Drawing.Color.Transparent
        Me.btnWH.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnWH.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnWH.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnWH.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnWH.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnWH.FillColor = System.Drawing.Color.Transparent
        Me.btnWH.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWH.ForeColor = System.Drawing.Color.Black
        Me.btnWH.HoverState.FillColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnWH.HoverState.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWH.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnWH.Location = New System.Drawing.Point(0, 0)
        Me.btnWH.Name = "btnWH"
        Me.btnWH.Size = New System.Drawing.Size(130, 28)
        Me.btnWH.TabIndex = 0
        Me.btnWH.Text = "Warehouse"
        '
        'btnReload
        '
        Me.btnReload.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnReload.BackColor = System.Drawing.SystemColors.Control
        Me.btnReload.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReload.ForeColor = System.Drawing.Color.Black
        Me.btnReload.Location = New System.Drawing.Point(975, 3)
        Me.btnReload.Name = "btnReload"
        Me.btnReload.Size = New System.Drawing.Size(84, 22)
        Me.btnReload.TabIndex = 1
        Me.btnReload.Text = "Reload All"
        Me.btnReload.UseVisualStyleBackColor = False
        '
        'cboSupplier
        '
        Me.cboSupplier.BackColor = System.Drawing.Color.Transparent
        Me.cboSupplier.BorderColor = System.Drawing.Color.Black
        Me.cboSupplier.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.cboSupplier.DefaultText = ""
        Me.cboSupplier.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.cboSupplier.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.cboSupplier.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.cboSupplier.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.cboSupplier.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboSupplier.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cboSupplier.ForeColor = System.Drawing.Color.Black
        Me.cboSupplier.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboSupplier.Location = New System.Drawing.Point(16, 70)
        Me.cboSupplier.Margin = New System.Windows.Forms.Padding(5)
        Me.cboSupplier.MaxLength = 50
        Me.cboSupplier.Name = "cboSupplier"
        Me.cboSupplier.PlaceholderForeColor = System.Drawing.Color.Black
        Me.cboSupplier.PlaceholderText = "Type here the supplier name"
        Me.cboSupplier.SelectedText = ""
        Me.cboSupplier.ShadowDecoration.BorderRadius = 0
        Me.cboSupplier.ShadowDecoration.Depth = 15
        Me.cboSupplier.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.cboSupplier.Size = New System.Drawing.Size(401, 36)
        Me.cboSupplier.TabIndex = 223
        Me.cboSupplier.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(12, 45)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(79, 21)
        Me.Label3.TabIndex = 222
        Me.Label3.Text = "Supplier:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(425, 45)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(61, 21)
        Me.Label9.TabIndex = 218
        Me.Label9.Text = "Search"
        '
        'cboSearch
        '
        Me.cboSearch.BackColor = System.Drawing.Color.Transparent
        Me.cboSearch.BorderColor = System.Drawing.Color.Black
        Me.cboSearch.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboSearch.DropDownHeight = 250
        Me.cboSearch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSearch.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboSearch.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cboSearch.ForeColor = System.Drawing.Color.Black
        Me.cboSearch.IntegralHeight = False
        Me.cboSearch.ItemHeight = 30
        Me.cboSearch.Items.AddRange(New Object() {"Invoice #", "DR #", "AWB/BL"})
        Me.cboSearch.Location = New System.Drawing.Point(429, 69)
        Me.cboSearch.Name = "cboSearch"
        Me.cboSearch.ShadowDecoration.BorderRadius = 0
        Me.cboSearch.ShadowDecoration.Depth = 15
        Me.cboSearch.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.cboSearch.Size = New System.Drawing.Size(166, 36)
        Me.cboSearch.TabIndex = 0
        '
        'btnViewRcvdDocs
        '
        Me.btnViewRcvdDocs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnViewRcvdDocs.BackColor = System.Drawing.Color.Transparent
        Me.btnViewRcvdDocs.BorderColor = System.Drawing.Color.DimGray
        Me.btnViewRcvdDocs.BorderRadius = 13
        Me.btnViewRcvdDocs.BorderThickness = 1
        Me.btnViewRcvdDocs.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnViewRcvdDocs.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnViewRcvdDocs.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewRcvdDocs.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnViewRcvdDocs.FillColor = System.Drawing.Color.Orange
        Me.btnViewRcvdDocs.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnViewRcvdDocs.ForeColor = System.Drawing.Color.White
        Me.btnViewRcvdDocs.Location = New System.Drawing.Point(855, 12)
        Me.btnViewRcvdDocs.Name = "btnViewRcvdDocs"
        Me.btnViewRcvdDocs.Size = New System.Drawing.Size(216, 30)
        Me.btnViewRcvdDocs.TabIndex = 2
        Me.btnViewRcvdDocs.Text = "View all recieved documents"
        '
        'txtSearch
        '
        Me.txtSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtSearch.BorderColor = System.Drawing.Color.Black
        Me.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtSearch.DefaultText = ""
        Me.txtSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSearch.ForeColor = System.Drawing.Color.Black
        Me.txtSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSearch.Location = New System.Drawing.Point(603, 69)
        Me.txtSearch.Margin = New System.Windows.Forms.Padding(5)
        Me.txtSearch.MaxLength = 50
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderForeColor = System.Drawing.Color.Black
        Me.txtSearch.PlaceholderText = "Type here..."
        Me.txtSearch.SelectedText = ""
        Me.txtSearch.ShadowDecoration.BorderRadius = 0
        Me.txtSearch.ShadowDecoration.Depth = 15
        Me.txtSearch.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtSearch.Size = New System.Drawing.Size(294, 36)
        Me.txtSearch.TabIndex = 217
        Me.txtSearch.TabStop = False
        '
        'btnReceive
        '
        Me.btnReceive.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnReceive.BackColor = System.Drawing.Color.Transparent
        Me.btnReceive.BorderRadius = 10
        Me.btnReceive.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnReceive.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnReceive.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnReceive.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnReceive.FillColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnReceive.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReceive.ForeColor = System.Drawing.Color.White
        Me.btnReceive.Location = New System.Drawing.Point(941, 859)
        Me.btnReceive.Name = "btnReceive"
        Me.btnReceive.Size = New System.Drawing.Size(131, 45)
        Me.btnReceive.TabIndex = 3
        Me.btnReceive.Text = "Received"
        Me.btnReceive.Visible = False
        '
        'CheckBox_RecAll
        '
        Me.CheckBox_RecAll.AutoSize = True
        Me.CheckBox_RecAll.BackColor = System.Drawing.Color.Transparent
        Me.CheckBox_RecAll.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.CheckBox_RecAll.CheckedState.BorderRadius = 0
        Me.CheckBox_RecAll.CheckedState.BorderThickness = 0
        Me.CheckBox_RecAll.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.CheckBox_RecAll.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox_RecAll.ForeColor = System.Drawing.Color.DimGray
        Me.CheckBox_RecAll.Location = New System.Drawing.Point(16, 114)
        Me.CheckBox_RecAll.Name = "CheckBox_RecAll"
        Me.CheckBox_RecAll.Size = New System.Drawing.Size(112, 29)
        Me.CheckBox_RecAll.TabIndex = 204
        Me.CheckBox_RecAll.Text = "Check All"
        Me.CheckBox_RecAll.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.CheckBox_RecAll.UncheckedState.BorderRadius = 0
        Me.CheckBox_RecAll.UncheckedState.BorderThickness = 0
        Me.CheckBox_RecAll.UncheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.CheckBox_RecAll.UseVisualStyleBackColor = False
        Me.CheckBox_RecAll.Visible = False
        '
        'lblNote
        '
        Me.lblNote.AutoSize = True
        Me.lblNote.BackColor = System.Drawing.Color.Transparent
        Me.lblNote.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Italic)
        Me.lblNote.ForeColor = System.Drawing.Color.DimGray
        Me.lblNote.Location = New System.Drawing.Point(190, 20)
        Me.lblNote.Name = "lblNote"
        Me.lblNote.Size = New System.Drawing.Size(338, 19)
        Me.lblNote.TabIndex = 115
        Me.lblNote.Text = "Note: Double-click the row to add receiving remarks." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.lblNote.Visible = False
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Impact", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.SeaGreen
        Me.lblTitle.Location = New System.Drawing.Point(10, 9)
        Me.lblTitle.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(175, 36)
        Me.lblTitle.TabIndex = 5
        Me.lblTitle.Text = "For Receiving"
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Panel2.Controls.Add(Me.DataGridView1)
        Me.Panel2.Location = New System.Drawing.Point(12, 172)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1060, 681)
        Me.Panel2.TabIndex = 226
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.DataGridView1.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.DarkGreen
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DarkGreen
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(11, 11)
        Me.DataGridView1.Name = "DataGridView1"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.RowHeadersVisible = False
        Me.DataGridView1.RowHeadersWidth = 51
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        Me.DataGridView1.RowsDefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(1039, 658)
        Me.DataGridView1.TabIndex = 4
        '
        'Project2_Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1084, 961)
        Me.Controls.Add(Me.Guna2GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Project2_Form"
        Me.Text = "Pro2Finance_Form"
        Me.Guna2GroupBox1.ResumeLayout(False)
        Me.Guna2GroupBox1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Guna2GroupBox1 As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents btnReload As Button
    Friend WithEvents lblNote As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents CheckBox_RecAll As Guna.UI2.WinForms.Guna2CheckBox
    Friend WithEvents btnReceive As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnViewRcvdDocs As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents cboSearch As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents cboSupplier As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnSP As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnWH As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnAll As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnExport As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents FolderBrowserDialog1 As FolderBrowserDialog
End Class
