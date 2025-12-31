<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Label1 = New Label()
        txtFoldertoCopy = New TextBox()
        btnPickCopyFolder = New Button()
        ckboxRemoveSuffix = New CheckBox()
        ckboxAddSuffix = New CheckBox()
        btnPickCreateFolder = New Button()
        txtFoldertoCreate = New TextBox()
        Label2 = New Label()
        btnExecute = New Button()
        ProgressBar1 = New ProgressBar()
        lbFolders = New ListBox()
        Label3 = New Label()
        txtQty = New TextBox()
        Label4 = New Label()
        ToolTip1 = New ToolTip(components)
        HelpProvider1 = New HelpProvider()
        MenuStrip1 = New MenuStrip()
        HelpToolStripMenuItem1 = New ToolStripMenuItem()
        AboutToolStripMenuItem = New ToolStripMenuItem()
        InstructionsToolStripMenuItem = New ToolStripMenuItem()
        ToolStripSeparator1 = New ToolStripSeparator()
        EditLocToolStripMenuItem = New ToolStripMenuItem()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 45)
        Label1.Name = "Label1"
        Label1.Size = New Size(85, 15)
        Label1.TabIndex = 0
        Label1.Text = "Folder to Copy"
        ' 
        ' txtFoldertoCopy
        ' 
        txtFoldertoCopy.Location = New Point(95, 41)
        txtFoldertoCopy.Name = "txtFoldertoCopy"
        txtFoldertoCopy.Size = New Size(518, 23)
        txtFoldertoCopy.TabIndex = 1
        ToolTip1.SetToolTip(txtFoldertoCopy, "The default folder to be copied is the current year folder.")
        ' 
        ' btnPickCopyFolder
        ' 
        btnPickCopyFolder.BackColor = SystemColors.ActiveCaption
        btnPickCopyFolder.Location = New Point(616, 38)
        btnPickCopyFolder.Name = "btnPickCopyFolder"
        btnPickCopyFolder.Size = New Size(35, 24)
        btnPickCopyFolder.TabIndex = 2
        btnPickCopyFolder.Text = ". . ."
        ToolTip1.SetToolTip(btnPickCopyFolder, "Choose folder to copy (override default)")
        btnPickCopyFolder.UseVisualStyleBackColor = False
        ' 
        ' ckboxRemoveSuffix
        ' 
        ckboxRemoveSuffix.AutoSize = True
        ckboxRemoveSuffix.Checked = True
        ckboxRemoveSuffix.CheckState = CheckState.Checked
        ckboxRemoveSuffix.Location = New Point(653, 41)
        ckboxRemoveSuffix.Name = "ckboxRemoveSuffix"
        HelpProvider1.SetShowHelp(ckboxRemoveSuffix, True)
        ckboxRemoveSuffix.Size = New Size(101, 19)
        ckboxRemoveSuffix.TabIndex = 3
        ckboxRemoveSuffix.Text = "Remove Suffix"
        ToolTip1.SetToolTip(ckboxRemoveSuffix, "If checked, the program will remove " & vbCrLf & """Current Approval File Folder"" from" & vbCrLf & "the name of the copied folder." & vbCrLf)
        ckboxRemoveSuffix.UseVisualStyleBackColor = False
        ' 
        ' ckboxAddSuffix
        ' 
        ckboxAddSuffix.AutoSize = True
        ckboxAddSuffix.Checked = True
        ckboxAddSuffix.CheckState = CheckState.Checked
        ckboxAddSuffix.Location = New Point(653, 81)
        ckboxAddSuffix.Name = "ckboxAddSuffix"
        ckboxAddSuffix.Size = New Size(80, 19)
        ckboxAddSuffix.TabIndex = 7
        ckboxAddSuffix.Text = "Add Suffix"
        ToolTip1.SetToolTip(ckboxAddSuffix, "If checked, the program will append " & vbCrLf & """Current Approval File Folder"" to" & vbCrLf & "the name of the new folder.")
        ckboxAddSuffix.UseVisualStyleBackColor = False
        ' 
        ' btnPickCreateFolder
        ' 
        btnPickCreateFolder.BackColor = SystemColors.ActiveCaption
        btnPickCreateFolder.Location = New Point(616, 78)
        btnPickCreateFolder.Name = "btnPickCreateFolder"
        btnPickCreateFolder.Size = New Size(35, 24)
        btnPickCreateFolder.TabIndex = 6
        btnPickCreateFolder.Text = ". . ."
        ToolTip1.SetToolTip(btnPickCreateFolder, "Choose folder to create (override default)")
        btnPickCreateFolder.UseVisualStyleBackColor = False
        ' 
        ' txtFoldertoCreate
        ' 
        txtFoldertoCreate.Location = New Point(95, 81)
        txtFoldertoCreate.Name = "txtFoldertoCreate"
        txtFoldertoCreate.Size = New Size(518, 23)
        txtFoldertoCreate.TabIndex = 5
        ToolTip1.SetToolTip(txtFoldertoCreate, "Defaults to path of copy folder.")
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(6, 85)
        Label2.Name = "Label2"
        Label2.Size = New Size(91, 15)
        Label2.TabIndex = 4
        Label2.Text = "Folder to Create"
        ' 
        ' btnExecute
        ' 
        btnExecute.BackColor = SystemColors.ActiveCaption
        btnExecute.Font = New Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnExecute.Location = New Point(12, 133)
        btnExecute.Name = "btnExecute"
        btnExecute.Size = New Size(235, 124)
        btnExecute.TabIndex = 8
        btnExecute.Text = "Create New Folder"
        ToolTip1.SetToolTip(btnExecute, "Copy the current year folder to a new folder for the new year.")
        btnExecute.UseMnemonic = False
        btnExecute.UseVisualStyleBackColor = False
        ' 
        ' ProgressBar1
        ' 
        ProgressBar1.Location = New Point(12, 275)
        ProgressBar1.Name = "ProgressBar1"
        ProgressBar1.Size = New Size(235, 27)
        ProgressBar1.TabIndex = 9
        ProgressBar1.Visible = False
        ' 
        ' lbFolders
        ' 
        lbFolders.FormattingEnabled = True
        lbFolders.Location = New Point(267, 133)
        lbFolders.Name = "lbFolders"
        lbFolders.Size = New Size(384, 169)
        lbFolders.TabIndex = 10
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(267, 115)
        Label3.Name = "Label3"
        Label3.Size = New Size(83, 15)
        Label3.TabIndex = 11
        Label3.Text = "Folder Names:"
        ' 
        ' txtQty
        ' 
        txtQty.Enabled = False
        txtQty.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtQty.Location = New Point(676, 265)
        txtQty.Name = "txtQty"
        txtQty.Size = New Size(66, 33)
        txtQty.TabIndex = 12
        txtQty.WordWrap = False
        ' 
        ' Label4
        ' 
        Label4.Location = New Point(676, 216)
        Label4.Name = "Label4"
        Label4.Size = New Size(66, 46)
        Label4.TabIndex = 13
        Label4.Text = "# of Sub" & vbCrLf & "Folders Created:"
        ' 
        ' ToolTip1
        ' 
        ToolTip1.AutomaticDelay = 200
        ' 
        ' HelpProvider1
        ' 
        HelpProvider1.HelpNamespace = "D:\Documents\Visual Studio 2022\Source\Repos\Annual Folder Creator\Annual Folder Creator Help.chm"
        ' 
        ' MenuStrip1
        ' 
        HelpProvider1.SetHelpKeyword(MenuStrip1, "Overview")
        HelpProvider1.SetHelpString(MenuStrip1, "Overview")
        MenuStrip1.Items.AddRange(New ToolStripItem() {HelpToolStripMenuItem1})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        HelpProvider1.SetShowHelp(MenuStrip1, True)
        MenuStrip1.Size = New Size(754, 24)
        MenuStrip1.TabIndex = 14
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' HelpToolStripMenuItem1
        ' 
        HelpToolStripMenuItem1.Alignment = ToolStripItemAlignment.Right
        HelpToolStripMenuItem1.DropDownItems.AddRange(New ToolStripItem() {AboutToolStripMenuItem, InstructionsToolStripMenuItem, ToolStripSeparator1, EditLocToolStripMenuItem})
        HelpToolStripMenuItem1.Name = "HelpToolStripMenuItem1"
        HelpToolStripMenuItem1.Size = New Size(44, 20)
        HelpToolStripMenuItem1.Text = "&Help"
        ' 
        ' AboutToolStripMenuItem
        ' 
        AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        AboutToolStripMenuItem.Size = New Size(184, 22)
        AboutToolStripMenuItem.Text = "&About..."
        ' 
        ' InstructionsToolStripMenuItem
        ' 
        InstructionsToolStripMenuItem.Name = "InstructionsToolStripMenuItem"
        InstructionsToolStripMenuItem.Size = New Size(184, 22)
        InstructionsToolStripMenuItem.Text = "Instructions"
        ' 
        ' ToolStripSeparator1
        ' 
        ToolStripSeparator1.Name = "ToolStripSeparator1"
        ToolStripSeparator1.Size = New Size(181, 6)
        ' 
        ' EditLocToolStripMenuItem
        ' 
        EditLocToolStripMenuItem.Name = "EditLocToolStripMenuItem"
        EditLocToolStripMenuItem.Size = New Size(184, 22)
        EditLocToolStripMenuItem.Text = "Edit Default Location"
        ' 
        ' Form1
        ' 
        AcceptButton = btnExecute
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ControlLight
        ClientSize = New Size(754, 311)
        Controls.Add(Label4)
        Controls.Add(txtQty)
        Controls.Add(Label3)
        Controls.Add(lbFolders)
        Controls.Add(ProgressBar1)
        Controls.Add(btnExecute)
        Controls.Add(ckboxAddSuffix)
        Controls.Add(btnPickCreateFolder)
        Controls.Add(txtFoldertoCreate)
        Controls.Add(Label2)
        Controls.Add(ckboxRemoveSuffix)
        Controls.Add(btnPickCopyFolder)
        Controls.Add(txtFoldertoCopy)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        HelpButton = True
        HelpProvider1.SetHelpKeyword(Me, "Overview")
        HelpProvider1.SetHelpNavigator(Me, HelpNavigator.KeywordIndex)
        HelpProvider1.SetHelpString(Me, "Overview")
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        KeyPreview = True
        MainMenuStrip = MenuStrip1
        MaximizeBox = False
        MaximumSize = New Size(770, 350)
        MinimumSize = New Size(770, 350)
        Name = "Form1"
        HelpProvider1.SetShowHelp(Me, True)
        StartPosition = FormStartPosition.CenterScreen
        Text = "Annual Folder Creator"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtFoldertoCopy As TextBox
    Friend WithEvents btnPickCopyFolder As Button
    Friend WithEvents ckboxRemoveSuffix As CheckBox
    Friend WithEvents ckboxAddSuffix As CheckBox
    Friend WithEvents btnPickCreateFolder As Button
    Friend WithEvents txtFoldertoCreate As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents btnExecute As Button
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents lbFolders As ListBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtQty As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents HelpProvider1 As HelpProvider
    Friend WithEvents HelpToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents InstructionsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents EditLocToolStripMenuItem As ToolStripMenuItem

End Class
