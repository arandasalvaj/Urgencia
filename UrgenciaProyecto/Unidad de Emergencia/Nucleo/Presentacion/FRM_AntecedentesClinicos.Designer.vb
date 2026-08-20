<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_AntecedentesClinicos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_AntecedentesClinicos))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.PAC_PAC_ApellMater = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.PAC_PAC_ApellPater = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.PAC_PAC_Nombre = New System.Windows.Forms.TextBox()
        Me.PAC_CAR_NumerFicha = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PAC_PAC_Rut = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.PAC_DM2 = New System.Windows.Forms.CheckBox()
        Me.PAC_ONCO = New System.Windows.Forms.CheckBox()
        Me.PAC_Cardiopatia = New System.Windows.Forms.CheckBox()
        Me.PAC_Embarazada = New System.Windows.Forms.CheckBox()
        Me.PAC_ANT_Observacio = New System.Windows.Forms.TextBox()
        Me.PAC_Epileptico = New System.Windows.Forms.CheckBox()
        Me.PAC_FiebreReumatica = New System.Windows.Forms.CheckBox()
        Me.PAC_Anticoagulante = New System.Windows.Forms.CheckBox()
        Me.PAC_HIV = New System.Windows.Forms.CheckBox()
        Me.PAC_Esquizofrenico = New System.Windows.Forms.CheckBox()
        Me.PAC_Hipertenso = New System.Windows.Forms.CheckBox()
        Me.PAC_Diabetico = New System.Windows.Forms.CheckBox()
        Me.PAC_Alergico = New System.Windows.Forms.CheckBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.PAC_ANT_Identifica = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.FrCo = New System.Windows.Forms.Panel()
        Me.PAC_ANT_CoombIndir_2 = New System.Windows.Forms.RadioButton()
        Me.PAC_ANT_CoombIndir_1 = New System.Windows.Forms.RadioButton()
        Me.FrDU = New System.Windows.Forms.Panel()
        Me.PAC_ANT_FactorDU_2 = New System.Windows.Forms.RadioButton()
        Me.PAC_ANT_FactorDU_1 = New System.Windows.Forms.RadioButton()
        Me.FrRH = New System.Windows.Forms.Panel()
        Me.PAC_ANT_FactorRH_2 = New System.Windows.Forms.RadioButton()
        Me.PAC_ANT_FactorRH_1 = New System.Windows.Forms.RadioButton()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Cmb_GrupoSang = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.BtGrabar = New System.Windows.Forms.Button()
        Me.BtCerrar = New System.Windows.Forms.Button()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txt_altura = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txt_peso = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.FrCo.SuspendLayout()
        Me.FrDU.SuspendLayout()
        Me.FrRH.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.PAC_PAC_ApellMater)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.PAC_PAC_ApellPater)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.PAC_PAC_Nombre)
        Me.GroupBox1.Controls.Add(Me.PAC_CAR_NumerFicha)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.PAC_PAC_Rut)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(424, 101)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Identificación del Paciente"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(237, 55)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(86, 13)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Apellido Materno"
        '
        'PAC_PAC_ApellMater
        '
        Me.PAC_PAC_ApellMater.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_PAC_ApellMater.Enabled = False
        Me.PAC_PAC_ApellMater.Location = New System.Drawing.Point(240, 71)
        Me.PAC_PAC_ApellMater.Name = "PAC_PAC_ApellMater"
        Me.PAC_PAC_ApellMater.Size = New System.Drawing.Size(100, 20)
        Me.PAC_PAC_ApellMater.TabIndex = 8
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(122, 55)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(84, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Apellido Paterno"
        '
        'PAC_PAC_ApellPater
        '
        Me.PAC_PAC_ApellPater.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_PAC_ApellPater.Enabled = False
        Me.PAC_PAC_ApellPater.Location = New System.Drawing.Point(125, 71)
        Me.PAC_PAC_ApellPater.Name = "PAC_PAC_ApellPater"
        Me.PAC_PAC_ApellPater.Size = New System.Drawing.Size(100, 20)
        Me.PAC_PAC_ApellPater.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 55)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(49, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Nombres"
        '
        'PAC_PAC_Nombre
        '
        Me.PAC_PAC_Nombre.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_PAC_Nombre.Enabled = False
        Me.PAC_PAC_Nombre.Location = New System.Drawing.Point(9, 71)
        Me.PAC_PAC_Nombre.Name = "PAC_PAC_Nombre"
        Me.PAC_PAC_Nombre.Size = New System.Drawing.Size(100, 20)
        Me.PAC_PAC_Nombre.TabIndex = 4
        '
        'PAC_CAR_NumerFicha
        '
        Me.PAC_CAR_NumerFicha.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_CAR_NumerFicha.Enabled = False
        Me.PAC_CAR_NumerFicha.Location = New System.Drawing.Point(125, 32)
        Me.PAC_CAR_NumerFicha.Name = "PAC_CAR_NumerFicha"
        Me.PAC_CAR_NumerFicha.Size = New System.Drawing.Size(100, 20)
        Me.PAC_CAR_NumerFicha.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(122, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(88, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Número de Ficha"
        '
        'PAC_PAC_Rut
        '
        Me.PAC_PAC_Rut.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_PAC_Rut.Enabled = False
        Me.PAC_PAC_Rut.Location = New System.Drawing.Point(9, 32)
        Me.PAC_PAC_Rut.Name = "PAC_PAC_Rut"
        Me.PAC_PAC_Rut.Size = New System.Drawing.Size(100, 20)
        Me.PAC_PAC_Rut.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(24, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Rut"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.PAC_DM2)
        Me.GroupBox2.Controls.Add(Me.PAC_ONCO)
        Me.GroupBox2.Controls.Add(Me.PAC_Cardiopatia)
        Me.GroupBox2.Controls.Add(Me.PAC_Embarazada)
        Me.GroupBox2.Controls.Add(Me.PAC_ANT_Observacio)
        Me.GroupBox2.Controls.Add(Me.PAC_Epileptico)
        Me.GroupBox2.Controls.Add(Me.PAC_FiebreReumatica)
        Me.GroupBox2.Controls.Add(Me.PAC_Anticoagulante)
        Me.GroupBox2.Controls.Add(Me.PAC_HIV)
        Me.GroupBox2.Controls.Add(Me.PAC_Esquizofrenico)
        Me.GroupBox2.Controls.Add(Me.PAC_Hipertenso)
        Me.GroupBox2.Controls.Add(Me.PAC_Diabetico)
        Me.GroupBox2.Controls.Add(Me.PAC_Alergico)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 158)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(424, 142)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Antecedentes Generales"
        '
        'PAC_DM2
        '
        Me.PAC_DM2.AutoSize = True
        Me.PAC_DM2.Location = New System.Drawing.Point(9, 65)
        Me.PAC_DM2.Name = "PAC_DM2"
        Me.PAC_DM2.Size = New System.Drawing.Size(52, 17)
        Me.PAC_DM2.TabIndex = 13
        Me.PAC_DM2.Text = "DM 2"
        Me.PAC_DM2.UseVisualStyleBackColor = True
        '
        'PAC_ONCO
        '
        Me.PAC_ONCO.AutoSize = True
        Me.PAC_ONCO.Location = New System.Drawing.Point(279, 65)
        Me.PAC_ONCO.Name = "PAC_ONCO"
        Me.PAC_ONCO.Size = New System.Drawing.Size(80, 17)
        Me.PAC_ONCO.TabIndex = 12
        Me.PAC_ONCO.Text = "Oncológico"
        Me.PAC_ONCO.UseVisualStyleBackColor = True
        '
        'PAC_Cardiopatia
        '
        Me.PAC_Cardiopatia.AutoSize = True
        Me.PAC_Cardiopatia.Location = New System.Drawing.Point(279, 42)
        Me.PAC_Cardiopatia.Name = "PAC_Cardiopatia"
        Me.PAC_Cardiopatia.Size = New System.Drawing.Size(81, 17)
        Me.PAC_Cardiopatia.TabIndex = 11
        Me.PAC_Cardiopatia.Text = "Cardiopatía"
        Me.PAC_Cardiopatia.UseVisualStyleBackColor = True
        '
        'PAC_Embarazada
        '
        Me.PAC_Embarazada.AutoSize = True
        Me.PAC_Embarazada.Location = New System.Drawing.Point(279, 88)
        Me.PAC_Embarazada.Name = "PAC_Embarazada"
        Me.PAC_Embarazada.Size = New System.Drawing.Size(85, 17)
        Me.PAC_Embarazada.TabIndex = 8
        Me.PAC_Embarazada.Text = "Embarazada"
        Me.PAC_Embarazada.UseVisualStyleBackColor = True
        '
        'PAC_ANT_Observacio
        '
        Me.PAC_ANT_Observacio.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_ANT_Observacio.Location = New System.Drawing.Point(79, 17)
        Me.PAC_ANT_Observacio.Name = "PAC_ANT_Observacio"
        Me.PAC_ANT_Observacio.Size = New System.Drawing.Size(339, 20)
        Me.PAC_ANT_Observacio.TabIndex = 10
        '
        'PAC_Epileptico
        '
        Me.PAC_Epileptico.AutoSize = True
        Me.PAC_Epileptico.Location = New System.Drawing.Point(114, 88)
        Me.PAC_Epileptico.Name = "PAC_Epileptico"
        Me.PAC_Epileptico.Size = New System.Drawing.Size(72, 17)
        Me.PAC_Epileptico.TabIndex = 7
        Me.PAC_Epileptico.Text = "Epiléptico"
        Me.PAC_Epileptico.UseVisualStyleBackColor = True
        '
        'PAC_FiebreReumatica
        '
        Me.PAC_FiebreReumatica.AutoSize = True
        Me.PAC_FiebreReumatica.Location = New System.Drawing.Point(114, 65)
        Me.PAC_FiebreReumatica.Name = "PAC_FiebreReumatica"
        Me.PAC_FiebreReumatica.Size = New System.Drawing.Size(109, 17)
        Me.PAC_FiebreReumatica.TabIndex = 6
        Me.PAC_FiebreReumatica.Text = "Fiebre Reumática"
        Me.PAC_FiebreReumatica.UseVisualStyleBackColor = True
        '
        'PAC_Anticoagulante
        '
        Me.PAC_Anticoagulante.AutoSize = True
        Me.PAC_Anticoagulante.Location = New System.Drawing.Point(114, 42)
        Me.PAC_Anticoagulante.Name = "PAC_Anticoagulante"
        Me.PAC_Anticoagulante.Size = New System.Drawing.Size(156, 17)
        Me.PAC_Anticoagulante.TabIndex = 5
        Me.PAC_Anticoagulante.Text = "Tratamiento Anticoagulante"
        Me.PAC_Anticoagulante.UseVisualStyleBackColor = True
        '
        'PAC_HIV
        '
        Me.PAC_HIV.AutoSize = True
        Me.PAC_HIV.Location = New System.Drawing.Point(114, 111)
        Me.PAC_HIV.Name = "PAC_HIV"
        Me.PAC_HIV.Size = New System.Drawing.Size(60, 17)
        Me.PAC_HIV.TabIndex = 4
        Me.PAC_HIV.Text = "Ges 18"
        Me.PAC_HIV.UseVisualStyleBackColor = True
        '
        'PAC_Esquizofrenico
        '
        Me.PAC_Esquizofrenico.AutoSize = True
        Me.PAC_Esquizofrenico.Location = New System.Drawing.Point(9, 111)
        Me.PAC_Esquizofrenico.Name = "PAC_Esquizofrenico"
        Me.PAC_Esquizofrenico.Size = New System.Drawing.Size(88, 17)
        Me.PAC_Esquizofrenico.TabIndex = 3
        Me.PAC_Esquizofrenico.Text = "Salud Mental"
        Me.PAC_Esquizofrenico.UseVisualStyleBackColor = True
        '
        'PAC_Hipertenso
        '
        Me.PAC_Hipertenso.AutoSize = True
        Me.PAC_Hipertenso.Location = New System.Drawing.Point(9, 88)
        Me.PAC_Hipertenso.Name = "PAC_Hipertenso"
        Me.PAC_Hipertenso.Size = New System.Drawing.Size(77, 17)
        Me.PAC_Hipertenso.TabIndex = 2
        Me.PAC_Hipertenso.Text = "Hipertenso"
        Me.PAC_Hipertenso.UseVisualStyleBackColor = True
        '
        'PAC_Diabetico
        '
        Me.PAC_Diabetico.AutoSize = True
        Me.PAC_Diabetico.Location = New System.Drawing.Point(9, 42)
        Me.PAC_Diabetico.Name = "PAC_Diabetico"
        Me.PAC_Diabetico.Size = New System.Drawing.Size(52, 17)
        Me.PAC_Diabetico.TabIndex = 1
        Me.PAC_Diabetico.Text = "DM 1"
        Me.PAC_Diabetico.UseVisualStyleBackColor = True
        '
        'PAC_Alergico
        '
        Me.PAC_Alergico.AutoSize = True
        Me.PAC_Alergico.Location = New System.Drawing.Point(9, 19)
        Me.PAC_Alergico.Name = "PAC_Alergico"
        Me.PAC_Alergico.Size = New System.Drawing.Size(64, 17)
        Me.PAC_Alergico.TabIndex = 0
        Me.PAC_Alergico.Text = "Alérgico"
        Me.PAC_Alergico.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(351, 20)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(67, 13)
        Me.Label6.TabIndex = 9
        Me.Label6.Text = "Observación"
        Me.Label6.Visible = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.PAC_ANT_Identifica)
        Me.GroupBox3.Controls.Add(Me.Label11)
        Me.GroupBox3.Controls.Add(Me.FrCo)
        Me.GroupBox3.Controls.Add(Me.FrDU)
        Me.GroupBox3.Controls.Add(Me.FrRH)
        Me.GroupBox3.Controls.Add(Me.Label10)
        Me.GroupBox3.Controls.Add(Me.Label9)
        Me.GroupBox3.Controls.Add(Me.Label8)
        Me.GroupBox3.Controls.Add(Me.Cmb_GrupoSang)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 303)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(424, 128)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Antecedentes Sanguíneos"
        '
        'PAC_ANT_Identifica
        '
        Me.PAC_ANT_Identifica.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_ANT_Identifica.Location = New System.Drawing.Point(9, 100)
        Me.PAC_ANT_Identifica.Name = "PAC_ANT_Identifica"
        Me.PAC_ANT_Identifica.Size = New System.Drawing.Size(396, 20)
        Me.PAC_ANT_Identifica.TabIndex = 11
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(6, 84)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(70, 13)
        Me.Label11.TabIndex = 8
        Me.Label11.Text = "Identificación"
        '
        'FrCo
        '
        Me.FrCo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.FrCo.Controls.Add(Me.PAC_ANT_CoombIndir_2)
        Me.FrCo.Controls.Add(Me.PAC_ANT_CoombIndir_1)
        Me.FrCo.Location = New System.Drawing.Point(325, 32)
        Me.FrCo.Name = "FrCo"
        Me.FrCo.Size = New System.Drawing.Size(39, 54)
        Me.FrCo.TabIndex = 7
        '
        'PAC_ANT_CoombIndir_2
        '
        Me.PAC_ANT_CoombIndir_2.AutoSize = True
        Me.PAC_ANT_CoombIndir_2.Location = New System.Drawing.Point(3, 26)
        Me.PAC_ANT_CoombIndir_2.Name = "PAC_ANT_CoombIndir_2"
        Me.PAC_ANT_CoombIndir_2.Size = New System.Drawing.Size(28, 17)
        Me.PAC_ANT_CoombIndir_2.TabIndex = 7
        Me.PAC_ANT_CoombIndir_2.TabStop = True
        Me.PAC_ANT_CoombIndir_2.Text = "-"
        Me.PAC_ANT_CoombIndir_2.UseVisualStyleBackColor = True
        '
        'PAC_ANT_CoombIndir_1
        '
        Me.PAC_ANT_CoombIndir_1.AutoSize = True
        Me.PAC_ANT_CoombIndir_1.Location = New System.Drawing.Point(3, 3)
        Me.PAC_ANT_CoombIndir_1.Name = "PAC_ANT_CoombIndir_1"
        Me.PAC_ANT_CoombIndir_1.Size = New System.Drawing.Size(31, 17)
        Me.PAC_ANT_CoombIndir_1.TabIndex = 6
        Me.PAC_ANT_CoombIndir_1.TabStop = True
        Me.PAC_ANT_CoombIndir_1.Text = "+"
        Me.PAC_ANT_CoombIndir_1.UseVisualStyleBackColor = True
        '
        'FrDU
        '
        Me.FrDU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.FrDU.Controls.Add(Me.PAC_ANT_FactorDU_2)
        Me.FrDU.Controls.Add(Me.PAC_ANT_FactorDU_1)
        Me.FrDU.Location = New System.Drawing.Point(247, 32)
        Me.FrDU.Name = "FrDU"
        Me.FrDU.Size = New System.Drawing.Size(39, 54)
        Me.FrDU.TabIndex = 6
        '
        'PAC_ANT_FactorDU_2
        '
        Me.PAC_ANT_FactorDU_2.AutoSize = True
        Me.PAC_ANT_FactorDU_2.Location = New System.Drawing.Point(3, 26)
        Me.PAC_ANT_FactorDU_2.Name = "PAC_ANT_FactorDU_2"
        Me.PAC_ANT_FactorDU_2.Size = New System.Drawing.Size(28, 17)
        Me.PAC_ANT_FactorDU_2.TabIndex = 7
        Me.PAC_ANT_FactorDU_2.TabStop = True
        Me.PAC_ANT_FactorDU_2.Text = "-"
        Me.PAC_ANT_FactorDU_2.UseVisualStyleBackColor = True
        '
        'PAC_ANT_FactorDU_1
        '
        Me.PAC_ANT_FactorDU_1.AutoSize = True
        Me.PAC_ANT_FactorDU_1.Location = New System.Drawing.Point(3, 3)
        Me.PAC_ANT_FactorDU_1.Name = "PAC_ANT_FactorDU_1"
        Me.PAC_ANT_FactorDU_1.Size = New System.Drawing.Size(31, 17)
        Me.PAC_ANT_FactorDU_1.TabIndex = 6
        Me.PAC_ANT_FactorDU_1.TabStop = True
        Me.PAC_ANT_FactorDU_1.Text = "+"
        Me.PAC_ANT_FactorDU_1.UseVisualStyleBackColor = True
        '
        'FrRH
        '
        Me.FrRH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.FrRH.Controls.Add(Me.PAC_ANT_FactorRH_2)
        Me.FrRH.Controls.Add(Me.PAC_ANT_FactorRH_1)
        Me.FrRH.Location = New System.Drawing.Point(171, 32)
        Me.FrRH.Name = "FrRH"
        Me.FrRH.Size = New System.Drawing.Size(39, 54)
        Me.FrRH.TabIndex = 5
        '
        'PAC_ANT_FactorRH_2
        '
        Me.PAC_ANT_FactorRH_2.AutoSize = True
        Me.PAC_ANT_FactorRH_2.Location = New System.Drawing.Point(3, 26)
        Me.PAC_ANT_FactorRH_2.Name = "PAC_ANT_FactorRH_2"
        Me.PAC_ANT_FactorRH_2.Size = New System.Drawing.Size(28, 17)
        Me.PAC_ANT_FactorRH_2.TabIndex = 7
        Me.PAC_ANT_FactorRH_2.TabStop = True
        Me.PAC_ANT_FactorRH_2.Text = "-"
        Me.PAC_ANT_FactorRH_2.UseVisualStyleBackColor = True
        '
        'PAC_ANT_FactorRH_1
        '
        Me.PAC_ANT_FactorRH_1.AutoSize = True
        Me.PAC_ANT_FactorRH_1.Location = New System.Drawing.Point(3, 3)
        Me.PAC_ANT_FactorRH_1.Name = "PAC_ANT_FactorRH_1"
        Me.PAC_ANT_FactorRH_1.Size = New System.Drawing.Size(31, 17)
        Me.PAC_ANT_FactorRH_1.TabIndex = 6
        Me.PAC_ANT_FactorRH_1.TabStop = True
        Me.PAC_ANT_FactorRH_1.Text = "+"
        Me.PAC_ANT_FactorRH_1.UseVisualStyleBackColor = True
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(322, 16)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(45, 13)
        Me.Label10.TabIndex = 4
        Me.Label10.Text = "Coombs"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(244, 16)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(56, 13)
        Me.Label9.TabIndex = 3
        Me.Label9.Text = "Factor DU"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(168, 16)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(56, 13)
        Me.Label8.TabIndex = 2
        Me.Label8.Text = "Factor RH"
        '
        'Cmb_GrupoSang
        '
        Me.Cmb_GrupoSang.BackColor = System.Drawing.Color.LightGoldenrodYellow
        Me.Cmb_GrupoSang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_GrupoSang.FormattingEnabled = True
        Me.Cmb_GrupoSang.Location = New System.Drawing.Point(9, 32)
        Me.Cmb_GrupoSang.Name = "Cmb_GrupoSang"
        Me.Cmb_GrupoSang.Size = New System.Drawing.Size(100, 21)
        Me.Cmb_GrupoSang.TabIndex = 1
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(6, 16)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(36, 13)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "Grupo"
        '
        'BtGrabar
        '
        Me.BtGrabar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Save
        Me.BtGrabar.Location = New System.Drawing.Point(289, 437)
        Me.BtGrabar.Name = "BtGrabar"
        Me.BtGrabar.Size = New System.Drawing.Size(83, 54)
        Me.BtGrabar.TabIndex = 5
        Me.BtGrabar.Text = "Grabar"
        Me.BtGrabar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.BtGrabar.UseVisualStyleBackColor = True
        '
        'BtCerrar
        '
        Me.BtCerrar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.BtCerrar.Location = New System.Drawing.Point(377, 437)
        Me.BtCerrar.Name = "BtCerrar"
        Me.BtCerrar.Size = New System.Drawing.Size(59, 54)
        Me.BtCerrar.TabIndex = 8
        Me.BtCerrar.Text = "Cerrar"
        Me.BtCerrar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.BtCerrar.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.Label12)
        Me.GroupBox4.Controls.Add(Me.txt_altura)
        Me.GroupBox4.Controls.Add(Me.Label13)
        Me.GroupBox4.Controls.Add(Me.txt_peso)
        Me.GroupBox4.Location = New System.Drawing.Point(11, 109)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(425, 43)
        Me.GroupBox4.TabIndex = 10
        Me.GroupBox4.TabStop = False
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(200, 19)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(60, 13)
        Me.Label12.TabIndex = 11
        Me.Label12.Text = "Altura (cm.)"
        '
        'txt_altura
        '
        Me.txt_altura.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_altura.Location = New System.Drawing.Point(278, 16)
        Me.txt_altura.Name = "txt_altura"
        Me.txt_altura.Size = New System.Drawing.Size(75, 20)
        Me.txt_altura.TabIndex = 10
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(7, 19)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(55, 13)
        Me.Label13.TabIndex = 9
        Me.Label13.Text = "Peso (kg.)"
        '
        'txt_peso
        '
        Me.txt_peso.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_peso.Location = New System.Drawing.Point(80, 16)
        Me.txt_peso.Name = "txt_peso"
        Me.txt_peso.Size = New System.Drawing.Size(75, 20)
        Me.txt_peso.TabIndex = 8
        '
        'FRM_AntecedentesClinicos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(448, 493)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.BtCerrar)
        Me.Controls.Add(Me.BtGrabar)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_AntecedentesClinicos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Antecedentes Clínicos"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.FrCo.ResumeLayout(False)
        Me.FrCo.PerformLayout()
        Me.FrDU.ResumeLayout(False)
        Me.FrDU.PerformLayout()
        Me.FrRH.ResumeLayout(False)
        Me.FrRH.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents PAC_PAC_ApellMater As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents PAC_PAC_ApellPater As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents PAC_PAC_Nombre As System.Windows.Forms.TextBox
    Friend WithEvents PAC_CAR_NumerFicha As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents PAC_PAC_Rut As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents PAC_HIV As System.Windows.Forms.CheckBox
    Friend WithEvents PAC_Esquizofrenico As System.Windows.Forms.CheckBox
    Friend WithEvents PAC_Hipertenso As System.Windows.Forms.CheckBox
    Friend WithEvents PAC_Diabetico As System.Windows.Forms.CheckBox
    Friend WithEvents PAC_Alergico As System.Windows.Forms.CheckBox
    Friend WithEvents PAC_ANT_Observacio As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents PAC_Embarazada As System.Windows.Forms.CheckBox
    Friend WithEvents PAC_Epileptico As System.Windows.Forms.CheckBox
    Friend WithEvents PAC_FiebreReumatica As System.Windows.Forms.CheckBox
    Friend WithEvents PAC_Anticoagulante As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents PAC_ANT_Identifica As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents FrCo As System.Windows.Forms.Panel
    Friend WithEvents PAC_ANT_CoombIndir_2 As System.Windows.Forms.RadioButton
    Friend WithEvents PAC_ANT_CoombIndir_1 As System.Windows.Forms.RadioButton
    Friend WithEvents FrDU As System.Windows.Forms.Panel
    Friend WithEvents PAC_ANT_FactorDU_2 As System.Windows.Forms.RadioButton
    Friend WithEvents PAC_ANT_FactorDU_1 As System.Windows.Forms.RadioButton
    Friend WithEvents FrRH As System.Windows.Forms.Panel
    Friend WithEvents PAC_ANT_FactorRH_2 As System.Windows.Forms.RadioButton
    Friend WithEvents PAC_ANT_FactorRH_1 As System.Windows.Forms.RadioButton
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Cmb_GrupoSang As System.Windows.Forms.ComboBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents BtGrabar As System.Windows.Forms.Button
    Friend WithEvents BtCerrar As System.Windows.Forms.Button
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txt_altura As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txt_peso As System.Windows.Forms.TextBox
    Friend WithEvents PAC_Cardiopatia As CheckBox
    Friend WithEvents PAC_ONCO As CheckBox
    Friend WithEvents PAC_DM2 As CheckBox
End Class
