<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_DetCategorizacionESI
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_DetCategorizacionESI))
        Me.btn_grabarCateg = New System.Windows.Forms.Button()
        Me.grupo_pac = New System.Windows.Forms.GroupBox()
        Me.bt_anClinicos = New System.Windows.Forms.Button()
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
        Me.Label34 = New System.Windows.Forms.Label()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.gbESI = New System.Windows.Forms.GroupBox()
        Me.gb_AntEpidemia = New System.Windows.Forms.GroupBox()
        Me.GroupBox9 = New System.Windows.Forms.GroupBox()
        Me.rb_FiebreNO = New System.Windows.Forms.RadioButton()
        Me.rb_FiebreSI = New System.Windows.Forms.RadioButton()
        Me.GroupBox8 = New System.Windows.Forms.GroupBox()
        Me.rbEI_NO = New System.Windows.Forms.RadioButton()
        Me.rbEI_SI = New System.Windows.Forms.RadioButton()
        Me.gbSignosVitales = New System.Windows.Forms.GroupBox()
        Me.btnSignosVitales = New System.Windows.Forms.Button()
        Me.txt_sat02 = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txt_hgt = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txt_temp = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txt_fr = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txt_fc = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txt_pa = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.gbxPreguntaB = New System.Windows.Forms.GroupBox()
        Me.gbAVDI = New System.Windows.Forms.GroupBox()
        Me.rbInconsciente = New System.Windows.Forms.RadioButton()
        Me.rbRespondeDolor = New System.Windows.Forms.RadioButton()
        Me.rbRespuestaVerbal = New System.Windows.Forms.RadioButton()
        Me.rbAlerta = New System.Windows.Forms.RadioButton()
        Me.grbDolor = New System.Windows.Forms.GroupBox()
        Me.rbDolorMenor = New System.Windows.Forms.RadioButton()
        Me.rbDolorMayor = New System.Windows.Forms.RadioButton()
        Me.gbxDistresado = New System.Windows.Forms.GroupBox()
        Me.rbNo_Distresado = New System.Windows.Forms.RadioButton()
        Me.rbSi_Distresado = New System.Windows.Forms.RadioButton()
        Me.grbD = New System.Windows.Forms.GroupBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.rbDno = New System.Windows.Forms.RadioButton()
        Me.rbDsi = New System.Windows.Forms.RadioButton()
        Me.grbC = New System.Windows.Forms.GroupBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.grbC_1 = New System.Windows.Forms.GroupBox()
        Me.rbCvarios = New System.Windows.Forms.RadioButton()
        Me.rbCuno = New System.Windows.Forms.RadioButton()
        Me.rbCninguno = New System.Windows.Forms.RadioButton()
        Me.pan_categorizacion = New System.Windows.Forms.GroupBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.txt_detalleCateg = New System.Windows.Forms.RichTextBox()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.rbAmbulancia = New System.Windows.Forms.RadioButton()
        Me.rbSala = New System.Windows.Forms.RadioButton()
        Me.lblCategbtnCategVisual = New System.Windows.Forms.Label()
        Me.Label49 = New System.Windows.Forms.Label()
        Me.lb_QuienCategoriza = New System.Windows.Forms.Label()
        Me.grupo_categ = New System.Windows.Forms.GroupBox()
        Me.OpC5 = New System.Windows.Forms.RadioButton()
        Me.OpC4 = New System.Windows.Forms.RadioButton()
        Me.OpC3 = New System.Windows.Forms.RadioButton()
        Me.OpC2 = New System.Windows.Forms.RadioButton()
        Me.OpC1 = New System.Windows.Forms.RadioButton()
        Me.Label43 = New System.Windows.Forms.Label()
        Me.grbA = New System.Windows.Forms.GroupBox()
        Me.grbA_1 = New System.Windows.Forms.GroupBox()
        Me.rbAno = New System.Windows.Forms.RadioButton()
        Me.rbAsi = New System.Windows.Forms.RadioButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.gbCategAnterior = New System.Windows.Forms.GroupBox()
        Me.lblCat = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.rbDental = New System.Windows.Forms.RadioButton()
        Me.rbMaternal = New System.Windows.Forms.RadioButton()
        Me.rbPediatrico = New System.Windows.Forms.RadioButton()
        Me.rbAdulto = New System.Windows.Forms.RadioButton()
        Me.grupo_numfolio = New System.Windows.Forms.GroupBox()
        Me.RPA_FOR_NumerFormu = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chbSI = New System.Windows.Forms.CheckBox()
        Me.cbxAtencionPaciente = New System.Windows.Forms.ComboBox()
        Me.chbNO = New System.Windows.Forms.CheckBox()
        Me.gbRut = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtRut = New System.Windows.Forms.TextBox()
        Me.btnGenerarFormulario = New System.Windows.Forms.Button()
        Me.Cmd_Limpiar = New System.Windows.Forms.Button()
        Me.btnExcelCat = New System.Windows.Forms.Button()
        Me.grupo_pac.SuspendLayout()
        Me.gbESI.SuspendLayout()
        Me.gb_AntEpidemia.SuspendLayout()
        Me.GroupBox9.SuspendLayout()
        Me.GroupBox8.SuspendLayout()
        Me.gbSignosVitales.SuspendLayout()
        Me.gbxPreguntaB.SuspendLayout()
        Me.gbAVDI.SuspendLayout()
        Me.grbDolor.SuspendLayout()
        Me.gbxDistresado.SuspendLayout()
        Me.grbD.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.grbC.SuspendLayout()
        Me.grbC_1.SuspendLayout()
        Me.pan_categorizacion.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.grupo_categ.SuspendLayout()
        Me.grbA.SuspendLayout()
        Me.grbA_1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.gbCategAnterior.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.grupo_numfolio.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.gbRut.SuspendLayout()
        Me.SuspendLayout()
        '
        'btn_grabarCateg
        '
        Me.btn_grabarCateg.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.DoctorFemale
        Me.btn_grabarCateg.Location = New System.Drawing.Point(404, 129)
        Me.btn_grabarCateg.Name = "btn_grabarCateg"
        Me.btn_grabarCateg.Size = New System.Drawing.Size(117, 40)
        Me.btn_grabarCateg.TabIndex = 45
        Me.btn_grabarCateg.Text = "Guardar Categorización"
        Me.btn_grabarCateg.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_grabarCateg.UseVisualStyleBackColor = True
        '
        'grupo_pac
        '
        Me.grupo_pac.Controls.Add(Me.bt_anClinicos)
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
        Me.grupo_pac.Controls.Add(Me.Label34)
        Me.grupo_pac.Location = New System.Drawing.Point(356, 23)
        Me.grupo_pac.Name = "grupo_pac"
        Me.grupo_pac.Size = New System.Drawing.Size(407, 109)
        Me.grupo_pac.TabIndex = 74
        Me.grupo_pac.TabStop = False
        Me.grupo_pac.Text = "Datos Paciente"
        '
        'bt_anClinicos
        '
        Me.bt_anClinicos.Location = New System.Drawing.Point(364, 78)
        Me.bt_anClinicos.Name = "bt_anClinicos"
        Me.bt_anClinicos.Size = New System.Drawing.Size(35, 22)
        Me.bt_anClinicos.TabIndex = 69
        Me.bt_anClinicos.Text = "Anteced.Clínicos"
        Me.bt_anClinicos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.bt_anClinicos.UseVisualStyleBackColor = True
        '
        'lb_hipertenso
        '
        Me.lb_hipertenso.AutoSize = True
        Me.lb_hipertenso.BackColor = System.Drawing.Color.Red
        Me.lb_hipertenso.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_hipertenso.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lb_hipertenso.Location = New System.Drawing.Point(90, 83)
        Me.lb_hipertenso.Name = "lb_hipertenso"
        Me.lb_hipertenso.Size = New System.Drawing.Size(87, 13)
        Me.lb_hipertenso.TabIndex = 68
        Me.lb_hipertenso.Text = "HIPERTENSO"
        Me.lb_hipertenso.Visible = False
        '
        'lb_diabetico
        '
        Me.lb_diabetico.AutoSize = True
        Me.lb_diabetico.BackColor = System.Drawing.Color.Red
        Me.lb_diabetico.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_diabetico.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lb_diabetico.Location = New System.Drawing.Point(8, 83)
        Me.lb_diabetico.Name = "lb_diabetico"
        Me.lb_diabetico.Size = New System.Drawing.Size(73, 13)
        Me.lb_diabetico.TabIndex = 67
        Me.lb_diabetico.Text = "DIABETICO"
        Me.lb_diabetico.Visible = False
        '
        'lb_alergico
        '
        Me.lb_alergico.AutoSize = True
        Me.lb_alergico.BackColor = System.Drawing.Color.Red
        Me.lb_alergico.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_alergico.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lb_alergico.Location = New System.Drawing.Point(183, 83)
        Me.lb_alergico.Name = "lb_alergico"
        Me.lb_alergico.Size = New System.Drawing.Size(69, 13)
        Me.lb_alergico.TabIndex = 66
        Me.lb_alergico.Text = "ALERGICO"
        Me.lb_alergico.Visible = False
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Location = New System.Drawing.Point(217, 40)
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
        Me.PAC_PAC_Nombre.Location = New System.Drawing.Point(6, 18)
        Me.PAC_PAC_Nombre.Name = "PAC_PAC_Nombre"
        Me.PAC_PAC_Nombre.Size = New System.Drawing.Size(57, 18)
        Me.PAC_PAC_Nombre.TabIndex = 61
        Me.PAC_PAC_Nombre.Text = "Label5"
        '
        'PAC_Unidad
        '
        Me.PAC_Unidad.AutoSize = True
        Me.PAC_Unidad.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_Unidad.ForeColor = System.Drawing.Color.Blue
        Me.PAC_Unidad.Location = New System.Drawing.Point(302, 40)
        Me.PAC_Unidad.Name = "PAC_Unidad"
        Me.PAC_Unidad.Size = New System.Drawing.Size(45, 13)
        Me.PAC_Unidad.TabIndex = 60
        Me.PAC_Unidad.Text = "Label7"
        '
        'PAC_CAR_NumerFicha
        '
        Me.PAC_CAR_NumerFicha.AutoSize = True
        Me.PAC_CAR_NumerFicha.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_CAR_NumerFicha.ForeColor = System.Drawing.Color.Blue
        Me.PAC_CAR_NumerFicha.Location = New System.Drawing.Point(152, 40)
        Me.PAC_CAR_NumerFicha.Name = "PAC_CAR_NumerFicha"
        Me.PAC_CAR_NumerFicha.Size = New System.Drawing.Size(45, 13)
        Me.PAC_CAR_NumerFicha.TabIndex = 60
        Me.PAC_CAR_NumerFicha.Text = "Label5"
        '
        'PAC_Edad
        '
        Me.PAC_Edad.AutoSize = True
        Me.PAC_Edad.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_Edad.ForeColor = System.Drawing.Color.Blue
        Me.PAC_Edad.Location = New System.Drawing.Point(253, 40)
        Me.PAC_Edad.Name = "PAC_Edad"
        Me.PAC_Edad.Size = New System.Drawing.Size(45, 13)
        Me.PAC_Edad.TabIndex = 59
        Me.PAC_Edad.Text = "Label5"
        '
        'PAC_PAC_Rut
        '
        Me.PAC_PAC_Rut.AutoSize = True
        Me.PAC_PAC_Rut.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_PAC_Rut.ForeColor = System.Drawing.Color.Blue
        Me.PAC_PAC_Rut.Location = New System.Drawing.Point(36, 40)
        Me.PAC_PAC_Rut.Name = "PAC_PAC_Rut"
        Me.PAC_PAC_Rut.Size = New System.Drawing.Size(45, 13)
        Me.PAC_PAC_Rut.TabIndex = 59
        Me.PAC_PAC_Rut.Text = "Label5"
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Location = New System.Drawing.Point(6, 40)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(24, 13)
        Me.Label34.TabIndex = 43
        Me.Label34.Text = "Rut"
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Location = New System.Drawing.Point(301, 840)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(45, 13)
        Me.Label36.TabIndex = 51
        Me.Label36.Text = "N°Ficha"
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Cmd_Salir.Location = New System.Drawing.Point(992, 545)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(110, 40)
        Me.Cmd_Salir.TabIndex = 73
        Me.Cmd_Salir.Text = "Cerrar"
        Me.Cmd_Salir.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Cmd_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Cmd_Salir.UseVisualStyleBackColor = True
        '
        'gbESI
        '
        Me.gbESI.Controls.Add(Me.gbSignosVitales)
        Me.gbESI.Controls.Add(Me.gbxPreguntaB)
        Me.gbESI.Controls.Add(Me.grbD)
        Me.gbESI.Controls.Add(Me.grbC)
        Me.gbESI.Controls.Add(Me.pan_categorizacion)
        Me.gbESI.Controls.Add(Me.grbA)
        Me.gbESI.Enabled = False
        Me.gbESI.Location = New System.Drawing.Point(7, 160)
        Me.gbESI.Name = "gbESI"
        Me.gbESI.Size = New System.Drawing.Size(1095, 379)
        Me.gbESI.TabIndex = 91
        Me.gbESI.TabStop = False
        Me.gbESI.Text = "CATEGORIZACION ESI"
        '
        'gb_AntEpidemia
        '
        Me.gb_AntEpidemia.Controls.Add(Me.GroupBox9)
        Me.gb_AntEpidemia.Controls.Add(Me.GroupBox8)
        Me.gb_AntEpidemia.Location = New System.Drawing.Point(5, 70)
        Me.gb_AntEpidemia.Name = "gb_AntEpidemia"
        Me.gb_AntEpidemia.Size = New System.Drawing.Size(373, 91)
        Me.gb_AntEpidemia.TabIndex = 100
        Me.gb_AntEpidemia.TabStop = False
        Me.gb_AntEpidemia.Text = "Antecedentes Epodemiológico"
        '
        'GroupBox9
        '
        Me.GroupBox9.Controls.Add(Me.rb_FiebreNO)
        Me.GroupBox9.Controls.Add(Me.rb_FiebreSI)
        Me.GroupBox9.Location = New System.Drawing.Point(188, 25)
        Me.GroupBox9.Name = "GroupBox9"
        Me.GroupBox9.Size = New System.Drawing.Size(172, 60)
        Me.GroupBox9.TabIndex = 1
        Me.GroupBox9.TabStop = False
        Me.GroupBox9.Text = "Fiebre de origen no evidente a la evaluación"
        '
        'rb_FiebreNO
        '
        Me.rb_FiebreNO.AutoSize = True
        Me.rb_FiebreNO.Location = New System.Drawing.Point(58, 34)
        Me.rb_FiebreNO.Name = "rb_FiebreNO"
        Me.rb_FiebreNO.Size = New System.Drawing.Size(41, 17)
        Me.rb_FiebreNO.TabIndex = 1
        Me.rb_FiebreNO.TabStop = True
        Me.rb_FiebreNO.Text = "NO"
        Me.rb_FiebreNO.UseVisualStyleBackColor = True
        '
        'rb_FiebreSI
        '
        Me.rb_FiebreSI.AutoSize = True
        Me.rb_FiebreSI.Location = New System.Drawing.Point(11, 34)
        Me.rb_FiebreSI.Name = "rb_FiebreSI"
        Me.rb_FiebreSI.Size = New System.Drawing.Size(35, 17)
        Me.rb_FiebreSI.TabIndex = 0
        Me.rb_FiebreSI.TabStop = True
        Me.rb_FiebreSI.Text = "SI"
        Me.rb_FiebreSI.UseVisualStyleBackColor = True
        '
        'GroupBox8
        '
        Me.GroupBox8.Controls.Add(Me.rbEI_NO)
        Me.GroupBox8.Controls.Add(Me.rbEI_SI)
        Me.GroupBox8.Location = New System.Drawing.Point(10, 25)
        Me.GroupBox8.Name = "GroupBox8"
        Me.GroupBox8.Size = New System.Drawing.Size(172, 60)
        Me.GroupBox8.TabIndex = 0
        Me.GroupBox8.TabStop = False
        Me.GroupBox8.Text = "Esquema de inmunizaciones incompleto"
        '
        'rbEI_NO
        '
        Me.rbEI_NO.AutoSize = True
        Me.rbEI_NO.Location = New System.Drawing.Point(58, 34)
        Me.rbEI_NO.Name = "rbEI_NO"
        Me.rbEI_NO.Size = New System.Drawing.Size(41, 17)
        Me.rbEI_NO.TabIndex = 1
        Me.rbEI_NO.TabStop = True
        Me.rbEI_NO.Text = "NO"
        Me.rbEI_NO.UseVisualStyleBackColor = True
        '
        'rbEI_SI
        '
        Me.rbEI_SI.AutoSize = True
        Me.rbEI_SI.Location = New System.Drawing.Point(11, 34)
        Me.rbEI_SI.Name = "rbEI_SI"
        Me.rbEI_SI.Size = New System.Drawing.Size(35, 17)
        Me.rbEI_SI.TabIndex = 0
        Me.rbEI_SI.TabStop = True
        Me.rbEI_SI.Text = "SI"
        Me.rbEI_SI.UseVisualStyleBackColor = True
        '
        'gbSignosVitales
        '
        Me.gbSignosVitales.Controls.Add(Me.gb_AntEpidemia)
        Me.gbSignosVitales.Controls.Add(Me.btnSignosVitales)
        Me.gbSignosVitales.Controls.Add(Me.txt_sat02)
        Me.gbSignosVitales.Controls.Add(Me.Label10)
        Me.gbSignosVitales.Controls.Add(Me.txt_hgt)
        Me.gbSignosVitales.Controls.Add(Me.Label7)
        Me.gbSignosVitales.Controls.Add(Me.txt_temp)
        Me.gbSignosVitales.Controls.Add(Me.Label9)
        Me.gbSignosVitales.Controls.Add(Me.txt_fr)
        Me.gbSignosVitales.Controls.Add(Me.Label12)
        Me.gbSignosVitales.Controls.Add(Me.txt_fc)
        Me.gbSignosVitales.Controls.Add(Me.Label13)
        Me.gbSignosVitales.Controls.Add(Me.txt_pa)
        Me.gbSignosVitales.Controls.Add(Me.Label14)
        Me.gbSignosVitales.Enabled = False
        Me.gbSignosVitales.Location = New System.Drawing.Point(559, 23)
        Me.gbSignosVitales.Name = "gbSignosVitales"
        Me.gbSignosVitales.Size = New System.Drawing.Size(531, 165)
        Me.gbSignosVitales.TabIndex = 99
        Me.gbSignosVitales.TabStop = False
        Me.gbSignosVitales.Text = "Signos Vitales"
        '
        'btnSignosVitales
        '
        Me.btnSignosVitales.Image = CType(resources.GetObject("btnSignosVitales.Image"), System.Drawing.Image)
        Me.btnSignosVitales.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSignosVitales.Location = New System.Drawing.Point(428, 125)
        Me.btnSignosVitales.Name = "btnSignosVitales"
        Me.btnSignosVitales.Size = New System.Drawing.Size(94, 30)
        Me.btnSignosVitales.TabIndex = 20
        Me.btnSignosVitales.Text = "Agregar"
        Me.btnSignosVitales.UseVisualStyleBackColor = True
        '
        'txt_sat02
        '
        Me.txt_sat02.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_sat02.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_sat02.Enabled = False
        Me.txt_sat02.Location = New System.Drawing.Point(5, 41)
        Me.txt_sat02.Name = "txt_sat02"
        Me.txt_sat02.Size = New System.Drawing.Size(70, 20)
        Me.txt_sat02.TabIndex = 18
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(5, 24)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(35, 13)
        Me.Label10.TabIndex = 16
        Me.Label10.Text = "Sat02"
        '
        'txt_hgt
        '
        Me.txt_hgt.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_hgt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_hgt.Enabled = False
        Me.txt_hgt.Location = New System.Drawing.Point(358, 41)
        Me.txt_hgt.Name = "txt_hgt"
        Me.txt_hgt.Size = New System.Drawing.Size(73, 20)
        Me.txt_hgt.TabIndex = 13
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(355, 25)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(30, 13)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "HGT"
        '
        'txt_temp
        '
        Me.txt_temp.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_temp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_temp.Enabled = False
        Me.txt_temp.Location = New System.Drawing.Point(269, 41)
        Me.txt_temp.Name = "txt_temp"
        Me.txt_temp.Size = New System.Drawing.Size(73, 20)
        Me.txt_temp.TabIndex = 9
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(266, 25)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(18, 13)
        Me.Label9.TabIndex = 8
        Me.Label9.Text = "T°"
        '
        'txt_fr
        '
        Me.txt_fr.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_fr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_fr.Enabled = False
        Me.txt_fr.Location = New System.Drawing.Point(180, 41)
        Me.txt_fr.Name = "txt_fr"
        Me.txt_fr.Size = New System.Drawing.Size(73, 20)
        Me.txt_fr.TabIndex = 7
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(177, 25)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(21, 13)
        Me.Label12.TabIndex = 6
        Me.Label12.Text = "FR"
        '
        'txt_fc
        '
        Me.txt_fc.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_fc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_fc.Enabled = False
        Me.txt_fc.Location = New System.Drawing.Point(91, 41)
        Me.txt_fc.Name = "txt_fc"
        Me.txt_fc.Size = New System.Drawing.Size(73, 20)
        Me.txt_fc.TabIndex = 5
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(88, 25)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(20, 13)
        Me.Label13.TabIndex = 4
        Me.Label13.Text = "FC"
        '
        'txt_pa
        '
        Me.txt_pa.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_pa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_pa.Enabled = False
        Me.txt_pa.Location = New System.Drawing.Point(445, 41)
        Me.txt_pa.Name = "txt_pa"
        Me.txt_pa.Size = New System.Drawing.Size(73, 20)
        Me.txt_pa.TabIndex = 3
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(442, 25)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(61, 13)
        Me.Label14.TabIndex = 2
        Me.Label14.Text = "Presión Art."
        '
        'gbxPreguntaB
        '
        Me.gbxPreguntaB.Controls.Add(Me.gbAVDI)
        Me.gbxPreguntaB.Controls.Add(Me.grbDolor)
        Me.gbxPreguntaB.Controls.Add(Me.gbxDistresado)
        Me.gbxPreguntaB.Enabled = False
        Me.gbxPreguntaB.Location = New System.Drawing.Point(4, 84)
        Me.gbxPreguntaB.Name = "gbxPreguntaB"
        Me.gbxPreguntaB.Size = New System.Drawing.Size(549, 131)
        Me.gbxPreguntaB.TabIndex = 98
        Me.gbxPreguntaB.TabStop = False
        Me.gbxPreguntaB.Text = "Pregunta B"
        '
        'gbAVDI
        '
        Me.gbAVDI.Controls.Add(Me.rbInconsciente)
        Me.gbAVDI.Controls.Add(Me.rbRespondeDolor)
        Me.gbAVDI.Controls.Add(Me.rbRespuestaVerbal)
        Me.gbAVDI.Controls.Add(Me.rbAlerta)
        Me.gbAVDI.Location = New System.Drawing.Point(5, 73)
        Me.gbAVDI.Name = "gbAVDI"
        Me.gbAVDI.Size = New System.Drawing.Size(389, 52)
        Me.gbAVDI.TabIndex = 86
        Me.gbAVDI.TabStop = False
        Me.gbAVDI.Text = "Estado de conciencia, AVDI"
        '
        'rbInconsciente
        '
        Me.rbInconsciente.AutoSize = True
        Me.rbInconsciente.Location = New System.Drawing.Point(294, 22)
        Me.rbInconsciente.Name = "rbInconsciente"
        Me.rbInconsciente.Size = New System.Drawing.Size(86, 17)
        Me.rbInconsciente.TabIndex = 3
        Me.rbInconsciente.TabStop = True
        Me.rbInconsciente.Text = "Inconsciente"
        Me.rbInconsciente.UseVisualStyleBackColor = True
        '
        'rbRespondeDolor
        '
        Me.rbRespondeDolor.AutoSize = True
        Me.rbRespondeDolor.Location = New System.Drawing.Point(178, 22)
        Me.rbRespondeDolor.Name = "rbRespondeDolor"
        Me.rbRespondeDolor.Size = New System.Drawing.Size(111, 17)
        Me.rbRespondeDolor.TabIndex = 2
        Me.rbRespondeDolor.TabStop = True
        Me.rbRespondeDolor.Text = "Responde al dolor"
        Me.rbRespondeDolor.UseVisualStyleBackColor = True
        '
        'rbRespuestaVerbal
        '
        Me.rbRespuestaVerbal.AutoSize = True
        Me.rbRespuestaVerbal.Location = New System.Drawing.Point(64, 22)
        Me.rbRespuestaVerbal.Name = "rbRespuestaVerbal"
        Me.rbRespuestaVerbal.Size = New System.Drawing.Size(109, 17)
        Me.rbRespuestaVerbal.TabIndex = 1
        Me.rbRespuestaVerbal.TabStop = True
        Me.rbRespuestaVerbal.Text = "Respuesta Verbal"
        Me.rbRespuestaVerbal.UseVisualStyleBackColor = True
        '
        'rbAlerta
        '
        Me.rbAlerta.AutoSize = True
        Me.rbAlerta.Location = New System.Drawing.Point(7, 22)
        Me.rbAlerta.Name = "rbAlerta"
        Me.rbAlerta.Size = New System.Drawing.Size(52, 17)
        Me.rbAlerta.TabIndex = 0
        Me.rbAlerta.TabStop = True
        Me.rbAlerta.Text = "Alerta"
        Me.rbAlerta.UseVisualStyleBackColor = True
        '
        'grbDolor
        '
        Me.grbDolor.Controls.Add(Me.rbDolorMenor)
        Me.grbDolor.Controls.Add(Me.rbDolorMayor)
        Me.grbDolor.Location = New System.Drawing.Point(406, 73)
        Me.grbDolor.Name = "grbDolor"
        Me.grbDolor.Size = New System.Drawing.Size(135, 52)
        Me.grbDolor.TabIndex = 88
        Me.grbDolor.TabStop = False
        Me.grbDolor.Text = "Dolor Eva >= 7"
        '
        'rbDolorMenor
        '
        Me.rbDolorMenor.AutoSize = True
        Me.rbDolorMenor.Location = New System.Drawing.Point(64, 20)
        Me.rbDolorMenor.Name = "rbDolorMenor"
        Me.rbDolorMenor.Size = New System.Drawing.Size(41, 17)
        Me.rbDolorMenor.TabIndex = 1
        Me.rbDolorMenor.TabStop = True
        Me.rbDolorMenor.Text = "NO"
        Me.rbDolorMenor.UseVisualStyleBackColor = True
        '
        'rbDolorMayor
        '
        Me.rbDolorMayor.AutoSize = True
        Me.rbDolorMayor.Location = New System.Drawing.Point(21, 20)
        Me.rbDolorMayor.Name = "rbDolorMayor"
        Me.rbDolorMayor.Size = New System.Drawing.Size(35, 17)
        Me.rbDolorMayor.TabIndex = 0
        Me.rbDolorMayor.TabStop = True
        Me.rbDolorMayor.Text = "SI"
        Me.rbDolorMayor.UseVisualStyleBackColor = True
        '
        'gbxDistresado
        '
        Me.gbxDistresado.Controls.Add(Me.rbNo_Distresado)
        Me.gbxDistresado.Controls.Add(Me.rbSi_Distresado)
        Me.gbxDistresado.Location = New System.Drawing.Point(5, 19)
        Me.gbxDistresado.Name = "gbxDistresado"
        Me.gbxDistresado.Size = New System.Drawing.Size(140, 48)
        Me.gbxDistresado.TabIndex = 87
        Me.gbxDistresado.TabStop = False
        Me.gbxDistresado.Text = "Situación de Alto Riesgo"
        '
        'rbNo_Distresado
        '
        Me.rbNo_Distresado.AutoSize = True
        Me.rbNo_Distresado.Location = New System.Drawing.Point(48, 22)
        Me.rbNo_Distresado.Name = "rbNo_Distresado"
        Me.rbNo_Distresado.Size = New System.Drawing.Size(41, 17)
        Me.rbNo_Distresado.TabIndex = 1
        Me.rbNo_Distresado.TabStop = True
        Me.rbNo_Distresado.Text = "NO"
        Me.rbNo_Distresado.UseVisualStyleBackColor = True
        '
        'rbSi_Distresado
        '
        Me.rbSi_Distresado.AutoSize = True
        Me.rbSi_Distresado.Location = New System.Drawing.Point(7, 22)
        Me.rbSi_Distresado.Name = "rbSi_Distresado"
        Me.rbSi_Distresado.Size = New System.Drawing.Size(35, 17)
        Me.rbSi_Distresado.TabIndex = 0
        Me.rbSi_Distresado.TabStop = True
        Me.rbSi_Distresado.Text = "SI"
        Me.rbSi_Distresado.UseVisualStyleBackColor = True
        '
        'grbD
        '
        Me.grbD.Controls.Add(Me.Label5)
        Me.grbD.Controls.Add(Me.GroupBox6)
        Me.grbD.Enabled = False
        Me.grbD.Location = New System.Drawing.Point(4, 315)
        Me.grbD.Name = "grbD"
        Me.grbD.Size = New System.Drawing.Size(550, 55)
        Me.grbD.TabIndex = 97
        Me.grbD.TabStop = False
        Me.grbD.Text = "Pregunta D"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(275, 27)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(172, 13)
        Me.Label5.TabIndex = 85
        Me.Label5.Text = "¿Signos Vitales en zona de riesgo?"
        '
        'GroupBox6
        '
        Me.GroupBox6.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox6.Controls.Add(Me.rbDno)
        Me.GroupBox6.Controls.Add(Me.rbDsi)
        Me.GroupBox6.Location = New System.Drawing.Point(449, 11)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(92, 39)
        Me.GroupBox6.TabIndex = 85
        Me.GroupBox6.TabStop = False
        '
        'rbDno
        '
        Me.rbDno.AutoSize = True
        Me.rbDno.Location = New System.Drawing.Point(48, 13)
        Me.rbDno.Name = "rbDno"
        Me.rbDno.Size = New System.Drawing.Size(41, 17)
        Me.rbDno.TabIndex = 1
        Me.rbDno.TabStop = True
        Me.rbDno.Text = "NO"
        Me.rbDno.UseVisualStyleBackColor = True
        '
        'rbDsi
        '
        Me.rbDsi.AutoSize = True
        Me.rbDsi.Location = New System.Drawing.Point(6, 13)
        Me.rbDsi.Name = "rbDsi"
        Me.rbDsi.Size = New System.Drawing.Size(35, 17)
        Me.rbDsi.TabIndex = 0
        Me.rbDsi.TabStop = True
        Me.rbDsi.Text = "SI"
        Me.rbDsi.UseVisualStyleBackColor = True
        '
        'grbC
        '
        Me.grbC.Controls.Add(Me.Label4)
        Me.grbC.Controls.Add(Me.grbC_1)
        Me.grbC.Enabled = False
        Me.grbC.Location = New System.Drawing.Point(4, 221)
        Me.grbC.Name = "grbC"
        Me.grbC.Size = New System.Drawing.Size(550, 93)
        Me.grbC.TabIndex = 96
        Me.grbC.TabStop = False
        Me.grbC.Text = "Pregunta C"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(216, 31)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(325, 13)
        Me.Label4.TabIndex = 85
        Me.Label4.Text = "¿Cuántos recursos se necesitan para la atención de este paciente?"
        '
        'grbC_1
        '
        Me.grbC_1.BackColor = System.Drawing.Color.Transparent
        Me.grbC_1.Controls.Add(Me.rbCvarios)
        Me.grbC_1.Controls.Add(Me.rbCuno)
        Me.grbC_1.Controls.Add(Me.rbCninguno)
        Me.grbC_1.Location = New System.Drawing.Point(332, 47)
        Me.grbC_1.Name = "grbC_1"
        Me.grbC_1.Size = New System.Drawing.Size(209, 39)
        Me.grbC_1.TabIndex = 85
        Me.grbC_1.TabStop = False
        '
        'rbCvarios
        '
        Me.rbCvarios.AutoSize = True
        Me.rbCvarios.Location = New System.Drawing.Point(141, 13)
        Me.rbCvarios.Name = "rbCvarios"
        Me.rbCvarios.Size = New System.Drawing.Size(65, 17)
        Me.rbCvarios.TabIndex = 2
        Me.rbCvarios.TabStop = True
        Me.rbCvarios.Text = "VARIOS"
        Me.rbCvarios.UseVisualStyleBackColor = True
        '
        'rbCuno
        '
        Me.rbCuno.AutoSize = True
        Me.rbCuno.Location = New System.Drawing.Point(87, 13)
        Me.rbCuno.Name = "rbCuno"
        Me.rbCuno.Size = New System.Drawing.Size(49, 17)
        Me.rbCuno.TabIndex = 1
        Me.rbCuno.TabStop = True
        Me.rbCuno.Text = "UNO"
        Me.rbCuno.UseVisualStyleBackColor = True
        '
        'rbCninguno
        '
        Me.rbCninguno.AutoSize = True
        Me.rbCninguno.Location = New System.Drawing.Point(6, 13)
        Me.rbCninguno.Name = "rbCninguno"
        Me.rbCninguno.Size = New System.Drawing.Size(76, 17)
        Me.rbCninguno.TabIndex = 0
        Me.rbCninguno.TabStop = True
        Me.rbCninguno.Text = "NINGUNO"
        Me.rbCninguno.UseVisualStyleBackColor = True
        '
        'pan_categorizacion
        '
        Me.pan_categorizacion.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.pan_categorizacion.Controls.Add(Me.GroupBox4)
        Me.pan_categorizacion.Controls.Add(Me.GroupBox5)
        Me.pan_categorizacion.Controls.Add(Me.lblCategbtnCategVisual)
        Me.pan_categorizacion.Controls.Add(Me.btn_grabarCateg)
        Me.pan_categorizacion.Controls.Add(Me.Label49)
        Me.pan_categorizacion.Controls.Add(Me.lb_QuienCategoriza)
        Me.pan_categorizacion.Controls.Add(Me.grupo_categ)
        Me.pan_categorizacion.Controls.Add(Me.Label43)
        Me.pan_categorizacion.Location = New System.Drawing.Point(560, 188)
        Me.pan_categorizacion.Name = "pan_categorizacion"
        Me.pan_categorizacion.Size = New System.Drawing.Size(529, 183)
        Me.pan_categorizacion.TabIndex = 93
        Me.pan_categorizacion.TabStop = False
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.txt_detalleCateg)
        Me.GroupBox4.Location = New System.Drawing.Point(5, 55)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(383, 79)
        Me.GroupBox4.TabIndex = 96
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Detalle Categorización"
        '
        'txt_detalleCateg
        '
        Me.txt_detalleCateg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_detalleCateg.Location = New System.Drawing.Point(6, 16)
        Me.txt_detalleCateg.MaxLength = 250
        Me.txt_detalleCateg.Name = "txt_detalleCateg"
        Me.txt_detalleCateg.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        Me.txt_detalleCateg.Size = New System.Drawing.Size(363, 55)
        Me.txt_detalleCateg.TabIndex = 48
        Me.txt_detalleCateg.Text = ""
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.rbAmbulancia)
        Me.GroupBox5.Controls.Add(Me.rbSala)
        Me.GroupBox5.Location = New System.Drawing.Point(402, 55)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(119, 64)
        Me.GroupBox5.TabIndex = 95
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Espera en"
        '
        'rbAmbulancia
        '
        Me.rbAmbulancia.AutoSize = True
        Me.rbAmbulancia.Location = New System.Drawing.Point(10, 38)
        Me.rbAmbulancia.Name = "rbAmbulancia"
        Me.rbAmbulancia.Size = New System.Drawing.Size(96, 17)
        Me.rbAmbulancia.TabIndex = 2
        Me.rbAmbulancia.TabStop = True
        Me.rbAmbulancia.Text = "En Ambulancia"
        Me.rbAmbulancia.UseVisualStyleBackColor = True
        '
        'rbSala
        '
        Me.rbSala.AutoSize = True
        Me.rbSala.Location = New System.Drawing.Point(10, 18)
        Me.rbSala.Name = "rbSala"
        Me.rbSala.Size = New System.Drawing.Size(62, 17)
        Me.rbSala.TabIndex = 0
        Me.rbSala.TabStop = True
        Me.rbSala.Text = "En Sala"
        Me.rbSala.UseVisualStyleBackColor = True
        '
        'lblCategbtnCategVisual
        '
        Me.lblCategbtnCategVisual.AutoSize = True
        Me.lblCategbtnCategVisual.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCategbtnCategVisual.Location = New System.Drawing.Point(435, 18)
        Me.lblCategbtnCategVisual.Name = "lblCategbtnCategVisual"
        Me.lblCategbtnCategVisual.Size = New System.Drawing.Size(23, 31)
        Me.lblCategbtnCategVisual.TabIndex = 51
        Me.lblCategbtnCategVisual.Text = "."
        Me.lblCategbtnCategVisual.Visible = False
        '
        'Label49
        '
        Me.Label49.AutoSize = True
        Me.Label49.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label49.ForeColor = System.Drawing.Color.Blue
        Me.Label49.Location = New System.Drawing.Point(3, 25)
        Me.Label49.Name = "Label49"
        Me.Label49.Size = New System.Drawing.Size(140, 16)
        Me.Label49.TabIndex = 50
        Me.Label49.Text = "CATEGORIZACION"
        '
        'lb_QuienCategoriza
        '
        Me.lb_QuienCategoriza.AutoSize = True
        Me.lb_QuienCategoriza.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lb_QuienCategoriza.Location = New System.Drawing.Point(8, 163)
        Me.lb_QuienCategoriza.Name = "lb_QuienCategoriza"
        Me.lb_QuienCategoriza.Size = New System.Drawing.Size(61, 13)
        Me.lb_QuienCategoriza.TabIndex = 92
        Me.lb_QuienCategoriza.Text = "------------------"
        '
        'grupo_categ
        '
        Me.grupo_categ.Controls.Add(Me.OpC5)
        Me.grupo_categ.Controls.Add(Me.OpC4)
        Me.grupo_categ.Controls.Add(Me.OpC3)
        Me.grupo_categ.Controls.Add(Me.OpC2)
        Me.grupo_categ.Controls.Add(Me.OpC1)
        Me.grupo_categ.Location = New System.Drawing.Point(142, 9)
        Me.grupo_categ.Name = "grupo_categ"
        Me.grupo_categ.Size = New System.Drawing.Size(278, 40)
        Me.grupo_categ.TabIndex = 44
        Me.grupo_categ.TabStop = False
        '
        'OpC5
        '
        Me.OpC5.AutoSize = True
        Me.OpC5.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.OpC5.Enabled = False
        Me.OpC5.Location = New System.Drawing.Point(217, 14)
        Me.OpC5.Name = "OpC5"
        Me.OpC5.Size = New System.Drawing.Size(51, 17)
        Me.OpC5.TabIndex = 14
        Me.OpC5.Text = "ESI 5"
        Me.OpC5.UseVisualStyleBackColor = False
        '
        'OpC4
        '
        Me.OpC4.AutoSize = True
        Me.OpC4.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.OpC4.Enabled = False
        Me.OpC4.Location = New System.Drawing.Point(164, 14)
        Me.OpC4.Name = "OpC4"
        Me.OpC4.Size = New System.Drawing.Size(51, 17)
        Me.OpC4.TabIndex = 13
        Me.OpC4.Text = "ESI 4"
        Me.OpC4.UseVisualStyleBackColor = False
        '
        'OpC3
        '
        Me.OpC3.AutoSize = True
        Me.OpC3.BackColor = System.Drawing.Color.Yellow
        Me.OpC3.Enabled = False
        Me.OpC3.Location = New System.Drawing.Point(111, 14)
        Me.OpC3.Name = "OpC3"
        Me.OpC3.Size = New System.Drawing.Size(51, 17)
        Me.OpC3.TabIndex = 12
        Me.OpC3.Text = "ESI 3"
        Me.OpC3.UseVisualStyleBackColor = False
        '
        'OpC2
        '
        Me.OpC2.AutoSize = True
        Me.OpC2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.OpC2.Enabled = False
        Me.OpC2.Location = New System.Drawing.Point(58, 14)
        Me.OpC2.Name = "OpC2"
        Me.OpC2.Size = New System.Drawing.Size(51, 17)
        Me.OpC2.TabIndex = 11
        Me.OpC2.Text = "ESI 2"
        Me.OpC2.UseVisualStyleBackColor = False
        '
        'OpC1
        '
        Me.OpC1.AutoSize = True
        Me.OpC1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.OpC1.Enabled = False
        Me.OpC1.Location = New System.Drawing.Point(5, 14)
        Me.OpC1.Name = "OpC1"
        Me.OpC1.Size = New System.Drawing.Size(51, 17)
        Me.OpC1.TabIndex = 10
        Me.OpC1.Text = "ESI 1"
        Me.OpC1.UseVisualStyleBackColor = False
        '
        'Label43
        '
        Me.Label43.AutoSize = True
        Me.Label43.Location = New System.Drawing.Point(8, 137)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(91, 13)
        Me.Label43.TabIndex = 91
        Me.Label43.Text = "Categorizado Por:"
        '
        'grbA
        '
        Me.grbA.Controls.Add(Me.grbA_1)
        Me.grbA.Controls.Add(Me.Label2)
        Me.grbA.Location = New System.Drawing.Point(4, 23)
        Me.grbA.Name = "grbA"
        Me.grbA.Size = New System.Drawing.Size(550, 55)
        Me.grbA.TabIndex = 94
        Me.grbA.TabStop = False
        Me.grbA.Text = "Pregunta A"
        '
        'grbA_1
        '
        Me.grbA_1.BackColor = System.Drawing.Color.Transparent
        Me.grbA_1.Controls.Add(Me.rbAno)
        Me.grbA_1.Controls.Add(Me.rbAsi)
        Me.grbA_1.Location = New System.Drawing.Point(449, 11)
        Me.grbA_1.Name = "grbA_1"
        Me.grbA_1.Size = New System.Drawing.Size(92, 39)
        Me.grbA_1.TabIndex = 80
        Me.grbA_1.TabStop = False
        '
        'rbAno
        '
        Me.rbAno.AutoSize = True
        Me.rbAno.Location = New System.Drawing.Point(48, 13)
        Me.rbAno.Name = "rbAno"
        Me.rbAno.Size = New System.Drawing.Size(41, 17)
        Me.rbAno.TabIndex = 1
        Me.rbAno.TabStop = True
        Me.rbAno.Text = "NO"
        Me.rbAno.UseVisualStyleBackColor = True
        '
        'rbAsi
        '
        Me.rbAsi.AutoSize = True
        Me.rbAsi.Location = New System.Drawing.Point(6, 13)
        Me.rbAsi.Name = "rbAsi"
        Me.rbAsi.Size = New System.Drawing.Size(35, 17)
        Me.rbAsi.TabIndex = 0
        Me.rbAsi.TabStop = True
        Me.rbAsi.Text = "SI"
        Me.rbAsi.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(3, 27)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(444, 13)
        Me.Label2.TabIndex = 78
        Me.Label2.Text = "¿Este paciente presenta una amenaza real para su vida, requiere de intervención i" & _
    "nmediata?"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.gbCategAnterior)
        Me.GroupBox2.Controls.Add(Me.GroupBox3)
        Me.GroupBox2.Controls.Add(Me.grupo_numfolio)
        Me.GroupBox2.Controls.Add(Me.GroupBox1)
        Me.GroupBox2.Controls.Add(Me.grupo_pac)
        Me.GroupBox2.Controls.Add(Me.btnGenerarFormulario)
        Me.GroupBox2.Location = New System.Drawing.Point(7, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(1095, 143)
        Me.GroupBox2.TabIndex = 92
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "PACIENTE"
        '
        'gbCategAnterior
        '
        Me.gbCategAnterior.Controls.Add(Me.lblCat)
        Me.gbCategAnterior.Controls.Add(Me.Label6)
        Me.gbCategAnterior.Location = New System.Drawing.Point(878, 23)
        Me.gbCategAnterior.Name = "gbCategAnterior"
        Me.gbCategAnterior.Size = New System.Drawing.Size(210, 57)
        Me.gbCategAnterior.TabIndex = 96
        Me.gbCategAnterior.TabStop = False
        Me.gbCategAnterior.Visible = False
        '
        'lblCat
        '
        Me.lblCat.AutoSize = True
        Me.lblCat.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCat.Location = New System.Drawing.Point(141, 16)
        Me.lblCat.Name = "lblCat"
        Me.lblCat.Size = New System.Drawing.Size(23, 31)
        Me.lblCat.TabIndex = 1
        Me.lblCat.Text = "."
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(6, 11)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(116, 13)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "Categorización Anterior"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.rbDental)
        Me.GroupBox3.Controls.Add(Me.rbMaternal)
        Me.GroupBox3.Controls.Add(Me.rbPediatrico)
        Me.GroupBox3.Controls.Add(Me.rbAdulto)
        Me.GroupBox3.Location = New System.Drawing.Point(769, 23)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(104, 109)
        Me.GroupBox3.TabIndex = 95
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Tipo Atención"
        '
        'rbDental
        '
        Me.rbDental.AutoSize = True
        Me.rbDental.Location = New System.Drawing.Point(5, 81)
        Me.rbDental.Name = "rbDental"
        Me.rbDental.Size = New System.Drawing.Size(56, 17)
        Me.rbDental.TabIndex = 3
        Me.rbDental.TabStop = True
        Me.rbDental.Text = "Dental"
        Me.rbDental.UseVisualStyleBackColor = True
        '
        'rbMaternal
        '
        Me.rbMaternal.AutoSize = True
        Me.rbMaternal.Location = New System.Drawing.Point(5, 59)
        Me.rbMaternal.Name = "rbMaternal"
        Me.rbMaternal.Size = New System.Drawing.Size(66, 17)
        Me.rbMaternal.TabIndex = 2
        Me.rbMaternal.TabStop = True
        Me.rbMaternal.Text = "Maternal"
        Me.rbMaternal.UseVisualStyleBackColor = True
        '
        'rbPediatrico
        '
        Me.rbPediatrico.AutoSize = True
        Me.rbPediatrico.Location = New System.Drawing.Point(5, 38)
        Me.rbPediatrico.Name = "rbPediatrico"
        Me.rbPediatrico.Size = New System.Drawing.Size(72, 17)
        Me.rbPediatrico.TabIndex = 1
        Me.rbPediatrico.TabStop = True
        Me.rbPediatrico.Text = "Pediátrico"
        Me.rbPediatrico.UseVisualStyleBackColor = True
        '
        'rbAdulto
        '
        Me.rbAdulto.AutoSize = True
        Me.rbAdulto.Location = New System.Drawing.Point(5, 19)
        Me.rbAdulto.Name = "rbAdulto"
        Me.rbAdulto.Size = New System.Drawing.Size(55, 17)
        Me.rbAdulto.TabIndex = 0
        Me.rbAdulto.TabStop = True
        Me.rbAdulto.Text = "Adulto"
        Me.rbAdulto.UseVisualStyleBackColor = True
        '
        'grupo_numfolio
        '
        Me.grupo_numfolio.Controls.Add(Me.RPA_FOR_NumerFormu)
        Me.grupo_numfolio.Location = New System.Drawing.Point(933, 80)
        Me.grupo_numfolio.Name = "grupo_numfolio"
        Me.grupo_numfolio.Size = New System.Drawing.Size(155, 52)
        Me.grupo_numfolio.TabIndex = 71
        Me.grupo_numfolio.TabStop = False
        Me.grupo_numfolio.Text = "Número de Folio"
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
        Me.RPA_FOR_NumerFormu.Size = New System.Drawing.Size(143, 29)
        Me.RPA_FOR_NumerFormu.TabIndex = 50
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chbSI)
        Me.GroupBox1.Controls.Add(Me.cbxAtencionPaciente)
        Me.GroupBox1.Controls.Add(Me.chbNO)
        Me.GroupBox1.Controls.Add(Me.gbRut)
        Me.GroupBox1.Location = New System.Drawing.Point(5, 23)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(342, 109)
        Me.GroupBox1.TabIndex = 94
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Identificable"
        '
        'chbSI
        '
        Me.chbSI.AutoSize = True
        Me.chbSI.Location = New System.Drawing.Point(7, 38)
        Me.chbSI.Name = "chbSI"
        Me.chbSI.Size = New System.Drawing.Size(36, 17)
        Me.chbSI.TabIndex = 4
        Me.chbSI.Text = "SI"
        Me.chbSI.UseVisualStyleBackColor = True
        '
        'cbxAtencionPaciente
        '
        Me.cbxAtencionPaciente.Enabled = False
        Me.cbxAtencionPaciente.FormattingEnabled = True
        Me.cbxAtencionPaciente.Location = New System.Drawing.Point(50, 73)
        Me.cbxAtencionPaciente.Name = "cbxAtencionPaciente"
        Me.cbxAtencionPaciente.Size = New System.Drawing.Size(286, 21)
        Me.cbxAtencionPaciente.TabIndex = 3
        '
        'chbNO
        '
        Me.chbNO.AutoSize = True
        Me.chbNO.Location = New System.Drawing.Point(7, 76)
        Me.chbNO.Name = "chbNO"
        Me.chbNO.Size = New System.Drawing.Size(42, 17)
        Me.chbNO.TabIndex = 5
        Me.chbNO.Text = "NO"
        Me.chbNO.UseVisualStyleBackColor = True
        '
        'gbRut
        '
        Me.gbRut.Controls.Add(Me.Label1)
        Me.gbRut.Controls.Add(Me.txtRut)
        Me.gbRut.Enabled = False
        Me.gbRut.Location = New System.Drawing.Point(50, 22)
        Me.gbRut.Name = "gbRut"
        Me.gbRut.Size = New System.Drawing.Size(144, 42)
        Me.gbRut.TabIndex = 6
        Me.gbRut.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(7, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(24, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Rut"
        '
        'txtRut
        '
        Me.txtRut.Location = New System.Drawing.Point(37, 14)
        Me.txtRut.MaxLength = 10
        Me.txtRut.Name = "txtRut"
        Me.txtRut.Size = New System.Drawing.Size(100, 20)
        Me.txtRut.TabIndex = 2
        '
        'btnGenerarFormulario
        '
        Me.btnGenerarFormulario.Image = CType(resources.GetObject("btnGenerarFormulario.Image"), System.Drawing.Image)
        Me.btnGenerarFormulario.Location = New System.Drawing.Point(878, 86)
        Me.btnGenerarFormulario.Name = "btnGenerarFormulario"
        Me.btnGenerarFormulario.Size = New System.Drawing.Size(51, 46)
        Me.btnGenerarFormulario.TabIndex = 3
        Me.btnGenerarFormulario.UseVisualStyleBackColor = True
        '
        'Cmd_Limpiar
        '
        Me.Cmd_Limpiar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.new1
        Me.Cmd_Limpiar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Cmd_Limpiar.Location = New System.Drawing.Point(876, 545)
        Me.Cmd_Limpiar.Name = "Cmd_Limpiar"
        Me.Cmd_Limpiar.Size = New System.Drawing.Size(110, 40)
        Me.Cmd_Limpiar.TabIndex = 93
        Me.Cmd_Limpiar.Text = "Limpiar"
        Me.Cmd_Limpiar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Cmd_Limpiar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Cmd_Limpiar.UseVisualStyleBackColor = True
        '
        'btnExcelCat
        '
        Me.btnExcelCat.Image = CType(resources.GetObject("btnExcelCat.Image"), System.Drawing.Image)
        Me.btnExcelCat.Location = New System.Drawing.Point(836, 545)
        Me.btnExcelCat.Name = "btnExcelCat"
        Me.btnExcelCat.Size = New System.Drawing.Size(35, 40)
        Me.btnExcelCat.TabIndex = 98
        Me.btnExcelCat.UseVisualStyleBackColor = True
        '
        'FRM_DetCategorizacionESI
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1106, 592)
        Me.Controls.Add(Me.btnExcelCat)
        Me.Controls.Add(Me.Cmd_Limpiar)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.gbESI)
        Me.Controls.Add(Me.Label36)
        Me.Controls.Add(Me.Cmd_Salir)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_DetCategorizacionESI"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ADMISION CATEGORIZACION"
        Me.grupo_pac.ResumeLayout(False)
        Me.grupo_pac.PerformLayout()
        Me.gbESI.ResumeLayout(False)
        Me.gb_AntEpidemia.ResumeLayout(False)
        Me.GroupBox9.ResumeLayout(False)
        Me.GroupBox9.PerformLayout()
        Me.GroupBox8.ResumeLayout(False)
        Me.GroupBox8.PerformLayout()
        Me.gbSignosVitales.ResumeLayout(False)
        Me.gbSignosVitales.PerformLayout()
        Me.gbxPreguntaB.ResumeLayout(False)
        Me.gbAVDI.ResumeLayout(False)
        Me.gbAVDI.PerformLayout()
        Me.grbDolor.ResumeLayout(False)
        Me.grbDolor.PerformLayout()
        Me.gbxDistresado.ResumeLayout(False)
        Me.gbxDistresado.PerformLayout()
        Me.grbD.ResumeLayout(False)
        Me.grbD.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.grbC.ResumeLayout(False)
        Me.grbC.PerformLayout()
        Me.grbC_1.ResumeLayout(False)
        Me.grbC_1.PerformLayout()
        Me.pan_categorizacion.ResumeLayout(False)
        Me.pan_categorizacion.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.grupo_categ.ResumeLayout(False)
        Me.grupo_categ.PerformLayout()
        Me.grbA.ResumeLayout(False)
        Me.grbA.PerformLayout()
        Me.grbA_1.ResumeLayout(False)
        Me.grbA_1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.gbCategAnterior.ResumeLayout(False)
        Me.gbCategAnterior.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.grupo_numfolio.ResumeLayout(False)
        Me.grupo_numfolio.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.gbRut.ResumeLayout(False)
        Me.gbRut.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btn_grabarCateg As System.Windows.Forms.Button
    Friend WithEvents grupo_pac As System.Windows.Forms.GroupBox
    Friend WithEvents Label35 As System.Windows.Forms.Label
    Friend WithEvents PAC_NUM As System.Windows.Forms.Label
    Friend WithEvents PAC_PAC_Nombre As System.Windows.Forms.Label
    Friend WithEvents PAC_Unidad As System.Windows.Forms.Label
    Friend WithEvents PAC_CAR_NumerFicha As System.Windows.Forms.Label
    Friend WithEvents PAC_Edad As System.Windows.Forms.Label
    Friend WithEvents PAC_PAC_Rut As System.Windows.Forms.Label
    Friend WithEvents Label36 As System.Windows.Forms.Label
    Friend WithEvents Label34 As System.Windows.Forms.Label
    Friend WithEvents Cmd_Salir As System.Windows.Forms.Button
    Friend WithEvents gbESI As System.Windows.Forms.GroupBox
    Friend WithEvents gbSignosVitales As System.Windows.Forms.GroupBox
    Friend WithEvents btnSignosVitales As System.Windows.Forms.Button
    Friend WithEvents txt_sat02 As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txt_hgt As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txt_temp As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txt_fr As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txt_fc As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txt_pa As System.Windows.Forms.TextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents lb_QuienCategoriza As System.Windows.Forms.Label
    Friend WithEvents gbxPreguntaB As System.Windows.Forms.GroupBox
    Friend WithEvents gbAVDI As System.Windows.Forms.GroupBox
    Friend WithEvents rbInconsciente As System.Windows.Forms.RadioButton
    Friend WithEvents rbRespondeDolor As System.Windows.Forms.RadioButton
    Friend WithEvents rbRespuestaVerbal As System.Windows.Forms.RadioButton
    Friend WithEvents rbAlerta As System.Windows.Forms.RadioButton
    Friend WithEvents grbDolor As System.Windows.Forms.GroupBox
    Friend WithEvents rbDolorMenor As System.Windows.Forms.RadioButton
    Friend WithEvents rbDolorMayor As System.Windows.Forms.RadioButton
    Friend WithEvents gbxDistresado As System.Windows.Forms.GroupBox
    Friend WithEvents rbNo_Distresado As System.Windows.Forms.RadioButton
    Friend WithEvents rbSi_Distresado As System.Windows.Forms.RadioButton
    Friend WithEvents Label43 As System.Windows.Forms.Label
    Friend WithEvents grbD As System.Windows.Forms.GroupBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents rbDno As System.Windows.Forms.RadioButton
    Friend WithEvents rbDsi As System.Windows.Forms.RadioButton
    Friend WithEvents grbC As System.Windows.Forms.GroupBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents grbC_1 As System.Windows.Forms.GroupBox
    Friend WithEvents rbCvarios As System.Windows.Forms.RadioButton
    Friend WithEvents rbCuno As System.Windows.Forms.RadioButton
    Friend WithEvents rbCninguno As System.Windows.Forms.RadioButton
    Friend WithEvents pan_categorizacion As System.Windows.Forms.GroupBox
    Friend WithEvents lblCategbtnCategVisual As System.Windows.Forms.Label
    Friend WithEvents Label49 As System.Windows.Forms.Label
    Friend WithEvents grupo_categ As System.Windows.Forms.GroupBox
    Friend WithEvents OpC5 As System.Windows.Forms.RadioButton
    Friend WithEvents OpC4 As System.Windows.Forms.RadioButton
    Friend WithEvents OpC3 As System.Windows.Forms.RadioButton
    Friend WithEvents OpC2 As System.Windows.Forms.RadioButton
    Friend WithEvents OpC1 As System.Windows.Forms.RadioButton
    Friend WithEvents grbA As System.Windows.Forms.GroupBox
    Friend WithEvents grbA_1 As System.Windows.Forms.GroupBox
    Friend WithEvents rbAno As System.Windows.Forms.RadioButton
    Friend WithEvents rbAsi As System.Windows.Forms.RadioButton
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents txtRut As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnGenerarFormulario As System.Windows.Forms.Button
    Friend WithEvents grupo_numfolio As System.Windows.Forms.GroupBox
    Friend WithEvents RPA_FOR_NumerFormu As System.Windows.Forms.TextBox
    Friend WithEvents gbRut As System.Windows.Forms.GroupBox
    Friend WithEvents chbNO As System.Windows.Forms.CheckBox
    Friend WithEvents chbSI As System.Windows.Forms.CheckBox
    Friend WithEvents cbxAtencionPaciente As System.Windows.Forms.ComboBox
    Friend WithEvents lb_hipertenso As System.Windows.Forms.Label
    Friend WithEvents lb_diabetico As System.Windows.Forms.Label
    Friend WithEvents lb_alergico As System.Windows.Forms.Label
    Friend WithEvents bt_anClinicos As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents rbDental As System.Windows.Forms.RadioButton
    Friend WithEvents rbMaternal As System.Windows.Forms.RadioButton
    Friend WithEvents rbPediatrico As System.Windows.Forms.RadioButton
    Friend WithEvents rbAdulto As System.Windows.Forms.RadioButton
    Friend WithEvents Cmd_Limpiar As System.Windows.Forms.Button
    Friend WithEvents gbCategAnterior As System.Windows.Forms.GroupBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents lblCat As System.Windows.Forms.Label
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents txt_detalleCateg As System.Windows.Forms.RichTextBox
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents rbAmbulancia As System.Windows.Forms.RadioButton
    Friend WithEvents rbSala As System.Windows.Forms.RadioButton
    Friend WithEvents btnExcelCat As System.Windows.Forms.Button
    Friend WithEvents gb_AntEpidemia As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox9 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox8 As System.Windows.Forms.GroupBox
    Friend WithEvents rb_FiebreNO As System.Windows.Forms.RadioButton
    Friend WithEvents rb_FiebreSI As System.Windows.Forms.RadioButton
    Friend WithEvents rbEI_NO As System.Windows.Forms.RadioButton
    Friend WithEvents rbEI_SI As System.Windows.Forms.RadioButton
End Class
