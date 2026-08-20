<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class btnListaEspera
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(btnListaEspera))
        Me.picBoxListaEspera = New System.Windows.Forms.PictureBox
        CType(Me.picBoxListaEspera, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picBoxListaEspera
        '
        Me.picBoxListaEspera.AccessibleDescription = "&Informacion del Paciente"
        Me.picBoxListaEspera.AccessibleName = "&Informacion del Paciente"
        Me.picBoxListaEspera.BackColor = System.Drawing.Color.Transparent
        Me.picBoxListaEspera.Image = CType(resources.GetObject("picBoxListaEspera.Image"), System.Drawing.Image)
        Me.picBoxListaEspera.Location = New System.Drawing.Point(0, 0)
        Me.picBoxListaEspera.Name = "picBoxListaEspera"
        Me.picBoxListaEspera.Size = New System.Drawing.Size(50, 50)
        Me.picBoxListaEspera.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.picBoxListaEspera.TabIndex = 48
        Me.picBoxListaEspera.TabStop = False
        '
        'btnListaEspera
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.picBoxListaEspera)
        Me.Name = "btnListaEspera"
        Me.Size = New System.Drawing.Size(50, 50)
        CType(Me.picBoxListaEspera, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents picBoxListaEspera As System.Windows.Forms.PictureBox

End Class
