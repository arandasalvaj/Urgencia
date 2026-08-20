<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SalaDeCamas
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.fpnlSala = New System.Windows.Forms.FlowLayoutPanel
        Me.gboxComboSala = New System.Windows.Forms.GroupBox
        Me.gboxComboSala.SuspendLayout()
        Me.SuspendLayout()
        '
        'fpnlSala
        '
        Me.fpnlSala.AutoSize = True
        Me.fpnlSala.Location = New System.Drawing.Point(6, 19)
        Me.fpnlSala.MaximumSize = New System.Drawing.Size(119, 0)
        Me.fpnlSala.Name = "fpnlSala"
        Me.fpnlSala.Size = New System.Drawing.Size(78, 36)
        Me.fpnlSala.TabIndex = 0
        '
        'gboxComboSala
        '
        Me.gboxComboSala.AutoSize = True
        Me.gboxComboSala.BackColor = System.Drawing.Color.Transparent
        Me.gboxComboSala.Controls.Add(Me.fpnlSala)
        Me.gboxComboSala.Location = New System.Drawing.Point(2, 0)
        Me.gboxComboSala.Name = "gboxComboSala"
        Me.gboxComboSala.Size = New System.Drawing.Size(90, 76)
        Me.gboxComboSala.TabIndex = 1
        Me.gboxComboSala.TabStop = False
        Me.gboxComboSala.Text = "Nombre de sala"
        '
        'SalaDeCamas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.BackColor = System.Drawing.Color.Transparent
        Me.Controls.Add(Me.gboxComboSala)
        Me.Name = "SalaDeCamas"
        Me.Size = New System.Drawing.Size(136, 79)
        Me.gboxComboSala.ResumeLayout(False)
        Me.gboxComboSala.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents fpnlSala As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents gboxComboSala As System.Windows.Forms.GroupBox

End Class
