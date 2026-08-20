<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BtnAgregar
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
        Me.btn = New System.Windows.Forms.PictureBox()
        CType(Me.btn, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btn
        '
        Me.btn.Image = Global.Solicitario.Imagenes.btn_retroceso_e
        Me.btn.InitialImage = Global.Solicitario.Imagenes.btn_retroceso_e
        Me.btn.Location = New System.Drawing.Point(0, 0)
        Me.btn.Name = "btn"
        Me.btn.Size = New System.Drawing.Size(50, 50)
        Me.btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.btn.TabIndex = 0
        Me.btn.TabStop = False
        '
        'BtnAgregar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btn)
        Me.Name = "BtnAgregar"
        Me.Size = New System.Drawing.Size(50, 50)
        CType(Me.btn, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btn As System.Windows.Forms.PictureBox

End Class
