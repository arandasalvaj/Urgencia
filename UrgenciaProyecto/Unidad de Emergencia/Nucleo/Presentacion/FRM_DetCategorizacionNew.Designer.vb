<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_DetCategorizacionNew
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_DetCategorizacionNew))
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.RAU_GrillaSignosVitales = New System.Windows.Forms.DataGridView()
        Me.gr_sig_numero = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_sig_fecha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_sig_hora = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_sig_registro = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_sig_prof = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_sig_pa = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_sig_fc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_sig_fr = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_sig_t = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_sig_glasgow = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_sig_tr = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_sig_hgt = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Sat02 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Eva = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txt_registro_enfermeria = New System.Windows.Forms.RichTextBox()
        Me.pan_categorizacion = New System.Windows.Forms.GroupBox()
        Me.Label49 = New System.Windows.Forms.Label()
        Me.lb_QuienCategoriza = New System.Windows.Forms.Label()
        Me.Label43 = New System.Windows.Forms.Label()
        Me.txt_detalleCateg = New System.Windows.Forms.RichTextBox()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.btn_grabarCateg = New System.Windows.Forms.Button()
        Me.grupo_categ = New System.Windows.Forms.GroupBox()
        Me.OpC5 = New System.Windows.Forms.RadioButton()
        Me.OpC4 = New System.Windows.Forms.RadioButton()
        Me.OpC3 = New System.Windows.Forms.RadioButton()
        Me.OpC2 = New System.Windows.Forms.RadioButton()
        Me.OpC1 = New System.Windows.Forms.RadioButton()
        Me.btn_grRegEnfermeria = New System.Windows.Forms.Button()
        Me.Quitar_SignosVitales = New System.Windows.Forms.Button()
        Me.Agregar_SignosVitales = New System.Windows.Forms.Button()
        Me.Frame_MotivoAtencion = New System.Windows.Forms.GroupBox()
        Me.lb_observacion = New System.Windows.Forms.Label()
        Me.Btn_antecedPaciente = New System.Windows.Forms.Button()
        Me.lbl_motivoAtencionUbic = New System.Windows.Forms.Label()
        Me.lbl_motivoAtencion = New System.Windows.Forms.Label()
        Me.grupo_pac = New System.Windows.Forms.GroupBox()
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
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.Btn_ImprimirDato100 = New System.Windows.Forms.Button()
        Me.Btn_ImprimirDato = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RAU_GrillaSignosVitales, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pan_categorizacion.SuspendLayout()
        Me.grupo_categ.SuspendLayout()
        Me.Frame_MotivoAtencion.SuspendLayout()
        Me.grupo_pac.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.PictureBox1)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.Label26)
        Me.GroupBox1.Controls.Add(Me.RAU_GrillaSignosVitales)
        Me.GroupBox1.Controls.Add(Me.txt_registro_enfermeria)
        Me.GroupBox1.Controls.Add(Me.pan_categorizacion)
        Me.GroupBox1.Controls.Add(Me.btn_grRegEnfermeria)
        Me.GroupBox1.Controls.Add(Me.Quitar_SignosVitales)
        Me.GroupBox1.Controls.Add(Me.Agregar_SignosVitales)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 123)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1079, 340)
        Me.GroupBox1.TabIndex = 76
        Me.GroupBox1.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(6, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(46, 35)
        Me.PictureBox1.TabIndex = 71
        Me.PictureBox1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Blue
        Me.Label1.Location = New System.Drawing.Point(58, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(131, 16)
        Me.Label1.TabIndex = 59
        Me.Label1.Text = "SIGNOS VITALES"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.Label26.Location = New System.Drawing.Point(3, 224)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(173, 13)
        Me.Label26.TabIndex = 61
        Me.Label26.Text = "Registro - Matrona/ Enfermería/TP"
        '
        'RAU_GrillaSignosVitales
        '
        Me.RAU_GrillaSignosVitales.AllowUserToAddRows = False
        Me.RAU_GrillaSignosVitales.AllowUserToDeleteRows = False
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.RAU_GrillaSignosVitales.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle10
        Me.RAU_GrillaSignosVitales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.RAU_GrillaSignosVitales.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.gr_sig_numero, Me.gr_sig_fecha, Me.gr_sig_hora, Me.gr_sig_registro, Me.gr_sig_prof, Me.gr_sig_pa, Me.gr_sig_fc, Me.gr_sig_fr, Me.gr_sig_t, Me.gr_sig_glasgow, Me.gr_sig_tr, Me.gr_sig_hgt, Me.Sat02, Me.Eva})
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.RAU_GrillaSignosVitales.DefaultCellStyle = DataGridViewCellStyle11
        Me.RAU_GrillaSignosVitales.Location = New System.Drawing.Point(6, 53)
        Me.RAU_GrillaSignosVitales.Name = "RAU_GrillaSignosVitales"
        Me.RAU_GrillaSignosVitales.ReadOnly = True
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.RAU_GrillaSignosVitales.RowHeadersDefaultCellStyle = DataGridViewCellStyle12
        Me.RAU_GrillaSignosVitales.RowHeadersVisible = False
        Me.RAU_GrillaSignosVitales.Size = New System.Drawing.Size(744, 157)
        Me.RAU_GrillaSignosVitales.TabIndex = 60
        '
        'gr_sig_numero
        '
        Me.gr_sig_numero.HeaderText = "Número"
        Me.gr_sig_numero.Name = "gr_sig_numero"
        Me.gr_sig_numero.ReadOnly = True
        Me.gr_sig_numero.Visible = False
        '
        'gr_sig_fecha
        '
        Me.gr_sig_fecha.HeaderText = "Fecha"
        Me.gr_sig_fecha.Name = "gr_sig_fecha"
        Me.gr_sig_fecha.ReadOnly = True
        Me.gr_sig_fecha.Width = 80
        '
        'gr_sig_hora
        '
        Me.gr_sig_hora.HeaderText = "Hora"
        Me.gr_sig_hora.Name = "gr_sig_hora"
        Me.gr_sig_hora.ReadOnly = True
        Me.gr_sig_hora.Width = 45
        '
        'gr_sig_registro
        '
        Me.gr_sig_registro.HeaderText = "Registro"
        Me.gr_sig_registro.Name = "gr_sig_registro"
        Me.gr_sig_registro.ReadOnly = True
        Me.gr_sig_registro.Visible = False
        '
        'gr_sig_prof
        '
        Me.gr_sig_prof.HeaderText = "Profesional"
        Me.gr_sig_prof.Name = "gr_sig_prof"
        Me.gr_sig_prof.ReadOnly = True
        Me.gr_sig_prof.Width = 190
        '
        'gr_sig_pa
        '
        Me.gr_sig_pa.HeaderText = "PA"
        Me.gr_sig_pa.Name = "gr_sig_pa"
        Me.gr_sig_pa.ReadOnly = True
        Me.gr_sig_pa.Width = 45
        '
        'gr_sig_fc
        '
        Me.gr_sig_fc.HeaderText = "FC"
        Me.gr_sig_fc.Name = "gr_sig_fc"
        Me.gr_sig_fc.ReadOnly = True
        Me.gr_sig_fc.Width = 45
        '
        'gr_sig_fr
        '
        Me.gr_sig_fr.HeaderText = "FR"
        Me.gr_sig_fr.Name = "gr_sig_fr"
        Me.gr_sig_fr.ReadOnly = True
        Me.gr_sig_fr.Width = 45
        '
        'gr_sig_t
        '
        Me.gr_sig_t.HeaderText = "Tº"
        Me.gr_sig_t.Name = "gr_sig_t"
        Me.gr_sig_t.ReadOnly = True
        Me.gr_sig_t.Width = 45
        '
        'gr_sig_glasgow
        '
        Me.gr_sig_glasgow.HeaderText = "Glasgow"
        Me.gr_sig_glasgow.Name = "gr_sig_glasgow"
        Me.gr_sig_glasgow.ReadOnly = True
        Me.gr_sig_glasgow.Width = 50
        '
        'gr_sig_tr
        '
        Me.gr_sig_tr.HeaderText = "TºR"
        Me.gr_sig_tr.Name = "gr_sig_tr"
        Me.gr_sig_tr.ReadOnly = True
        Me.gr_sig_tr.Width = 45
        '
        'gr_sig_hgt
        '
        Me.gr_sig_hgt.HeaderText = "HGT"
        Me.gr_sig_hgt.Name = "gr_sig_hgt"
        Me.gr_sig_hgt.ReadOnly = True
        Me.gr_sig_hgt.Width = 45
        '
        'Sat02
        '
        Me.Sat02.HeaderText = "Sat02"
        Me.Sat02.Name = "Sat02"
        Me.Sat02.ReadOnly = True
        Me.Sat02.Width = 45
        '
        'Eva
        '
        Me.Eva.HeaderText = "Eva"
        Me.Eva.Name = "Eva"
        Me.Eva.ReadOnly = True
        Me.Eva.Width = 45
        '
        'txt_registro_enfermeria
        '
        Me.txt_registro_enfermeria.BackColor = System.Drawing.Color.White
        Me.txt_registro_enfermeria.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_registro_enfermeria.Location = New System.Drawing.Point(6, 240)
        Me.txt_registro_enfermeria.Name = "txt_registro_enfermeria"
        Me.txt_registro_enfermeria.Size = New System.Drawing.Size(708, 94)
        Me.txt_registro_enfermeria.TabIndex = 62
        Me.txt_registro_enfermeria.Text = ""
        '
        'pan_categorizacion
        '
        Me.pan_categorizacion.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.pan_categorizacion.Controls.Add(Me.Label49)
        Me.pan_categorizacion.Controls.Add(Me.lb_QuienCategoriza)
        Me.pan_categorizacion.Controls.Add(Me.Label43)
        Me.pan_categorizacion.Controls.Add(Me.txt_detalleCateg)
        Me.pan_categorizacion.Controls.Add(Me.Label28)
        Me.pan_categorizacion.Controls.Add(Me.btn_grabarCateg)
        Me.pan_categorizacion.Controls.Add(Me.grupo_categ)
        Me.pan_categorizacion.Location = New System.Drawing.Point(814, 19)
        Me.pan_categorizacion.Name = "pan_categorizacion"
        Me.pan_categorizacion.Size = New System.Drawing.Size(258, 293)
        Me.pan_categorizacion.TabIndex = 65
        Me.pan_categorizacion.TabStop = False
        '
        'Label49
        '
        Me.Label49.AutoSize = True
        Me.Label49.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label49.ForeColor = System.Drawing.Color.Blue
        Me.Label49.Location = New System.Drawing.Point(16, 16)
        Me.Label49.Name = "Label49"
        Me.Label49.Size = New System.Drawing.Size(203, 16)
        Me.Label49.TabIndex = 50
        Me.Label49.Text = "CATEGORIZACION ACTUAL"
        '
        'lb_QuienCategoriza
        '
        Me.lb_QuienCategoriza.AutoSize = True
        Me.lb_QuienCategoriza.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lb_QuienCategoriza.Location = New System.Drawing.Point(8, 261)
        Me.lb_QuienCategoriza.Name = "lb_QuienCategoriza"
        Me.lb_QuienCategoriza.Size = New System.Drawing.Size(61, 13)
        Me.lb_QuienCategoriza.TabIndex = 49
        Me.lb_QuienCategoriza.Text = "------------------"
        '
        'Label43
        '
        Me.Label43.AutoSize = True
        Me.Label43.Location = New System.Drawing.Point(7, 248)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(91, 13)
        Me.Label43.TabIndex = 48
        Me.Label43.Text = "Categorizado Por:"
        '
        'txt_detalleCateg
        '
        Me.txt_detalleCateg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_detalleCateg.Location = New System.Drawing.Point(7, 87)
        Me.txt_detalleCateg.Name = "txt_detalleCateg"
        Me.txt_detalleCateg.Size = New System.Drawing.Size(243, 138)
        Me.txt_detalleCateg.TabIndex = 47
        Me.txt_detalleCateg.Text = ""
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.Label28.Location = New System.Drawing.Point(10, 71)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(74, 13)
        Me.Label28.TabIndex = 46
        Me.Label28.Text = "Detalle Categ."
        '
        'btn_grabarCateg
        '
        Me.btn_grabarCateg.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.DoctorFemale
        Me.btn_grabarCateg.Location = New System.Drawing.Point(133, 248)
        Me.btn_grabarCateg.Name = "btn_grabarCateg"
        Me.btn_grabarCateg.Size = New System.Drawing.Size(117, 39)
        Me.btn_grabarCateg.TabIndex = 45
        Me.btn_grabarCateg.Text = "Guardar Categorización"
        Me.btn_grabarCateg.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_grabarCateg.UseVisualStyleBackColor = True
        '
        'grupo_categ
        '
        Me.grupo_categ.Controls.Add(Me.OpC5)
        Me.grupo_categ.Controls.Add(Me.OpC4)
        Me.grupo_categ.Controls.Add(Me.OpC3)
        Me.grupo_categ.Controls.Add(Me.OpC2)
        Me.grupo_categ.Controls.Add(Me.OpC1)
        Me.grupo_categ.Location = New System.Drawing.Point(7, 26)
        Me.grupo_categ.Name = "grupo_categ"
        Me.grupo_categ.Size = New System.Drawing.Size(243, 42)
        Me.grupo_categ.TabIndex = 44
        Me.grupo_categ.TabStop = False
        '
        'OpC5
        '
        Me.OpC5.AutoSize = True
        Me.OpC5.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.OpC5.Location = New System.Drawing.Point(190, 19)
        Me.OpC5.Name = "OpC5"
        Me.OpC5.Size = New System.Drawing.Size(38, 17)
        Me.OpC5.TabIndex = 14
        Me.OpC5.Text = "C5"
        Me.OpC5.UseVisualStyleBackColor = False
        '
        'OpC4
        '
        Me.OpC4.AutoSize = True
        Me.OpC4.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.OpC4.Location = New System.Drawing.Point(145, 19)
        Me.OpC4.Name = "OpC4"
        Me.OpC4.Size = New System.Drawing.Size(38, 17)
        Me.OpC4.TabIndex = 13
        Me.OpC4.Text = "C4"
        Me.OpC4.UseVisualStyleBackColor = False
        '
        'OpC3
        '
        Me.OpC3.AutoSize = True
        Me.OpC3.BackColor = System.Drawing.Color.Yellow
        Me.OpC3.Location = New System.Drawing.Point(101, 19)
        Me.OpC3.Name = "OpC3"
        Me.OpC3.Size = New System.Drawing.Size(38, 17)
        Me.OpC3.TabIndex = 12
        Me.OpC3.Text = "C3"
        Me.OpC3.UseVisualStyleBackColor = False
        '
        'OpC2
        '
        Me.OpC2.AutoSize = True
        Me.OpC2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.OpC2.Location = New System.Drawing.Point(54, 19)
        Me.OpC2.Name = "OpC2"
        Me.OpC2.Size = New System.Drawing.Size(38, 17)
        Me.OpC2.TabIndex = 11
        Me.OpC2.Text = "C2"
        Me.OpC2.UseVisualStyleBackColor = False
        '
        'OpC1
        '
        Me.OpC1.AutoSize = True
        Me.OpC1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.OpC1.Location = New System.Drawing.Point(10, 19)
        Me.OpC1.Name = "OpC1"
        Me.OpC1.Size = New System.Drawing.Size(38, 17)
        Me.OpC1.TabIndex = 10
        Me.OpC1.Text = "C1"
        Me.OpC1.UseVisualStyleBackColor = False
        '
        'btn_grRegEnfermeria
        '
        Me.btn_grRegEnfermeria.BackgroundImage = Global.Unidad_de_Emergencia.My.Resources.Resources.kfloppy
        Me.btn_grRegEnfermeria.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btn_grRegEnfermeria.Location = New System.Drawing.Point(719, 240)
        Me.btn_grRegEnfermeria.Name = "btn_grRegEnfermeria"
        Me.btn_grRegEnfermeria.Size = New System.Drawing.Size(34, 30)
        Me.btn_grRegEnfermeria.TabIndex = 66
        Me.btn_grRegEnfermeria.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_grRegEnfermeria.UseVisualStyleBackColor = True
        '
        'Quitar_SignosVitales
        '
        Me.Quitar_SignosVitales.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.edit_remove
        Me.Quitar_SignosVitales.Location = New System.Drawing.Point(756, 99)
        Me.Quitar_SignosVitales.Name = "Quitar_SignosVitales"
        Me.Quitar_SignosVitales.Size = New System.Drawing.Size(42, 38)
        Me.Quitar_SignosVitales.TabIndex = 64
        Me.Quitar_SignosVitales.UseVisualStyleBackColor = True
        '
        'Agregar_SignosVitales
        '
        Me.Agregar_SignosVitales.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.edit_add1
        Me.Agregar_SignosVitales.Location = New System.Drawing.Point(756, 53)
        Me.Agregar_SignosVitales.Name = "Agregar_SignosVitales"
        Me.Agregar_SignosVitales.Size = New System.Drawing.Size(42, 38)
        Me.Agregar_SignosVitales.TabIndex = 63
        Me.Agregar_SignosVitales.UseVisualStyleBackColor = True
        '
        'Frame_MotivoAtencion
        '
        Me.Frame_MotivoAtencion.Controls.Add(Me.lb_observacion)
        Me.Frame_MotivoAtencion.Controls.Add(Me.Btn_antecedPaciente)
        Me.Frame_MotivoAtencion.Controls.Add(Me.lbl_motivoAtencionUbic)
        Me.Frame_MotivoAtencion.Controls.Add(Me.lbl_motivoAtencion)
        Me.Frame_MotivoAtencion.Location = New System.Drawing.Point(473, 14)
        Me.Frame_MotivoAtencion.Name = "Frame_MotivoAtencion"
        Me.Frame_MotivoAtencion.Size = New System.Drawing.Size(388, 103)
        Me.Frame_MotivoAtencion.TabIndex = 75
        Me.Frame_MotivoAtencion.TabStop = False
        Me.Frame_MotivoAtencion.Text = "MOTIVO ATENCION"
        '
        'lb_observacion
        '
        Me.lb_observacion.AutoSize = True
        Me.lb_observacion.ForeColor = System.Drawing.Color.Blue
        Me.lb_observacion.Location = New System.Drawing.Point(29, 61)
        Me.lb_observacion.Name = "lb_observacion"
        Me.lb_observacion.Size = New System.Drawing.Size(22, 13)
        Me.lb_observacion.TabIndex = 59
        Me.lb_observacion.Text = "--:--"
        '
        'Btn_antecedPaciente
        '
        Me.Btn_antecedPaciente.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Btn_antecedPaciente.Location = New System.Drawing.Point(344, 64)
        Me.Btn_antecedPaciente.Name = "Btn_antecedPaciente"
        Me.Btn_antecedPaciente.Size = New System.Drawing.Size(35, 22)
        Me.Btn_antecedPaciente.TabIndex = 57
        Me.Btn_antecedPaciente.Text = "Mas Información"
        Me.Btn_antecedPaciente.UseVisualStyleBackColor = True
        '
        'lbl_motivoAtencionUbic
        '
        Me.lbl_motivoAtencionUbic.AutoSize = True
        Me.lbl_motivoAtencionUbic.ForeColor = System.Drawing.Color.Blue
        Me.lbl_motivoAtencionUbic.Location = New System.Drawing.Point(148, 31)
        Me.lbl_motivoAtencionUbic.Name = "lbl_motivoAtencionUbic"
        Me.lbl_motivoAtencionUbic.Size = New System.Drawing.Size(22, 13)
        Me.lbl_motivoAtencionUbic.TabIndex = 58
        Me.lbl_motivoAtencionUbic.Text = "--:--"
        '
        'lbl_motivoAtencion
        '
        Me.lbl_motivoAtencion.AutoSize = True
        Me.lbl_motivoAtencion.ForeColor = System.Drawing.Color.Blue
        Me.lbl_motivoAtencion.Location = New System.Drawing.Point(29, 31)
        Me.lbl_motivoAtencion.Name = "lbl_motivoAtencion"
        Me.lbl_motivoAtencion.Size = New System.Drawing.Size(22, 13)
        Me.lbl_motivoAtencion.TabIndex = 57
        Me.lbl_motivoAtencion.Text = "--:--"
        '
        'grupo_pac
        '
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
        Me.grupo_pac.Location = New System.Drawing.Point(12, 12)
        Me.grupo_pac.Name = "grupo_pac"
        Me.grupo_pac.Size = New System.Drawing.Size(455, 105)
        Me.grupo_pac.TabIndex = 74
        Me.grupo_pac.TabStop = False
        Me.grupo_pac.Text = "PACIENTE"
        '
        'lb_hipertenso
        '
        Me.lb_hipertenso.AutoSize = True
        Me.lb_hipertenso.BackColor = System.Drawing.Color.Red
        Me.lb_hipertenso.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_hipertenso.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lb_hipertenso.Location = New System.Drawing.Point(88, 78)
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
        Me.lb_diabetico.Location = New System.Drawing.Point(6, 78)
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
        Me.lb_alergico.Location = New System.Drawing.Point(181, 78)
        Me.lb_alergico.Name = "lb_alergico"
        Me.lb_alergico.Size = New System.Drawing.Size(69, 13)
        Me.lb_alergico.TabIndex = 63
        Me.lb_alergico.Text = "ALERGICO"
        Me.lb_alergico.Visible = False
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Location = New System.Drawing.Point(240, 48)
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
        Me.PAC_Unidad.Location = New System.Drawing.Point(329, 48)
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
        Me.PAC_CAR_NumerFicha.Location = New System.Drawing.Point(176, 48)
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
        Me.PAC_Edad.Location = New System.Drawing.Point(278, 48)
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
        Me.PAC_PAC_Rut.Location = New System.Drawing.Point(36, 48)
        Me.PAC_PAC_Rut.Name = "PAC_PAC_Rut"
        Me.PAC_PAC_Rut.Size = New System.Drawing.Size(45, 13)
        Me.PAC_PAC_Rut.TabIndex = 59
        Me.PAC_PAC_Rut.Text = "Label5"
        '
        'bt_anClinicos
        '
        Me.bt_anClinicos.Location = New System.Drawing.Point(414, 66)
        Me.bt_anClinicos.Name = "bt_anClinicos"
        Me.bt_anClinicos.Size = New System.Drawing.Size(35, 22)
        Me.bt_anClinicos.TabIndex = 14
        Me.bt_anClinicos.Text = "Anteced.Clínicos"
        Me.bt_anClinicos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.bt_anClinicos.UseVisualStyleBackColor = True
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Location = New System.Drawing.Point(125, 48)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(45, 13)
        Me.Label36.TabIndex = 51
        Me.Label36.Text = "N°Ficha"
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Location = New System.Drawing.Point(6, 48)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(24, 13)
        Me.Label34.TabIndex = 43
        Me.Label34.Text = "Rut"
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.Location = New System.Drawing.Point(1015, 469)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(61, 52)
        Me.Cmd_Salir.TabIndex = 73
        Me.Cmd_Salir.Text = "Cerrar"
        Me.Cmd_Salir.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Cmd_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Salir.UseVisualStyleBackColor = True
        '
        'Btn_ImprimirDato100
        '
        Me.Btn_ImprimirDato100.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.PrinterSettings
        Me.Btn_ImprimirDato100.Location = New System.Drawing.Point(12, 473)
        Me.Btn_ImprimirDato100.Name = "Btn_ImprimirDato100"
        Me.Btn_ImprimirDato100.Size = New System.Drawing.Size(109, 42)
        Me.Btn_ImprimirDato100.TabIndex = 77
        Me.Btn_ImprimirDato100.Text = "Imp DAU 100%"
        Me.Btn_ImprimirDato100.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_ImprimirDato100.UseVisualStyleBackColor = True
        '
        'Btn_ImprimirDato
        '
        Me.Btn_ImprimirDato.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.PrinterSettings
        Me.Btn_ImprimirDato.Location = New System.Drawing.Point(127, 473)
        Me.Btn_ImprimirDato.Name = "Btn_ImprimirDato"
        Me.Btn_ImprimirDato.Size = New System.Drawing.Size(109, 42)
        Me.Btn_ImprimirDato.TabIndex = 78
        Me.Btn_ImprimirDato.Text = "Imp DAU"
        Me.Btn_ImprimirDato.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_ImprimirDato.UseVisualStyleBackColor = True
        '
        'FRM_DetCategorizacion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1101, 527)
        Me.Controls.Add(Me.Btn_ImprimirDato)
        Me.Controls.Add(Me.Btn_ImprimirDato100)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Frame_MotivoAtencion)
        Me.Controls.Add(Me.grupo_pac)
        Me.Controls.Add(Me.Cmd_Salir)
        Me.Name = "FRM_DetCategorizacion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FRM_DetCategorizacion"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RAU_GrillaSignosVitales, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pan_categorizacion.ResumeLayout(False)
        Me.pan_categorizacion.PerformLayout()
        Me.grupo_categ.ResumeLayout(False)
        Me.grupo_categ.PerformLayout()
        Me.Frame_MotivoAtencion.ResumeLayout(False)
        Me.Frame_MotivoAtencion.PerformLayout()
        Me.grupo_pac.ResumeLayout(False)
        Me.grupo_pac.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents RAU_GrillaSignosVitales As System.Windows.Forms.DataGridView
    Friend WithEvents gr_sig_numero As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_sig_fecha As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_sig_hora As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_sig_registro As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_sig_prof As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_sig_pa As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_sig_fc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_sig_fr As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_sig_t As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_sig_glasgow As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_sig_tr As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_sig_hgt As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Sat02 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Eva As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txt_registro_enfermeria As System.Windows.Forms.RichTextBox
    Friend WithEvents pan_categorizacion As System.Windows.Forms.GroupBox
    Friend WithEvents Label49 As System.Windows.Forms.Label
    Friend WithEvents lb_QuienCategoriza As System.Windows.Forms.Label
    Friend WithEvents Label43 As System.Windows.Forms.Label
    Friend WithEvents txt_detalleCateg As System.Windows.Forms.RichTextBox
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents btn_grabarCateg As System.Windows.Forms.Button
    Friend WithEvents grupo_categ As System.Windows.Forms.GroupBox
    Friend WithEvents OpC5 As System.Windows.Forms.RadioButton
    Friend WithEvents OpC4 As System.Windows.Forms.RadioButton
    Friend WithEvents OpC3 As System.Windows.Forms.RadioButton
    Friend WithEvents OpC2 As System.Windows.Forms.RadioButton
    Friend WithEvents OpC1 As System.Windows.Forms.RadioButton
    Friend WithEvents btn_grRegEnfermeria As System.Windows.Forms.Button
    Friend WithEvents Quitar_SignosVitales As System.Windows.Forms.Button
    Friend WithEvents Agregar_SignosVitales As System.Windows.Forms.Button
    Friend WithEvents Frame_MotivoAtencion As System.Windows.Forms.GroupBox
    Friend WithEvents lb_observacion As System.Windows.Forms.Label
    Friend WithEvents Btn_antecedPaciente As System.Windows.Forms.Button
    Friend WithEvents lbl_motivoAtencionUbic As System.Windows.Forms.Label
    Friend WithEvents lbl_motivoAtencion As System.Windows.Forms.Label
    Friend WithEvents grupo_pac As System.Windows.Forms.GroupBox
    Friend WithEvents lb_hipertenso As System.Windows.Forms.Label
    Friend WithEvents lb_diabetico As System.Windows.Forms.Label
    Friend WithEvents lb_alergico As System.Windows.Forms.Label
    Friend WithEvents Label35 As System.Windows.Forms.Label
    Friend WithEvents PAC_NUM As System.Windows.Forms.Label
    Friend WithEvents PAC_PAC_Nombre As System.Windows.Forms.Label
    Friend WithEvents PAC_Unidad As System.Windows.Forms.Label
    Friend WithEvents PAC_CAR_NumerFicha As System.Windows.Forms.Label
    Friend WithEvents PAC_Edad As System.Windows.Forms.Label
    Friend WithEvents PAC_PAC_Rut As System.Windows.Forms.Label
    Friend WithEvents bt_anClinicos As System.Windows.Forms.Button
    Friend WithEvents Label36 As System.Windows.Forms.Label
    Friend WithEvents Label34 As System.Windows.Forms.Label
    Friend WithEvents Cmd_Salir As System.Windows.Forms.Button
    Friend WithEvents Btn_ImprimirDato100 As System.Windows.Forms.Button
    Friend WithEvents Btn_ImprimirDato As System.Windows.Forms.Button
End Class
