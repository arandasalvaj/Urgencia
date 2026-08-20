<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class btnImprimir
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(btnImprimir))
        Me.picBoxImprimir = New System.Windows.Forms.PictureBox
        CType(Me.picBoxImprimir, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picBoxImprimir
        '
        Me.picBoxImprimir.AccessibleDescription = "&Imprimir"
        Me.picBoxImprimir.AccessibleName = "&Imprimir"
        Me.picBoxImprimir.BackColor = System.Drawing.Color.Transparent
        Me.picBoxImprimir.Image = CType(resources.GetObject("picBoxImprimir.Image"), System.Drawing.Image)
        Me.picBoxImprimir.Location = New System.Drawing.Point(0, 0)
        Me.picBoxImprimir.Name = "picBoxImprimir"
        Me.picBoxImprimir.Size = New System.Drawing.Size(50, 50)
        Me.picBoxImprimir.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.picBoxImprimir.TabIndex = 82
        Me.picBoxImprimir.TabStop = False
        '
        'btnImprimir
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.picBoxImprimir)
        Me.Name = "btnImprimir"
        Me.Size = New System.Drawing.Size(50, 50)
        CType(Me.picBoxImprimir, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents picBoxImprimir As System.Windows.Forms.PictureBox

End Class
