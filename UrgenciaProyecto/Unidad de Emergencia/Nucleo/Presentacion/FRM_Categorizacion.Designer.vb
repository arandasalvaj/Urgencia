<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_Categorizacion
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_Categorizacion))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.GroupBox23 = New System.Windows.Forms.GroupBox()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.BT_SacarLlamado = New System.Windows.Forms.Button()
        Me.BT_AnularDAU = New System.Windows.Forms.Button()
        Me.grupo_numfolio = New System.Windows.Forms.GroupBox()
        Me.RPA_FOR_NumerFormu = New System.Windows.Forms.TextBox()
        Me.PictureBox5 = New System.Windows.Forms.PictureBox()
        Me.grupo_pacientes = New System.Windows.Forms.GroupBox()
        Me.GR_Pacientes = New System.Windows.Forms.DataGridView()
        Me.gr_dau = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_paciente = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_edad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_tipoaten = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_motcon = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_motcod = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_detcon = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_fecha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_hora = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_categ = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_llambox_espera = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.bt_categorizar = New System.Windows.Forms.Button()
        Me.grupo_recep = New System.Windows.Forms.GroupBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Txt_FechaDigit = New System.Windows.Forms.Label()
        Me.Txt_Recep = New System.Windows.Forms.Label()
        Me.Frame_MotivoAtencion = New System.Windows.Forms.GroupBox()
        Me.lb_observacion = New System.Windows.Forms.Label()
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
        Me.box_busq = New System.Windows.Forms.ComboBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GR_PacientesRecat = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.bt_ReCategorizar = New System.Windows.Forms.Button()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.Txt_RecepCategREGRec = New System.Windows.Forms.Label()
        Me.Txt_FechaCategREGRec = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Txt_FechaDigitRec = New System.Windows.Forms.Label()
        Me.Txt_RecepRec = New System.Windows.Forms.Label()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.lb_observacionRec = New System.Windows.Forms.Label()
        Me.lbl_motivoAtencionUbicRec = New System.Windows.Forms.Label()
        Me.lbl_motivoAtencionRec = New System.Windows.Forms.Label()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.lb_hipertensoRec = New System.Windows.Forms.Label()
        Me.lb_diabeticoRec = New System.Windows.Forms.Label()
        Me.lb_alergicoRec = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.PAC_NUMRec = New System.Windows.Forms.Label()
        Me.PAC_PAC_NombreRec = New System.Windows.Forms.Label()
        Me.PAC_UnidadRec = New System.Windows.Forms.Label()
        Me.PAC_CAR_NumerFichaRec = New System.Windows.Forms.Label()
        Me.PAC_EdadRec = New System.Windows.Forms.Label()
        Me.PAC_PAC_RutRec = New System.Windows.Forms.Label()
        Me.bt_anClinicosRec = New System.Windows.Forms.Button()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.GroupBox23.SuspendLayout()
        Me.grupo_numfolio.SuspendLayout()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grupo_pacientes.SuspendLayout()
        CType(Me.GR_Pacientes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.grupo_recep.SuspendLayout()
        Me.Frame_MotivoAtencion.SuspendLayout()
        Me.grupo_pac.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.GR_PacientesRecat, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox7.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox23
        '
        Me.GroupBox23.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.GroupBox23.Controls.Add(Me.btnLimpiar)
        Me.GroupBox23.Controls.Add(Me.BT_SacarLlamado)
        Me.GroupBox23.Controls.Add(Me.BT_AnularDAU)
        Me.GroupBox23.Controls.Add(Me.grupo_numfolio)
        Me.GroupBox23.Controls.Add(Me.PictureBox5)
        Me.GroupBox23.Controls.Add(Me.grupo_pacientes)
        Me.GroupBox23.Controls.Add(Me.Label1)
        Me.GroupBox23.Controls.Add(Me.Label20)
        Me.GroupBox23.Controls.Add(Me.GroupBox3)
        Me.GroupBox23.Controls.Add(Me.box_busq)
        Me.GroupBox23.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox23.Name = "GroupBox23"
        Me.GroupBox23.Size = New System.Drawing.Size(1297, 326)
        Me.GroupBox23.TabIndex = 67
        Me.GroupBox23.TabStop = False
        '
        'btnLimpiar
        '
        Me.btnLimpiar.Image = CType(resources.GetObject("btnLimpiar.Image"), System.Drawing.Image)
        Me.btnLimpiar.Location = New System.Drawing.Point(1192, 27)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(35, 35)
        Me.btnLimpiar.TabIndex = 73
        Me.ToolTip1.SetToolTip(Me.btnLimpiar, " Limpiar Formulario")
        Me.btnLimpiar.UseVisualStyleBackColor = True
        '
        'BT_SacarLlamado
        '
        Me.BT_SacarLlamado.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.delete_user
        Me.BT_SacarLlamado.Location = New System.Drawing.Point(1096, 28)
        Me.BT_SacarLlamado.Name = "BT_SacarLlamado"
        Me.BT_SacarLlamado.Size = New System.Drawing.Size(90, 35)
        Me.BT_SacarLlamado.TabIndex = 72
        Me.BT_SacarLlamado.Text = "Sacar de Llamado"
        Me.BT_SacarLlamado.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.BT_SacarLlamado.UseVisualStyleBackColor = True
        '
        'BT_AnularDAU
        '
        Me.BT_AnularDAU.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.edit_remove
        Me.BT_AnularDAU.Location = New System.Drawing.Point(1000, 28)
        Me.BT_AnularDAU.Name = "BT_AnularDAU"
        Me.BT_AnularDAU.Size = New System.Drawing.Size(90, 35)
        Me.BT_AnularDAU.TabIndex = 71
        Me.BT_AnularDAU.Text = "Anular DAU"
        Me.BT_AnularDAU.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.BT_AnularDAU.UseVisualStyleBackColor = True
        '
        'grupo_numfolio
        '
        Me.grupo_numfolio.Controls.Add(Me.RPA_FOR_NumerFormu)
        Me.grupo_numfolio.Location = New System.Drawing.Point(837, 17)
        Me.grupo_numfolio.Name = "grupo_numfolio"
        Me.grupo_numfolio.Size = New System.Drawing.Size(155, 52)
        Me.grupo_numfolio.TabIndex = 70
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
        Me.RPA_FOR_NumerFormu.Size = New System.Drawing.Size(134, 29)
        Me.RPA_FOR_NumerFormu.TabIndex = 50
        '
        'PictureBox5
        '
        Me.PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), System.Drawing.Image)
        Me.PictureBox5.Location = New System.Drawing.Point(3, 5)
        Me.PictureBox5.Name = "PictureBox5"
        Me.PictureBox5.Size = New System.Drawing.Size(46, 47)
        Me.PictureBox5.TabIndex = 62
        Me.PictureBox5.TabStop = False
        '
        'grupo_pacientes
        '
        Me.grupo_pacientes.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grupo_pacientes.Controls.Add(Me.GR_Pacientes)
        Me.grupo_pacientes.Location = New System.Drawing.Point(409, 72)
        Me.grupo_pacientes.Name = "grupo_pacientes"
        Me.grupo_pacientes.Size = New System.Drawing.Size(870, 249)
        Me.grupo_pacientes.TabIndex = 62
        Me.grupo_pacientes.TabStop = False
        '
        'GR_Pacientes
        '
        Me.GR_Pacientes.AllowUserToAddRows = False
        Me.GR_Pacientes.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.GR_Pacientes.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.GR_Pacientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.GR_Pacientes.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.gr_dau, Me.gr_paciente, Me.gr_edad, Me.gr_tipoaten, Me.gr_motcon, Me.gr_motcod, Me.gr_detcon, Me.gr_fecha, Me.gr_hora, Me.gr_categ, Me.gr_llambox_espera})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.GR_Pacientes.DefaultCellStyle = DataGridViewCellStyle2
        Me.GR_Pacientes.Dock = System.Windows.Forms.DockStyle.Top
        Me.GR_Pacientes.Location = New System.Drawing.Point(3, 16)
        Me.GR_Pacientes.Name = "GR_Pacientes"
        Me.GR_Pacientes.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.GR_Pacientes.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.GR_Pacientes.RowHeadersVisible = False
        Me.GR_Pacientes.Size = New System.Drawing.Size(864, 228)
        Me.GR_Pacientes.TabIndex = 58
        '
        'gr_dau
        '
        Me.gr_dau.HeaderText = "DAU"
        Me.gr_dau.Name = "gr_dau"
        Me.gr_dau.ReadOnly = True
        Me.gr_dau.Width = 70
        '
        'gr_paciente
        '
        Me.gr_paciente.HeaderText = "PACIENTE"
        Me.gr_paciente.Name = "gr_paciente"
        Me.gr_paciente.ReadOnly = True
        Me.gr_paciente.Width = 210
        '
        'gr_edad
        '
        Me.gr_edad.HeaderText = "EDAD"
        Me.gr_edad.Name = "gr_edad"
        Me.gr_edad.ReadOnly = True
        Me.gr_edad.Width = 40
        '
        'gr_tipoaten
        '
        Me.gr_tipoaten.HeaderText = "TIPO"
        Me.gr_tipoaten.Name = "gr_tipoaten"
        Me.gr_tipoaten.ReadOnly = True
        Me.gr_tipoaten.Width = 80
        '
        'gr_motcon
        '
        Me.gr_motcon.HeaderText = "MOT.CON."
        Me.gr_motcon.Name = "gr_motcon"
        Me.gr_motcon.ReadOnly = True
        '
        'gr_motcod
        '
        Me.gr_motcod.HeaderText = "MOT.COD."
        Me.gr_motcod.Name = "gr_motcod"
        Me.gr_motcod.ReadOnly = True
        Me.gr_motcod.Visible = False
        '
        'gr_detcon
        '
        Me.gr_detcon.HeaderText = "DET.CON."
        Me.gr_detcon.Name = "gr_detcon"
        Me.gr_detcon.ReadOnly = True
        '
        'gr_fecha
        '
        Me.gr_fecha.HeaderText = "FECHA"
        Me.gr_fecha.Name = "gr_fecha"
        Me.gr_fecha.ReadOnly = True
        Me.gr_fecha.Width = 70
        '
        'gr_hora
        '
        Me.gr_hora.HeaderText = "HORA"
        Me.gr_hora.Name = "gr_hora"
        Me.gr_hora.ReadOnly = True
        Me.gr_hora.Width = 40
        '
        'gr_categ
        '
        Me.gr_categ.HeaderText = "CATEG."
        Me.gr_categ.Name = "gr_categ"
        Me.gr_categ.ReadOnly = True
        Me.gr_categ.Width = 50
        '
        'gr_llambox_espera
        '
        Me.gr_llambox_espera.HeaderText = "T. ADMINSION (HH:MM:SS)"
        Me.gr_llambox_espera.Name = "gr_llambox_espera"
        Me.gr_llambox_espera.ReadOnly = True
        Me.gr_llambox_espera.Width = 90
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Blue
        Me.Label1.Location = New System.Drawing.Point(56, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(190, 16)
        Me.Label1.TabIndex = 61
        Me.Label1.Text = "En Espera Sin Categorizar"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(409, 39)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(85, 13)
        Me.Label20.TabIndex = 60
        Me.Label20.Text = "Box de Atención"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.bt_categorizar)
        Me.GroupBox3.Controls.Add(Me.grupo_recep)
        Me.GroupBox3.Controls.Add(Me.Frame_MotivoAtencion)
        Me.GroupBox3.Controls.Add(Me.grupo_pac)
        Me.GroupBox3.Location = New System.Drawing.Point(3, 72)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(400, 249)
        Me.GroupBox3.TabIndex = 69
        Me.GroupBox3.TabStop = False
        '
        'bt_categorizar
        '
        Me.bt_categorizar.Location = New System.Drawing.Point(288, 203)
        Me.bt_categorizar.Name = "bt_categorizar"
        Me.bt_categorizar.Size = New System.Drawing.Size(103, 31)
        Me.bt_categorizar.TabIndex = 58
        Me.bt_categorizar.Text = "CATEGORIZAR"
        Me.bt_categorizar.UseVisualStyleBackColor = True
        '
        'grupo_recep
        '
        Me.grupo_recep.Controls.Add(Me.Label5)
        Me.grupo_recep.Controls.Add(Me.Txt_FechaDigit)
        Me.grupo_recep.Controls.Add(Me.Txt_Recep)
        Me.grupo_recep.Location = New System.Drawing.Point(3, 146)
        Me.grupo_recep.Name = "grupo_recep"
        Me.grupo_recep.Size = New System.Drawing.Size(388, 51)
        Me.grupo_recep.TabIndex = 57
        Me.grupo_recep.TabStop = False
        Me.grupo_recep.Text = "    REGISTROS                 FECHA         HORA                   USUARIO       " &
    "            "
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(16, 20)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(60, 13)
        Me.Label5.TabIndex = 60
        Me.Label5.Text = "ADMISION"
        '
        'Txt_FechaDigit
        '
        Me.Txt_FechaDigit.AutoSize = True
        Me.Txt_FechaDigit.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt_FechaDigit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Txt_FechaDigit.Location = New System.Drawing.Point(129, 19)
        Me.Txt_FechaDigit.Name = "Txt_FechaDigit"
        Me.Txt_FechaDigit.Size = New System.Drawing.Size(22, 13)
        Me.Txt_FechaDigit.TabIndex = 59
        Me.Txt_FechaDigit.Text = "--:--"
        '
        'Txt_Recep
        '
        Me.Txt_Recep.AutoSize = True
        Me.Txt_Recep.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt_Recep.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Txt_Recep.Location = New System.Drawing.Point(258, 20)
        Me.Txt_Recep.Name = "Txt_Recep"
        Me.Txt_Recep.Size = New System.Drawing.Size(22, 13)
        Me.Txt_Recep.TabIndex = 58
        Me.Txt_Recep.Text = "--:--"
        '
        'Frame_MotivoAtencion
        '
        Me.Frame_MotivoAtencion.Controls.Add(Me.lb_observacion)
        Me.Frame_MotivoAtencion.Controls.Add(Me.lbl_motivoAtencionUbic)
        Me.Frame_MotivoAtencion.Controls.Add(Me.lbl_motivoAtencion)
        Me.Frame_MotivoAtencion.Location = New System.Drawing.Point(3, 94)
        Me.Frame_MotivoAtencion.Name = "Frame_MotivoAtencion"
        Me.Frame_MotivoAtencion.Size = New System.Drawing.Size(388, 46)
        Me.Frame_MotivoAtencion.TabIndex = 56
        Me.Frame_MotivoAtencion.TabStop = False
        Me.Frame_MotivoAtencion.Text = "MOTIVO ATENCION"
        '
        'lb_observacion
        '
        Me.lb_observacion.AutoSize = True
        Me.lb_observacion.ForeColor = System.Drawing.Color.Blue
        Me.lb_observacion.Location = New System.Drawing.Point(29, 29)
        Me.lb_observacion.Name = "lb_observacion"
        Me.lb_observacion.Size = New System.Drawing.Size(22, 13)
        Me.lb_observacion.TabIndex = 59
        Me.lb_observacion.Text = "--:--"
        '
        'lbl_motivoAtencionUbic
        '
        Me.lbl_motivoAtencionUbic.AutoSize = True
        Me.lbl_motivoAtencionUbic.ForeColor = System.Drawing.Color.Blue
        Me.lbl_motivoAtencionUbic.Location = New System.Drawing.Point(148, 16)
        Me.lbl_motivoAtencionUbic.Name = "lbl_motivoAtencionUbic"
        Me.lbl_motivoAtencionUbic.Size = New System.Drawing.Size(22, 13)
        Me.lbl_motivoAtencionUbic.TabIndex = 58
        Me.lbl_motivoAtencionUbic.Text = "--:--"
        '
        'lbl_motivoAtencion
        '
        Me.lbl_motivoAtencion.AutoSize = True
        Me.lbl_motivoAtencion.ForeColor = System.Drawing.Color.Blue
        Me.lbl_motivoAtencion.Location = New System.Drawing.Point(29, 16)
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
        Me.grupo_pac.Location = New System.Drawing.Point(3, 12)
        Me.grupo_pac.Name = "grupo_pac"
        Me.grupo_pac.Size = New System.Drawing.Size(388, 79)
        Me.grupo_pac.TabIndex = 55
        Me.grupo_pac.TabStop = False
        Me.grupo_pac.Text = "PACIENTE"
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
        Me.PAC_PAC_Nombre.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_PAC_Nombre.ForeColor = System.Drawing.Color.Blue
        Me.PAC_PAC_Nombre.Location = New System.Drawing.Point(2, 11)
        Me.PAC_PAC_Nombre.Name = "PAC_PAC_Nombre"
        Me.PAC_PAC_Nombre.Size = New System.Drawing.Size(139, 16)
        Me.PAC_PAC_Nombre.TabIndex = 61
        Me.PAC_PAC_Nombre.Text = "PAC_PAC_Nombre"
        '
        'PAC_Unidad
        '
        Me.PAC_Unidad.AutoSize = True
        Me.PAC_Unidad.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_Unidad.ForeColor = System.Drawing.Color.Blue
        Me.PAC_Unidad.Location = New System.Drawing.Point(296, 35)
        Me.PAC_Unidad.Name = "PAC_Unidad"
        Me.PAC_Unidad.Size = New System.Drawing.Size(67, 13)
        Me.PAC_Unidad.TabIndex = 60
        Me.PAC_Unidad.Text = "lbl_Unidad"
        '
        'PAC_CAR_NumerFicha
        '
        Me.PAC_CAR_NumerFicha.AutoSize = True
        Me.PAC_CAR_NumerFicha.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_CAR_NumerFicha.ForeColor = System.Drawing.Color.Blue
        Me.PAC_CAR_NumerFicha.Location = New System.Drawing.Point(145, 35)
        Me.PAC_CAR_NumerFicha.Name = "PAC_CAR_NumerFicha"
        Me.PAC_CAR_NumerFicha.Size = New System.Drawing.Size(58, 13)
        Me.PAC_CAR_NumerFicha.TabIndex = 60
        Me.PAC_CAR_NumerFicha.Text = "lbl_Ficha"
        '
        'PAC_Edad
        '
        Me.PAC_Edad.AutoSize = True
        Me.PAC_Edad.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_Edad.ForeColor = System.Drawing.Color.Blue
        Me.PAC_Edad.Location = New System.Drawing.Point(245, 35)
        Me.PAC_Edad.Name = "PAC_Edad"
        Me.PAC_Edad.Size = New System.Drawing.Size(56, 13)
        Me.PAC_Edad.TabIndex = 59
        Me.PAC_Edad.Text = "lbl_Edad"
        '
        'PAC_PAC_Rut
        '
        Me.PAC_PAC_Rut.AutoSize = True
        Me.PAC_PAC_Rut.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_PAC_Rut.ForeColor = System.Drawing.Color.Blue
        Me.PAC_PAC_Rut.Location = New System.Drawing.Point(25, 35)
        Me.PAC_PAC_Rut.Name = "PAC_PAC_Rut"
        Me.PAC_PAC_Rut.Size = New System.Drawing.Size(47, 13)
        Me.PAC_PAC_Rut.TabIndex = 59
        Me.PAC_PAC_Rut.Text = "lbl_Rut"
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
        'box_busq
        '
        Me.box_busq.BackColor = System.Drawing.Color.LightSteelBlue
        Me.box_busq.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.box_busq.FormattingEnabled = True
        Me.box_busq.Location = New System.Drawing.Point(518, 36)
        Me.box_busq.Name = "box_busq"
        Me.box_busq.Size = New System.Drawing.Size(126, 21)
        Me.box_busq.TabIndex = 59
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.LightGray
        Me.GroupBox2.Controls.Add(Me.PictureBox1)
        Me.GroupBox2.Controls.Add(Me.GroupBox1)
        Me.GroupBox2.Controls.Add(Me.GroupBox4)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 344)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(1294, 317)
        Me.GroupBox2.TabIndex = 69
        Me.GroupBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(3, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(46, 41)
        Me.PictureBox1.TabIndex = 62
        Me.PictureBox1.TabStop = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.GR_PacientesRecat)
        Me.GroupBox1.Location = New System.Drawing.Point(409, 47)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(859, 250)
        Me.GroupBox1.TabIndex = 67
        Me.GroupBox1.TabStop = False
        '
        'GR_PacientesRecat
        '
        Me.GR_PacientesRecat.AllowUserToAddRows = False
        Me.GR_PacientesRecat.AllowUserToDeleteRows = False
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.GR_PacientesRecat.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.GR_PacientesRecat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.GR_PacientesRecat.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11})
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.GR_PacientesRecat.DefaultCellStyle = DataGridViewCellStyle5
        Me.GR_PacientesRecat.Dock = System.Windows.Forms.DockStyle.Top
        Me.GR_PacientesRecat.Location = New System.Drawing.Point(3, 16)
        Me.GR_PacientesRecat.Name = "GR_PacientesRecat"
        Me.GR_PacientesRecat.ReadOnly = True
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.GR_PacientesRecat.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.GR_PacientesRecat.RowHeadersVisible = False
        Me.GR_PacientesRecat.Size = New System.Drawing.Size(853, 221)
        Me.GR_PacientesRecat.TabIndex = 58
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.HeaderText = "DAU"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Width = 70
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.HeaderText = "PACIENTE"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Width = 210
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.HeaderText = "EDAD"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        Me.DataGridViewTextBoxColumn3.Width = 40
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.HeaderText = "TIPO"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Width = 80
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.HeaderText = "MOT.CON."
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.HeaderText = "MOT.COD."
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        Me.DataGridViewTextBoxColumn6.Visible = False
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.HeaderText = "DET.CON."
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.HeaderText = "FECHA"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        Me.DataGridViewTextBoxColumn8.Width = 70
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.HeaderText = "HORA"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        Me.DataGridViewTextBoxColumn9.Width = 40
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.HeaderText = "CATEG."
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        Me.DataGridViewTextBoxColumn10.Width = 50
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.HeaderText = "T. ULT CAT (HH:MM:SS)"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        Me.DataGridViewTextBoxColumn11.Width = 80
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.bt_ReCategorizar)
        Me.GroupBox4.Controls.Add(Me.GroupBox7)
        Me.GroupBox4.Controls.Add(Me.GroupBox5)
        Me.GroupBox4.Controls.Add(Me.GroupBox6)
        Me.GroupBox4.Location = New System.Drawing.Point(6, 41)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(400, 256)
        Me.GroupBox4.TabIndex = 70
        Me.GroupBox4.TabStop = False
        '
        'bt_ReCategorizar
        '
        Me.bt_ReCategorizar.Location = New System.Drawing.Point(264, 219)
        Me.bt_ReCategorizar.Name = "bt_ReCategorizar"
        Me.bt_ReCategorizar.Size = New System.Drawing.Size(126, 31)
        Me.bt_ReCategorizar.TabIndex = 60
        Me.bt_ReCategorizar.Text = "RE_CATEGORIZAR"
        Me.bt_ReCategorizar.UseVisualStyleBackColor = True
        Me.bt_ReCategorizar.Visible = False
        '
        'GroupBox7
        '
        Me.GroupBox7.Controls.Add(Me.Txt_RecepCategREGRec)
        Me.GroupBox7.Controls.Add(Me.Txt_FechaCategREGRec)
        Me.GroupBox7.Controls.Add(Me.Label21)
        Me.GroupBox7.Controls.Add(Me.Label23)
        Me.GroupBox7.Controls.Add(Me.Txt_FechaDigitRec)
        Me.GroupBox7.Controls.Add(Me.Txt_RecepRec)
        Me.GroupBox7.Location = New System.Drawing.Point(8, 140)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(383, 69)
        Me.GroupBox7.TabIndex = 59
        Me.GroupBox7.TabStop = False
        Me.GroupBox7.Text = "    REGISTROS                 FECHA         HORA                   USUARIO       " &
    "            "
        '
        'Txt_RecepCategREGRec
        '
        Me.Txt_RecepCategREGRec.AutoSize = True
        Me.Txt_RecepCategREGRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt_RecepCategREGRec.ForeColor = System.Drawing.Color.Maroon
        Me.Txt_RecepCategREGRec.Location = New System.Drawing.Point(258, 45)
        Me.Txt_RecepCategREGRec.Name = "Txt_RecepCategREGRec"
        Me.Txt_RecepCategREGRec.Size = New System.Drawing.Size(22, 13)
        Me.Txt_RecepCategREGRec.TabIndex = 67
        Me.Txt_RecepCategREGRec.Text = "--:--"
        '
        'Txt_FechaCategREGRec
        '
        Me.Txt_FechaCategREGRec.AutoSize = True
        Me.Txt_FechaCategREGRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt_FechaCategREGRec.ForeColor = System.Drawing.Color.Maroon
        Me.Txt_FechaCategREGRec.Location = New System.Drawing.Point(129, 45)
        Me.Txt_FechaCategREGRec.Name = "Txt_FechaCategREGRec"
        Me.Txt_FechaCategREGRec.Size = New System.Drawing.Size(22, 13)
        Me.Txt_FechaCategREGRec.TabIndex = 64
        Me.Txt_FechaCategREGRec.Text = "--:--"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.Maroon
        Me.Label21.Location = New System.Drawing.Point(16, 45)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(102, 13)
        Me.Label21.TabIndex = 61
        Me.Label21.Text = "CATEGORIZACION"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.ForeColor = System.Drawing.Color.Maroon
        Me.Label23.Location = New System.Drawing.Point(16, 20)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(60, 13)
        Me.Label23.TabIndex = 60
        Me.Label23.Text = "ADMISION"
        '
        'Txt_FechaDigitRec
        '
        Me.Txt_FechaDigitRec.AutoSize = True
        Me.Txt_FechaDigitRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt_FechaDigitRec.ForeColor = System.Drawing.Color.Maroon
        Me.Txt_FechaDigitRec.Location = New System.Drawing.Point(129, 19)
        Me.Txt_FechaDigitRec.Name = "Txt_FechaDigitRec"
        Me.Txt_FechaDigitRec.Size = New System.Drawing.Size(22, 13)
        Me.Txt_FechaDigitRec.TabIndex = 59
        Me.Txt_FechaDigitRec.Text = "--:--"
        '
        'Txt_RecepRec
        '
        Me.Txt_RecepRec.AutoSize = True
        Me.Txt_RecepRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt_RecepRec.ForeColor = System.Drawing.Color.Maroon
        Me.Txt_RecepRec.Location = New System.Drawing.Point(258, 20)
        Me.Txt_RecepRec.Name = "Txt_RecepRec"
        Me.Txt_RecepRec.Size = New System.Drawing.Size(22, 13)
        Me.Txt_RecepRec.TabIndex = 58
        Me.Txt_RecepRec.Text = "--:--"
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.lb_observacionRec)
        Me.GroupBox5.Controls.Add(Me.lbl_motivoAtencionUbicRec)
        Me.GroupBox5.Controls.Add(Me.lbl_motivoAtencionRec)
        Me.GroupBox5.Location = New System.Drawing.Point(8, 88)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(388, 46)
        Me.GroupBox5.TabIndex = 58
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "MOTIVO ATENCION"
        '
        'lb_observacionRec
        '
        Me.lb_observacionRec.AutoSize = True
        Me.lb_observacionRec.ForeColor = System.Drawing.Color.Maroon
        Me.lb_observacionRec.Location = New System.Drawing.Point(29, 29)
        Me.lb_observacionRec.Name = "lb_observacionRec"
        Me.lb_observacionRec.Size = New System.Drawing.Size(22, 13)
        Me.lb_observacionRec.TabIndex = 59
        Me.lb_observacionRec.Text = "--:--"
        '
        'lbl_motivoAtencionUbicRec
        '
        Me.lbl_motivoAtencionUbicRec.AutoSize = True
        Me.lbl_motivoAtencionUbicRec.ForeColor = System.Drawing.Color.Maroon
        Me.lbl_motivoAtencionUbicRec.Location = New System.Drawing.Point(148, 16)
        Me.lbl_motivoAtencionUbicRec.Name = "lbl_motivoAtencionUbicRec"
        Me.lbl_motivoAtencionUbicRec.Size = New System.Drawing.Size(22, 13)
        Me.lbl_motivoAtencionUbicRec.TabIndex = 58
        Me.lbl_motivoAtencionUbicRec.Text = "--:--"
        '
        'lbl_motivoAtencionRec
        '
        Me.lbl_motivoAtencionRec.AutoSize = True
        Me.lbl_motivoAtencionRec.ForeColor = System.Drawing.Color.Maroon
        Me.lbl_motivoAtencionRec.Location = New System.Drawing.Point(29, 16)
        Me.lbl_motivoAtencionRec.Name = "lbl_motivoAtencionRec"
        Me.lbl_motivoAtencionRec.Size = New System.Drawing.Size(22, 13)
        Me.lbl_motivoAtencionRec.TabIndex = 57
        Me.lbl_motivoAtencionRec.Text = "--:--"
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.lb_hipertensoRec)
        Me.GroupBox6.Controls.Add(Me.lb_diabeticoRec)
        Me.GroupBox6.Controls.Add(Me.lb_alergicoRec)
        Me.GroupBox6.Controls.Add(Me.Label10)
        Me.GroupBox6.Controls.Add(Me.PAC_NUMRec)
        Me.GroupBox6.Controls.Add(Me.PAC_PAC_NombreRec)
        Me.GroupBox6.Controls.Add(Me.PAC_UnidadRec)
        Me.GroupBox6.Controls.Add(Me.PAC_CAR_NumerFichaRec)
        Me.GroupBox6.Controls.Add(Me.PAC_EdadRec)
        Me.GroupBox6.Controls.Add(Me.PAC_PAC_RutRec)
        Me.GroupBox6.Controls.Add(Me.bt_anClinicosRec)
        Me.GroupBox6.Controls.Add(Me.Label17)
        Me.GroupBox6.Controls.Add(Me.Label18)
        Me.GroupBox6.Location = New System.Drawing.Point(8, 6)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(388, 79)
        Me.GroupBox6.TabIndex = 57
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "PACIENTE"
        '
        'lb_hipertensoRec
        '
        Me.lb_hipertensoRec.AutoSize = True
        Me.lb_hipertensoRec.BackColor = System.Drawing.Color.Red
        Me.lb_hipertensoRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_hipertensoRec.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lb_hipertensoRec.Location = New System.Drawing.Point(88, 59)
        Me.lb_hipertensoRec.Name = "lb_hipertensoRec"
        Me.lb_hipertensoRec.Size = New System.Drawing.Size(87, 13)
        Me.lb_hipertensoRec.TabIndex = 65
        Me.lb_hipertensoRec.Text = "HIPERTENSO"
        Me.lb_hipertensoRec.Visible = False
        '
        'lb_diabeticoRec
        '
        Me.lb_diabeticoRec.AutoSize = True
        Me.lb_diabeticoRec.BackColor = System.Drawing.Color.Red
        Me.lb_diabeticoRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_diabeticoRec.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lb_diabeticoRec.Location = New System.Drawing.Point(8, 59)
        Me.lb_diabeticoRec.Name = "lb_diabeticoRec"
        Me.lb_diabeticoRec.Size = New System.Drawing.Size(73, 13)
        Me.lb_diabeticoRec.TabIndex = 64
        Me.lb_diabeticoRec.Text = "DIABETICO"
        Me.lb_diabeticoRec.Visible = False
        '
        'lb_alergicoRec
        '
        Me.lb_alergicoRec.AutoSize = True
        Me.lb_alergicoRec.BackColor = System.Drawing.Color.Red
        Me.lb_alergicoRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_alergicoRec.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lb_alergicoRec.Location = New System.Drawing.Point(181, 59)
        Me.lb_alergicoRec.Name = "lb_alergicoRec"
        Me.lb_alergicoRec.Size = New System.Drawing.Size(69, 13)
        Me.lb_alergicoRec.TabIndex = 63
        Me.lb_alergicoRec.Text = "ALERGICO"
        Me.lb_alergicoRec.Visible = False
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(208, 35)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(32, 13)
        Me.Label10.TabIndex = 53
        Me.Label10.Text = "Edad"
        '
        'PAC_NUMRec
        '
        Me.PAC_NUMRec.AutoSize = True
        Me.PAC_NUMRec.Location = New System.Drawing.Point(287, 11)
        Me.PAC_NUMRec.Name = "PAC_NUMRec"
        Me.PAC_NUMRec.Size = New System.Drawing.Size(45, 13)
        Me.PAC_NUMRec.TabIndex = 62
        Me.PAC_NUMRec.Text = "Label13"
        Me.PAC_NUMRec.Visible = False
        '
        'PAC_PAC_NombreRec
        '
        Me.PAC_PAC_NombreRec.AutoSize = True
        Me.PAC_PAC_NombreRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_PAC_NombreRec.ForeColor = System.Drawing.Color.Maroon
        Me.PAC_PAC_NombreRec.Location = New System.Drawing.Point(2, 11)
        Me.PAC_PAC_NombreRec.Name = "PAC_PAC_NombreRec"
        Me.PAC_PAC_NombreRec.Size = New System.Drawing.Size(57, 18)
        Me.PAC_PAC_NombreRec.TabIndex = 61
        Me.PAC_PAC_NombreRec.Text = "Label5"
        '
        'PAC_UnidadRec
        '
        Me.PAC_UnidadRec.AutoSize = True
        Me.PAC_UnidadRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_UnidadRec.ForeColor = System.Drawing.Color.Maroon
        Me.PAC_UnidadRec.Location = New System.Drawing.Point(296, 35)
        Me.PAC_UnidadRec.Name = "PAC_UnidadRec"
        Me.PAC_UnidadRec.Size = New System.Drawing.Size(45, 13)
        Me.PAC_UnidadRec.TabIndex = 60
        Me.PAC_UnidadRec.Text = "Label7"
        '
        'PAC_CAR_NumerFichaRec
        '
        Me.PAC_CAR_NumerFichaRec.AutoSize = True
        Me.PAC_CAR_NumerFichaRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_CAR_NumerFichaRec.ForeColor = System.Drawing.Color.Maroon
        Me.PAC_CAR_NumerFichaRec.Location = New System.Drawing.Point(145, 35)
        Me.PAC_CAR_NumerFichaRec.Name = "PAC_CAR_NumerFichaRec"
        Me.PAC_CAR_NumerFichaRec.Size = New System.Drawing.Size(45, 13)
        Me.PAC_CAR_NumerFichaRec.TabIndex = 60
        Me.PAC_CAR_NumerFichaRec.Text = "Label5"
        '
        'PAC_EdadRec
        '
        Me.PAC_EdadRec.AutoSize = True
        Me.PAC_EdadRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_EdadRec.ForeColor = System.Drawing.Color.Maroon
        Me.PAC_EdadRec.Location = New System.Drawing.Point(245, 35)
        Me.PAC_EdadRec.Name = "PAC_EdadRec"
        Me.PAC_EdadRec.Size = New System.Drawing.Size(45, 13)
        Me.PAC_EdadRec.TabIndex = 59
        Me.PAC_EdadRec.Text = "Label5"
        '
        'PAC_PAC_RutRec
        '
        Me.PAC_PAC_RutRec.AutoSize = True
        Me.PAC_PAC_RutRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_PAC_RutRec.ForeColor = System.Drawing.Color.Maroon
        Me.PAC_PAC_RutRec.Location = New System.Drawing.Point(25, 35)
        Me.PAC_PAC_RutRec.Name = "PAC_PAC_RutRec"
        Me.PAC_PAC_RutRec.Size = New System.Drawing.Size(45, 13)
        Me.PAC_PAC_RutRec.TabIndex = 59
        Me.PAC_PAC_RutRec.Text = "Label5"
        '
        'bt_anClinicosRec
        '
        Me.bt_anClinicosRec.Location = New System.Drawing.Point(347, 54)
        Me.bt_anClinicosRec.Name = "bt_anClinicosRec"
        Me.bt_anClinicosRec.Size = New System.Drawing.Size(35, 22)
        Me.bt_anClinicosRec.TabIndex = 14
        Me.bt_anClinicosRec.Text = "Anteced.Clínicos"
        Me.bt_anClinicosRec.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.bt_anClinicosRec.UseVisualStyleBackColor = True
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(102, 35)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(45, 13)
        Me.Label17.TabIndex = 51
        Me.Label17.Text = "N°Ficha"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(2, 35)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(24, 13)
        Me.Label18.TabIndex = 43
        Me.Label18.Text = "Rut"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Firebrick
        Me.Label2.Location = New System.Drawing.Point(55, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(192, 16)
        Me.Label2.TabIndex = 61
        Me.Label2.Text = "Pacientes a Recategorizar"
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.Location = New System.Drawing.Point(1245, 665)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(61, 52)
        Me.Cmd_Salir.TabIndex = 70
        Me.Cmd_Salir.Text = "Cerrar"
        Me.Cmd_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Salir.UseVisualStyleBackColor = True
        '
        'Timer1
        '
        Me.Timer1.Interval = 2000
        '
        'FRM_Categorizacion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(1320, 721)
        Me.Controls.Add(Me.Cmd_Salir)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox23)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_Categorizacion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Categorizacion"
        Me.GroupBox23.ResumeLayout(False)
        Me.GroupBox23.PerformLayout()
        Me.grupo_numfolio.ResumeLayout(False)
        Me.grupo_numfolio.PerformLayout()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grupo_pacientes.ResumeLayout(False)
        CType(Me.GR_Pacientes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.grupo_recep.ResumeLayout(False)
        Me.grupo_recep.PerformLayout()
        Me.Frame_MotivoAtencion.ResumeLayout(False)
        Me.Frame_MotivoAtencion.PerformLayout()
        Me.grupo_pac.ResumeLayout(False)
        Me.grupo_pac.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.GR_PacientesRecat, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox7.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox23 As System.Windows.Forms.GroupBox
    Friend WithEvents PictureBox5 As System.Windows.Forms.PictureBox
    Friend WithEvents grupo_pacientes As System.Windows.Forms.GroupBox
    Friend WithEvents GR_Pacientes As System.Windows.Forms.DataGridView
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents bt_categorizar As System.Windows.Forms.Button
    Friend WithEvents grupo_recep As System.Windows.Forms.GroupBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Txt_FechaDigit As System.Windows.Forms.Label
    Friend WithEvents Txt_Recep As System.Windows.Forms.Label
    Friend WithEvents Frame_MotivoAtencion As System.Windows.Forms.GroupBox
    Friend WithEvents lb_observacion As System.Windows.Forms.Label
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
    Friend WithEvents box_busq As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GR_PacientesRecat As System.Windows.Forms.DataGridView
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents bt_ReCategorizar As System.Windows.Forms.Button
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents Txt_RecepCategREGRec As System.Windows.Forms.Label
    Friend WithEvents Txt_FechaCategREGRec As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Txt_FechaDigitRec As System.Windows.Forms.Label
    Friend WithEvents Txt_RecepRec As System.Windows.Forms.Label
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents lb_observacionRec As System.Windows.Forms.Label
    Friend WithEvents lbl_motivoAtencionUbicRec As System.Windows.Forms.Label
    Friend WithEvents lbl_motivoAtencionRec As System.Windows.Forms.Label
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents lb_hipertensoRec As System.Windows.Forms.Label
    Friend WithEvents lb_diabeticoRec As System.Windows.Forms.Label
    Friend WithEvents lb_alergicoRec As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents PAC_NUMRec As System.Windows.Forms.Label
    Friend WithEvents PAC_PAC_NombreRec As System.Windows.Forms.Label
    Friend WithEvents PAC_UnidadRec As System.Windows.Forms.Label
    Friend WithEvents PAC_CAR_NumerFichaRec As System.Windows.Forms.Label
    Friend WithEvents PAC_EdadRec As System.Windows.Forms.Label
    Friend WithEvents PAC_PAC_RutRec As System.Windows.Forms.Label
    Friend WithEvents bt_anClinicosRec As System.Windows.Forms.Button
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Cmd_Salir As System.Windows.Forms.Button
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents gr_dau As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_paciente As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_edad As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_tipoaten As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_motcon As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_motcod As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_detcon As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_fecha As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_hora As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_categ As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_espera As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents grupo_numfolio As System.Windows.Forms.GroupBox
    Friend WithEvents RPA_FOR_NumerFormu As System.Windows.Forms.TextBox
    Friend WithEvents BT_SacarLlamado As System.Windows.Forms.Button
    Friend WithEvents BT_AnularDAU As System.Windows.Forms.Button
    Friend WithEvents btnLimpiar As System.Windows.Forms.Button
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
End Class
