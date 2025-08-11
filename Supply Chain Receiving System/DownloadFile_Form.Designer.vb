<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DownloadFile_Form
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DownloadFile_Form))
        Me.GroupBoxTitle = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.Guna2GroupBox1 = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.lblNofile4 = New System.Windows.Forms.Label()
        Me.lblNofile3 = New System.Windows.Forms.Label()
        Me.lblNofile2 = New System.Windows.Forms.Label()
        Me.lblNofile1 = New System.Windows.Forms.Label()
        Me.btmBrowse = New Guna.UI2.WinForms.Guna2Button()
        Me.radBuyerRes3 = New Guna.UI2.WinForms.Guna2RadioButton()
        Me.radBuyerRes2 = New Guna.UI2.WinForms.Guna2RadioButton()
        Me.txtLocation = New Guna.UI2.WinForms.Guna2TextBox()
        Me.radBuyerRes1 = New Guna.UI2.WinForms.Guna2RadioButton()
        Me.radDelfile = New Guna.UI2.WinForms.Guna2RadioButton()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnDownload = New Guna.UI2.WinForms.Guna2Button()
        Me.txtSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.GroupBoxTitle.SuspendLayout()
        Me.Guna2GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBoxTitle
        '
        Me.GroupBoxTitle.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupBoxTitle.BackColor = System.Drawing.Color.Transparent
        Me.GroupBoxTitle.BorderColor = System.Drawing.Color.Black
        Me.GroupBoxTitle.BorderRadius = 10
        Me.GroupBoxTitle.BorderThickness = 5
        Me.GroupBoxTitle.Controls.Add(Me.Guna2GroupBox1)
        Me.GroupBoxTitle.Controls.Add(Me.txtSearch)
        Me.GroupBoxTitle.Controls.Add(Me.Label6)
        Me.GroupBoxTitle.CustomBorderColor = System.Drawing.Color.Transparent
        Me.GroupBoxTitle.FillColor = System.Drawing.Color.WhiteSmoke
        Me.GroupBoxTitle.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBoxTitle.ForeColor = System.Drawing.Color.Black
        Me.GroupBoxTitle.Location = New System.Drawing.Point(46, 27)
        Me.GroupBoxTitle.Name = "GroupBoxTitle"
        Me.GroupBoxTitle.Size = New System.Drawing.Size(990, 678)
        Me.GroupBoxTitle.TabIndex = 22
        Me.GroupBoxTitle.Text = "Files for Download"
        '
        'Guna2GroupBox1
        '
        Me.Guna2GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Guna2GroupBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GroupBox1.BorderColor = System.Drawing.Color.Black
        Me.Guna2GroupBox1.BorderRadius = 10
        Me.Guna2GroupBox1.Controls.Add(Me.lblNofile4)
        Me.Guna2GroupBox1.Controls.Add(Me.lblNofile3)
        Me.Guna2GroupBox1.Controls.Add(Me.lblNofile2)
        Me.Guna2GroupBox1.Controls.Add(Me.lblNofile1)
        Me.Guna2GroupBox1.Controls.Add(Me.btmBrowse)
        Me.Guna2GroupBox1.Controls.Add(Me.radBuyerRes3)
        Me.Guna2GroupBox1.Controls.Add(Me.radBuyerRes2)
        Me.Guna2GroupBox1.Controls.Add(Me.txtLocation)
        Me.Guna2GroupBox1.Controls.Add(Me.radBuyerRes1)
        Me.Guna2GroupBox1.Controls.Add(Me.radDelfile)
        Me.Guna2GroupBox1.Controls.Add(Me.Label4)
        Me.Guna2GroupBox1.Controls.Add(Me.btnDownload)
        Me.Guna2GroupBox1.CustomBorderColor = System.Drawing.Color.SeaGreen
        Me.Guna2GroupBox1.CustomBorderThickness = New System.Windows.Forms.Padding(3, 40, 3, 3)
        Me.Guna2GroupBox1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GroupBox1.ForeColor = System.Drawing.Color.White
        Me.Guna2GroupBox1.Location = New System.Drawing.Point(77, 167)
        Me.Guna2GroupBox1.Name = "Guna2GroupBox1"
        Me.Guna2GroupBox1.ShadowDecoration.BorderRadius = 20
        Me.Guna2GroupBox1.Size = New System.Drawing.Size(841, 407)
        Me.Guna2GroupBox1.TabIndex = 83
        Me.Guna2GroupBox1.Text = "Available Files"
        '
        'lblNofile4
        '
        Me.lblNofile4.AutoSize = True
        Me.lblNofile4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNofile4.ForeColor = System.Drawing.Color.Red
        Me.lblNofile4.Location = New System.Drawing.Point(463, 126)
        Me.lblNofile4.Name = "lblNofile4"
        Me.lblNofile4.Size = New System.Drawing.Size(104, 17)
        Me.lblNofile4.TabIndex = 18
        Me.lblNofile4.Text = "No file attached"
        Me.lblNofile4.Visible = False
        '
        'lblNofile3
        '
        Me.lblNofile3.AutoSize = True
        Me.lblNofile3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNofile3.ForeColor = System.Drawing.Color.Red
        Me.lblNofile3.Location = New System.Drawing.Point(463, 74)
        Me.lblNofile3.Name = "lblNofile3"
        Me.lblNofile3.Size = New System.Drawing.Size(104, 17)
        Me.lblNofile3.TabIndex = 17
        Me.lblNofile3.Text = "No file attached"
        Me.lblNofile3.Visible = False
        '
        'lblNofile2
        '
        Me.lblNofile2.AutoSize = True
        Me.lblNofile2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNofile2.ForeColor = System.Drawing.Color.Red
        Me.lblNofile2.Location = New System.Drawing.Point(86, 126)
        Me.lblNofile2.Name = "lblNofile2"
        Me.lblNofile2.Size = New System.Drawing.Size(104, 17)
        Me.lblNofile2.TabIndex = 16
        Me.lblNofile2.Text = "No file attached"
        Me.lblNofile2.Visible = False
        '
        'lblNofile1
        '
        Me.lblNofile1.AutoSize = True
        Me.lblNofile1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNofile1.ForeColor = System.Drawing.Color.Red
        Me.lblNofile1.Location = New System.Drawing.Point(86, 74)
        Me.lblNofile1.Name = "lblNofile1"
        Me.lblNofile1.Size = New System.Drawing.Size(104, 17)
        Me.lblNofile1.TabIndex = 15
        Me.lblNofile1.Text = "No file attached"
        Me.lblNofile1.Visible = False
        '
        'btmBrowse
        '
        Me.btmBrowse.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btmBrowse.BackColor = System.Drawing.Color.Transparent
        Me.btmBrowse.BorderRadius = 5
        Me.btmBrowse.BorderThickness = 1
        Me.btmBrowse.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btmBrowse.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btmBrowse.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btmBrowse.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btmBrowse.FillColor = System.Drawing.SystemColors.Control
        Me.btmBrowse.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btmBrowse.ForeColor = System.Drawing.Color.Black
        Me.btmBrowse.Location = New System.Drawing.Point(683, 266)
        Me.btmBrowse.Name = "btmBrowse"
        Me.btmBrowse.Size = New System.Drawing.Size(110, 35)
        Me.btmBrowse.TabIndex = 0
        Me.btmBrowse.Text = "Browse"
        '
        'radBuyerRes3
        '
        Me.radBuyerRes3.AutoSize = True
        Me.radBuyerRes3.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radBuyerRes3.CheckedState.BorderThickness = 0
        Me.radBuyerRes3.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radBuyerRes3.CheckedState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radBuyerRes3.CheckedState.InnerOffset = -4
        Me.radBuyerRes3.Enabled = False
        Me.radBuyerRes3.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.radBuyerRes3.ForeColor = System.Drawing.Color.Black
        Me.radBuyerRes3.Location = New System.Drawing.Point(445, 140)
        Me.radBuyerRes3.Name = "radBuyerRes3"
        Me.radBuyerRes3.Size = New System.Drawing.Size(337, 29)
        Me.radBuyerRes3.TabIndex = 3
        Me.radBuyerRes3.Text = "Buyer's Response file attachment 3"
        Me.radBuyerRes3.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.radBuyerRes3.UncheckedState.BorderThickness = 2
        Me.radBuyerRes3.UncheckedState.FillColor = System.Drawing.Color.Transparent
        Me.radBuyerRes3.UncheckedState.InnerColor = System.Drawing.Color.Transparent
        '
        'radBuyerRes2
        '
        Me.radBuyerRes2.AutoSize = True
        Me.radBuyerRes2.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radBuyerRes2.CheckedState.BorderThickness = 0
        Me.radBuyerRes2.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radBuyerRes2.CheckedState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radBuyerRes2.CheckedState.InnerOffset = -4
        Me.radBuyerRes2.Enabled = False
        Me.radBuyerRes2.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.radBuyerRes2.ForeColor = System.Drawing.Color.Black
        Me.radBuyerRes2.Location = New System.Drawing.Point(445, 89)
        Me.radBuyerRes2.Name = "radBuyerRes2"
        Me.radBuyerRes2.Size = New System.Drawing.Size(337, 29)
        Me.radBuyerRes2.TabIndex = 2
        Me.radBuyerRes2.Text = "Buyer's Response file attachment 2"
        Me.radBuyerRes2.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.radBuyerRes2.UncheckedState.BorderThickness = 2
        Me.radBuyerRes2.UncheckedState.FillColor = System.Drawing.Color.Transparent
        Me.radBuyerRes2.UncheckedState.InnerColor = System.Drawing.Color.Transparent
        '
        'txtLocation
        '
        Me.txtLocation.BackColor = System.Drawing.Color.Transparent
        Me.txtLocation.BorderColor = System.Drawing.Color.Black
        Me.txtLocation.BorderRadius = 20
        Me.txtLocation.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtLocation.DefaultText = ""
        Me.txtLocation.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtLocation.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtLocation.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtLocation.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtLocation.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtLocation.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLocation.ForeColor = System.Drawing.Color.Black
        Me.txtLocation.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtLocation.Location = New System.Drawing.Point(58, 258)
        Me.txtLocation.Margin = New System.Windows.Forms.Padding(6)
        Me.txtLocation.MaxLength = 3
        Me.txtLocation.Name = "txtLocation"
        Me.txtLocation.PlaceholderText = ""
        Me.txtLocation.ReadOnly = True
        Me.txtLocation.SelectedText = ""
        Me.txtLocation.ShadowDecoration.BorderRadius = 20
        Me.txtLocation.ShadowDecoration.Depth = 15
        Me.txtLocation.ShadowDecoration.Enabled = True
        Me.txtLocation.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtLocation.Size = New System.Drawing.Size(601, 43)
        Me.txtLocation.TabIndex = 14
        '
        'radBuyerRes1
        '
        Me.radBuyerRes1.AutoSize = True
        Me.radBuyerRes1.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radBuyerRes1.CheckedState.BorderThickness = 0
        Me.radBuyerRes1.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radBuyerRes1.CheckedState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radBuyerRes1.CheckedState.InnerOffset = -4
        Me.radBuyerRes1.Enabled = False
        Me.radBuyerRes1.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.radBuyerRes1.ForeColor = System.Drawing.Color.Black
        Me.radBuyerRes1.Location = New System.Drawing.Point(67, 140)
        Me.radBuyerRes1.Name = "radBuyerRes1"
        Me.radBuyerRes1.Size = New System.Drawing.Size(337, 29)
        Me.radBuyerRes1.TabIndex = 1
        Me.radBuyerRes1.Text = "Buyer's Response file attachment 1"
        Me.radBuyerRes1.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.radBuyerRes1.UncheckedState.BorderThickness = 2
        Me.radBuyerRes1.UncheckedState.FillColor = System.Drawing.Color.Transparent
        Me.radBuyerRes1.UncheckedState.InnerColor = System.Drawing.Color.Transparent
        '
        'radDelfile
        '
        Me.radDelfile.AutoSize = True
        Me.radDelfile.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radDelfile.CheckedState.BorderThickness = 0
        Me.radDelfile.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radDelfile.CheckedState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.radDelfile.CheckedState.InnerOffset = -4
        Me.radDelfile.Enabled = False
        Me.radDelfile.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.radDelfile.ForeColor = System.Drawing.Color.Black
        Me.radDelfile.Location = New System.Drawing.Point(67, 89)
        Me.radDelfile.Name = "radDelfile"
        Me.radDelfile.Size = New System.Drawing.Size(240, 29)
        Me.radDelfile.TabIndex = 0
        Me.radDelfile.Text = "Delivery file attachment"
        Me.radDelfile.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.radDelfile.UncheckedState.BorderThickness = 2
        Me.radDelfile.UncheckedState.FillColor = System.Drawing.Color.Transparent
        Me.radDelfile.UncheckedState.InnerColor = System.Drawing.Color.Transparent
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Impact", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.SeaGreen
        Me.Label4.Location = New System.Drawing.Point(62, 223)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(101, 29)
        Me.Label4.TabIndex = 12
        Me.Label4.Text = "Location:"
        '
        'btnDownload
        '
        Me.btnDownload.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnDownload.BackColor = System.Drawing.Color.Transparent
        Me.btnDownload.BorderRadius = 10
        Me.btnDownload.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnDownload.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnDownload.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnDownload.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnDownload.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDownload.ForeColor = System.Drawing.Color.White
        Me.btnDownload.Location = New System.Drawing.Point(357, 338)
        Me.btnDownload.Name = "btnDownload"
        Me.btnDownload.Size = New System.Drawing.Size(131, 45)
        Me.btnDownload.TabIndex = 2
        Me.btnDownload.Text = "Download"
        '
        'txtSearch
        '
        Me.txtSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtSearch.BorderColor = System.Drawing.Color.Black
        Me.txtSearch.BorderRadius = 15
        Me.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtSearch.DefaultText = ""
        Me.txtSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.ForeColor = System.Drawing.Color.Black
        Me.txtSearch.HoverState.BorderColor = System.Drawing.Color.LightGray
        Me.txtSearch.IconLeft = CType(resources.GetObject("txtSearch.IconLeft"), System.Drawing.Image)
        Me.txtSearch.IconLeftOffset = New System.Drawing.Point(5, 0)
        Me.txtSearch.Location = New System.Drawing.Point(77, 125)
        Me.txtSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderText = "Search P.O number"
        Me.txtSearch.SelectedText = ""
        Me.txtSearch.Size = New System.Drawing.Size(427, 35)
        Me.txtSearch.TabIndex = 82
        Me.txtSearch.TextOffset = New System.Drawing.Point(10, 0)
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.DimGray
        Me.Label6.Location = New System.Drawing.Point(74, 104)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(254, 17)
        Me.Label6.TabIndex = 81
        Me.Label6.Text = "Note: After typing, press Enter to search files"
        '
        'DownloadFile_Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.AutoScrollMargin = New System.Drawing.Size(0, 50)
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1084, 961)
        Me.Controls.Add(Me.GroupBoxTitle)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "DownloadFile_Form"
        Me.Text = "DownloadFile_Form"
        Me.GroupBoxTitle.ResumeLayout(False)
        Me.GroupBoxTitle.PerformLayout()
        Me.Guna2GroupBox1.ResumeLayout(False)
        Me.Guna2GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBoxTitle As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents Label6 As Label
    Friend WithEvents btmBrowse As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtLocation As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btnDownload As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2GroupBox1 As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents radDelfile As Guna.UI2.WinForms.Guna2RadioButton
    Friend WithEvents FolderBrowserDialog1 As FolderBrowserDialog
    Friend WithEvents radBuyerRes3 As Guna.UI2.WinForms.Guna2RadioButton
    Friend WithEvents radBuyerRes2 As Guna.UI2.WinForms.Guna2RadioButton
    Friend WithEvents radBuyerRes1 As Guna.UI2.WinForms.Guna2RadioButton
    Friend WithEvents lblNofile1 As Label
    Friend WithEvents lblNofile4 As Label
    Friend WithEvents lblNofile3 As Label
    Friend WithEvents lblNofile2 As Label
End Class
