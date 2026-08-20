<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_VistaPaciente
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_VistaPaciente))
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lblLugarAtencion = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.pbTraslado = New System.Windows.Forms.PictureBox()
        Me.lblCamilla = New System.Windows.Forms.Label()
        Me.lblSala = New System.Windows.Forms.Label()
        Me.lblBoxAtencion = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lbldiscapacidad = New System.Windows.Forms.Label()
        Me.grupo_pac = New System.Windows.Forms.GroupBox()
        Me.lblEstado = New System.Windows.Forms.Label()
        Me.lbl_Isapre = New System.Windows.Forms.Label()
        Me.lb_hipertenso = New System.Windows.Forms.Label()
        Me.lb_diabetico = New System.Windows.Forms.Label()
        Me.lb_alergico = New System.Windows.Forms.Label()
        Me.Label35 = New System.Windows.Forms.Label()
        Me.PAC_NUM = New System.Windows.Forms.Label()
        Me.PAC_PAC_Nombre = New System.Windows.Forms.Label()
        Me.PAC_Unidad = New System.Windows.Forms.Label()
        Me.PAC_CAR_NumerFicha = New System.Windows.Forms.Label()
        Me.PAC_Edad = New System.Windows.Forms.Label()
        Me.PAC_PAC_Rut = New System.Windows.Forms.Label()
        Me.bt_anClinicos = New System.Windows.Forms.Button()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.Label34 = New System.Windows.Forms.Label()
        Me.grupo_numfolio = New System.Windows.Forms.GroupBox()
        Me.Btn_BuscarDau = New System.Windows.Forms.Button()
        Me.RPA_FOR_NumerFormu = New System.Windows.Forms.TextBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txt_registro_asistente = New System.Windows.Forms.TextBox()
        Me.btn_grIngreso = New System.Windows.Forms.Button()
        Me.Cmd_Limpiar = New System.Windows.Forms.Button()
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.ImageListCamas = New System.Windows.Forms.ImageList(Me.components)
        Me.GroupBox2.SuspendLayout()
        CType(Me.pbTraslado, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.grupo_pac.SuspendLayout()
        Me.grupo_numfolio.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lblLugarAtencion)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.pbTraslado)
        Me.GroupBox2.Controls.Add(Me.lblCamilla)
        Me.GroupBox2.Controls.Add(Me.lblSala)
        Me.GroupBox2.Controls.Add(Me.lblBoxAtencion)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Location = New System.Drawing.Point(10, 122)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(228, 114)
        Me.GroupBox2.TabIndex = 106
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Paciente Atención Origen"
        '
        'lblLugarAtencion
        '
        Me.lblLugarAtencion.AutoSize = True
        Me.lblLugarAtencion.BackColor = System.Drawing.Color.Crimson
        Me.lblLugarAtencion.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLugarAtencion.ForeColor = System.Drawing.Color.White
        Me.lblLugarAtencion.Location = New System.Drawing.Point(9, 22)
        Me.lblLugarAtencion.Name = "lblLugarAtencion"
        Me.lblLugarAtencion.Size = New System.Drawing.Size(55, 13)
        Me.lblLugarAtencion.TabIndex = 1
        Me.lblLugarAtencion.Text = "------------"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(82, 82)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(43, 13)
        Me.Label3.TabIndex = 105
        Me.Label3.Text = "Camilla:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(82, 45)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(73, 13)
        Me.Label1.TabIndex = 103
        Me.Label1.Text = "Box Atencion:"
        '
        'pbTraslado
        '
        Me.pbTraslado.Location = New System.Drawing.Point(11, 45)
        Me.pbTraslado.Name = "pbTraslado"
        Me.pbTraslado.Size = New System.Drawing.Size(60, 45)
        Me.pbTraslado.TabIndex = 0
        Me.pbTraslado.TabStop = False
        '
        'lblCamilla
        '
        Me.lblCamilla.AutoSize = True
        Me.lblCamilla.Location = New System.Drawing.Point(153, 82)
        Me.lblCamilla.Name = "lblCamilla"
        Me.lblCamilla.Size = New System.Drawing.Size(10, 13)
        Me.lblCamilla.TabIndex = 4
        Me.lblCamilla.Text = "."
        '
        'lblSala
        '
        Me.lblSala.AutoSize = True
        Me.lblSala.Location = New System.Drawing.Point(153, 64)
        Me.lblSala.Name = "lblSala"
        Me.lblSala.Size = New System.Drawing.Size(10, 13)
        Me.lblSala.TabIndex = 3
        Me.lblSala.Text = "."
        '
        'lblBoxAtencion
        '
        Me.lblBoxAtencion.AutoSize = True
        Me.lblBoxAtencion.Location = New System.Drawing.Point(153, 45)
        Me.lblBoxAtencion.Name = "lblBoxAtencion"
        Me.lblBoxAtencion.Size = New System.Drawing.Size(10, 13)
        Me.lblBoxAtencion.TabIndex = 2
        Me.lblBoxAtencion.Text = "."
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(82, 64)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(31, 13)
        Me.Label2.TabIndex = 104
        Me.Label2.Text = "Sala:"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lbldiscapacidad)
        Me.GroupBox1.Location = New System.Drawing.Point(10, 71)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(200, 45)
        Me.GroupBox1.TabIndex = 105
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Tipo de Discapacidad"
        '
        'lbldiscapacidad
        '
        Me.lbldiscapacidad.AutoSize = True
        Me.lbldiscapacidad.BackColor = System.Drawing.Color.Crimson
        Me.lbldiscapacidad.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldiscapacidad.ForeColor = System.Drawing.Color.Yellow
        Me.lbldiscapacidad.Location = New System.Drawing.Point(6, 16)
        Me.lbldiscapacidad.Name = "lbldiscapacidad"
        Me.lbldiscapacidad.Size = New System.Drawing.Size(119, 16)
        Me.lbldiscapacidad.TabIndex = 99
        Me.lbldiscapacidad.Text = "DISCAPACIDAD"
        Me.lbldiscapacidad.Visible = False
        '
        'grupo_pac
        '
        Me.grupo_pac.Controls.Add(Me.lblEstado)
        Me.grupo_pac.Controls.Add(Me.lbl_Isapre)
        Me.grupo_pac.Controls.Add(Me.lb_hipertenso)
        Me.grupo_pac.Controls.Add(Me.lb_diabetico)
        Me.grupo_pac.Controls.Add(Me.lb_alergico)
        Me.grupo_pac.Controls.Add(Me.Label35)
        Me.grupo_pac.Controls.Add(Me.PAC_NUM)
        Me.grupo_pac.Controls.Add(Me.PAC_PAC_Nombre)
        Me.grupo_pac.Controls.Add(Me.PAC_Unidad)
        Me.grupo_pac.Controls.Add(Me.PAC_CAR_NumerFicha)
        Me.grupo_pac.Controls.Add(Me.PAC_Edad)
        Me.grupo_pac.Controls.Add(Me.PAC_PAC_Rut)
        Me.grupo_pac.Controls.Add(Me.bt_anClinicos)
        Me.grupo_pac.Controls.Add(Me.Label36)
        Me.grupo_pac.Controls.Add(Me.Label34)
        Me.grupo_pac.Location = New System.Drawing.Point(223, 12)
        Me.grupo_pac.Name = "grupo_pac"
        Me.grupo_pac.Size = New System.Drawing.Size(392, 104)
        Me.grupo_pac.TabIndex = 104
        Me.grupo_pac.TabStop = False
        Me.grupo_pac.Text = "PACIENTE"
        '
        'lblEstado
        '
        Me.lblEstado.AutoSize = True
        Me.lblEstado.BackColor = System.Drawing.Color.DarkRed
        Me.lblEstado.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEstado.ForeColor = System.Drawing.Color.White
        Me.lblEstado.Location = New System.Drawing.Point(8, 85)
        Me.lblEstado.Name = "lblEstado"
        Me.lblEstado.Size = New System.Drawing.Size(57, 13)
        Me.lblEstado.TabIndex = 67
        Me.lblEstado.Text = "ESTADO"
        Me.lblEstado.Visible = False
        '
        'lbl_Isapre
        '
        Me.lbl_Isapre.AutoSize = True
        Me.lbl_Isapre.BackColor = System.Drawing.Color.Crimson
        Me.lbl_Isapre.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Isapre.ForeColor = System.Drawing.Color.Yellow
        Me.lbl_Isapre.Location = New System.Drawing.Point(263, 56)
        Me.lbl_Isapre.Name = "lbl_Isapre"
        Me.lbl_Isapre.Size = New System.Drawing.Size(77, 16)
        Me.lbl_Isapre.TabIndex = 66
        Me.lbl_Isapre.Text = "lbl_Isapre"
        Me.lbl_Isapre.Visible = False
        '
        'lb_hipertenso
        '
        Me.lb_hipertenso.AutoSize = True
        Me.lb_hipertenso.BackColor = System.Drawing.Color.Red
        Me.lb_hipertenso.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_hipertenso.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lb_hipertenso.Location = New System.Drawing.Point(88, 59)
        Me.lb_hipertenso.Name = "lb_hipertenso"
        Me.lb_hipertenso.Size = New System.Drawing.Size(87, 13)
        Me.lb_hipertenso.TabIndex = 65
        Me.lb_hipertenso.Text = "HIPERTENSO"
        Me.lb_hipertenso.Visible = False
        '
        'lb_diabetico
        '
        Me.lb_diabetico.AutoSize = True
        Me.lb_diabetico.BackColor = System.Drawing.Color.Red
        Me.lb_diabetico.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_diabetico.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lb_diabetico.Location = New System.Drawing.Point(8, 59)
        Me.lb_diabetico.Name = "lb_diabetico"
        Me.lb_diabetico.Size = New System.Drawing.Size(73, 13)
        Me.lb_diabetico.TabIndex = 64
        Me.lb_diabetico.Text = "DIABETICO"
        Me.lb_diabetico.Visible = False
        '
        'lb_alergico
        '
        Me.lb_alergico.AutoSize = True
        Me.lb_alergico.BackColor = System.Drawing.Color.Red
        Me.lb_alergico.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_alergico.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lb_alergico.Location = New System.Drawing.Point(181, 59)
        Me.lb_alergico.Name = "lb_alergico"
        Me.lb_alergico.Size = New System.Drawing.Size(69, 13)
        Me.lb_alergico.TabIndex = 63
        Me.lb_alergico.Text = "ALERGICO"
        Me.lb_alergico.Visible = False
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Location = New System.Drawing.Point(208, 35)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(32, 13)
        Me.Label35.TabIndex = 53
        Me.Label35.Text = "Edad"
        '
        'PAC_NUM
        '
        Me.PAC_NUM.AutoSize = True
        Me.PAC_NUM.Location = New System.Drawing.Point(287, 11)
        Me.PAC_NUM.Name = "PAC_NUM"
        Me.PAC_NUM.Size = New System.Drawing.Size(45, 13)
        Me.PAC_NUM.TabIndex = 62
        Me.PAC_NUM.Text = "Label13"
        Me.PAC_NUM.Visible = False
        '
        'PAC_PAC_Nombre
        '
        Me.PAC_PAC_Nombre.AutoSize = True
        Me.PAC_PAC_Nombre.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_PAC_Nombre.ForeColor = System.Drawing.Color.Blue
        Me.PAC_PAC_Nombre.Location = New System.Drawing.Point(2, 11)
        Me.PAC_PAC_Nombre.Name = "PAC_PAC_Nombre"
        Me.PAC_PAC_Nombre.Size = New System.Drawing.Size(13, 18)
        Me.PAC_PAC_Nombre.TabIndex = 61
        Me.PAC_PAC_Nombre.Text = "."
        '
        'PAC_Unidad
        '
        Me.PAC_Unidad.AutoSize = True
        Me.PAC_Unidad.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_Unidad.ForeColor = System.Drawing.Color.Blue
        Me.PAC_Unidad.Location = New System.Drawing.Point(287, 35)
        Me.PAC_Unidad.Name = "PAC_Unidad"
        Me.PAC_Unidad.Size = New System.Drawing.Size(11, 13)
        Me.PAC_Unidad.TabIndex = 60
        Me.PAC_Unidad.Text = "."
        '
        'PAC_CAR_NumerFicha
        '
        Me.PAC_CAR_NumerFicha.AutoSize = True
        Me.PAC_CAR_NumerFicha.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_CAR_NumerFicha.ForeColor = System.Drawing.Color.Blue
        Me.PAC_CAR_NumerFicha.Location = New System.Drawing.Point(145, 35)
        Me.PAC_CAR_NumerFicha.Name = "PAC_CAR_NumerFicha"
        Me.PAC_CAR_NumerFicha.Size = New System.Drawing.Size(11, 13)
        Me.PAC_CAR_NumerFicha.TabIndex = 60
        Me.PAC_CAR_NumerFicha.Text = "."
        '
        'PAC_Edad
        '
        Me.PAC_Edad.AutoSize = True
        Me.PAC_Edad.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_Edad.ForeColor = System.Drawing.Color.Blue
        Me.PAC_Edad.Location = New System.Drawing.Point(245, 35)
        Me.PAC_Edad.Name = "PAC_Edad"
        Me.PAC_Edad.Size = New System.Drawing.Size(11, 13)
        Me.PAC_Edad.TabIndex = 59
        Me.PAC_Edad.Text = "."
        '
        'PAC_PAC_Rut
        '
        Me.PAC_PAC_Rut.AutoSize = True
        Me.PAC_PAC_Rut.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_PAC_Rut.ForeColor = System.Drawing.Color.Blue
        Me.PAC_PAC_Rut.Location = New System.Drawing.Point(25, 35)
        Me.PAC_PAC_Rut.Name = "PAC_PAC_Rut"
        Me.PAC_PAC_Rut.Size = New System.Drawing.Size(11, 13)
        Me.PAC_PAC_Rut.TabIndex = 59
        Me.PAC_PAC_Rut.Text = "."
        '
        'bt_anClinicos
        '
        Me.bt_anClinicos.Location = New System.Drawing.Point(347, 54)
        Me.bt_anClinicos.Name = "bt_anClinicos"
        Me.bt_anClinicos.Size = New System.Drawing.Size(35, 22)
        Me.bt_anClinicos.TabIndex = 14
        Me.bt_anClinicos.Text = "Anteced.Clínicos"
        Me.bt_anClinicos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.bt_anClinicos.UseVisualStyleBackColor = True
        Me.bt_anClinicos.Visible = False
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Location = New System.Drawing.Point(102, 35)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(45, 13)
        Me.Label36.TabIndex = 51
        Me.Label36.Text = "N°Ficha"
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Location = New System.Drawing.Point(2, 35)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(24, 13)
        Me.Label34.TabIndex = 43
        Me.Label34.Text = "Rut"
        '
        'grupo_numfolio
        '
        Me.grupo_numfolio.Controls.Add(Me.Btn_BuscarDau)
        Me.grupo_numfolio.Controls.Add(Me.RPA_FOR_NumerFormu)
        Me.grupo_numfolio.Location = New System.Drawing.Point(10, 12)
        Me.grupo_numfolio.Name = "grupo_numfolio"
        Me.grupo_numfolio.Size = New System.Drawing.Size(193, 52)
        Me.grupo_numfolio.TabIndex = 103
        Me.grupo_numfolio.TabStop = False
        Me.grupo_numfolio.Text = "Número de Folio"
        '
        'Btn_BuscarDau
        '
        Me.Btn_BuscarDau.BackgroundImage = Global.Unidad_de_Emergencia.My.Resources.Resources.search1
        Me.Btn_BuscarDau.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Btn_BuscarDau.Location = New System.Drawing.Point(146, 17)
        Me.Btn_BuscarDau.Name = "Btn_BuscarDau"
        Me.Btn_BuscarDau.Size = New System.Drawing.Size(34, 29)
        Me.Btn_BuscarDau.TabIndex = 51
        Me.Btn_BuscarDau.UseVisualStyleBackColor = True
        '
        'RPA_FOR_NumerFormu
        '
        Me.RPA_FOR_NumerFormu.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.RPA_FOR_NumerFormu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RPA_FOR_NumerFormu.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RPA_FOR_NumerFormu.ForeColor = System.Drawing.Color.Red
        Me.RPA_FOR_NumerFormu.Location = New System.Drawing.Point(6, 16)
        Me.RPA_FOR_NumerFormu.MaxLength = 10
        Me.RPA_FOR_NumerFormu.Name = "RPA_FOR_NumerFormu"
        Me.RPA_FOR_NumerFormu.Size = New System.Drawing.Size(134, 29)
        Me.RPA_FOR_NumerFormu.TabIndex = 50
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txt_registro_asistente)
        Me.GroupBox3.Location = New System.Drawing.Point(244, 122)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(371, 114)
        Me.GroupBox3.TabIndex = 107
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Contacto Familiar"
        '
        'txt_registro_asistente
        '
        Me.txt_registro_asistente.Location = New System.Drawing.Point(6, 17)
        Me.txt_registro_asistente.Multiline = True
        Me.txt_registro_asistente.Name = "txt_registro_asistente"
        Me.txt_registro_asistente.Size = New System.Drawing.Size(355, 90)
        Me.txt_registro_asistente.TabIndex = 0
        '
        'btn_grIngreso
        '
        Me.btn_grIngreso.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Save
        Me.btn_grIngreso.Location = New System.Drawing.Point(434, 242)
        Me.btn_grIngreso.Name = "btn_grIngreso"
        Me.btn_grIngreso.Size = New System.Drawing.Size(88, 43)
        Me.btn_grIngreso.TabIndex = 110
        Me.btn_grIngreso.Text = "Grabar"
        Me.btn_grIngreso.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_grIngreso.UseVisualStyleBackColor = True
        '
        'Cmd_Limpiar
        '
        Me.Cmd_Limpiar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.new1
        Me.Cmd_Limpiar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Cmd_Limpiar.Location = New System.Drawing.Point(340, 242)
        Me.Cmd_Limpiar.Name = "Cmd_Limpiar"
        Me.Cmd_Limpiar.Size = New System.Drawing.Size(88, 42)
        Me.Cmd_Limpiar.TabIndex = 109
        Me.Cmd_Limpiar.Text = "Limpiar"
        Me.Cmd_Limpiar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Cmd_Limpiar.UseVisualStyleBackColor = True
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.Location = New System.Drawing.Point(528, 242)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(88, 42)
        Me.Cmd_Salir.TabIndex = 108
        Me.Cmd_Salir.Text = "Cerrar"
        Me.Cmd_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Cmd_Salir.UseVisualStyleBackColor = True
        '
        'ImageListCamas
        '
        Me.ImageListCamas.ImageStream = CType(resources.GetObject("ImageListCamas.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageListCamas.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageListCamas.Images.SetKeyName(0, "Camilla_Disp.png")
        Me.ImageListCamas.Images.SetKeyName(1, "Camilla_Act.png")
        Me.ImageListCamas.Images.SetKeyName(2, "Camilla_Bloq.png")
        Me.ImageListCamas.Images.SetKeyName(3, "Camilla_Hosp.png")
        Me.ImageListCamas.Images.SetKeyName(4, "Camilla_Obs.png")
        Me.ImageListCamas.Images.SetKeyName(5, "Camilla_Ocp.png")
        Me.ImageListCamas.Images.SetKeyName(6, "Camilla_Ocp2.png")
        Me.ImageListCamas.Images.SetKeyName(7, "Camilla_Ocp3.png")
        Me.ImageListCamas.Images.SetKeyName(8, "Camilla_Ocp4.png")
        '
        'FRM_VistaPaciente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(637, 295)
        Me.Controls.Add(Me.btn_grIngreso)
        Me.Controls.Add(Me.Cmd_Limpiar)
        Me.Controls.Add(Me.Cmd_Salir)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.grupo_pac)
        Me.Controls.Add(Me.grupo_numfolio)
        Me.Name = "FRM_VistaPaciente"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Vista Paciente"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.pbTraslado, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.grupo_pac.ResumeLayout(False)
        Me.grupo_pac.PerformLayout()
        Me.grupo_numfolio.ResumeLayout(False)
        Me.grupo_numfolio.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lblLugarAtencion As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents pbTraslado As PictureBox
    Friend WithEvents lblCamilla As Label
    Friend WithEvents lblSala As Label
    Friend WithEvents lblBoxAtencion As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lbldiscapacidad As Label
    Friend WithEvents grupo_pac As GroupBox
    Friend WithEvents lblEstado As Label
    Friend WithEvents lbl_Isapre As Label
    Friend WithEvents lb_hipertenso As Label
    Friend WithEvents lb_diabetico As Label
    Friend WithEvents lb_alergico As Label
    Friend WithEvents Label35 As Label
    Friend WithEvents PAC_NUM As Label
    Friend WithEvents PAC_PAC_Nombre As Label
    Friend WithEvents PAC_Unidad As Label
    Friend WithEvents PAC_CAR_NumerFicha As Label
    Friend WithEvents PAC_Edad As Label
    Friend WithEvents PAC_PAC_Rut As Label
    Friend WithEvents bt_anClinicos As Button
    Friend WithEvents Label36 As Label
    Friend WithEvents Label34 As Label
    Friend WithEvents grupo_numfolio As GroupBox
    Friend WithEvents Btn_BuscarDau As Button
    Friend WithEvents RPA_FOR_NumerFormu As TextBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents txt_registro_asistente As TextBox
    Friend WithEvents btn_grIngreso As Button
    Friend WithEvents Cmd_Limpiar As Button
    Friend WithEvents Cmd_Salir As Button
    Friend WithEvents ImageListCamas As ImageList
End Class
