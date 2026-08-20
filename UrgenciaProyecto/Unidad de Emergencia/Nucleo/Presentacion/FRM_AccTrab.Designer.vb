<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_AccTrab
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_AccTrab))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Cmd_Cerrar = New System.Windows.Forms.Button()
        Me.Cmd_Limpiar = New System.Windows.Forms.Button()
        Me.Cmd_Grabar = New System.Windows.Forms.Button()
        Me.ACC_Numero = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.ACC_Fono = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.ACC_Calle = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TAB_Comuna_Glosa = New System.Windows.Forms.ComboBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.TAB_Ciudad_Glosa = New System.Windows.Forms.ComboBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.TAB_Region_Glosa = New System.Windows.Forms.ComboBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.ACC_HoraAccidente = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.ACC_FechaAccidente = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.ACC_Ubicacion = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txt_giroEmpresa = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.ACC_RutEmp = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.ACC_NombreEmp = New System.Windows.Forms.TextBox()
        Me.TAB_AgeCausa = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.CbACC_DiaGlosa = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.CbACC_MecanismoGlosa = New System.Windows.Forms.ComboBox()
        Me.CbACC_OcupacionGlosa = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.ACC_Ocasion2 = New System.Windows.Forms.RadioButton()
        Me.ACC_Ocasion1 = New System.Windows.Forms.RadioButton()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.Window
        Me.GroupBox1.Controls.Add(Me.Cmd_Cerrar)
        Me.GroupBox1.Controls.Add(Me.Cmd_Limpiar)
        Me.GroupBox1.Controls.Add(Me.Cmd_Grabar)
        Me.GroupBox1.Controls.Add(Me.ACC_Numero)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.ACC_Fono)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.ACC_Calle)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.TAB_Comuna_Glosa)
        Me.GroupBox1.Controls.Add(Me.Label16)
        Me.GroupBox1.Controls.Add(Me.TAB_Ciudad_Glosa)
        Me.GroupBox1.Controls.Add(Me.Label15)
        Me.GroupBox1.Controls.Add(Me.TAB_Region_Glosa)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Controls.Add(Me.ACC_HoraAccidente)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.ACC_FechaAccidente)
        Me.GroupBox1.Controls.Add(Me.Label12)
        Me.GroupBox1.Controls.Add(Me.ACC_Ubicacion)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.txt_giroEmpresa)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.ACC_RutEmp)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.ACC_NombreEmp)
        Me.GroupBox1.Controls.Add(Me.TAB_AgeCausa)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.CbACC_DiaGlosa)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.CbACC_MecanismoGlosa)
        Me.GroupBox1.Controls.Add(Me.CbACC_OcupacionGlosa)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(479, 479)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'Cmd_Cerrar
        '
        Me.Cmd_Cerrar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Delete
        Me.Cmd_Cerrar.Location = New System.Drawing.Point(412, 405)
        Me.Cmd_Cerrar.Name = "Cmd_Cerrar"
        Me.Cmd_Cerrar.Size = New System.Drawing.Size(61, 59)
        Me.Cmd_Cerrar.TabIndex = 54
        Me.Cmd_Cerrar.Text = "Salir"
        Me.Cmd_Cerrar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Cerrar.UseVisualStyleBackColor = True
        '
        'Cmd_Limpiar
        '
        Me.Cmd_Limpiar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.new1
        Me.Cmd_Limpiar.Location = New System.Drawing.Point(340, 405)
        Me.Cmd_Limpiar.Name = "Cmd_Limpiar"
        Me.Cmd_Limpiar.Size = New System.Drawing.Size(61, 59)
        Me.Cmd_Limpiar.TabIndex = 53
        Me.Cmd_Limpiar.Text = "Limpiar"
        Me.Cmd_Limpiar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Limpiar.UseVisualStyleBackColor = True
        '
        'Cmd_Grabar
        '
        Me.Cmd_Grabar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Save
        Me.Cmd_Grabar.Location = New System.Drawing.Point(270, 405)
        Me.Cmd_Grabar.Name = "Cmd_Grabar"
        Me.Cmd_Grabar.Size = New System.Drawing.Size(64, 59)
        Me.Cmd_Grabar.TabIndex = 52
        Me.Cmd_Grabar.Text = "Grabar"
        Me.Cmd_Grabar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Grabar.UseVisualStyleBackColor = True
        '
        'ACC_Numero
        '
        Me.ACC_Numero.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_Numero.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_Numero.Location = New System.Drawing.Point(334, 367)
        Me.ACC_Numero.Name = "ACC_Numero"
        Me.ACC_Numero.Size = New System.Drawing.Size(61, 20)
        Me.ACC_Numero.TabIndex = 51
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(404, 349)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(31, 13)
        Me.Label10.TabIndex = 50
        Me.Label10.Text = "Fono"
        '
        'ACC_Fono
        '
        Me.ACC_Fono.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_Fono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_Fono.Location = New System.Drawing.Point(407, 367)
        Me.ACC_Fono.Name = "ACC_Fono"
        Me.ACC_Fono.Size = New System.Drawing.Size(61, 20)
        Me.ACC_Fono.TabIndex = 49
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(331, 349)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(19, 13)
        Me.Label9.TabIndex = 48
        Me.Label9.Text = "Nº"
        '
        'ACC_Calle
        '
        Me.ACC_Calle.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_Calle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_Calle.Location = New System.Drawing.Point(10, 367)
        Me.ACC_Calle.Name = "ACC_Calle"
        Me.ACC_Calle.Size = New System.Drawing.Size(308, 20)
        Me.ACC_Calle.TabIndex = 47
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(10, 349)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(30, 13)
        Me.Label8.TabIndex = 46
        Me.Label8.Text = "Calle"
        '
        'TAB_Comuna_Glosa
        '
        Me.TAB_Comuna_Glosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_Comuna_Glosa.FormattingEnabled = True
        Me.TAB_Comuna_Glosa.Location = New System.Drawing.Point(301, 309)
        Me.TAB_Comuna_Glosa.Name = "TAB_Comuna_Glosa"
        Me.TAB_Comuna_Glosa.Size = New System.Drawing.Size(121, 21)
        Me.TAB_Comuna_Glosa.TabIndex = 45
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(300, 293)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(46, 13)
        Me.Label16.TabIndex = 44
        Me.Label16.Text = "Comuna"
        '
        'TAB_Ciudad_Glosa
        '
        Me.TAB_Ciudad_Glosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_Ciudad_Glosa.FormattingEnabled = True
        Me.TAB_Ciudad_Glosa.Location = New System.Drawing.Point(152, 310)
        Me.TAB_Ciudad_Glosa.Name = "TAB_Ciudad_Glosa"
        Me.TAB_Ciudad_Glosa.Size = New System.Drawing.Size(121, 21)
        Me.TAB_Ciudad_Glosa.TabIndex = 43
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(149, 293)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(51, 13)
        Me.Label15.TabIndex = 42
        Me.Label15.Text = "Provincia"
        '
        'TAB_Region_Glosa
        '
        Me.TAB_Region_Glosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_Region_Glosa.FormattingEnabled = True
        Me.TAB_Region_Glosa.Location = New System.Drawing.Point(6, 310)
        Me.TAB_Region_Glosa.Name = "TAB_Region_Glosa"
        Me.TAB_Region_Glosa.Size = New System.Drawing.Size(121, 21)
        Me.TAB_Region_Glosa.TabIndex = 41
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(10, 293)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(41, 13)
        Me.Label14.TabIndex = 40
        Me.Label14.Text = "Region"
        '
        'ACC_HoraAccidente
        '
        Me.ACC_HoraAccidente.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_HoraAccidente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_HoraAccidente.Location = New System.Drawing.Point(402, 258)
        Me.ACC_HoraAccidente.Name = "ACC_HoraAccidente"
        Me.ACC_HoraAccidente.Size = New System.Drawing.Size(66, 20)
        Me.ACC_HoraAccidente.TabIndex = 39
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(404, 242)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(52, 13)
        Me.Label13.TabIndex = 38
        Me.Label13.Text = "Hora Acc"
        '
        'ACC_FechaAccidente
        '
        Me.ACC_FechaAccidente.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_FechaAccidente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_FechaAccidente.Location = New System.Drawing.Point(301, 258)
        Me.ACC_FechaAccidente.Name = "ACC_FechaAccidente"
        Me.ACC_FechaAccidente.Size = New System.Drawing.Size(66, 20)
        Me.ACC_FechaAccidente.TabIndex = 37
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(300, 242)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(59, 13)
        Me.Label12.TabIndex = 36
        Me.Label12.Text = "Fecha Acc"
        '
        'ACC_Ubicacion
        '
        Me.ACC_Ubicacion.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_Ubicacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_Ubicacion.Location = New System.Drawing.Point(10, 258)
        Me.ACC_Ubicacion.Name = "ACC_Ubicacion"
        Me.ACC_Ubicacion.Size = New System.Drawing.Size(271, 20)
        Me.ACC_Ubicacion.TabIndex = 35
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(9, 238)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(85, 13)
        Me.Label11.TabIndex = 34
        Me.Label11.Text = "Lugar Accidente"
        '
        'txt_giroEmpresa
        '
        Me.txt_giroEmpresa.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_giroEmpresa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_giroEmpresa.Location = New System.Drawing.Point(134, 213)
        Me.txt_giroEmpresa.Name = "txt_giroEmpresa"
        Me.txt_giroEmpresa.Size = New System.Drawing.Size(225, 20)
        Me.txt_giroEmpresa.TabIndex = 18
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(134, 197)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(26, 13)
        Me.Label7.TabIndex = 17
        Me.Label7.Text = "Giro"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(10, 149)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(68, 13)
        Me.Label5.TabIndex = 13
        Me.Label5.Text = "Rut Empresa"
        '
        'ACC_RutEmp
        '
        Me.ACC_RutEmp.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_RutEmp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_RutEmp.Location = New System.Drawing.Point(10, 165)
        Me.ACC_RutEmp.Name = "ACC_RutEmp"
        Me.ACC_RutEmp.Size = New System.Drawing.Size(90, 20)
        Me.ACC_RutEmp.TabIndex = 14
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(134, 149)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(119, 13)
        Me.Label6.TabIndex = 15
        Me.Label6.Text = "Nombre o Razón Social"
        '
        'ACC_NombreEmp
        '
        Me.ACC_NombreEmp.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_NombreEmp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_NombreEmp.Location = New System.Drawing.Point(134, 165)
        Me.ACC_NombreEmp.Name = "ACC_NombreEmp"
        Me.ACC_NombreEmp.Size = New System.Drawing.Size(334, 20)
        Me.ACC_NombreEmp.TabIndex = 16
        '
        'TAB_AgeCausa
        '
        Me.TAB_AgeCausa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_AgeCausa.FormattingEnabled = True
        Me.TAB_AgeCausa.Location = New System.Drawing.Point(6, 114)
        Me.TAB_AgeCausa.Name = "TAB_AgeCausa"
        Me.TAB_AgeCausa.Size = New System.Drawing.Size(121, 21)
        Me.TAB_AgeCausa.TabIndex = 8
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(6, 98)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(76, 13)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Agente Casual"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(149, 98)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 13)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "Día Semana"
        '
        'CbACC_DiaGlosa
        '
        Me.CbACC_DiaGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbACC_DiaGlosa.FormattingEnabled = True
        Me.CbACC_DiaGlosa.Location = New System.Drawing.Point(152, 114)
        Me.CbACC_DiaGlosa.Name = "CbACC_DiaGlosa"
        Me.CbACC_DiaGlosa.Size = New System.Drawing.Size(121, 21)
        Me.CbACC_DiaGlosa.TabIndex = 10
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(298, 98)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(61, 13)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "Mecanismo"
        '
        'CbACC_MecanismoGlosa
        '
        Me.CbACC_MecanismoGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbACC_MecanismoGlosa.FormattingEnabled = True
        Me.CbACC_MecanismoGlosa.Location = New System.Drawing.Point(301, 114)
        Me.CbACC_MecanismoGlosa.Name = "CbACC_MecanismoGlosa"
        Me.CbACC_MecanismoGlosa.Size = New System.Drawing.Size(121, 21)
        Me.CbACC_MecanismoGlosa.TabIndex = 12
        '
        'CbACC_OcupacionGlosa
        '
        Me.CbACC_OcupacionGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbACC_OcupacionGlosa.FormattingEnabled = True
        Me.CbACC_OcupacionGlosa.Location = New System.Drawing.Point(301, 45)
        Me.CbACC_OcupacionGlosa.Name = "CbACC_OcupacionGlosa"
        Me.CbACC_OcupacionGlosa.Size = New System.Drawing.Size(121, 21)
        Me.CbACC_OcupacionGlosa.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(307, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(115, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Ocupación o Actividad"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.ACC_Ocasion2)
        Me.GroupBox2.Controls.Add(Me.ACC_Ocasion1)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 19)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(287, 47)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Ocasión"
        '
        'ACC_Ocasion2
        '
        Me.ACC_Ocasion2.AutoSize = True
        Me.ACC_Ocasion2.Location = New System.Drawing.Point(179, 19)
        Me.ACC_Ocasion2.Name = "ACC_Ocasion2"
        Me.ACC_Ocasion2.Size = New System.Drawing.Size(88, 17)
        Me.ACC_Ocasion2.TabIndex = 1
        Me.ACC_Ocasion2.TabStop = True
        Me.ACC_Ocasion2.Text = "En el Trabajo"
        Me.ACC_Ocasion2.UseVisualStyleBackColor = True
        '
        'ACC_Ocasion1
        '
        Me.ACC_Ocasion1.AutoSize = True
        Me.ACC_Ocasion1.Location = New System.Drawing.Point(46, 19)
        Me.ACC_Ocasion1.Name = "ACC_Ocasion1"
        Me.ACC_Ocasion1.Size = New System.Drawing.Size(94, 17)
        Me.ACC_Ocasion1.TabIndex = 1
        Me.ACC_Ocasion1.TabStop = True
        Me.ACC_Ocasion1.Text = "En el Trayecto"
        Me.ACC_Ocasion1.UseVisualStyleBackColor = True
        '
        'FRM_AccTrab
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(502, 497)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_AccTrab"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Accidente de Trabajo"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents ACC_Ocasion2 As System.Windows.Forms.RadioButton
    Friend WithEvents ACC_Ocasion1 As System.Windows.Forms.RadioButton
    Friend WithEvents CbACC_OcupacionGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TAB_AgeCausa As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents CbACC_DiaGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents CbACC_MecanismoGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents ACC_RutEmp As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents ACC_NombreEmp As System.Windows.Forms.TextBox
    Friend WithEvents txt_giroEmpresa As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents TAB_Comuna_Glosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents TAB_Ciudad_Glosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents TAB_Region_Glosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents ACC_HoraAccidente As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents ACC_FechaAccidente As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents ACC_Ubicacion As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents ACC_Numero As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents ACC_Fono As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents ACC_Calle As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Cmd_Cerrar As System.Windows.Forms.Button
    Friend WithEvents Cmd_Limpiar As System.Windows.Forms.Button
    Friend WithEvents Cmd_Grabar As System.Windows.Forms.Button
End Class
