<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_ImprimirDau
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_ImprimirDau))
        Me.grupo_datospaciente = New System.Windows.Forms.GroupBox()
        Me.lblEstado = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmb_box = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.buscar_sinrut = New System.Windows.Forms.Button()
        Me.calendario = New System.Windows.Forms.DateTimePicker()
        Me.txt_FechaDigit = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Btn_BuscarDau = New System.Windows.Forms.Button()
        Me.grupo_recep = New System.Windows.Forms.GroupBox()
        Me.Txt_Recep = New System.Windows.Forms.TextBox()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.Txt_HoraDigit = New System.Windows.Forms.TextBox()
        Me.H = New System.Windows.Forms.Label()
        Me.Frame_MotivoAtencion = New System.Windows.Forms.GroupBox()
        Me.lbl_motivoAtencionUbic = New System.Windows.Forms.Label()
        Me.lbl_motivoAtencion = New System.Windows.Forms.Label()
        Me.grupo_numfolio = New System.Windows.Forms.GroupBox()
        Me.RPA_FOR_NumerFormu = New System.Windows.Forms.TextBox()
        Me.grupo_pac = New System.Windows.Forms.GroupBox()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.PAC_Unidad = New System.Windows.Forms.TextBox()
        Me.PAC_Edad = New System.Windows.Forms.TextBox()
        Me.Label35 = New System.Windows.Forms.Label()
        Me.PAC_CAR_NumerFicha = New System.Windows.Forms.TextBox()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.PAC_PAC_ApellMater = New System.Windows.Forms.TextBox()
        Me.PAC_PAC_ApellPater = New System.Windows.Forms.TextBox()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.PAC_PAC_Nombre = New System.Windows.Forms.TextBox()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.PAC_PAC_Rut = New System.Windows.Forms.TextBox()
        Me.Label34 = New System.Windows.Forms.Label()
        Me.Btn_ImprimirDato = New System.Windows.Forms.Button()
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.Cmd_Limpiar = New System.Windows.Forms.Button()
        Me.grupo_datospaciente.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.grupo_recep.SuspendLayout()
        Me.Frame_MotivoAtencion.SuspendLayout()
        Me.grupo_numfolio.SuspendLayout()
        Me.grupo_pac.SuspendLayout()
        Me.SuspendLayout()
        '
        'grupo_datospaciente
        '
        Me.grupo_datospaciente.Controls.Add(Me.lblEstado)
        Me.grupo_datospaciente.Controls.Add(Me.GroupBox1)
        Me.grupo_datospaciente.Controls.Add(Me.txt_FechaDigit)
        Me.grupo_datospaciente.Controls.Add(Me.Label1)
        Me.grupo_datospaciente.Controls.Add(Me.Btn_BuscarDau)
        Me.grupo_datospaciente.Controls.Add(Me.grupo_recep)
        Me.grupo_datospaciente.Controls.Add(Me.Frame_MotivoAtencion)
        Me.grupo_datospaciente.Controls.Add(Me.grupo_numfolio)
        Me.grupo_datospaciente.Controls.Add(Me.grupo_pac)
        Me.grupo_datospaciente.Location = New System.Drawing.Point(12, 12)
        Me.grupo_datospaciente.Name = "grupo_datospaciente"
        Me.grupo_datospaciente.Size = New System.Drawing.Size(468, 327)
        Me.grupo_datospaciente.TabIndex = 64
        Me.grupo_datospaciente.TabStop = False
        '
        'lblEstado
        '
        Me.lblEstado.AutoSize = True
        Me.lblEstado.BackColor = System.Drawing.Color.DarkRed
        Me.lblEstado.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEstado.ForeColor = System.Drawing.Color.White
        Me.lblEstado.Location = New System.Drawing.Point(10, 303)
        Me.lblEstado.Name = "lblEstado"
        Me.lblEstado.Size = New System.Drawing.Size(57, 13)
        Me.lblEstado.TabIndex = 61
        Me.lblEstado.Text = "ESTADO"
        Me.lblEstado.Visible = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmb_box)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.buscar_sinrut)
        Me.GroupBox1.Controls.Add(Me.calendario)
        Me.GroupBox1.Location = New System.Drawing.Point(126, 19)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(336, 63)
        Me.GroupBox1.TabIndex = 60
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Paciente Sin Rut (Extranjeros, R.N., Paciente Inconciente)"
        '
        'cmb_box
        '
        Me.cmb_box.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_box.FormattingEnabled = True
        Me.cmb_box.Location = New System.Drawing.Point(156, 32)
        Me.cmb_box.Name = "cmb_box"
        Me.cmb_box.Size = New System.Drawing.Size(135, 21)
        Me.cmb_box.TabIndex = 61
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(153, 15)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(25, 13)
        Me.Label3.TabIndex = 60
        Me.Label3.Text = "Box"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(3, 15)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(37, 13)
        Me.Label2.TabIndex = 59
        Me.Label2.Text = "Fecha"
        '
        'buscar_sinrut
        '
        Me.buscar_sinrut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.buscar_sinrut.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.search1
        Me.buscar_sinrut.Location = New System.Drawing.Point(297, 28)
        Me.buscar_sinrut.Name = "buscar_sinrut"
        Me.buscar_sinrut.Size = New System.Drawing.Size(33, 29)
        Me.buscar_sinrut.TabIndex = 59
        Me.buscar_sinrut.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.buscar_sinrut.UseVisualStyleBackColor = True
        '
        'calendario
        '
        Me.calendario.Location = New System.Drawing.Point(6, 32)
        Me.calendario.Name = "calendario"
        Me.calendario.Size = New System.Drawing.Size(143, 20)
        Me.calendario.TabIndex = 58
        '
        'txt_FechaDigit
        '
        Me.txt_FechaDigit.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_FechaDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_FechaDigit.ForeColor = System.Drawing.Color.Red
        Me.txt_FechaDigit.Location = New System.Drawing.Point(115, 100)
        Me.txt_FechaDigit.Name = "txt_FechaDigit"
        Me.txt_FechaDigit.ReadOnly = True
        Me.txt_FechaDigit.Size = New System.Drawing.Size(163, 20)
        Me.txt_FechaDigit.TabIndex = 56
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(6, 102)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(103, 13)
        Me.Label1.TabIndex = 55
        Me.Label1.Text = "Fecha Digitación"
        '
        'Btn_BuscarDau
        '
        Me.Btn_BuscarDau.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Btn_BuscarDau.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.search1
        Me.Btn_BuscarDau.Location = New System.Drawing.Point(10, 26)
        Me.Btn_BuscarDau.Name = "Btn_BuscarDau"
        Me.Btn_BuscarDau.Size = New System.Drawing.Size(104, 29)
        Me.Btn_BuscarDau.TabIndex = 51
        Me.Btn_BuscarDau.Text = "Buscar DAU"
        Me.Btn_BuscarDau.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_BuscarDau.UseVisualStyleBackColor = True
        '
        'grupo_recep
        '
        Me.grupo_recep.Controls.Add(Me.Txt_Recep)
        Me.grupo_recep.Controls.Add(Me.Label31)
        Me.grupo_recep.Controls.Add(Me.Txt_HoraDigit)
        Me.grupo_recep.Controls.Add(Me.H)
        Me.grupo_recep.Location = New System.Drawing.Point(198, 127)
        Me.grupo_recep.Name = "grupo_recep"
        Me.grupo_recep.Size = New System.Drawing.Size(211, 64)
        Me.grupo_recep.TabIndex = 54
        Me.grupo_recep.TabStop = False
        Me.grupo_recep.Text = "Recepción"
        '
        'Txt_Recep
        '
        Me.Txt_Recep.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Txt_Recep.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Txt_Recep.Location = New System.Drawing.Point(91, 32)
        Me.Txt_Recep.Name = "Txt_Recep"
        Me.Txt_Recep.ReadOnly = True
        Me.Txt_Recep.Size = New System.Drawing.Size(74, 20)
        Me.Txt_Recep.TabIndex = 56
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Location = New System.Drawing.Point(88, 16)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(75, 13)
        Me.Label31.TabIndex = 55
        Me.Label31.Text = "Recepcionista"
        '
        'Txt_HoraDigit
        '
        Me.Txt_HoraDigit.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Txt_HoraDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Txt_HoraDigit.Location = New System.Drawing.Point(9, 32)
        Me.Txt_HoraDigit.Name = "Txt_HoraDigit"
        Me.Txt_HoraDigit.ReadOnly = True
        Me.Txt_HoraDigit.Size = New System.Drawing.Size(71, 20)
        Me.Txt_HoraDigit.TabIndex = 54
        '
        'H
        '
        Me.H.AutoSize = True
        Me.H.Location = New System.Drawing.Point(6, 16)
        Me.H.Name = "H"
        Me.H.Size = New System.Drawing.Size(71, 13)
        Me.H.TabIndex = 54
        Me.H.Text = "Hora Llegada"
        '
        'Frame_MotivoAtencion
        '
        Me.Frame_MotivoAtencion.Controls.Add(Me.lbl_motivoAtencionUbic)
        Me.Frame_MotivoAtencion.Controls.Add(Me.lbl_motivoAtencion)
        Me.Frame_MotivoAtencion.Location = New System.Drawing.Point(310, 197)
        Me.Frame_MotivoAtencion.Name = "Frame_MotivoAtencion"
        Me.Frame_MotivoAtencion.Size = New System.Drawing.Size(152, 68)
        Me.Frame_MotivoAtencion.TabIndex = 53
        Me.Frame_MotivoAtencion.TabStop = False
        Me.Frame_MotivoAtencion.Text = "Motivo de Atención"
        '
        'lbl_motivoAtencionUbic
        '
        Me.lbl_motivoAtencionUbic.AutoSize = True
        Me.lbl_motivoAtencionUbic.Location = New System.Drawing.Point(6, 39)
        Me.lbl_motivoAtencionUbic.Name = "lbl_motivoAtencionUbic"
        Me.lbl_motivoAtencionUbic.Size = New System.Drawing.Size(37, 13)
        Me.lbl_motivoAtencionUbic.TabIndex = 58
        Me.lbl_motivoAtencionUbic.Text = "----------"
        '
        'lbl_motivoAtencion
        '
        Me.lbl_motivoAtencion.AutoSize = True
        Me.lbl_motivoAtencion.Location = New System.Drawing.Point(6, 20)
        Me.lbl_motivoAtencion.Name = "lbl_motivoAtencion"
        Me.lbl_motivoAtencion.Size = New System.Drawing.Size(37, 13)
        Me.lbl_motivoAtencion.TabIndex = 57
        Me.lbl_motivoAtencion.Text = "----------"
        '
        'grupo_numfolio
        '
        Me.grupo_numfolio.Controls.Add(Me.RPA_FOR_NumerFormu)
        Me.grupo_numfolio.Location = New System.Drawing.Point(10, 127)
        Me.grupo_numfolio.Name = "grupo_numfolio"
        Me.grupo_numfolio.Size = New System.Drawing.Size(182, 52)
        Me.grupo_numfolio.TabIndex = 52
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
        Me.RPA_FOR_NumerFormu.Size = New System.Drawing.Size(159, 29)
        Me.RPA_FOR_NumerFormu.TabIndex = 50
        '
        'grupo_pac
        '
        Me.grupo_pac.Controls.Add(Me.Label32)
        Me.grupo_pac.Controls.Add(Me.PAC_Unidad)
        Me.grupo_pac.Controls.Add(Me.PAC_Edad)
        Me.grupo_pac.Controls.Add(Me.Label35)
        Me.grupo_pac.Controls.Add(Me.PAC_CAR_NumerFicha)
        Me.grupo_pac.Controls.Add(Me.Label36)
        Me.grupo_pac.Controls.Add(Me.PAC_PAC_ApellMater)
        Me.grupo_pac.Controls.Add(Me.PAC_PAC_ApellPater)
        Me.grupo_pac.Controls.Add(Me.Label29)
        Me.grupo_pac.Controls.Add(Me.PAC_PAC_Nombre)
        Me.grupo_pac.Controls.Add(Me.Label30)
        Me.grupo_pac.Controls.Add(Me.PAC_PAC_Rut)
        Me.grupo_pac.Controls.Add(Me.Label34)
        Me.grupo_pac.Location = New System.Drawing.Point(10, 197)
        Me.grupo_pac.Name = "grupo_pac"
        Me.grupo_pac.Size = New System.Drawing.Size(294, 99)
        Me.grupo_pac.TabIndex = 43
        Me.grupo_pac.TabStop = False
        Me.grupo_pac.Text = "Paciente"
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Location = New System.Drawing.Point(202, 54)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(86, 13)
        Me.Label32.TabIndex = 56
        Me.Label32.Text = "Apellido Materno"
        '
        'PAC_Unidad
        '
        Me.PAC_Unidad.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_Unidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PAC_Unidad.Location = New System.Drawing.Point(228, 31)
        Me.PAC_Unidad.Name = "PAC_Unidad"
        Me.PAC_Unidad.ReadOnly = True
        Me.PAC_Unidad.Size = New System.Drawing.Size(60, 20)
        Me.PAC_Unidad.TabIndex = 54
        '
        'PAC_Edad
        '
        Me.PAC_Edad.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_Edad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PAC_Edad.Location = New System.Drawing.Point(193, 31)
        Me.PAC_Edad.Name = "PAC_Edad"
        Me.PAC_Edad.ReadOnly = True
        Me.PAC_Edad.Size = New System.Drawing.Size(29, 20)
        Me.PAC_Edad.TabIndex = 52
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Location = New System.Drawing.Point(190, 15)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(32, 13)
        Me.Label35.TabIndex = 53
        Me.Label35.Text = "Edad"
        '
        'PAC_CAR_NumerFicha
        '
        Me.PAC_CAR_NumerFicha.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_CAR_NumerFicha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PAC_CAR_NumerFicha.Location = New System.Drawing.Point(112, 31)
        Me.PAC_CAR_NumerFicha.Name = "PAC_CAR_NumerFicha"
        Me.PAC_CAR_NumerFicha.ReadOnly = True
        Me.PAC_CAR_NumerFicha.Size = New System.Drawing.Size(70, 20)
        Me.PAC_CAR_NumerFicha.TabIndex = 50
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Location = New System.Drawing.Point(109, 15)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(45, 13)
        Me.Label36.TabIndex = 51
        Me.Label36.Text = "N°Ficha"
        '
        'PAC_PAC_ApellMater
        '
        Me.PAC_PAC_ApellMater.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_PAC_ApellMater.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PAC_PAC_ApellMater.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.PAC_PAC_ApellMater.Location = New System.Drawing.Point(205, 70)
        Me.PAC_PAC_ApellMater.Name = "PAC_PAC_ApellMater"
        Me.PAC_PAC_ApellMater.ReadOnly = True
        Me.PAC_PAC_ApellMater.Size = New System.Drawing.Size(83, 20)
        Me.PAC_PAC_ApellMater.TabIndex = 46
        '
        'PAC_PAC_ApellPater
        '
        Me.PAC_PAC_ApellPater.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_PAC_ApellPater.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PAC_PAC_ApellPater.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.PAC_PAC_ApellPater.Location = New System.Drawing.Point(112, 70)
        Me.PAC_PAC_ApellPater.Name = "PAC_PAC_ApellPater"
        Me.PAC_PAC_ApellPater.ReadOnly = True
        Me.PAC_PAC_ApellPater.Size = New System.Drawing.Size(87, 20)
        Me.PAC_PAC_ApellPater.TabIndex = 45
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Location = New System.Drawing.Point(109, 54)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(84, 13)
        Me.Label29.TabIndex = 48
        Me.Label29.Text = "Apellido Paterno"
        '
        'PAC_PAC_Nombre
        '
        Me.PAC_PAC_Nombre.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_PAC_Nombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PAC_PAC_Nombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.PAC_PAC_Nombre.Location = New System.Drawing.Point(6, 70)
        Me.PAC_PAC_Nombre.Name = "PAC_PAC_Nombre"
        Me.PAC_PAC_Nombre.ReadOnly = True
        Me.PAC_PAC_Nombre.Size = New System.Drawing.Size(100, 20)
        Me.PAC_PAC_Nombre.TabIndex = 44
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Location = New System.Drawing.Point(3, 54)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(44, 13)
        Me.Label30.TabIndex = 47
        Me.Label30.Text = "Nombre"
        '
        'PAC_PAC_Rut
        '
        Me.PAC_PAC_Rut.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_PAC_Rut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PAC_PAC_Rut.Location = New System.Drawing.Point(6, 31)
        Me.PAC_PAC_Rut.Name = "PAC_PAC_Rut"
        Me.PAC_PAC_Rut.ReadOnly = True
        Me.PAC_PAC_Rut.Size = New System.Drawing.Size(100, 20)
        Me.PAC_PAC_Rut.TabIndex = 42
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Location = New System.Drawing.Point(6, 15)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(24, 13)
        Me.Label34.TabIndex = 43
        Me.Label34.Text = "Rut"
        '
        'Btn_ImprimirDato
        '
        Me.Btn_ImprimirDato.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.PrinterSettings
        Me.Btn_ImprimirDato.Location = New System.Drawing.Point(299, 345)
        Me.Btn_ImprimirDato.Name = "Btn_ImprimirDato"
        Me.Btn_ImprimirDato.Size = New System.Drawing.Size(88, 42)
        Me.Btn_ImprimirDato.TabIndex = 8
        Me.Btn_ImprimirDato.Text = "Imprimir"
        Me.Btn_ImprimirDato.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_ImprimirDato.UseVisualStyleBackColor = True
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.Location = New System.Drawing.Point(393, 345)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(88, 42)
        Me.Cmd_Salir.TabIndex = 9
        Me.Cmd_Salir.Text = "Cerrar"
        Me.Cmd_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Cmd_Salir.UseVisualStyleBackColor = True
        '
        'Cmd_Limpiar
        '
        Me.Cmd_Limpiar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.new1
        Me.Cmd_Limpiar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Cmd_Limpiar.Location = New System.Drawing.Point(205, 345)
        Me.Cmd_Limpiar.Name = "Cmd_Limpiar"
        Me.Cmd_Limpiar.Size = New System.Drawing.Size(88, 42)
        Me.Cmd_Limpiar.TabIndex = 65
        Me.Cmd_Limpiar.Text = "Limpiar"
        Me.Cmd_Limpiar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Cmd_Limpiar.UseVisualStyleBackColor = True
        '
        'FRM_ImprimirDau
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(492, 395)
        Me.Controls.Add(Me.Cmd_Limpiar)
        Me.Controls.Add(Me.grupo_datospaciente)
        Me.Controls.Add(Me.Btn_ImprimirDato)
        Me.Controls.Add(Me.Cmd_Salir)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_ImprimirDau"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Imprimir DAU"
        Me.grupo_datospaciente.ResumeLayout(False)
        Me.grupo_datospaciente.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.grupo_recep.ResumeLayout(False)
        Me.grupo_recep.PerformLayout()
        Me.Frame_MotivoAtencion.ResumeLayout(False)
        Me.Frame_MotivoAtencion.PerformLayout()
        Me.grupo_numfolio.ResumeLayout(False)
        Me.grupo_numfolio.PerformLayout()
        Me.grupo_pac.ResumeLayout(False)
        Me.grupo_pac.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Btn_ImprimirDato As System.Windows.Forms.Button
    Friend WithEvents Cmd_Salir As System.Windows.Forms.Button
    Friend WithEvents grupo_datospaciente As System.Windows.Forms.GroupBox
    Friend WithEvents Btn_BuscarDau As System.Windows.Forms.Button
    Friend WithEvents grupo_recep As System.Windows.Forms.GroupBox
    Friend WithEvents Txt_Recep As System.Windows.Forms.TextBox
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents Txt_HoraDigit As System.Windows.Forms.TextBox
    Friend WithEvents H As System.Windows.Forms.Label
    Friend WithEvents Frame_MotivoAtencion As System.Windows.Forms.GroupBox
    Friend WithEvents lbl_motivoAtencionUbic As System.Windows.Forms.Label
    Friend WithEvents lbl_motivoAtencion As System.Windows.Forms.Label
    Friend WithEvents grupo_numfolio As System.Windows.Forms.GroupBox
    Friend WithEvents RPA_FOR_NumerFormu As System.Windows.Forms.TextBox
    Friend WithEvents grupo_pac As System.Windows.Forms.GroupBox
    Friend WithEvents Label32 As System.Windows.Forms.Label
    Friend WithEvents PAC_Unidad As System.Windows.Forms.TextBox
    Friend WithEvents PAC_Edad As System.Windows.Forms.TextBox
    Friend WithEvents Label35 As System.Windows.Forms.Label
    Friend WithEvents PAC_CAR_NumerFicha As System.Windows.Forms.TextBox
    Friend WithEvents Label36 As System.Windows.Forms.Label
    Friend WithEvents PAC_PAC_ApellMater As System.Windows.Forms.TextBox
    Friend WithEvents PAC_PAC_ApellPater As System.Windows.Forms.TextBox
    Friend WithEvents Label29 As System.Windows.Forms.Label
    Friend WithEvents PAC_PAC_Nombre As System.Windows.Forms.TextBox
    Friend WithEvents Label30 As System.Windows.Forms.Label
    Friend WithEvents PAC_PAC_Rut As System.Windows.Forms.TextBox
    Friend WithEvents Label34 As System.Windows.Forms.Label
    Friend WithEvents txt_FechaDigit As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents buscar_sinrut As System.Windows.Forms.Button
    Friend WithEvents calendario As System.Windows.Forms.DateTimePicker
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cmb_box As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lblEstado As System.Windows.Forms.Label
    Friend WithEvents Cmd_Limpiar As System.Windows.Forms.Button
End Class
