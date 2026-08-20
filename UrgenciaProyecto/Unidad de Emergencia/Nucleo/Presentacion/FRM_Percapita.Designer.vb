<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_Percapita
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.OpN = New System.Windows.Forms.RadioButton()
        Me.OpS = New System.Windows.Forms.RadioButton()
        Me.OKButton = New System.Windows.Forms.Button()
        Me.CancelarButton = New System.Windows.Forms.Button()
        Me.CConsultorio = New System.Windows.Forms.ComboBox()
        Me.LbConsultorio = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.OpN)
        Me.GroupBox1.Controls.Add(Me.OpS)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(196, 54)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Percápita"
        '
        'OpN
        '
        Me.OpN.AutoSize = True
        Me.OpN.Location = New System.Drawing.Point(112, 19)
        Me.OpN.Name = "OpN"
        Me.OpN.Size = New System.Drawing.Size(39, 17)
        Me.OpN.TabIndex = 1
        Me.OpN.TabStop = True
        Me.OpN.Text = "No"
        Me.OpN.UseVisualStyleBackColor = True
        '
        'OpS
        '
        Me.OpS.AutoSize = True
        Me.OpS.Location = New System.Drawing.Point(16, 19)
        Me.OpS.Name = "OpS"
        Me.OpS.Size = New System.Drawing.Size(36, 17)
        Me.OpS.TabIndex = 1
        Me.OpS.TabStop = True
        Me.OpS.Text = "Sí"
        Me.OpS.UseVisualStyleBackColor = True
        '
        'OKButton
        '
        Me.OKButton.Location = New System.Drawing.Point(224, 25)
        Me.OKButton.Name = "OKButton"
        Me.OKButton.Size = New System.Drawing.Size(75, 23)
        Me.OKButton.TabIndex = 1
        Me.OKButton.Text = "Grabar"
        Me.OKButton.UseVisualStyleBackColor = True
        '
        'CancelarButton
        '
        Me.CancelarButton.Location = New System.Drawing.Point(224, 64)
        Me.CancelarButton.Name = "CancelarButton"
        Me.CancelarButton.Size = New System.Drawing.Size(75, 23)
        Me.CancelarButton.TabIndex = 2
        Me.CancelarButton.Text = "Salir"
        Me.CancelarButton.UseVisualStyleBackColor = True
        Me.CancelarButton.Visible = False
        '
        'CConsultorio
        '
        Me.CConsultorio.BackColor = System.Drawing.Color.LightSteelBlue
        Me.CConsultorio.FormattingEnabled = True
        Me.CConsultorio.Location = New System.Drawing.Point(12, 85)
        Me.CConsultorio.Name = "CConsultorio"
        Me.CConsultorio.Size = New System.Drawing.Size(192, 21)
        Me.CConsultorio.TabIndex = 3
        '
        'LbConsultorio
        '
        Me.LbConsultorio.AutoSize = True
        Me.LbConsultorio.Location = New System.Drawing.Point(12, 69)
        Me.LbConsultorio.Name = "LbConsultorio"
        Me.LbConsultorio.Size = New System.Drawing.Size(59, 13)
        Me.LbConsultorio.TabIndex = 4
        Me.LbConsultorio.Text = "Consultorio"
        '
        'FRM_Percapita
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(311, 113)
        Me.ControlBox = False
        Me.Controls.Add(Me.LbConsultorio)
        Me.Controls.Add(Me.CConsultorio)
        Me.Controls.Add(Me.CancelarButton)
        Me.Controls.Add(Me.OKButton)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FRM_Percapita"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ingreso Paciente Percápita"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents OpN As System.Windows.Forms.RadioButton
    Friend WithEvents OpS As System.Windows.Forms.RadioButton
    Friend WithEvents OKButton As System.Windows.Forms.Button
    Friend WithEvents CancelarButton As System.Windows.Forms.Button
    Friend WithEvents CConsultorio As System.Windows.Forms.ComboBox
    Friend WithEvents LbConsultorio As System.Windows.Forms.Label
End Class
