<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_AccEsco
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_AccEsco))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ACC_Ocasion3 = New System.Windows.Forms.RadioButton()
        Me.ACC_Ocasion2 = New System.Windows.Forms.RadioButton()
        Me.ACC_Ocasion1 = New System.Windows.Forms.RadioButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TAB_AgeCausaGlosa = New System.Windows.Forms.ComboBox()
        Me.CbACC_DiaGlosa = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CbACC_MecanismoGlosa = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.ACC_RutEmp = New System.Windows.Forms.TextBox()
        Me.ACC_NombreEmp = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TAB_ColegioGlosa = New System.Windows.Forms.ComboBox()
        Me.cmb_tipoEstablecimiento = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cmb_establecimiento = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.TAB_CursoGlosa = New System.Windows.Forms.ComboBox()
        Me.TAB_JornadaGlosa = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.ACC_Ubicacion = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.ACC_FechaAccidente = New System.Windows.Forms.TextBox()
        Me.ACC_HoraAccidente = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.TAB_Region_Glosa = New System.Windows.Forms.ComboBox()
        Me.TAB_Ciudad_Glosa = New System.Windows.Forms.ComboBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.TAB_Comuna_Glosa = New System.Windows.Forms.ComboBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.ACC_Observacion = New System.Windows.Forms.RichTextBox()
        Me.Cmd_Cerrar = New System.Windows.Forms.Button()
        Me.Cmd_Limpiar = New System.Windows.Forms.Button()
        Me.Cmd_Grabar = New System.Windows.Forms.Button()
        Me.btn_AgregarEstablecimientos = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.ACC_Ocasion3)
        Me.GroupBox1.Controls.Add(Me.ACC_Ocasion2)
        Me.GroupBox1.Controls.Add(Me.ACC_Ocasion1)
        Me.GroupBox1.Location = New System.Drawing.Point(9, 9)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(590, 50)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Ocasión"
        '
        'ACC_Ocasion3
        '
        Me.ACC_Ocasion3.AutoSize = True
        Me.ACC_Ocasion3.Location = New System.Drawing.Point(296, 19)
        Me.ACC_Ocasion3.Name = "ACC_Ocasion3"
        Me.ACC_Ocasion3.Size = New System.Drawing.Size(50, 17)
        Me.ACC_Ocasion3.TabIndex = 1
        Me.ACC_Ocasion3.TabStop = True
        Me.ACC_Ocasion3.Text = "Otros"
        Me.ACC_Ocasion3.UseVisualStyleBackColor = True
        '
        'ACC_Ocasion2
        '
        Me.ACC_Ocasion2.AutoSize = True
        Me.ACC_Ocasion2.Location = New System.Drawing.Point(172, 19)
        Me.ACC_Ocasion2.Name = "ACC_Ocasion2"
        Me.ACC_Ocasion2.Size = New System.Drawing.Size(87, 17)
        Me.ACC_Ocasion2.TabIndex = 1
        Me.ACC_Ocasion2.TabStop = True
        Me.ACC_Ocasion2.Text = "En el Colegio"
        Me.ACC_Ocasion2.UseVisualStyleBackColor = True
        '
        'ACC_Ocasion1
        '
        Me.ACC_Ocasion1.AutoSize = True
        Me.ACC_Ocasion1.Location = New System.Drawing.Point(50, 19)
        Me.ACC_Ocasion1.Name = "ACC_Ocasion1"
        Me.ACC_Ocasion1.Size = New System.Drawing.Size(94, 17)
        Me.ACC_Ocasion1.TabIndex = 1
        Me.ACC_Ocasion1.TabStop = True
        Me.ACC_Ocasion1.Text = "En el Trayecto"
        Me.ACC_Ocasion1.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(9, 71)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(76, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Agente Casual"
        '
        'TAB_AgeCausaGlosa
        '
        Me.TAB_AgeCausaGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_AgeCausaGlosa.FormattingEnabled = True
        Me.TAB_AgeCausaGlosa.Location = New System.Drawing.Point(12, 87)
        Me.TAB_AgeCausaGlosa.Name = "TAB_AgeCausaGlosa"
        Me.TAB_AgeCausaGlosa.Size = New System.Drawing.Size(121, 21)
        Me.TAB_AgeCausaGlosa.TabIndex = 2
        '
        'CbACC_DiaGlosa
        '
        Me.CbACC_DiaGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbACC_DiaGlosa.FormattingEnabled = True
        Me.CbACC_DiaGlosa.Location = New System.Drawing.Point(147, 87)
        Me.CbACC_DiaGlosa.Name = "CbACC_DiaGlosa"
        Me.CbACC_DiaGlosa.Size = New System.Drawing.Size(121, 21)
        Me.CbACC_DiaGlosa.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(144, 71)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(67, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Día Semana"
        '
        'CbACC_MecanismoGlosa
        '
        Me.CbACC_MecanismoGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbACC_MecanismoGlosa.FormattingEnabled = True
        Me.CbACC_MecanismoGlosa.Location = New System.Drawing.Point(285, 87)
        Me.CbACC_MecanismoGlosa.Name = "CbACC_MecanismoGlosa"
        Me.CbACC_MecanismoGlosa.Size = New System.Drawing.Size(121, 21)
        Me.CbACC_MecanismoGlosa.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(317, 71)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(61, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Mecanismo"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(12, 122)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(24, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Rut"
        '
        'ACC_RutEmp
        '
        Me.ACC_RutEmp.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_RutEmp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_RutEmp.Location = New System.Drawing.Point(15, 138)
        Me.ACC_RutEmp.Name = "ACC_RutEmp"
        Me.ACC_RutEmp.Size = New System.Drawing.Size(90, 20)
        Me.ACC_RutEmp.TabIndex = 8
        '
        'ACC_NombreEmp
        '
        Me.ACC_NombreEmp.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_NombreEmp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_NombreEmp.Location = New System.Drawing.Point(133, 138)
        Me.ACC_NombreEmp.Name = "ACC_NombreEmp"
        Me.ACC_NombreEmp.Size = New System.Drawing.Size(340, 20)
        Me.ACC_NombreEmp.TabIndex = 10
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(144, 122)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(44, 13)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Nombre"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(12, 171)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(81, 13)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "Tipo de Colegio"
        '
        'TAB_ColegioGlosa
        '
        Me.TAB_ColegioGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_ColegioGlosa.FormattingEnabled = True
        Me.TAB_ColegioGlosa.Location = New System.Drawing.Point(12, 187)
        Me.TAB_ColegioGlosa.Name = "TAB_ColegioGlosa"
        Me.TAB_ColegioGlosa.Size = New System.Drawing.Size(121, 21)
        Me.TAB_ColegioGlosa.TabIndex = 12
        '
        'cmb_tipoEstablecimiento
        '
        Me.cmb_tipoEstablecimiento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_tipoEstablecimiento.FormattingEnabled = True
        Me.cmb_tipoEstablecimiento.Location = New System.Drawing.Point(147, 187)
        Me.cmb_tipoEstablecimiento.Name = "cmb_tipoEstablecimiento"
        Me.cmb_tipoEstablecimiento.Size = New System.Drawing.Size(121, 21)
        Me.cmb_tipoEstablecimiento.TabIndex = 14
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(142, 171)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(105, 13)
        Me.Label7.TabIndex = 13
        Me.Label7.Text = "Tipo Establecimiento"
        '
        'cmb_establecimiento
        '
        Me.cmb_establecimiento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_establecimiento.FormattingEnabled = True
        Me.cmb_establecimiento.Location = New System.Drawing.Point(285, 187)
        Me.cmb_establecimiento.Name = "cmb_establecimiento"
        Me.cmb_establecimiento.Size = New System.Drawing.Size(299, 21)
        Me.cmb_establecimiento.TabIndex = 16
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(285, 171)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(121, 13)
        Me.Label8.TabIndex = 15
        Me.Label8.Text = "Nombre Establecimiento"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(12, 228)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(34, 13)
        Me.Label9.TabIndex = 18
        Me.Label9.Text = "Curso"
        '
        'TAB_CursoGlosa
        '
        Me.TAB_CursoGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_CursoGlosa.FormattingEnabled = True
        Me.TAB_CursoGlosa.Location = New System.Drawing.Point(12, 244)
        Me.TAB_CursoGlosa.Name = "TAB_CursoGlosa"
        Me.TAB_CursoGlosa.Size = New System.Drawing.Size(121, 21)
        Me.TAB_CursoGlosa.TabIndex = 19
        '
        'TAB_JornadaGlosa
        '
        Me.TAB_JornadaGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_JornadaGlosa.FormattingEnabled = True
        Me.TAB_JornadaGlosa.Location = New System.Drawing.Point(147, 244)
        Me.TAB_JornadaGlosa.Name = "TAB_JornadaGlosa"
        Me.TAB_JornadaGlosa.Size = New System.Drawing.Size(121, 21)
        Me.TAB_JornadaGlosa.TabIndex = 21
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(148, 228)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(45, 13)
        Me.Label10.TabIndex = 20
        Me.Label10.Text = "Jornada"
        '
        'ACC_Ubicacion
        '
        Me.ACC_Ubicacion.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_Ubicacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_Ubicacion.Location = New System.Drawing.Point(12, 298)
        Me.ACC_Ubicacion.Name = "ACC_Ubicacion"
        Me.ACC_Ubicacion.Size = New System.Drawing.Size(271, 20)
        Me.ACC_Ubicacion.TabIndex = 23
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(12, 282)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(85, 13)
        Me.Label11.TabIndex = 22
        Me.Label11.Text = "Lugar Accidente"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(322, 282)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(59, 13)
        Me.Label12.TabIndex = 24
        Me.Label12.Text = "Fecha Acc"
        '
        'ACC_FechaAccidente
        '
        Me.ACC_FechaAccidente.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_FechaAccidente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_FechaAccidente.Location = New System.Drawing.Point(325, 298)
        Me.ACC_FechaAccidente.Name = "ACC_FechaAccidente"
        Me.ACC_FechaAccidente.Size = New System.Drawing.Size(66, 20)
        Me.ACC_FechaAccidente.TabIndex = 25
        '
        'ACC_HoraAccidente
        '
        Me.ACC_HoraAccidente.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_HoraAccidente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_HoraAccidente.Location = New System.Drawing.Point(424, 298)
        Me.ACC_HoraAccidente.Name = "ACC_HoraAccidente"
        Me.ACC_HoraAccidente.Size = New System.Drawing.Size(66, 20)
        Me.ACC_HoraAccidente.TabIndex = 27
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(421, 282)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(52, 13)
        Me.Label13.TabIndex = 26
        Me.Label13.Text = "Hora Acc"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(12, 332)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(41, 13)
        Me.Label14.TabIndex = 28
        Me.Label14.Text = "Region"
        '
        'TAB_Region_Glosa
        '
        Me.TAB_Region_Glosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_Region_Glosa.FormattingEnabled = True
        Me.TAB_Region_Glosa.Location = New System.Drawing.Point(12, 348)
        Me.TAB_Region_Glosa.Name = "TAB_Region_Glosa"
        Me.TAB_Region_Glosa.Size = New System.Drawing.Size(121, 21)
        Me.TAB_Region_Glosa.TabIndex = 29
        '
        'TAB_Ciudad_Glosa
        '
        Me.TAB_Ciudad_Glosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_Ciudad_Glosa.FormattingEnabled = True
        Me.TAB_Ciudad_Glosa.Location = New System.Drawing.Point(147, 348)
        Me.TAB_Ciudad_Glosa.Name = "TAB_Ciudad_Glosa"
        Me.TAB_Ciudad_Glosa.Size = New System.Drawing.Size(121, 21)
        Me.TAB_Ciudad_Glosa.TabIndex = 31
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(142, 332)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(51, 13)
        Me.Label15.TabIndex = 30
        Me.Label15.Text = "Provincia"
        '
        'TAB_Comuna_Glosa
        '
        Me.TAB_Comuna_Glosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_Comuna_Glosa.FormattingEnabled = True
        Me.TAB_Comuna_Glosa.Location = New System.Drawing.Point(285, 348)
        Me.TAB_Comuna_Glosa.Name = "TAB_Comuna_Glosa"
        Me.TAB_Comuna_Glosa.Size = New System.Drawing.Size(121, 21)
        Me.TAB_Comuna_Glosa.TabIndex = 33
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(282, 332)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(46, 13)
        Me.Label16.TabIndex = 32
        Me.Label16.Text = "Comuna"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(14, 381)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(71, 13)
        Me.Label17.TabIndex = 34
        Me.Label17.Text = "Circunstancia"
        '
        'ACC_Observacion
        '
        Me.ACC_Observacion.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_Observacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_Observacion.Location = New System.Drawing.Point(12, 397)
        Me.ACC_Observacion.Name = "ACC_Observacion"
        Me.ACC_Observacion.Size = New System.Drawing.Size(296, 87)
        Me.ACC_Observacion.TabIndex = 35
        Me.ACC_Observacion.Text = ""
        '
        'Cmd_Cerrar
        '
        Me.Cmd_Cerrar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Delete
        Me.Cmd_Cerrar.Location = New System.Drawing.Point(538, 425)
        Me.Cmd_Cerrar.Name = "Cmd_Cerrar"
        Me.Cmd_Cerrar.Size = New System.Drawing.Size(61, 59)
        Me.Cmd_Cerrar.TabIndex = 38
        Me.Cmd_Cerrar.Text = "Salir"
        Me.Cmd_Cerrar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Cerrar.UseVisualStyleBackColor = True
        '
        'Cmd_Limpiar
        '
        Me.Cmd_Limpiar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.new1
        Me.Cmd_Limpiar.Location = New System.Drawing.Point(462, 425)
        Me.Cmd_Limpiar.Name = "Cmd_Limpiar"
        Me.Cmd_Limpiar.Size = New System.Drawing.Size(61, 59)
        Me.Cmd_Limpiar.TabIndex = 37
        Me.Cmd_Limpiar.Text = "Limpiar"
        Me.Cmd_Limpiar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Limpiar.UseVisualStyleBackColor = True
        '
        'Cmd_Grabar
        '
        Me.Cmd_Grabar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Save
        Me.Cmd_Grabar.Location = New System.Drawing.Point(377, 425)
        Me.Cmd_Grabar.Name = "Cmd_Grabar"
        Me.Cmd_Grabar.Size = New System.Drawing.Size(64, 59)
        Me.Cmd_Grabar.TabIndex = 36
        Me.Cmd_Grabar.Text = "Grabar"
        Me.Cmd_Grabar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Grabar.UseVisualStyleBackColor = True
        '
        'btn_AgregarEstablecimientos
        '
        Me.btn_AgregarEstablecimientos.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.establecimiento
        Me.btn_AgregarEstablecimientos.Location = New System.Drawing.Point(450, 214)
        Me.btn_AgregarEstablecimientos.Name = "btn_AgregarEstablecimientos"
        Me.btn_AgregarEstablecimientos.Size = New System.Drawing.Size(134, 41)
        Me.btn_AgregarEstablecimientos.TabIndex = 17
        Me.btn_AgregarEstablecimientos.Text = "Agregar" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Establecimiento"
        Me.btn_AgregarEstablecimientos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_AgregarEstablecimientos.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.SystemColors.Window
        Me.GroupBox2.Controls.Add(Me.TAB_AgeCausaGlosa)
        Me.GroupBox2.Controls.Add(Me.GroupBox1)
        Me.GroupBox2.Controls.Add(Me.Cmd_Cerrar)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.Cmd_Limpiar)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.Cmd_Grabar)
        Me.GroupBox2.Controls.Add(Me.CbACC_DiaGlosa)
        Me.GroupBox2.Controls.Add(Me.ACC_Observacion)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label17)
        Me.GroupBox2.Controls.Add(Me.CbACC_MecanismoGlosa)
        Me.GroupBox2.Controls.Add(Me.TAB_Comuna_Glosa)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label16)
        Me.GroupBox2.Controls.Add(Me.ACC_RutEmp)
        Me.GroupBox2.Controls.Add(Me.TAB_Ciudad_Glosa)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label15)
        Me.GroupBox2.Controls.Add(Me.ACC_NombreEmp)
        Me.GroupBox2.Controls.Add(Me.TAB_Region_Glosa)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label14)
        Me.GroupBox2.Controls.Add(Me.TAB_ColegioGlosa)
        Me.GroupBox2.Controls.Add(Me.ACC_HoraAccidente)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.Label13)
        Me.GroupBox2.Controls.Add(Me.cmb_tipoEstablecimiento)
        Me.GroupBox2.Controls.Add(Me.ACC_FechaAccidente)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Controls.Add(Me.Label12)
        Me.GroupBox2.Controls.Add(Me.cmb_establecimiento)
        Me.GroupBox2.Controls.Add(Me.ACC_Ubicacion)
        Me.GroupBox2.Controls.Add(Me.btn_AgregarEstablecimientos)
        Me.GroupBox2.Controls.Add(Me.Label11)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.TAB_JornadaGlosa)
        Me.GroupBox2.Controls.Add(Me.TAB_CursoGlosa)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(609, 502)
        Me.GroupBox2.TabIndex = 39
        Me.GroupBox2.TabStop = False
        '
        'FRM_AccEsco
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(630, 520)
        Me.Controls.Add(Me.GroupBox2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_AccEsco"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Accidente Escolar"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents ACC_Ocasion3 As System.Windows.Forms.RadioButton
    Friend WithEvents ACC_Ocasion2 As System.Windows.Forms.RadioButton
    Friend WithEvents ACC_Ocasion1 As System.Windows.Forms.RadioButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TAB_AgeCausaGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents CbACC_DiaGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents CbACC_MecanismoGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents ACC_RutEmp As System.Windows.Forms.TextBox
    Friend WithEvents ACC_NombreEmp As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents TAB_ColegioGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents cmb_tipoEstablecimiento As System.Windows.Forms.ComboBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents cmb_establecimiento As System.Windows.Forms.ComboBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents btn_AgregarEstablecimientos As System.Windows.Forms.Button
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents TAB_CursoGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents TAB_JornadaGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents ACC_Ubicacion As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents ACC_FechaAccidente As System.Windows.Forms.TextBox
    Friend WithEvents ACC_HoraAccidente As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents TAB_Region_Glosa As System.Windows.Forms.ComboBox
    Friend WithEvents TAB_Ciudad_Glosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents TAB_Comuna_Glosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents ACC_Observacion As System.Windows.Forms.RichTextBox
    Friend WithEvents Cmd_Grabar As System.Windows.Forms.Button
    Friend WithEvents Cmd_Limpiar As System.Windows.Forms.Button
    Friend WithEvents Cmd_Cerrar As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
End Class
