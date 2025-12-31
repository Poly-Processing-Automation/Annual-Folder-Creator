<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fmAbout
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
        txtAbout = New TextBox()
        SuspendLayout()
        ' 
        ' txtAbout
        ' 
        txtAbout.CausesValidation = False
        txtAbout.Enabled = False
        txtAbout.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtAbout.Location = New Point(0, 0)
        txtAbout.Multiline = True
        txtAbout.Name = "txtAbout"
        txtAbout.ReadOnly = True
        txtAbout.Size = New Size(166, 110)
        txtAbout.TabIndex = 0
        txtAbout.Text = "This program was created on 12/21/2024 by CJ Johnson."
        ' 
        ' fmAbout
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(166, 109)
        Controls.Add(txtAbout)
        MaximizeBox = False
        MinimizeBox = False
        Name = "fmAbout"
        StartPosition = FormStartPosition.CenterParent
        Text = "About"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtAbout As TextBox
End Class
