<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_AnularRecepcion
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_AnularRecepcion))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Txt_DAU = New System.Windows.Forms.TextBox()
        Me.Txt_Nombre = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Cmb_CausaAnulacion = New System.Windows.Forms.ComboBox()
        Me.Txt_Fecha = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Txt_Usuario = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Txt_Observacion = New System.Windows.Forms.TextBox()
        Me.Cmd_Cerrar = New System.Windows.Forms.Button()
        Me.Cmd_Aceptar = New System.Windows.Forms.Button()
        Me.Btn_ImprimirDato100 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(45, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Nº DAU"
        '
        'Txt_DAU
        '
        Me.Txt_DAU.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Txt_DAU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Txt_DAU.Enabled = False
        Me.Txt_DAU.Location = New System.Drawing.Point(12, 25)
        Me.Txt_DAU.Name = "Txt_DAU"
        Me.Txt_DAU.Size = New System.Drawing.Size(100, 20)
        Me.Txt_DAU.TabIndex = 1
        '
        'Txt_Nombre
        '
        Me.Txt_Nombre.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Txt_Nombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Txt_Nombre.Enabled = False
        Me.Txt_Nombre.Location = New System.Drawing.Point(131, 25)
        Me.Txt_Nombre.Name = "Txt_Nombre"
        Me.Txt_Nombre.Size = New System.Drawing.Size(312, 20)
        Me.Txt_Nombre.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(131, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(49, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Paciente"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 60)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(93, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Seleccione Causa"
        '
        'Cmb_CausaAnulacion
        '
        Me.Cmb_CausaAnulacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_CausaAnulacion.FormattingEnabled = True
        Me.Cmb_CausaAnulacion.Location = New System.Drawing.Point(12, 76)
        Me.Cmb_CausaAnulacion.Name = "Cmb_CausaAnulacion"
        Me.Cmb_CausaAnulacion.Size = New System.Drawing.Size(251, 21)
        Me.Cmb_CausaAnulacion.TabIndex = 5
        '
        'Txt_Fecha
        '
        Me.Txt_Fecha.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Txt_Fecha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Txt_Fecha.Enabled = False
        Me.Txt_Fecha.Location = New System.Drawing.Point(269, 76)
        Me.Txt_Fecha.Name = "Txt_Fecha"
        Me.Txt_Fecha.Size = New System.Drawing.Size(100, 20)
        Me.Txt_Fecha.TabIndex = 7
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(269, 60)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(37, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Fecha"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(12, 115)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(43, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Usuario"
        '
        'Txt_Usuario
        '
        Me.Txt_Usuario.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Txt_Usuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Txt_Usuario.Enabled = False
        Me.Txt_Usuario.Location = New System.Drawing.Point(12, 131)
        Me.Txt_Usuario.Name = "Txt_Usuario"
        Me.Txt_Usuario.Size = New System.Drawing.Size(100, 20)
        Me.Txt_Usuario.TabIndex = 9
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(131, 115)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(67, 13)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Observación"
        '
        'Txt_Observacion
        '
        Me.Txt_Observacion.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Txt_Observacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Txt_Observacion.Location = New System.Drawing.Point(131, 131)
        Me.Txt_Observacion.Name = "Txt_Observacion"
        Me.Txt_Observacion.Size = New System.Drawing.Size(312, 20)
        Me.Txt_Observacion.TabIndex = 11
        '
        'Cmd_Cerrar
        '
        Me.Cmd_Cerrar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Delete
        Me.Cmd_Cerrar.Location = New System.Drawing.Point(389, 157)
        Me.Cmd_Cerrar.Name = "Cmd_Cerrar"
        Me.Cmd_Cerrar.Size = New System.Drawing.Size(54, 53)
        Me.Cmd_Cerrar.TabIndex = 12
        Me.Cmd_Cerrar.Text = "Salir"
        Me.Cmd_Cerrar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Cerrar.UseVisualStyleBackColor = True
        '
        'Cmd_Aceptar
        '
        Me.Cmd_Aceptar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.aceptar1
        Me.Cmd_Aceptar.Location = New System.Drawing.Point(329, 157)
        Me.Cmd_Aceptar.Name = "Cmd_Aceptar"
        Me.Cmd_Aceptar.Size = New System.Drawing.Size(54, 53)
        Me.Cmd_Aceptar.TabIndex = 13
        Me.Cmd_Aceptar.Text = "Aceptar"
        Me.Cmd_Aceptar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Aceptar.UseVisualStyleBackColor = True
        '
        'Btn_ImprimirDato100
        '
        Me.Btn_ImprimirDato100.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.PrinterSettings
        Me.Btn_ImprimirDato100.Location = New System.Drawing.Point(214, 157)
        Me.Btn_ImprimirDato100.Name = "Btn_ImprimirDato100"
        Me.Btn_ImprimirDato100.Size = New System.Drawing.Size(109, 53)
        Me.Btn_ImprimirDato100.TabIndex = 67
        Me.Btn_ImprimirDato100.Text = "Imp DAU 100%"
        Me.Btn_ImprimirDato100.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_ImprimirDato100.UseVisualStyleBackColor = True
        Me.Btn_ImprimirDato100.Visible = False
        '
        'FRM_AnularRecepcion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(456, 215)
        Me.Controls.Add(Me.Btn_ImprimirDato100)
        Me.Controls.Add(Me.Cmd_Cerrar)
        Me.Controls.Add(Me.Cmd_Aceptar)
        Me.Controls.Add(Me.Txt_Observacion)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Txt_Usuario)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Txt_Fecha)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Cmb_CausaAnulacion)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Txt_Nombre)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Txt_DAU)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimizeBox = False
        Me.Name = "FRM_AnularRecepcion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Anular DAU"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Txt_DAU As System.Windows.Forms.TextBox
    Friend WithEvents Txt_Nombre As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Cmb_CausaAnulacion As System.Windows.Forms.ComboBox
    Friend WithEvents Txt_Fecha As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Txt_Usuario As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Txt_Observacion As System.Windows.Forms.TextBox
    Friend WithEvents Cmd_Cerrar As System.Windows.Forms.Button
    Friend WithEvents Cmd_Aceptar As System.Windows.Forms.Button
    Friend WithEvents Btn_ImprimirDato100 As System.Windows.Forms.Button
End Class
