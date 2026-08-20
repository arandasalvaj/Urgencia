<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_ConsentimientoInformado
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_ConsentimientoInformado))
        Me.grb_UrgVital = New System.Windows.Forms.GroupBox()
        Me.chk_UrgVital = New System.Windows.Forms.CheckBox()
        Me.txt_RutTestigoUrgVital = New System.Windows.Forms.TextBox()
        Me.Label110 = New System.Windows.Forms.Label()
        Me.txt_TestigoUrgVital = New System.Windows.Forms.TextBox()
        Me.Label113 = New System.Windows.Forms.Label()
        Me.grb_Consentimiento = New System.Windows.Forms.GroupBox()
        Me.Label40 = New System.Windows.Forms.Label()
        Me.Label38 = New System.Windows.Forms.Label()
        Me.chk_RechazaConsentimiento = New System.Windows.Forms.CheckBox()
        Me.chk_AceptaConsentimiento = New System.Windows.Forms.CheckBox()
        Me.grb_Revocacion = New System.Windows.Forms.GroupBox()
        Me.Label47 = New System.Windows.Forms.Label()
        Me.Label107 = New System.Windows.Forms.Label()
        Me.chk_RechazaRevocacion = New System.Windows.Forms.CheckBox()
        Me.chk_AceptaRevocacion = New System.Windows.Forms.CheckBox()
        Me.grb_Firma = New System.Windows.Forms.GroupBox()
        Me.op_representante = New System.Windows.Forms.RadioButton()
        Me.op_paciente = New System.Windows.Forms.RadioButton()
        Me.grb_Representante = New System.Windows.Forms.GroupBox()
        Me.lblDomicilioRepresentante = New System.Windows.Forms.Label()
        Me.txtDomicilioRepresentante = New System.Windows.Forms.TextBox()
        Me.txtRelacionPac = New System.Windows.Forms.TextBox()
        Me.Label46 = New System.Windows.Forms.Label()
        Me.op_CompromisoConciencia = New System.Windows.Forms.RadioButton()
        Me.op_CapMentalReducida = New System.Windows.Forms.RadioButton()
        Me.op_Menor18 = New System.Windows.Forms.RadioButton()
        Me.Label45 = New System.Windows.Forms.Label()
        Me.txt_rutRep = New System.Windows.Forms.TextBox()
        Me.Label44 = New System.Windows.Forms.Label()
        Me.txt_apellMatRep = New System.Windows.Forms.TextBox()
        Me.Label43 = New System.Windows.Forms.Label()
        Me.txt_apellPatRep = New System.Windows.Forms.TextBox()
        Me.Label42 = New System.Windows.Forms.Label()
        Me.txt_nombreRep = New System.Windows.Forms.TextBox()
        Me.Label41 = New System.Windows.Forms.Label()
        Me.grb_IntervDesc = New System.Windows.Forms.GroupBox()
        Me.txtCausaConsentimiento = New System.Windows.Forms.TextBox()
        Me.Label39 = New System.Windows.Forms.Label()
        Me.txtDescComplem = New System.Windows.Forms.TextBox()
        Me.pibBuscarProc = New System.Windows.Forms.PictureBox()
        Me.txtCodPrest_ConsInf = New System.Windows.Forms.TextBox()
        Me.txtDescProcedimiento = New System.Windows.Forms.TextBox()
        Me.pnlSugerido = New System.Windows.Forms.Panel()
        Me.dgvProcedimientoConsentimiento = New System.Windows.Forms.DataGridView()
        Me.sugerencia = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PictureBox5 = New System.Windows.Forms.PictureBox()
        Me.gbBotonera = New System.Windows.Forms.GroupBox()
        Me.Btn_ImprimirDato = New System.Windows.Forms.Button()
        Me.btnGrabar = New System.Windows.Forms.Button()
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.gbGrupoSanguineo = New System.Windows.Forms.GroupBox()
        Me.rbSangreNegativa = New System.Windows.Forms.RadioButton()
        Me.rbSangrePositiva = New System.Windows.Forms.RadioButton()
        Me.lblGrupoSanguineo = New System.Windows.Forms.Label()
        Me.cmbGrupoSanguineo = New System.Windows.Forms.ComboBox()
        Me.gbAnestesia = New System.Windows.Forms.GroupBox()
        Me.cmbAnestesia = New System.Windows.Forms.ComboBox()
        Me.gbCirujano = New System.Windows.Forms.GroupBox()
        Me.cmbCirujano = New System.Windows.Forms.ComboBox()
        Me.gbAyudante = New System.Windows.Forms.GroupBox()
        Me.cmbAyudante = New System.Windows.Forms.ComboBox()
        Me.gbOperacionARealizar = New System.Windows.Forms.GroupBox()
        Me.lblCodigoFonasa = New System.Windows.Forms.Label()
        Me.txtPrestacionFonasa = New System.Windows.Forms.TextBox()
        Me.txtCodigoFonasa = New System.Windows.Forms.TextBox()
        Me.gbDiagnostico = New System.Windows.Forms.GroupBox()
        Me.cmbDiagnostico = New System.Windows.Forms.ComboBox()
        Me.cbNoRegistraGrupoSanguineo = New System.Windows.Forms.CheckBox()
        Me.gbFechaSolicitudPabellon = New System.Windows.Forms.GroupBox()
        Me.dtpFechaSolicitud = New System.Windows.Forms.DateTimePicker()
        Me.grb_UrgVital.SuspendLayout()
        Me.grb_Consentimiento.SuspendLayout()
        Me.grb_Revocacion.SuspendLayout()
        Me.grb_Firma.SuspendLayout()
        Me.grb_Representante.SuspendLayout()
        Me.grb_IntervDesc.SuspendLayout()
        CType(Me.pibBuscarProc, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlSugerido.SuspendLayout()
        CType(Me.dgvProcedimientoConsentimiento, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbBotonera.SuspendLayout()
        Me.gbGrupoSanguineo.SuspendLayout()
        Me.gbAnestesia.SuspendLayout()
        Me.gbCirujano.SuspendLayout()
        Me.gbAyudante.SuspendLayout()
        Me.gbOperacionARealizar.SuspendLayout()
        Me.gbDiagnostico.SuspendLayout()
        Me.gbFechaSolicitudPabellon.SuspendLayout()
        Me.SuspendLayout()
        '
        'grb_UrgVital
        '
        Me.grb_UrgVital.Controls.Add(Me.chk_UrgVital)
        Me.grb_UrgVital.Controls.Add(Me.txt_RutTestigoUrgVital)
        Me.grb_UrgVital.Controls.Add(Me.Label110)
        Me.grb_UrgVital.Controls.Add(Me.txt_TestigoUrgVital)
        Me.grb_UrgVital.Controls.Add(Me.Label113)
        Me.grb_UrgVital.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grb_UrgVital.Location = New System.Drawing.Point(12, 657)
        Me.grb_UrgVital.Name = "grb_UrgVital"
        Me.grb_UrgVital.Size = New System.Drawing.Size(744, 107)
        Me.grb_UrgVital.TabIndex = 100
        Me.grb_UrgVital.TabStop = False
        Me.grb_UrgVital.Text = "CASO DE URGENCIA VITAL"
        '
        'chk_UrgVital
        '
        Me.chk_UrgVital.AutoSize = True
        Me.chk_UrgVital.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chk_UrgVital.ForeColor = System.Drawing.Color.Maroon
        Me.chk_UrgVital.Location = New System.Drawing.Point(26, 19)
        Me.chk_UrgVital.Name = "chk_UrgVital"
        Me.chk_UrgVital.Size = New System.Drawing.Size(191, 17)
        Me.chk_UrgVital.TabIndex = 8
        Me.chk_UrgVital.Text = "Es un caso de Urgencia Vital"
        Me.chk_UrgVital.UseVisualStyleBackColor = True
        '
        'txt_RutTestigoUrgVital
        '
        Me.txt_RutTestigoUrgVital.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txt_RutTestigoUrgVital.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_RutTestigoUrgVital.Location = New System.Drawing.Point(98, 78)
        Me.txt_RutTestigoUrgVital.MaxLength = 10
        Me.txt_RutTestigoUrgVital.Name = "txt_RutTestigoUrgVital"
        Me.txt_RutTestigoUrgVital.Size = New System.Drawing.Size(100, 20)
        Me.txt_RutTestigoUrgVital.TabIndex = 7
        '
        'Label110
        '
        Me.Label110.AutoSize = True
        Me.Label110.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label110.Location = New System.Drawing.Point(24, 81)
        Me.Label110.Name = "Label110"
        Me.Label110.Size = New System.Drawing.Size(24, 13)
        Me.Label110.TabIndex = 6
        Me.Label110.Text = "Rut"
        '
        'txt_TestigoUrgVital
        '
        Me.txt_TestigoUrgVital.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txt_TestigoUrgVital.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_TestigoUrgVital.Location = New System.Drawing.Point(262, 47)
        Me.txt_TestigoUrgVital.MaxLength = 160
        Me.txt_TestigoUrgVital.Name = "txt_TestigoUrgVital"
        Me.txt_TestigoUrgVital.Size = New System.Drawing.Size(418, 20)
        Me.txt_TestigoUrgVital.TabIndex = 1
        '
        'Label113
        '
        Me.Label113.AutoSize = True
        Me.Label113.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label113.Location = New System.Drawing.Point(24, 50)
        Me.Label113.Name = "Label113"
        Me.Label113.Size = New System.Drawing.Size(216, 13)
        Me.Label113.TabIndex = 0
        Me.Label113.Text = "Nombre médico que realizará procedimiento:"
        '
        'grb_Consentimiento
        '
        Me.grb_Consentimiento.Controls.Add(Me.Label40)
        Me.grb_Consentimiento.Controls.Add(Me.Label38)
        Me.grb_Consentimiento.Controls.Add(Me.chk_RechazaConsentimiento)
        Me.grb_Consentimiento.Controls.Add(Me.chk_AceptaConsentimiento)
        Me.grb_Consentimiento.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grb_Consentimiento.ForeColor = System.Drawing.Color.Black
        Me.grb_Consentimiento.Location = New System.Drawing.Point(12, 767)
        Me.grb_Consentimiento.Name = "grb_Consentimiento"
        Me.grb_Consentimiento.Size = New System.Drawing.Size(407, 61)
        Me.grb_Consentimiento.TabIndex = 99
        Me.grb_Consentimiento.TabStop = False
        Me.grb_Consentimiento.Text = "CONSENTIMIENTO INFORMADO"
        '
        'Label40
        '
        Me.Label40.AutoSize = True
        Me.Label40.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label40.ForeColor = System.Drawing.Color.Black
        Me.Label40.Location = New System.Drawing.Point(108, 43)
        Me.Label40.Name = "Label40"
        Me.Label40.Size = New System.Drawing.Size(74, 13)
        Me.Label40.TabIndex = 3
        Me.Label40.Text = "Procedimiento"
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label38.ForeColor = System.Drawing.Color.Black
        Me.Label38.Location = New System.Drawing.Point(95, 20)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(74, 13)
        Me.Label38.TabIndex = 2
        Me.Label38.Text = "Procedimiento"
        '
        'chk_RechazaConsentimiento
        '
        Me.chk_RechazaConsentimiento.AutoSize = True
        Me.chk_RechazaConsentimiento.ForeColor = System.Drawing.Color.Black
        Me.chk_RechazaConsentimiento.Location = New System.Drawing.Point(26, 42)
        Me.chk_RechazaConsentimiento.Name = "chk_RechazaConsentimiento"
        Me.chk_RechazaConsentimiento.Size = New System.Drawing.Size(84, 17)
        Me.chk_RechazaConsentimiento.TabIndex = 1
        Me.chk_RechazaConsentimiento.Text = "RECHAZA"
        Me.chk_RechazaConsentimiento.UseVisualStyleBackColor = True
        '
        'chk_AceptaConsentimiento
        '
        Me.chk_AceptaConsentimiento.AutoSize = True
        Me.chk_AceptaConsentimiento.ForeColor = System.Drawing.Color.Black
        Me.chk_AceptaConsentimiento.Location = New System.Drawing.Point(26, 19)
        Me.chk_AceptaConsentimiento.Name = "chk_AceptaConsentimiento"
        Me.chk_AceptaConsentimiento.Size = New System.Drawing.Size(74, 17)
        Me.chk_AceptaConsentimiento.TabIndex = 0
        Me.chk_AceptaConsentimiento.Text = "ACEPTA"
        Me.chk_AceptaConsentimiento.UseVisualStyleBackColor = True
        '
        'grb_Revocacion
        '
        Me.grb_Revocacion.Controls.Add(Me.Label47)
        Me.grb_Revocacion.Controls.Add(Me.Label107)
        Me.grb_Revocacion.Controls.Add(Me.chk_RechazaRevocacion)
        Me.grb_Revocacion.Controls.Add(Me.chk_AceptaRevocacion)
        Me.grb_Revocacion.Enabled = False
        Me.grb_Revocacion.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grb_Revocacion.ForeColor = System.Drawing.Color.Black
        Me.grb_Revocacion.Location = New System.Drawing.Point(425, 770)
        Me.grb_Revocacion.Name = "grb_Revocacion"
        Me.grb_Revocacion.Size = New System.Drawing.Size(331, 61)
        Me.grb_Revocacion.TabIndex = 98
        Me.grb_Revocacion.TabStop = False
        Me.grb_Revocacion.Text = "REVOCACIÓN DE CONSENTIMIENTO INFORMADO"
        '
        'Label47
        '
        Me.Label47.AutoSize = True
        Me.Label47.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label47.ForeColor = System.Drawing.Color.Black
        Me.Label47.Location = New System.Drawing.Point(112, 43)
        Me.Label47.Name = "Label47"
        Me.Label47.Size = New System.Drawing.Size(74, 13)
        Me.Label47.TabIndex = 7
        Me.Label47.Text = "Procedimiento"
        '
        'Label107
        '
        Me.Label107.AutoSize = True
        Me.Label107.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label107.ForeColor = System.Drawing.Color.Black
        Me.Label107.Location = New System.Drawing.Point(99, 20)
        Me.Label107.Name = "Label107"
        Me.Label107.Size = New System.Drawing.Size(74, 13)
        Me.Label107.TabIndex = 6
        Me.Label107.Text = "Procedimiento"
        '
        'chk_RechazaRevocacion
        '
        Me.chk_RechazaRevocacion.AutoSize = True
        Me.chk_RechazaRevocacion.ForeColor = System.Drawing.Color.Black
        Me.chk_RechazaRevocacion.Location = New System.Drawing.Point(30, 42)
        Me.chk_RechazaRevocacion.Name = "chk_RechazaRevocacion"
        Me.chk_RechazaRevocacion.Size = New System.Drawing.Size(84, 17)
        Me.chk_RechazaRevocacion.TabIndex = 5
        Me.chk_RechazaRevocacion.Text = "RECHAZA"
        Me.chk_RechazaRevocacion.UseVisualStyleBackColor = True
        '
        'chk_AceptaRevocacion
        '
        Me.chk_AceptaRevocacion.AutoSize = True
        Me.chk_AceptaRevocacion.ForeColor = System.Drawing.Color.Black
        Me.chk_AceptaRevocacion.Location = New System.Drawing.Point(30, 19)
        Me.chk_AceptaRevocacion.Name = "chk_AceptaRevocacion"
        Me.chk_AceptaRevocacion.Size = New System.Drawing.Size(74, 17)
        Me.chk_AceptaRevocacion.TabIndex = 4
        Me.chk_AceptaRevocacion.Text = "ACEPTA"
        Me.chk_AceptaRevocacion.UseVisualStyleBackColor = True
        '
        'grb_Firma
        '
        Me.grb_Firma.Controls.Add(Me.op_representante)
        Me.grb_Firma.Controls.Add(Me.op_paciente)
        Me.grb_Firma.Location = New System.Drawing.Point(12, 437)
        Me.grb_Firma.Name = "grb_Firma"
        Me.grb_Firma.Size = New System.Drawing.Size(744, 69)
        Me.grb_Firma.TabIndex = 97
        Me.grb_Firma.TabStop = False
        Me.grb_Firma.Text = "PERSONA QUE FIRMA EL CONSENTIMIENTO INFORMADO"
        '
        'op_representante
        '
        Me.op_representante.AutoSize = True
        Me.op_representante.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.op_representante.ForeColor = System.Drawing.Color.Maroon
        Me.op_representante.Location = New System.Drawing.Point(52, 45)
        Me.op_representante.Name = "op_representante"
        Me.op_representante.Size = New System.Drawing.Size(133, 17)
        Me.op_representante.TabIndex = 1
        Me.op_representante.Text = "REPRESENTANTE"
        Me.op_representante.UseVisualStyleBackColor = True
        '
        'op_paciente
        '
        Me.op_paciente.AutoSize = True
        Me.op_paciente.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.op_paciente.ForeColor = System.Drawing.Color.Maroon
        Me.op_paciente.Location = New System.Drawing.Point(52, 19)
        Me.op_paciente.Name = "op_paciente"
        Me.op_paciente.Size = New System.Drawing.Size(86, 17)
        Me.op_paciente.TabIndex = 0
        Me.op_paciente.Text = "PACIENTE"
        Me.op_paciente.UseVisualStyleBackColor = True
        '
        'grb_Representante
        '
        Me.grb_Representante.Controls.Add(Me.lblDomicilioRepresentante)
        Me.grb_Representante.Controls.Add(Me.txtDomicilioRepresentante)
        Me.grb_Representante.Controls.Add(Me.txtRelacionPac)
        Me.grb_Representante.Controls.Add(Me.Label46)
        Me.grb_Representante.Controls.Add(Me.op_CompromisoConciencia)
        Me.grb_Representante.Controls.Add(Me.op_CapMentalReducida)
        Me.grb_Representante.Controls.Add(Me.op_Menor18)
        Me.grb_Representante.Controls.Add(Me.Label45)
        Me.grb_Representante.Controls.Add(Me.txt_rutRep)
        Me.grb_Representante.Controls.Add(Me.Label44)
        Me.grb_Representante.Controls.Add(Me.txt_apellMatRep)
        Me.grb_Representante.Controls.Add(Me.Label43)
        Me.grb_Representante.Controls.Add(Me.txt_apellPatRep)
        Me.grb_Representante.Controls.Add(Me.Label42)
        Me.grb_Representante.Controls.Add(Me.txt_nombreRep)
        Me.grb_Representante.Controls.Add(Me.Label41)
        Me.grb_Representante.Enabled = False
        Me.grb_Representante.Location = New System.Drawing.Point(12, 512)
        Me.grb_Representante.Name = "grb_Representante"
        Me.grb_Representante.Size = New System.Drawing.Size(744, 139)
        Me.grb_Representante.TabIndex = 95
        Me.grb_Representante.TabStop = False
        Me.grb_Representante.Text = "DATOS DEL REPRESENTANTE"
        '
        'lblDomicilioRepresentante
        '
        Me.lblDomicilioRepresentante.AutoSize = True
        Me.lblDomicilioRepresentante.Location = New System.Drawing.Point(23, 120)
        Me.lblDomicilioRepresentante.Name = "lblDomicilioRepresentante"
        Me.lblDomicilioRepresentante.Size = New System.Drawing.Size(52, 13)
        Me.lblDomicilioRepresentante.TabIndex = 21
        Me.lblDomicilioRepresentante.Text = "Domicilio:"
        '
        'txtDomicilioRepresentante
        '
        Me.txtDomicilioRepresentante.Location = New System.Drawing.Point(97, 113)
        Me.txtDomicilioRepresentante.Name = "txtDomicilioRepresentante"
        Me.txtDomicilioRepresentante.Size = New System.Drawing.Size(575, 20)
        Me.txtDomicilioRepresentante.TabIndex = 20
        '
        'txtRelacionPac
        '
        Me.txtRelacionPac.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtRelacionPac.Location = New System.Drawing.Point(374, 87)
        Me.txtRelacionPac.MaxLength = 50
        Me.txtRelacionPac.Name = "txtRelacionPac"
        Me.txtRelacionPac.Size = New System.Drawing.Size(298, 20)
        Me.txtRelacionPac.TabIndex = 19
        '
        'Label46
        '
        Me.Label46.AutoSize = True
        Me.Label46.Location = New System.Drawing.Point(240, 93)
        Me.Label46.Name = "Label46"
        Me.Label46.Size = New System.Drawing.Size(128, 13)
        Me.Label46.TabIndex = 18
        Me.Label46.Text = "Relación con el paciente:"
        '
        'op_CompromisoConciencia
        '
        Me.op_CompromisoConciencia.AutoSize = True
        Me.op_CompromisoConciencia.Location = New System.Drawing.Point(587, 23)
        Me.op_CompromisoConciencia.Name = "op_CompromisoConciencia"
        Me.op_CompromisoConciencia.Size = New System.Drawing.Size(153, 17)
        Me.op_CompromisoConciencia.TabIndex = 17
        Me.op_CompromisoConciencia.TabStop = True
        Me.op_CompromisoConciencia.Text = "Compromiso de Conciencia"
        Me.op_CompromisoConciencia.UseVisualStyleBackColor = True
        '
        'op_CapMentalReducida
        '
        Me.op_CapMentalReducida.AutoSize = True
        Me.op_CapMentalReducida.Location = New System.Drawing.Point(364, 25)
        Me.op_CapMentalReducida.Name = "op_CapMentalReducida"
        Me.op_CapMentalReducida.Size = New System.Drawing.Size(211, 17)
        Me.op_CapMentalReducida.TabIndex = 16
        Me.op_CapMentalReducida.TabStop = True
        Me.op_CapMentalReducida.Text = "Capacidad Mental o Cognitiva reducida"
        Me.op_CapMentalReducida.UseVisualStyleBackColor = True
        '
        'op_Menor18
        '
        Me.op_Menor18.AutoSize = True
        Me.op_Menor18.Location = New System.Drawing.Point(245, 25)
        Me.op_Menor18.Name = "op_Menor18"
        Me.op_Menor18.Size = New System.Drawing.Size(111, 17)
        Me.op_Menor18.TabIndex = 15
        Me.op_Menor18.TabStop = True
        Me.op_Menor18.Text = "Menor de 18 años"
        Me.op_Menor18.UseVisualStyleBackColor = True
        '
        'Label45
        '
        Me.Label45.AutoSize = True
        Me.Label45.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label45.Location = New System.Drawing.Point(4, 27)
        Me.Label45.Name = "Label45"
        Me.Label45.Size = New System.Drawing.Size(236, 13)
        Me.Label45.TabIndex = 14
        Me.Label45.Text = "Causa Requerimiento de Representante:"
        '
        'txt_rutRep
        '
        Me.txt_rutRep.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txt_rutRep.Location = New System.Drawing.Point(98, 87)
        Me.txt_rutRep.MaxLength = 10
        Me.txt_rutRep.Name = "txt_rutRep"
        Me.txt_rutRep.Size = New System.Drawing.Size(100, 20)
        Me.txt_rutRep.TabIndex = 7
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Location = New System.Drawing.Point(23, 94)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(24, 13)
        Me.Label44.TabIndex = 6
        Me.Label44.Text = "Rut"
        '
        'txt_apellMatRep
        '
        Me.txt_apellMatRep.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txt_apellMatRep.Location = New System.Drawing.Point(539, 60)
        Me.txt_apellMatRep.MaxLength = 50
        Me.txt_apellMatRep.Name = "txt_apellMatRep"
        Me.txt_apellMatRep.Size = New System.Drawing.Size(133, 20)
        Me.txt_apellMatRep.TabIndex = 5
        '
        'Label43
        '
        Me.Label43.AutoSize = True
        Me.Label43.Location = New System.Drawing.Point(465, 63)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(68, 13)
        Me.Label43.TabIndex = 4
        Me.Label43.Text = "Apellido Mat."
        '
        'txt_apellPatRep
        '
        Me.txt_apellPatRep.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txt_apellPatRep.Location = New System.Drawing.Point(312, 60)
        Me.txt_apellPatRep.MaxLength = 3276750
        Me.txt_apellPatRep.Name = "txt_apellPatRep"
        Me.txt_apellPatRep.Size = New System.Drawing.Size(147, 20)
        Me.txt_apellPatRep.TabIndex = 3
        '
        'Label42
        '
        Me.Label42.AutoSize = True
        Me.Label42.Location = New System.Drawing.Point(240, 63)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(66, 13)
        Me.Label42.TabIndex = 2
        Me.Label42.Text = "Apellido Pat."
        '
        'txt_nombreRep
        '
        Me.txt_nombreRep.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txt_nombreRep.Location = New System.Drawing.Point(97, 60)
        Me.txt_nombreRep.MaxLength = 60
        Me.txt_nombreRep.Name = "txt_nombreRep"
        Me.txt_nombreRep.Size = New System.Drawing.Size(133, 20)
        Me.txt_nombreRep.TabIndex = 1
        '
        'Label41
        '
        Me.Label41.AutoSize = True
        Me.Label41.Location = New System.Drawing.Point(23, 63)
        Me.Label41.Name = "Label41"
        Me.Label41.Size = New System.Drawing.Size(44, 13)
        Me.Label41.TabIndex = 0
        Me.Label41.Text = "Nombre"
        '
        'grb_IntervDesc
        '
        Me.grb_IntervDesc.Controls.Add(Me.txtCausaConsentimiento)
        Me.grb_IntervDesc.Controls.Add(Me.Label39)
        Me.grb_IntervDesc.Controls.Add(Me.txtDescComplem)
        Me.grb_IntervDesc.Controls.Add(Me.pibBuscarProc)
        Me.grb_IntervDesc.Controls.Add(Me.txtCodPrest_ConsInf)
        Me.grb_IntervDesc.Controls.Add(Me.txtDescProcedimiento)
        Me.grb_IntervDesc.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grb_IntervDesc.Location = New System.Drawing.Point(10, 348)
        Me.grb_IntervDesc.Name = "grb_IntervDesc"
        Me.grb_IntervDesc.Size = New System.Drawing.Size(744, 83)
        Me.grb_IntervDesc.TabIndex = 94
        Me.grb_IntervDesc.TabStop = False
        Me.grb_IntervDesc.Text = "Detalle Consentimiento Informado"
        '
        'txtCausaConsentimiento
        '
        Me.txtCausaConsentimiento.AutoCompleteCustomSource.AddRange(New String() {"Esto es una prueba", "esta es otra prueba"})
        Me.txtCausaConsentimiento.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.txtCausaConsentimiento.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.txtCausaConsentimiento.Location = New System.Drawing.Point(5, 16)
        Me.txtCausaConsentimiento.Multiline = True
        Me.txtCausaConsentimiento.Name = "txtCausaConsentimiento"
        Me.txtCausaConsentimiento.Size = New System.Drawing.Size(735, 58)
        Me.txtCausaConsentimiento.TabIndex = 61
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label39.Location = New System.Drawing.Point(6, 57)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(116, 13)
        Me.Label39.TabIndex = 60
        Me.Label39.Text = "Desc. Complementaria:"
        '
        'txtDescComplem
        '
        Me.txtDescComplem.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtDescComplem.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDescComplem.Location = New System.Drawing.Point(131, 54)
        Me.txtDescComplem.MaxLength = 200
        Me.txtDescComplem.Name = "txtDescComplem"
        Me.txtDescComplem.Size = New System.Drawing.Size(546, 20)
        Me.txtDescComplem.TabIndex = 59
        '
        'pibBuscarProc
        '
        Me.pibBuscarProc.AccessibleDescription = "&Grabar"
        Me.pibBuscarProc.AccessibleName = "&Grabar"
        Me.pibBuscarProc.BackColor = System.Drawing.Color.Transparent
        Me.pibBuscarProc.Image = CType(resources.GetObject("pibBuscarProc.Image"), System.Drawing.Image)
        Me.pibBuscarProc.Location = New System.Drawing.Point(692, 16)
        Me.pibBuscarProc.Name = "pibBuscarProc"
        Me.pibBuscarProc.Size = New System.Drawing.Size(32, 31)
        Me.pibBuscarProc.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pibBuscarProc.TabIndex = 57
        Me.pibBuscarProc.TabStop = False
        Me.pibBuscarProc.Tag = "&Grabar"
        '
        'txtCodPrest_ConsInf
        '
        Me.txtCodPrest_ConsInf.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCodPrest_ConsInf.Location = New System.Drawing.Point(686, 34)
        Me.txtCodPrest_ConsInf.MaxLength = 10
        Me.txtCodPrest_ConsInf.Name = "txtCodPrest_ConsInf"
        Me.txtCodPrest_ConsInf.Size = New System.Drawing.Size(47, 20)
        Me.txtCodPrest_ConsInf.TabIndex = 58
        Me.txtCodPrest_ConsInf.Visible = False
        '
        'txtDescProcedimiento
        '
        Me.txtDescProcedimiento.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtDescProcedimiento.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDescProcedimiento.Location = New System.Drawing.Point(6, 19)
        Me.txtDescProcedimiento.MaxLength = 200
        Me.txtDescProcedimiento.Multiline = True
        Me.txtDescProcedimiento.Name = "txtDescProcedimiento"
        Me.txtDescProcedimiento.ReadOnly = True
        Me.txtDescProcedimiento.Size = New System.Drawing.Size(674, 28)
        Me.txtDescProcedimiento.TabIndex = 5
        '
        'pnlSugerido
        '
        Me.pnlSugerido.Controls.Add(Me.dgvProcedimientoConsentimiento)
        Me.pnlSugerido.Controls.Add(Me.PictureBox5)
        Me.pnlSugerido.Location = New System.Drawing.Point(214, 440)
        Me.pnlSugerido.Name = "pnlSugerido"
        Me.pnlSugerido.Size = New System.Drawing.Size(540, 332)
        Me.pnlSugerido.TabIndex = 102
        Me.pnlSugerido.Visible = False
        '
        'dgvProcedimientoConsentimiento
        '
        Me.dgvProcedimientoConsentimiento.AllowUserToAddRows = False
        Me.dgvProcedimientoConsentimiento.AllowUserToDeleteRows = False
        Me.dgvProcedimientoConsentimiento.AllowUserToResizeColumns = False
        Me.dgvProcedimientoConsentimiento.AllowUserToResizeRows = False
        Me.dgvProcedimientoConsentimiento.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvProcedimientoConsentimiento.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvProcedimientoConsentimiento.BackgroundColor = System.Drawing.SystemColors.Menu
        Me.dgvProcedimientoConsentimiento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvProcedimientoConsentimiento.ColumnHeadersVisible = False
        Me.dgvProcedimientoConsentimiento.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.sugerencia})
        Me.dgvProcedimientoConsentimiento.Location = New System.Drawing.Point(3, 43)
        Me.dgvProcedimientoConsentimiento.MultiSelect = False
        Me.dgvProcedimientoConsentimiento.Name = "dgvProcedimientoConsentimiento"
        Me.dgvProcedimientoConsentimiento.ReadOnly = True
        Me.dgvProcedimientoConsentimiento.RowHeadersVisible = False
        Me.dgvProcedimientoConsentimiento.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgvProcedimientoConsentimiento.ShowCellErrors = False
        Me.dgvProcedimientoConsentimiento.ShowCellToolTips = False
        Me.dgvProcedimientoConsentimiento.ShowEditingIcon = False
        Me.dgvProcedimientoConsentimiento.ShowRowErrors = False
        Me.dgvProcedimientoConsentimiento.Size = New System.Drawing.Size(531, 273)
        Me.dgvProcedimientoConsentimiento.TabIndex = 21
        '
        'sugerencia
        '
        Me.sugerencia.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.sugerencia.HeaderText = "sugerencia"
        Me.sugerencia.Name = "sugerencia"
        Me.sugerencia.ReadOnly = True
        Me.sugerencia.Width = 528
        '
        'PictureBox5
        '
        Me.PictureBox5.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox5.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.tooltip1
        Me.PictureBox5.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox5.Name = "PictureBox5"
        Me.PictureBox5.Size = New System.Drawing.Size(540, 330)
        Me.PictureBox5.TabIndex = 20
        Me.PictureBox5.TabStop = False
        '
        'gbBotonera
        '
        Me.gbBotonera.Controls.Add(Me.Btn_ImprimirDato)
        Me.gbBotonera.Controls.Add(Me.btnGrabar)
        Me.gbBotonera.Controls.Add(Me.Cmd_Salir)
        Me.gbBotonera.Location = New System.Drawing.Point(762, 2)
        Me.gbBotonera.Name = "gbBotonera"
        Me.gbBotonera.Size = New System.Drawing.Size(109, 826)
        Me.gbBotonera.TabIndex = 103
        Me.gbBotonera.TabStop = False
        '
        'Btn_ImprimirDato
        '
        Me.Btn_ImprimirDato.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.PrinterSettings
        Me.Btn_ImprimirDato.Location = New System.Drawing.Point(6, 66)
        Me.Btn_ImprimirDato.Name = "Btn_ImprimirDato"
        Me.Btn_ImprimirDato.Size = New System.Drawing.Size(95, 42)
        Me.Btn_ImprimirDato.TabIndex = 106
        Me.Btn_ImprimirDato.Text = "Imprimir Último"
        Me.Btn_ImprimirDato.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_ImprimirDato.UseVisualStyleBackColor = True
        '
        'btnGrabar
        '
        Me.btnGrabar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Save
        Me.btnGrabar.Location = New System.Drawing.Point(6, 16)
        Me.btnGrabar.Name = "btnGrabar"
        Me.btnGrabar.Size = New System.Drawing.Size(96, 44)
        Me.btnGrabar.TabIndex = 105
        Me.btnGrabar.Text = "Grabar"
        Me.btnGrabar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnGrabar.UseVisualStyleBackColor = True
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.Location = New System.Drawing.Point(6, 778)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(96, 42)
        Me.Cmd_Salir.TabIndex = 104
        Me.Cmd_Salir.Text = "Cerrar"
        Me.Cmd_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Cmd_Salir.UseVisualStyleBackColor = True
        '
        'gbGrupoSanguineo
        '
        Me.gbGrupoSanguineo.Controls.Add(Me.rbSangreNegativa)
        Me.gbGrupoSanguineo.Controls.Add(Me.rbSangrePositiva)
        Me.gbGrupoSanguineo.Controls.Add(Me.lblGrupoSanguineo)
        Me.gbGrupoSanguineo.Controls.Add(Me.cmbGrupoSanguineo)
        Me.gbGrupoSanguineo.Location = New System.Drawing.Point(12, 2)
        Me.gbGrupoSanguineo.Name = "gbGrupoSanguineo"
        Me.gbGrupoSanguineo.Size = New System.Drawing.Size(306, 49)
        Me.gbGrupoSanguineo.TabIndex = 104
        Me.gbGrupoSanguineo.TabStop = False
        Me.gbGrupoSanguineo.Text = "Grupo Sanguineo"
        '
        'rbSangreNegativa
        '
        Me.rbSangreNegativa.AutoSize = True
        Me.rbSangreNegativa.Location = New System.Drawing.Point(274, 20)
        Me.rbSangreNegativa.Name = "rbSangreNegativa"
        Me.rbSangreNegativa.Size = New System.Drawing.Size(28, 17)
        Me.rbSangreNegativa.TabIndex = 107
        Me.rbSangreNegativa.TabStop = True
        Me.rbSangreNegativa.Tag = "1"
        Me.rbSangreNegativa.Text = "-"
        Me.rbSangreNegativa.UseVisualStyleBackColor = True
        '
        'rbSangrePositiva
        '
        Me.rbSangrePositiva.AutoSize = True
        Me.rbSangrePositiva.Location = New System.Drawing.Point(237, 20)
        Me.rbSangrePositiva.Name = "rbSangrePositiva"
        Me.rbSangrePositiva.Size = New System.Drawing.Size(31, 17)
        Me.rbSangrePositiva.TabIndex = 106
        Me.rbSangrePositiva.TabStop = True
        Me.rbSangrePositiva.Tag = "2"
        Me.rbSangrePositiva.Text = "+"
        Me.rbSangrePositiva.UseVisualStyleBackColor = True
        '
        'lblGrupoSanguineo
        '
        Me.lblGrupoSanguineo.AutoSize = True
        Me.lblGrupoSanguineo.Location = New System.Drawing.Point(9, 22)
        Me.lblGrupoSanguineo.Name = "lblGrupoSanguineo"
        Me.lblGrupoSanguineo.Size = New System.Drawing.Size(93, 13)
        Me.lblGrupoSanguineo.TabIndex = 105
        Me.lblGrupoSanguineo.Text = "Grupo Sanguineo:"
        '
        'cmbGrupoSanguineo
        '
        Me.cmbGrupoSanguineo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbGrupoSanguineo.FormattingEnabled = True
        Me.cmbGrupoSanguineo.Location = New System.Drawing.Point(109, 19)
        Me.cmbGrupoSanguineo.Name = "cmbGrupoSanguineo"
        Me.cmbGrupoSanguineo.Size = New System.Drawing.Size(121, 21)
        Me.cmbGrupoSanguineo.TabIndex = 105
        '
        'gbAnestesia
        '
        Me.gbAnestesia.Controls.Add(Me.cmbAnestesia)
        Me.gbAnestesia.Location = New System.Drawing.Point(12, 55)
        Me.gbAnestesia.Name = "gbAnestesia"
        Me.gbAnestesia.Size = New System.Drawing.Size(744, 53)
        Me.gbAnestesia.TabIndex = 105
        Me.gbAnestesia.TabStop = False
        Me.gbAnestesia.Text = "Anestesia"
        '
        'cmbAnestesia
        '
        Me.cmbAnestesia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbAnestesia.FormattingEnabled = True
        Me.cmbAnestesia.Location = New System.Drawing.Point(7, 19)
        Me.cmbAnestesia.Name = "cmbAnestesia"
        Me.cmbAnestesia.Size = New System.Drawing.Size(732, 21)
        Me.cmbAnestesia.TabIndex = 108
        '
        'gbCirujano
        '
        Me.gbCirujano.Controls.Add(Me.cmbCirujano)
        Me.gbCirujano.Location = New System.Drawing.Point(12, 114)
        Me.gbCirujano.Name = "gbCirujano"
        Me.gbCirujano.Size = New System.Drawing.Size(744, 53)
        Me.gbCirujano.TabIndex = 109
        Me.gbCirujano.TabStop = False
        Me.gbCirujano.Text = "Cirujano, Dr."
        '
        'cmbCirujano
        '
        Me.cmbCirujano.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCirujano.FormattingEnabled = True
        Me.cmbCirujano.Location = New System.Drawing.Point(6, 19)
        Me.cmbCirujano.Name = "cmbCirujano"
        Me.cmbCirujano.Size = New System.Drawing.Size(732, 21)
        Me.cmbCirujano.TabIndex = 108
        '
        'gbAyudante
        '
        Me.gbAyudante.Controls.Add(Me.cmbAyudante)
        Me.gbAyudante.Location = New System.Drawing.Point(12, 173)
        Me.gbAyudante.Name = "gbAyudante"
        Me.gbAyudante.Size = New System.Drawing.Size(744, 53)
        Me.gbAyudante.TabIndex = 110
        Me.gbAyudante.TabStop = False
        Me.gbAyudante.Text = "Ayudante, Dr"
        '
        'cmbAyudante
        '
        Me.cmbAyudante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbAyudante.FormattingEnabled = True
        Me.cmbAyudante.Location = New System.Drawing.Point(6, 19)
        Me.cmbAyudante.Name = "cmbAyudante"
        Me.cmbAyudante.Size = New System.Drawing.Size(732, 21)
        Me.cmbAyudante.TabIndex = 108
        '
        'gbOperacionARealizar
        '
        Me.gbOperacionARealizar.Controls.Add(Me.lblCodigoFonasa)
        Me.gbOperacionARealizar.Controls.Add(Me.txtPrestacionFonasa)
        Me.gbOperacionARealizar.Controls.Add(Me.txtCodigoFonasa)
        Me.gbOperacionARealizar.Location = New System.Drawing.Point(12, 232)
        Me.gbOperacionARealizar.Name = "gbOperacionARealizar"
        Me.gbOperacionARealizar.Size = New System.Drawing.Size(744, 49)
        Me.gbOperacionARealizar.TabIndex = 111
        Me.gbOperacionARealizar.TabStop = False
        '
        'lblCodigoFonasa
        '
        Me.lblCodigoFonasa.AutoSize = True
        Me.lblCodigoFonasa.Location = New System.Drawing.Point(9, 22)
        Me.lblCodigoFonasa.Name = "lblCodigoFonasa"
        Me.lblCodigoFonasa.Size = New System.Drawing.Size(81, 13)
        Me.lblCodigoFonasa.TabIndex = 2
        Me.lblCodigoFonasa.Text = "Código Fonasa:"
        '
        'txtPrestacionFonasa
        '
        Me.txtPrestacionFonasa.Enabled = False
        Me.txtPrestacionFonasa.Location = New System.Drawing.Point(202, 19)
        Me.txtPrestacionFonasa.Name = "txtPrestacionFonasa"
        Me.txtPrestacionFonasa.Size = New System.Drawing.Size(536, 20)
        Me.txtPrestacionFonasa.TabIndex = 1
        '
        'txtCodigoFonasa
        '
        Me.txtCodigoFonasa.Location = New System.Drawing.Point(97, 19)
        Me.txtCodigoFonasa.Name = "txtCodigoFonasa"
        Me.txtCodigoFonasa.Size = New System.Drawing.Size(100, 20)
        Me.txtCodigoFonasa.TabIndex = 0
        '
        'gbDiagnostico
        '
        Me.gbDiagnostico.Controls.Add(Me.cmbDiagnostico)
        Me.gbDiagnostico.Location = New System.Drawing.Point(12, 289)
        Me.gbDiagnostico.Name = "gbDiagnostico"
        Me.gbDiagnostico.Size = New System.Drawing.Size(744, 53)
        Me.gbDiagnostico.TabIndex = 111
        Me.gbDiagnostico.TabStop = False
        Me.gbDiagnostico.Text = "Diagnostico"
        '
        'cmbDiagnostico
        '
        Me.cmbDiagnostico.FormattingEnabled = True
        Me.cmbDiagnostico.Location = New System.Drawing.Point(6, 19)
        Me.cmbDiagnostico.Name = "cmbDiagnostico"
        Me.cmbDiagnostico.Size = New System.Drawing.Size(732, 21)
        Me.cmbDiagnostico.TabIndex = 108
        '
        'cbNoRegistraGrupoSanguineo
        '
        Me.cbNoRegistraGrupoSanguineo.AutoSize = True
        Me.cbNoRegistraGrupoSanguineo.Location = New System.Drawing.Point(324, 23)
        Me.cbNoRegistraGrupoSanguineo.Name = "cbNoRegistraGrupoSanguineo"
        Me.cbNoRegistraGrupoSanguineo.Size = New System.Drawing.Size(77, 17)
        Me.cbNoRegistraGrupoSanguineo.TabIndex = 112
        Me.cbNoRegistraGrupoSanguineo.Text = "No registra"
        Me.cbNoRegistraGrupoSanguineo.UseVisualStyleBackColor = True
        '
        'gbFechaSolicitudPabellon
        '
        Me.gbFechaSolicitudPabellon.Controls.Add(Me.dtpFechaSolicitud)
        Me.gbFechaSolicitudPabellon.Location = New System.Drawing.Point(425, 2)
        Me.gbFechaSolicitudPabellon.Name = "gbFechaSolicitudPabellon"
        Me.gbFechaSolicitudPabellon.Size = New System.Drawing.Size(331, 49)
        Me.gbFechaSolicitudPabellon.TabIndex = 113
        Me.gbFechaSolicitudPabellon.TabStop = False
        Me.gbFechaSolicitudPabellon.Text = "Fecha Solicitud Pabellon"
        '
        'dtpFechaSolicitud
        '
        Me.dtpFechaSolicitud.CustomFormat = "dd/MM/yyyy HH:mm"
        Me.dtpFechaSolicitud.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFechaSolicitud.Location = New System.Drawing.Point(6, 19)
        Me.dtpFechaSolicitud.Name = "dtpFechaSolicitud"
        Me.dtpFechaSolicitud.Size = New System.Drawing.Size(124, 20)
        Me.dtpFechaSolicitud.TabIndex = 0
        '
        'FRM_ConsentimientoInformado
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(892, 832)
        Me.Controls.Add(Me.gbFechaSolicitudPabellon)
        Me.Controls.Add(Me.cbNoRegistraGrupoSanguineo)
        Me.Controls.Add(Me.grb_Revocacion)
        Me.Controls.Add(Me.pnlSugerido)
        Me.Controls.Add(Me.gbDiagnostico)
        Me.Controls.Add(Me.gbAnestesia)
        Me.Controls.Add(Me.gbOperacionARealizar)
        Me.Controls.Add(Me.gbAyudante)
        Me.Controls.Add(Me.gbCirujano)
        Me.Controls.Add(Me.gbGrupoSanguineo)
        Me.Controls.Add(Me.gbBotonera)
        Me.Controls.Add(Me.grb_UrgVital)
        Me.Controls.Add(Me.grb_Consentimiento)
        Me.Controls.Add(Me.grb_Firma)
        Me.Controls.Add(Me.grb_Representante)
        Me.Controls.Add(Me.grb_IntervDesc)
        Me.Name = "FRM_ConsentimientoInformado"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Solicitud de Pabellon"
        Me.grb_UrgVital.ResumeLayout(False)
        Me.grb_UrgVital.PerformLayout()
        Me.grb_Consentimiento.ResumeLayout(False)
        Me.grb_Consentimiento.PerformLayout()
        Me.grb_Revocacion.ResumeLayout(False)
        Me.grb_Revocacion.PerformLayout()
        Me.grb_Firma.ResumeLayout(False)
        Me.grb_Firma.PerformLayout()
        Me.grb_Representante.ResumeLayout(False)
        Me.grb_Representante.PerformLayout()
        Me.grb_IntervDesc.ResumeLayout(False)
        Me.grb_IntervDesc.PerformLayout()
        CType(Me.pibBuscarProc, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlSugerido.ResumeLayout(False)
        CType(Me.dgvProcedimientoConsentimiento, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbBotonera.ResumeLayout(False)
        Me.gbGrupoSanguineo.ResumeLayout(False)
        Me.gbGrupoSanguineo.PerformLayout()
        Me.gbAnestesia.ResumeLayout(False)
        Me.gbCirujano.ResumeLayout(False)
        Me.gbAyudante.ResumeLayout(False)
        Me.gbOperacionARealizar.ResumeLayout(False)
        Me.gbOperacionARealizar.PerformLayout()
        Me.gbDiagnostico.ResumeLayout(False)
        Me.gbFechaSolicitudPabellon.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents grb_UrgVital As System.Windows.Forms.GroupBox
    Friend WithEvents chk_UrgVital As System.Windows.Forms.CheckBox
    Friend WithEvents txt_RutTestigoUrgVital As System.Windows.Forms.TextBox
    Friend WithEvents Label110 As System.Windows.Forms.Label
    Friend WithEvents txt_TestigoUrgVital As System.Windows.Forms.TextBox
    Friend WithEvents Label113 As System.Windows.Forms.Label
    Friend WithEvents grb_Consentimiento As System.Windows.Forms.GroupBox
    Friend WithEvents Label40 As System.Windows.Forms.Label
    Friend WithEvents Label38 As System.Windows.Forms.Label
    Friend WithEvents chk_RechazaConsentimiento As System.Windows.Forms.CheckBox
    Friend WithEvents chk_AceptaConsentimiento As System.Windows.Forms.CheckBox
    Friend WithEvents grb_Revocacion As System.Windows.Forms.GroupBox
    Friend WithEvents Label47 As System.Windows.Forms.Label
    Friend WithEvents Label107 As System.Windows.Forms.Label
    Friend WithEvents chk_RechazaRevocacion As System.Windows.Forms.CheckBox
    Friend WithEvents chk_AceptaRevocacion As System.Windows.Forms.CheckBox
    Friend WithEvents grb_Firma As System.Windows.Forms.GroupBox
    Friend WithEvents op_representante As System.Windows.Forms.RadioButton
    Friend WithEvents op_paciente As System.Windows.Forms.RadioButton
    Friend WithEvents grb_Representante As System.Windows.Forms.GroupBox
    Friend WithEvents txtRelacionPac As System.Windows.Forms.TextBox
    Friend WithEvents Label46 As System.Windows.Forms.Label
    Friend WithEvents op_CompromisoConciencia As System.Windows.Forms.RadioButton
    Friend WithEvents op_CapMentalReducida As System.Windows.Forms.RadioButton
    Friend WithEvents op_Menor18 As System.Windows.Forms.RadioButton
    Friend WithEvents Label45 As System.Windows.Forms.Label
    Friend WithEvents txt_rutRep As System.Windows.Forms.TextBox
    Friend WithEvents Label44 As System.Windows.Forms.Label
    Friend WithEvents txt_apellMatRep As System.Windows.Forms.TextBox
    Friend WithEvents Label43 As System.Windows.Forms.Label
    Friend WithEvents txt_apellPatRep As System.Windows.Forms.TextBox
    Friend WithEvents Label42 As System.Windows.Forms.Label
    Friend WithEvents txt_nombreRep As System.Windows.Forms.TextBox
    Friend WithEvents Label41 As System.Windows.Forms.Label
    Friend WithEvents grb_IntervDesc As System.Windows.Forms.GroupBox
    Friend WithEvents txtCausaConsentimiento As System.Windows.Forms.TextBox
    Friend WithEvents Label39 As System.Windows.Forms.Label
    Friend WithEvents txtDescComplem As System.Windows.Forms.TextBox
    Friend WithEvents pibBuscarProc As System.Windows.Forms.PictureBox
    Friend WithEvents txtCodPrest_ConsInf As System.Windows.Forms.TextBox
    Friend WithEvents txtDescProcedimiento As System.Windows.Forms.TextBox
    Friend WithEvents pnlSugerido As System.Windows.Forms.Panel
    Friend WithEvents dgvProcedimientoConsentimiento As System.Windows.Forms.DataGridView
    Friend WithEvents sugerencia As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PictureBox5 As System.Windows.Forms.PictureBox
    Friend WithEvents gbBotonera As System.Windows.Forms.GroupBox
    Friend WithEvents Cmd_Salir As System.Windows.Forms.Button
    Friend WithEvents btnGrabar As System.Windows.Forms.Button
    Friend WithEvents Btn_ImprimirDato As System.Windows.Forms.Button
    Friend WithEvents gbGrupoSanguineo As System.Windows.Forms.GroupBox
    Friend WithEvents rbSangreNegativa As System.Windows.Forms.RadioButton
    Friend WithEvents rbSangrePositiva As System.Windows.Forms.RadioButton
    Friend WithEvents lblGrupoSanguineo As System.Windows.Forms.Label
    Friend WithEvents cmbGrupoSanguineo As System.Windows.Forms.ComboBox
    Friend WithEvents gbAnestesia As System.Windows.Forms.GroupBox
    Friend WithEvents cmbAnestesia As System.Windows.Forms.ComboBox
    Friend WithEvents gbCirujano As System.Windows.Forms.GroupBox
    Friend WithEvents cmbCirujano As System.Windows.Forms.ComboBox
    Friend WithEvents gbAyudante As System.Windows.Forms.GroupBox
    Friend WithEvents cmbAyudante As System.Windows.Forms.ComboBox
    Friend WithEvents gbOperacionARealizar As System.Windows.Forms.GroupBox
    Friend WithEvents lblCodigoFonasa As System.Windows.Forms.Label
    Friend WithEvents txtPrestacionFonasa As System.Windows.Forms.TextBox
    Friend WithEvents txtCodigoFonasa As System.Windows.Forms.TextBox
    Friend WithEvents gbDiagnostico As System.Windows.Forms.GroupBox
    Friend WithEvents cmbDiagnostico As System.Windows.Forms.ComboBox
    Friend WithEvents txtDomicilioRepresentante As System.Windows.Forms.TextBox
    Friend WithEvents lblDomicilioRepresentante As System.Windows.Forms.Label
    Friend WithEvents cbNoRegistraGrupoSanguineo As System.Windows.Forms.CheckBox
    Friend WithEvents gbFechaSolicitudPabellon As System.Windows.Forms.GroupBox
    Friend WithEvents dtpFechaSolicitud As System.Windows.Forms.DateTimePicker
End Class
