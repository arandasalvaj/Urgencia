<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class IconoCama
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
        Me.lblCategorizacion = New System.Windows.Forms.Label
        Me.SuspendLayout()
        '
        'lblCategorizacion
        '
        Me.lblCategorizacion.AutoSize = True
        Me.lblCategorizacion.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCategorizacion.Location = New System.Drawing.Point(-1, 11)
        Me.lblCategorizacion.Name = "lblCategorizacion"
        Me.lblCategorizacion.Size = New System.Drawing.Size(45, 13)
        Me.lblCategorizacion.TabIndex = 0
        Me.lblCategorizacion.Text = "Label1"
        '
        'IconoCama
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Controls.Add(Me.lblCategorizacion)
        Me.Name = "IconoCama"
        Me.Size = New System.Drawing.Size(36, 36)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblCategorizacion As System.Windows.Forms.Label

End Class
