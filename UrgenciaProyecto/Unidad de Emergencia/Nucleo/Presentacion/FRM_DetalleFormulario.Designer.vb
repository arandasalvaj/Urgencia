<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_DetalleFormulario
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_DetalleFormulario))
        Me.RPA_FOR_FechaDigit = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Txt_HoraDigit = New System.Windows.Forms.TextBox()
        Me.Txt_Usuario = New System.Windows.Forms.TextBox()
        Me.RPA_FOR_FechaForm = New System.Windows.Forms.TextBox()
        Me.Txt_HoraForm = New System.Windows.Forms.TextBox()
        Me.Txt_EstadoDAU = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Cmd_Cerrar = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'RPA_FOR_FechaDigit
        '
        Me.RPA_FOR_FechaDigit.BackColor = System.Drawing.Color.LightSteelBlue
        Me.RPA_FOR_FechaDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RPA_FOR_FechaDigit.Enabled = False
        Me.RPA_FOR_FechaDigit.Location = New System.Drawing.Point(9, 32)
        Me.RPA_FOR_FechaDigit.Name = "RPA_FOR_FechaDigit"
        Me.RPA_FOR_FechaDigit.Size = New System.Drawing.Size(100, 20)
        Me.RPA_FOR_FechaDigit.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(87, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Fecha Digitación"
        '
        'Txt_HoraDigit
        '
        Me.Txt_HoraDigit.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Txt_HoraDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Txt_HoraDigit.Enabled = False
        Me.Txt_HoraDigit.Location = New System.Drawing.Point(124, 32)
        Me.Txt_HoraDigit.Name = "Txt_HoraDigit"
        Me.Txt_HoraDigit.Size = New System.Drawing.Size(77, 20)
        Me.Txt_HoraDigit.TabIndex = 2
        '
        'Txt_Usuario
        '
        Me.Txt_Usuario.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Txt_Usuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Txt_Usuario.Enabled = False
        Me.Txt_Usuario.Location = New System.Drawing.Point(9, 82)
        Me.Txt_Usuario.Name = "Txt_Usuario"
        Me.Txt_Usuario.Size = New System.Drawing.Size(100, 20)
        Me.Txt_Usuario.TabIndex = 3
        '
        'RPA_FOR_FechaForm
        '
        Me.RPA_FOR_FechaForm.BackColor = System.Drawing.Color.LightSteelBlue
        Me.RPA_FOR_FechaForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RPA_FOR_FechaForm.Enabled = False
        Me.RPA_FOR_FechaForm.Location = New System.Drawing.Point(9, 130)
        Me.RPA_FOR_FechaForm.Name = "RPA_FOR_FechaForm"
        Me.RPA_FOR_FechaForm.Size = New System.Drawing.Size(100, 20)
        Me.RPA_FOR_FechaForm.TabIndex = 4
        '
        'Txt_HoraForm
        '
        Me.Txt_HoraForm.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Txt_HoraForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Txt_HoraForm.Enabled = False
        Me.Txt_HoraForm.Location = New System.Drawing.Point(124, 130)
        Me.Txt_HoraForm.Name = "Txt_HoraForm"
        Me.Txt_HoraForm.Size = New System.Drawing.Size(78, 20)
        Me.Txt_HoraForm.TabIndex = 5
        '
        'Txt_EstadoDAU
        '
        Me.Txt_EstadoDAU.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Txt_EstadoDAU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Txt_EstadoDAU.Enabled = False
        Me.Txt_EstadoDAU.Location = New System.Drawing.Point(55, 182)
        Me.Txt_EstadoDAU.Name = "Txt_EstadoDAU"
        Me.Txt_EstadoDAU.Size = New System.Drawing.Size(100, 20)
        Me.Txt_EstadoDAU.TabIndex = 6
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.Txt_EstadoDAU)
        Me.GroupBox1.Controls.Add(Me.RPA_FOR_FechaDigit)
        Me.GroupBox1.Controls.Add(Me.Txt_HoraForm)
        Me.GroupBox1.Controls.Add(Me.Txt_HoraDigit)
        Me.GroupBox1.Controls.Add(Me.RPA_FOR_FechaForm)
        Me.GroupBox1.Controls.Add(Me.Txt_Usuario)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(216, 213)
        Me.GroupBox1.TabIndex = 7
        Me.GroupBox1.TabStop = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(55, 166)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(66, 13)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "Estado DAU"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(121, 114)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(81, 13)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Hora Formulario"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(6, 116)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(88, 13)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Fecha Formulario"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 66)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(43, 13)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Usuario"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(121, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(80, 13)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Hora Digitación"
        '
        'Cmd_Cerrar
        '
        Me.Cmd_Cerrar.Location = New System.Drawing.Point(70, 231)
        Me.Cmd_Cerrar.Name = "Cmd_Cerrar"
        Me.Cmd_Cerrar.Size = New System.Drawing.Size(75, 23)
        Me.Cmd_Cerrar.TabIndex = 8
        Me.Cmd_Cerrar.Text = "Cerrar"
        Me.Cmd_Cerrar.UseVisualStyleBackColor = True
        '
        'FRM_DetalleFormulario
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(243, 266)
        Me.Controls.Add(Me.Cmd_Cerrar)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FRM_DetalleFormulario"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Detalle Formulario"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents RPA_FOR_FechaDigit As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Txt_HoraDigit As System.Windows.Forms.TextBox
    Friend WithEvents Txt_Usuario As System.Windows.Forms.TextBox
    Friend WithEvents RPA_FOR_FechaForm As System.Windows.Forms.TextBox
    Friend WithEvents Txt_HoraForm As System.Windows.Forms.TextBox
    Friend WithEvents Txt_EstadoDAU As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Cmd_Cerrar As System.Windows.Forms.Button
End Class
