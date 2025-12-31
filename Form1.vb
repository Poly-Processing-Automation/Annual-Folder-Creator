Imports System.IO

Public Class Form1
    Private defaultDir As String = My.Settings.Default_Folder
    Private Sub BtnPickFolder_Click(sender As Object, e As EventArgs) Handles btnPickCopyFolder.Click
        Dim dialog = New FolderBrowserDialog
        dialog.Description = "Choose folder to be copied."
        dialog.SelectedPath = defaultDir
        If DialogResult.OK = dialog.ShowDialog Then
            txtFoldertoCopy.Text = dialog.SelectedPath
        End If
    End Sub

    Private Sub BtnPickCreateFolder_Click(sender As Object, e As EventArgs) Handles btnPickCreateFolder.Click
        Dim dialog = New FolderBrowserDialog
        dialog.Description = "Choose folder in which to create the new folder."
        dialog.SelectedPath = Directory.GetParent(txtFoldertoCopy.Text).ToString & "\" & Date.Today.Year + 1
        If DialogResult.OK = dialog.ShowDialog Then
            Select Case ckboxAddSuffix.CheckState
                Case CheckState.Checked
                    txtFoldertoCreate.Text = dialog.SelectedPath & " Current Approval Files"
                Case Else
                    txtFoldertoCreate.Text = dialog.SelectedPath
            End Select
        End If
    End Sub

    Private Sub BtnExecute_Click(sender As Object, e As EventArgs) Handles btnExecute.Click
        Dim i As Integer
        ProgressBar1.Value = 1
        txtQty.Text = 0
        lbFolders.Items.Clear()
        If Not Directory.Exists(txtFoldertoCopy.Text) Then
            MsgBox("Copy folder not found.", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Cannot Execute")
            Exit Sub
        End If
        If Not Directory.Exists(txtFoldertoCreate.Text) Then
            Directory.CreateDirectory(txtFoldertoCreate.Text)
        Else
            MsgBox("A folder by that name already exists.", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Cannot Execute")
            Exit Sub
        End If
        Try
            For Each Dir As String In Directory.GetDirectories(txtFoldertoCopy.Text)
                Dim relPath = Dir.Substring(txtFoldertoCopy.Text.Length + 1)
                lbFolders.Items.Add(relPath)
                ProgressBar1.Maximum = Dir.Length + 1
                ProgressBar1.Show()
                ProgressBar1.Value = 1
                btnExecute.Enabled = False
            Next
        Catch ex As Exception
            MsgBox("An error has occurred and the folder was not created. Make sure you have entered a valid create folder.", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Cannot Execute")
            Exit Sub
        End Try

        For i = 0 To lbFolders.Items.Count - 1
            Directory.CreateDirectory(txtFoldertoCreate.Text & "/" & lbFolders.Items(i))
            txtQty.Text = i
            ProgressBar1.Increment(i + 1)
        Next
        Try
            Directory.Move(txtFoldertoCopy.Text, Trim(txtFoldertoCopy.Text.Replace("Current Approval Files", "")))
        Catch ex As Exception
            'do nothing because the folder did not have a suffix to start with
        End Try
        MsgBox("Folder successfully created.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Success!")
    End Sub

    Private Sub CkboxAddSuffix_CheckedChanged(sender As Object, e As EventArgs) Handles ckboxAddSuffix.CheckedChanged
        Select Case ckboxAddSuffix.CheckState
            Case CheckState.Checked
                txtFoldertoCreate.Text = txtFoldertoCreate.Text.Replace(" Current Approval Files", "") & " Current Approval Files"
            Case Else
                txtFoldertoCreate.Text = txtFoldertoCreate.Text.Replace(" Current Approval Files", "")
        End Select
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btnExecute.Enabled = True
        txtFoldertoCopy.Text = defaultDir & "\" & Date.Today.Year & " Current Approval Files"
        Select Case ckboxAddSuffix.CheckState
            Case CheckState.Checked
                txtFoldertoCreate.Text = defaultDir & "\" & Date.Today.Year + 1 & " Current Approval Files"
            Case Else
                txtFoldertoCreate.Text = defaultDir & "\" & Date.Today.Year + 1
        End Select
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs)
        MsgBox("This program was created on 12/21/2024 by CJ Johnson", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "About")
    End Sub

    Private Sub AboutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click
        Dim About = New fmAbout()
        About.Show()
    End Sub

    Private Sub InstructionsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InstructionsToolStripMenuItem.Click
        Dim RetVal
        RetVal = Shell("hh.exe " & Environment.CurrentDirectory & "\Annual Folder Creator Help.chm", vbNormalFocus)
    End Sub

    Private Sub EditLocToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditLocToolStripMenuItem.Click
        Dim dialog = New FolderBrowserDialog
        dialog.SelectedPath = Directory.GetParent(txtFoldertoCopy.Text).ToString & "\"
        dialog.Description = "Choose new default folder."
        If DialogResult.OK = dialog.ShowDialog Then
            defaultDir = dialog.SelectedPath
            My.Settings.Default_Folder = defaultDir
            My.Settings.Save()
            txtFoldertoCopy.Text = defaultDir & "\" & Date.Today.Year & " Current Approval Files"
            Select Case ckboxAddSuffix.CheckState
                Case CheckState.Checked
                    txtFoldertoCreate.Text = defaultDir & "\" & Date.Today.Year + 1 & " Current Approval Files"
                Case Else
                    txtFoldertoCreate.Text = defaultDir & "\" & Date.Today.Year + 1
            End Select
        End If
    End Sub

    Private Sub txtFoldertoCopy_TextChanged(sender As Object, e As EventArgs) Handles txtFoldertoCopy.TextChanged
        If txtFoldertoCopy.TextLength = 0 Or txtFoldertoCreate.TextLength = 0 Then
            btnExecute.Enabled = False
        Else
            btnExecute.Enabled = True
        End If
        ProgressBar1.Hide()
        txtQty.Clear()
        lbFolders.Items.Clear()
    End Sub

    Private Sub txtFoldertoCreate_TextChanged(sender As Object, e As EventArgs) Handles txtFoldertoCreate.TextChanged
        If txtFoldertoCopy.TextLength = 0 Or txtFoldertoCreate.TextLength = 0 Then
            btnExecute.Enabled = False
        Else
            btnExecute.Enabled = True
        End If
        ProgressBar1.Hide()
        txtQty.Clear()
        lbFolders.Items.Clear()
    End Sub
End Class
'
