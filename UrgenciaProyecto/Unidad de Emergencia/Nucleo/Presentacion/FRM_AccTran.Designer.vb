<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_AccTran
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_AccTran))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Cmd_Cerrar = New System.Windows.Forms.Button()
        Me.Cmd_Limpiar = New System.Windows.Forms.Button()
        Me.Cmd_Grabar = New System.Windows.Forms.Button()
        Me.ACC_ApellMaterPro = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.ACC_ApellPaterPro = New System.Windows.Forms.TextBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.ACC_NombrePro = New System.Windows.Forms.TextBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.ACC_RutPro = New System.Windows.Forms.TextBox()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.ACC_ApellMaterCon = New System.Windows.Forms.TextBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.ACC_ApellPaterCon = New System.Windows.Forms.TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.ACC_NombreCon = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.ACC_RutCon = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.ACC_VigenciaPoliza = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.ACC_NroPoliza = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.ACC_CIASegurosGlosa = New System.Windows.Forms.ComboBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.CbACC_TipoVehiculoGlosa = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.ACC_Comisaria = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.ACC_FechaParte = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.ACC_NroParte = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.CbACC_TipoAccidenteGlosa = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.CbACC_InvolucradoGlosa = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.ACC_HoraAccidente = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.ACC_FechaAccidente = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.ACC_Ubicacion = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ACC_NroPatente = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.Window
        Me.GroupBox1.Controls.Add(Me.Cmd_Cerrar)
        Me.GroupBox1.Controls.Add(Me.Cmd_Limpiar)
        Me.GroupBox1.Controls.Add(Me.Cmd_Grabar)
        Me.GroupBox1.Controls.Add(Me.ACC_ApellMaterPro)
        Me.GroupBox1.Controls.Add(Me.Label21)
        Me.GroupBox1.Controls.Add(Me.ACC_ApellPaterPro)
        Me.GroupBox1.Controls.Add(Me.Label22)
        Me.GroupBox1.Controls.Add(Me.ACC_NombrePro)
        Me.GroupBox1.Controls.Add(Me.Label23)
        Me.GroupBox1.Controls.Add(Me.ACC_RutPro)
        Me.GroupBox1.Controls.Add(Me.Label24)
        Me.GroupBox1.Controls.Add(Me.Label25)
        Me.GroupBox1.Controls.Add(Me.ACC_ApellMaterCon)
        Me.GroupBox1.Controls.Add(Me.Label20)
        Me.GroupBox1.Controls.Add(Me.ACC_ApellPaterCon)
        Me.GroupBox1.Controls.Add(Me.Label19)
        Me.GroupBox1.Controls.Add(Me.ACC_NombreCon)
        Me.GroupBox1.Controls.Add(Me.Label18)
        Me.GroupBox1.Controls.Add(Me.ACC_RutCon)
        Me.GroupBox1.Controls.Add(Me.Label17)
        Me.GroupBox1.Controls.Add(Me.Label16)
        Me.GroupBox1.Controls.Add(Me.ACC_VigenciaPoliza)
        Me.GroupBox1.Controls.Add(Me.Label15)
        Me.GroupBox1.Controls.Add(Me.ACC_NroPoliza)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Controls.Add(Me.ACC_CIASegurosGlosa)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.CbACC_TipoVehiculoGlosa)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.ACC_Comisaria)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.ACC_FechaParte)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.ACC_NroParte)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.CbACC_TipoAccidenteGlosa)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.CbACC_InvolucradoGlosa)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.ACC_HoraAccidente)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.ACC_FechaAccidente)
        Me.GroupBox1.Controls.Add(Me.Label12)
        Me.GroupBox1.Controls.Add(Me.ACC_Ubicacion)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.ACC_NroPatente)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(603, 475)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'Cmd_Cerrar
        '
        Me.Cmd_Cerrar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Delete
        Me.Cmd_Cerrar.Location = New System.Drawing.Point(528, 410)
        Me.Cmd_Cerrar.Name = "Cmd_Cerrar"
        Me.Cmd_Cerrar.Size = New System.Drawing.Size(61, 59)
        Me.Cmd_Cerrar.TabIndex = 83
        Me.Cmd_Cerrar.Text = "Salir"
        Me.Cmd_Cerrar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Cerrar.UseVisualStyleBackColor = True
        '
        'Cmd_Limpiar
        '
        Me.Cmd_Limpiar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.new1
        Me.Cmd_Limpiar.Location = New System.Drawing.Point(461, 410)
        Me.Cmd_Limpiar.Name = "Cmd_Limpiar"
        Me.Cmd_Limpiar.Size = New System.Drawing.Size(61, 59)
        Me.Cmd_Limpiar.TabIndex = 82
        Me.Cmd_Limpiar.Text = "Limpiar"
        Me.Cmd_Limpiar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Limpiar.UseVisualStyleBackColor = True
        '
        'Cmd_Grabar
        '
        Me.Cmd_Grabar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Save
        Me.Cmd_Grabar.Location = New System.Drawing.Point(391, 410)
        Me.Cmd_Grabar.Name = "Cmd_Grabar"
        Me.Cmd_Grabar.Size = New System.Drawing.Size(64, 59)
        Me.Cmd_Grabar.TabIndex = 81
        Me.Cmd_Grabar.Text = "Grabar"
        Me.Cmd_Grabar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Grabar.UseVisualStyleBackColor = True
        '
        'ACC_ApellMaterPro
        '
        Me.ACC_ApellMaterPro.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_ApellMaterPro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_ApellMaterPro.Location = New System.Drawing.Point(321, 359)
        Me.ACC_ApellMaterPro.Name = "ACC_ApellMaterPro"
        Me.ACC_ApellMaterPro.Size = New System.Drawing.Size(106, 20)
        Me.ACC_ApellMaterPro.TabIndex = 80
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(318, 343)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(86, 13)
        Me.Label21.TabIndex = 79
        Me.Label21.Text = "Apellido Materno"
        '
        'ACC_ApellPaterPro
        '
        Me.ACC_ApellPaterPro.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_ApellPaterPro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_ApellPaterPro.Location = New System.Drawing.Point(209, 359)
        Me.ACC_ApellPaterPro.Name = "ACC_ApellPaterPro"
        Me.ACC_ApellPaterPro.Size = New System.Drawing.Size(106, 20)
        Me.ACC_ApellPaterPro.TabIndex = 78
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(206, 343)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(84, 13)
        Me.Label22.TabIndex = 77
        Me.Label22.Text = "Apellido Paterno"
        '
        'ACC_NombrePro
        '
        Me.ACC_NombrePro.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_NombrePro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_NombrePro.Location = New System.Drawing.Point(97, 359)
        Me.ACC_NombrePro.Name = "ACC_NombrePro"
        Me.ACC_NombrePro.Size = New System.Drawing.Size(106, 20)
        Me.ACC_NombrePro.TabIndex = 76
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(94, 343)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(44, 13)
        Me.Label23.TabIndex = 75
        Me.Label23.Text = "Nombre"
        '
        'ACC_RutPro
        '
        Me.ACC_RutPro.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_RutPro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_RutPro.Location = New System.Drawing.Point(9, 359)
        Me.ACC_RutPro.Name = "ACC_RutPro"
        Me.ACC_RutPro.Size = New System.Drawing.Size(78, 20)
        Me.ACC_RutPro.TabIndex = 74
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(6, 343)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(24, 13)
        Me.Label24.TabIndex = 73
        Me.Label24.Text = "Rut"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.ForeColor = System.Drawing.Color.DarkRed
        Me.Label25.Location = New System.Drawing.Point(6, 316)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(105, 13)
        Me.Label25.TabIndex = 72
        Me.Label25.Text = "Datos Propietario"
        '
        'ACC_ApellMaterCon
        '
        Me.ACC_ApellMaterCon.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_ApellMaterCon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_ApellMaterCon.Location = New System.Drawing.Point(321, 274)
        Me.ACC_ApellMaterCon.Name = "ACC_ApellMaterCon"
        Me.ACC_ApellMaterCon.Size = New System.Drawing.Size(106, 20)
        Me.ACC_ApellMaterCon.TabIndex = 71
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(318, 258)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(86, 13)
        Me.Label20.TabIndex = 70
        Me.Label20.Text = "Apellido Materno"
        '
        'ACC_ApellPaterCon
        '
        Me.ACC_ApellPaterCon.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_ApellPaterCon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_ApellPaterCon.Location = New System.Drawing.Point(209, 274)
        Me.ACC_ApellPaterCon.Name = "ACC_ApellPaterCon"
        Me.ACC_ApellPaterCon.Size = New System.Drawing.Size(106, 20)
        Me.ACC_ApellPaterCon.TabIndex = 69
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(206, 258)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(84, 13)
        Me.Label19.TabIndex = 68
        Me.Label19.Text = "Apellido Paterno"
        '
        'ACC_NombreCon
        '
        Me.ACC_NombreCon.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_NombreCon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_NombreCon.Location = New System.Drawing.Point(97, 274)
        Me.ACC_NombreCon.Name = "ACC_NombreCon"
        Me.ACC_NombreCon.Size = New System.Drawing.Size(106, 20)
        Me.ACC_NombreCon.TabIndex = 67
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(94, 258)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(44, 13)
        Me.Label18.TabIndex = 66
        Me.Label18.Text = "Nombre"
        '
        'ACC_RutCon
        '
        Me.ACC_RutCon.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_RutCon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_RutCon.Location = New System.Drawing.Point(9, 274)
        Me.ACC_RutCon.Name = "ACC_RutCon"
        Me.ACC_RutCon.Size = New System.Drawing.Size(78, 20)
        Me.ACC_RutCon.TabIndex = 65
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(6, 258)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(24, 13)
        Me.Label17.TabIndex = 64
        Me.Label17.Text = "Rut"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.DarkRed
        Me.Label16.Location = New System.Drawing.Point(6, 231)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(102, 13)
        Me.Label16.TabIndex = 63
        Me.Label16.Text = "Datos Conductor"
        '
        'ACC_VigenciaPoliza
        '
        Me.ACC_VigenciaPoliza.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_VigenciaPoliza.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_VigenciaPoliza.Location = New System.Drawing.Point(378, 187)
        Me.ACC_VigenciaPoliza.Name = "ACC_VigenciaPoliza"
        Me.ACC_VigenciaPoliza.Size = New System.Drawing.Size(87, 20)
        Me.ACC_VigenciaPoliza.TabIndex = 62
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(375, 171)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(48, 13)
        Me.Label15.TabIndex = 61
        Me.Label15.Text = "Vigencia"
        '
        'ACC_NroPoliza
        '
        Me.ACC_NroPoliza.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_NroPoliza.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_NroPoliza.Location = New System.Drawing.Point(276, 187)
        Me.ACC_NroPoliza.Name = "ACC_NroPoliza"
        Me.ACC_NroPoliza.Size = New System.Drawing.Size(87, 20)
        Me.ACC_NroPoliza.TabIndex = 60
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(273, 171)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(55, 13)
        Me.Label14.TabIndex = 59
        Me.Label14.Text = "Nro Poliza"
        '
        'ACC_CIASegurosGlosa
        '
        Me.ACC_CIASegurosGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ACC_CIASegurosGlosa.FormattingEnabled = True
        Me.ACC_CIASegurosGlosa.Location = New System.Drawing.Point(140, 187)
        Me.ACC_CIASegurosGlosa.Name = "ACC_CIASegurosGlosa"
        Me.ACC_CIASegurosGlosa.Size = New System.Drawing.Size(121, 21)
        Me.ACC_CIASegurosGlosa.TabIndex = 58
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(137, 171)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(66, 13)
        Me.Label11.TabIndex = 57
        Me.Label11.Text = "CIA Seguros"
        '
        'CbACC_TipoVehiculoGlosa
        '
        Me.CbACC_TipoVehiculoGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbACC_TipoVehiculoGlosa.FormattingEnabled = True
        Me.CbACC_TipoVehiculoGlosa.Location = New System.Drawing.Point(9, 187)
        Me.CbACC_TipoVehiculoGlosa.Name = "CbACC_TipoVehiculoGlosa"
        Me.CbACC_TipoVehiculoGlosa.Size = New System.Drawing.Size(121, 21)
        Me.CbACC_TipoVehiculoGlosa.TabIndex = 56
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(6, 171)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(74, 13)
        Me.Label10.TabIndex = 55
        Me.Label10.Text = "Tipo Vehículo"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.DarkRed
        Me.Label9.Location = New System.Drawing.Point(6, 143)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(112, 13)
        Me.Label9.TabIndex = 54
        Me.Label9.Text = "Seguro Obligatorio"
        '
        'ACC_Comisaria
        '
        Me.ACC_Comisaria.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_Comisaria.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_Comisaria.Location = New System.Drawing.Point(312, 106)
        Me.ACC_Comisaria.Name = "ACC_Comisaria"
        Me.ACC_Comisaria.Size = New System.Drawing.Size(280, 20)
        Me.ACC_Comisaria.TabIndex = 53
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(309, 89)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(54, 13)
        Me.Label8.TabIndex = 52
        Me.Label8.Text = "Comisaría"
        '
        'ACC_FechaParte
        '
        Me.ACC_FechaParte.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_FechaParte.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_FechaParte.Location = New System.Drawing.Point(233, 105)
        Me.ACC_FechaParte.Name = "ACC_FechaParte"
        Me.ACC_FechaParte.Size = New System.Drawing.Size(66, 20)
        Me.ACC_FechaParte.TabIndex = 51
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(230, 88)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(65, 13)
        Me.Label7.TabIndex = 50
        Me.Label7.Text = "Fecha Parte"
        '
        'ACC_NroParte
        '
        Me.ACC_NroParte.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_NroParte.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_NroParte.Location = New System.Drawing.Point(140, 105)
        Me.ACC_NroParte.Name = "ACC_NroParte"
        Me.ACC_NroParte.Size = New System.Drawing.Size(85, 20)
        Me.ACC_NroParte.TabIndex = 49
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(137, 89)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(88, 13)
        Me.Label6.TabIndex = 48
        Me.Label6.Text = "Nro Parte Policial"
        '
        'CbACC_TipoAccidenteGlosa
        '
        Me.CbACC_TipoAccidenteGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbACC_TipoAccidenteGlosa.FormattingEnabled = True
        Me.CbACC_TipoAccidenteGlosa.Location = New System.Drawing.Point(9, 105)
        Me.CbACC_TipoAccidenteGlosa.Name = "CbACC_TipoAccidenteGlosa"
        Me.CbACC_TipoAccidenteGlosa.Size = New System.Drawing.Size(121, 21)
        Me.CbACC_TipoAccidenteGlosa.TabIndex = 47
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(6, 89)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(79, 13)
        Me.Label5.TabIndex = 46
        Me.Label5.Text = "Tipo Accidente"
        '
        'CbACC_InvolucradoGlosa
        '
        Me.CbACC_InvolucradoGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbACC_InvolucradoGlosa.FormattingEnabled = True
        Me.CbACC_InvolucradoGlosa.Location = New System.Drawing.Point(471, 56)
        Me.CbACC_InvolucradoGlosa.Name = "CbACC_InvolucradoGlosa"
        Me.CbACC_InvolucradoGlosa.Size = New System.Drawing.Size(121, 21)
        Me.CbACC_InvolucradoGlosa.TabIndex = 45
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(468, 41)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(87, 13)
        Me.Label4.TabIndex = 44
        Me.Label4.Text = "Tipo Involucrado"
        '
        'ACC_HoraAccidente
        '
        Me.ACC_HoraAccidente.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_HoraAccidente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_HoraAccidente.Location = New System.Drawing.Point(390, 58)
        Me.ACC_HoraAccidente.Name = "ACC_HoraAccidente"
        Me.ACC_HoraAccidente.Size = New System.Drawing.Size(66, 20)
        Me.ACC_HoraAccidente.TabIndex = 43
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(387, 41)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(52, 13)
        Me.Label13.TabIndex = 42
        Me.Label13.Text = "Hora Acc"
        '
        'ACC_FechaAccidente
        '
        Me.ACC_FechaAccidente.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_FechaAccidente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_FechaAccidente.Location = New System.Drawing.Point(312, 58)
        Me.ACC_FechaAccidente.Name = "ACC_FechaAccidente"
        Me.ACC_FechaAccidente.Size = New System.Drawing.Size(66, 20)
        Me.ACC_FechaAccidente.TabIndex = 41
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(309, 41)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(59, 13)
        Me.Label12.TabIndex = 40
        Me.Label12.Text = "Fecha Acc"
        '
        'ACC_Ubicacion
        '
        Me.ACC_Ubicacion.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_Ubicacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_Ubicacion.Location = New System.Drawing.Point(97, 57)
        Me.ACC_Ubicacion.Name = "ACC_Ubicacion"
        Me.ACC_Ubicacion.Size = New System.Drawing.Size(202, 20)
        Me.ACC_Ubicacion.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(94, 42)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(122, 13)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Lugar Accidente (Calles)"
        '
        'ACC_NroPatente
        '
        Me.ACC_NroPatente.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_NroPatente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_NroPatente.Location = New System.Drawing.Point(9, 57)
        Me.ACC_NroPatente.Name = "ACC_NroPatente"
        Me.ACC_NroPatente.Size = New System.Drawing.Size(78, 20)
        Me.ACC_NroPatente.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(6, 41)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Patente"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.DarkRed
        Me.Label1.Location = New System.Drawing.Point(6, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(101, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Datos Accidente"
        '
        'FRM_AccTran
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(627, 499)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_AccTran"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Accidente de Tránsito"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents ACC_NroPatente As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ACC_Ubicacion As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents CbACC_InvolucradoGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents ACC_HoraAccidente As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents ACC_FechaAccidente As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents ACC_ApellMaterPro As System.Windows.Forms.TextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents ACC_ApellPaterPro As System.Windows.Forms.TextBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents ACC_NombrePro As System.Windows.Forms.TextBox
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents ACC_RutPro As System.Windows.Forms.TextBox
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents ACC_ApellMaterCon As System.Windows.Forms.TextBox
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents ACC_ApellPaterCon As System.Windows.Forms.TextBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents ACC_NombreCon As System.Windows.Forms.TextBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents ACC_RutCon As System.Windows.Forms.TextBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents ACC_VigenciaPoliza As System.Windows.Forms.TextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents ACC_NroPoliza As System.Windows.Forms.TextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents ACC_CIASegurosGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents CbACC_TipoVehiculoGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents ACC_Comisaria As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents ACC_FechaParte As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents ACC_NroParte As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents CbACC_TipoAccidenteGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Cmd_Cerrar As System.Windows.Forms.Button
    Friend WithEvents Cmd_Limpiar As System.Windows.Forms.Button
    Friend WithEvents Cmd_Grabar As System.Windows.Forms.Button
End Class
