<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class btnEliminar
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(btnEliminar))
        Me.picBoxEliminar = New System.Windows.Forms.PictureBox
        CType(Me.picBoxEliminar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picBoxEliminar
        '
        Me.picBoxEliminar.AccessibleDescription = "&Salir"
        Me.picBoxEliminar.AccessibleName = "&Salir"
        Me.picBoxEliminar.BackColor = System.Drawing.Color.Transparent
        Me.picBoxEliminar.Image = CType(resources.GetObject("picBoxEliminar.Image"), System.Drawing.Image)
        Me.picBoxEliminar.Location = New System.Drawing.Point(0, 0)
        Me.picBoxEliminar.Name = "picBoxEliminar"
        Me.picBoxEliminar.Size = New System.Drawing.Size(50, 50)
        Me.picBoxEliminar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.picBoxEliminar.TabIndex = 80
        Me.picBoxEliminar.TabStop = False
        '
        'btnEliminar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.picBoxEliminar)
        Me.Name = "btnEliminar"
        Me.Size = New System.Drawing.Size(50, 50)
        CType(Me.picBoxEliminar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents picBoxEliminar As System.Windows.Forms.PictureBox

End Class
