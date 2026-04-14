<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    ' Label declaration (IMPORTANT)
    Friend WithEvents lblStatus As System.Windows.Forms.Label

    'Dispose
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

    'Initialize UI
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblStatus = New Label()
        SuspendLayout()
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(120, 80)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(155, 20)
        lblStatus.TabIndex = 0
        lblStatus.Text = "Checking connection..."
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(420, 264)
        Controls.Add(lblStatus)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Gas Agency System"
        ResumeLayout(False)
        PerformLayout()
    End Sub

End Class