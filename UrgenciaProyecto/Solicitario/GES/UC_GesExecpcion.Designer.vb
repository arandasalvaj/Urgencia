<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_GesExecpcion
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UC_GesExecpcion))
        Me.GroupBox65 = New System.Windows.Forms.GroupBox()
        Me.txtSubprobGesIPD = New System.Windows.Forms.TextBox()
        Me.Label97 = New System.Windows.Forms.Label()
        Me.cmbProblemaGesC = New System.Windows.Forms.ComboBox()
        Me.GroupBox43 = New System.Windows.Forms.GroupBox()
        Me.pnlResponsable = New System.Windows.Forms.Panel()
        Me.txtRutRExcep = New System.Windows.Forms.TextBox()
        Me.Label71 = New System.Windows.Forms.Label()
        Me.txtApeMRExcep = New System.Windows.Forms.TextBox()
        Me.Label72 = New System.Windows.Forms.Label()
        Me.txtApePRExcep = New System.Windows.Forms.TextBox()
        Me.Label74 = New System.Windows.Forms.Label()
        Me.txtNombreRExcep = New System.Windows.Forms.TextBox()
        Me.Label75 = New System.Windows.Forms.Label()
        Me.chkOtroResp = New System.Windows.Forms.CheckBox()
        Me.GroupBox38 = New System.Windows.Forms.GroupBox()
        Me.txtObservaGesExcep = New System.Windows.Forms.TextBox()
        Me.GroupBox39 = New System.Windows.Forms.GroupBox()
        Me.txtDiagGesExcep = New System.Windows.Forms.TextBox()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.GroupBox40 = New System.Windows.Forms.GroupBox()
        Me.pnlInasistencia = New System.Windows.Forms.Panel()
        Me.dtpFechaExcep = New System.Windows.Forms.DateTimePicker()
        Me.Label77 = New System.Windows.Forms.Label()
        Me.txtDiasExcep = New System.Windows.Forms.TextBox()
        Me.Label76 = New System.Windows.Forms.Label()
        Me.cmbCausalExc = New System.Windows.Forms.ComboBox()
        Me.pnlOtraCausal = New System.Windows.Forms.Panel()
        Me.txtOtraCausal = New System.Windows.Forms.TextBox()
        Me.Label80 = New System.Windows.Forms.Label()
        Me.pnlPrestacion = New System.Windows.Forms.Panel()
        Me.txtDesPrestExc = New System.Windows.Forms.TextBox()
        Me.Label79 = New System.Windows.Forms.Label()
        Me.txtCodPrestExc = New System.Windows.Forms.TextBox()
        Me.Label78 = New System.Windows.Forms.Label()
        Me.pibImprimirConsGes = New System.Windows.Forms.PictureBox()
        Me.pbDebug = New System.Windows.Forms.PictureBox()
        Me.BindingNavigator1 = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.iconos = New System.Windows.Forms.ImageList(Me.components)
        Me.GroupBox65.SuspendLayout
        Me.GroupBox43.SuspendLayout
        Me.pnlResponsable.SuspendLayout
        Me.GroupBox38.SuspendLayout
        Me.GroupBox39.SuspendLayout
        Me.TableLayoutPanel1.SuspendLayout
        Me.GroupBox40.SuspendLayout
        Me.pnlInasistencia.SuspendLayout
        Me.pnlOtraCausal.SuspendLayout
        Me.pnlPrestacion.SuspendLayout
        CType(Me.pibImprimirConsGes,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.pbDebug,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.BindingNavigator1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.BindingNavigator1.SuspendLayout
        CType(Me.BindingSource1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'GroupBox65
        '
        Me.GroupBox65.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox65.Controls.Add(Me.txtSubprobGesIPD)
        Me.GroupBox65.Controls.Add(Me.Label97)
        Me.GroupBox65.Controls.Add(Me.cmbProblemaGesC)
        Me.GroupBox65.Location = New System.Drawing.Point(3, 3)
        Me.GroupBox65.Name = "GroupBox65"
        Me.GroupBox65.Size = New System.Drawing.Size(733, 96)
        Me.GroupBox65.TabIndex = 106
        Me.GroupBox65.TabStop = false
        Me.GroupBox65.Text = "Problema de Salud GES:"
        '
        'txtSubprobGesIPD
        '
        Me.txtSubprobGesIPD.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.txtSubprobGesIPD.Location = New System.Drawing.Point(6, 65)
        Me.txtSubprobGesIPD.MaxLength = 100
        Me.txtSubprobGesIPD.Name = "txtSubprobGesIPD"
        Me.txtSubprobGesIPD.Size = New System.Drawing.Size(720, 20)
        Me.txtSubprobGesIPD.TabIndex = 67
        '
        'Label97
        '
        Me.Label97.AutoSize = true
        Me.Label97.ForeColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label97.Location = New System.Drawing.Point(5, 49)
        Me.Label97.Name = "Label97"
        Me.Label97.Size = New System.Drawing.Size(128, 13)
        Me.Label97.TabIndex = 66
        Me.Label97.Text = "Subgrupo o subproblema:"
        '
        'cmbProblemaGesC
        '
        Me.cmbProblemaGesC.AccessibleDescription = ""
        Me.cmbProblemaGesC.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.cmbProblemaGesC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProblemaGesC.FormattingEnabled = true
        Me.cmbProblemaGesC.Location = New System.Drawing.Point(6, 22)
        Me.cmbProblemaGesC.Name = "cmbProblemaGesC"
        Me.cmbProblemaGesC.Size = New System.Drawing.Size(720, 21)
        Me.cmbProblemaGesC.TabIndex = 65
        '
        'GroupBox43
        '
        Me.GroupBox43.Controls.Add(Me.pnlResponsable)
        Me.GroupBox43.Controls.Add(Me.chkOtroResp)
        Me.GroupBox43.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox43.Location = New System.Drawing.Point(3, 207)
        Me.GroupBox43.Name = "GroupBox43"
        Me.GroupBox43.Size = New System.Drawing.Size(727, 114)
        Me.GroupBox43.TabIndex = 110
        Me.GroupBox43.TabStop = false
        Me.GroupBox43.Text = "Datos del Responsable"
        '
        'pnlResponsable
        '
        Me.pnlResponsable.Controls.Add(Me.txtRutRExcep)
        Me.pnlResponsable.Controls.Add(Me.Label71)
        Me.pnlResponsable.Controls.Add(Me.txtApeMRExcep)
        Me.pnlResponsable.Controls.Add(Me.Label72)
        Me.pnlResponsable.Controls.Add(Me.txtApePRExcep)
        Me.pnlResponsable.Controls.Add(Me.Label74)
        Me.pnlResponsable.Controls.Add(Me.txtNombreRExcep)
        Me.pnlResponsable.Controls.Add(Me.Label75)
        Me.pnlResponsable.Enabled = false
        Me.pnlResponsable.Location = New System.Drawing.Point(10, 43)
        Me.pnlResponsable.Name = "pnlResponsable"
        Me.pnlResponsable.Size = New System.Drawing.Size(711, 67)
        Me.pnlResponsable.TabIndex = 3
        '
        'txtRutRExcep
        '
        Me.txtRutRExcep.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtRutRExcep.Location = New System.Drawing.Point(78, 34)
        Me.txtRutRExcep.MaxLength = 10
        Me.txtRutRExcep.Name = "txtRutRExcep"
        Me.txtRutRExcep.Size = New System.Drawing.Size(100, 20)
        Me.txtRutRExcep.TabIndex = 3
        '
        'Label71
        '
        Me.Label71.AutoSize = true
        Me.Label71.Location = New System.Drawing.Point(6, 40)
        Me.Label71.Name = "Label71"
        Me.Label71.Size = New System.Drawing.Size(24, 13)
        Me.Label71.TabIndex = 14
        Me.Label71.Text = "Rut"
        '
        'txtApeMRExcep
        '
        Me.txtApeMRExcep.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtApeMRExcep.Location = New System.Drawing.Point(519, 7)
        Me.txtApeMRExcep.MaxLength = 40
        Me.txtApeMRExcep.Name = "txtApeMRExcep"
        Me.txtApeMRExcep.Size = New System.Drawing.Size(133, 20)
        Me.txtApeMRExcep.TabIndex = 2
        '
        'Label72
        '
        Me.Label72.AutoSize = true
        Me.Label72.Location = New System.Drawing.Point(445, 10)
        Me.Label72.Name = "Label72"
        Me.Label72.Size = New System.Drawing.Size(68, 13)
        Me.Label72.TabIndex = 12
        Me.Label72.Text = "Apellido Mat."
        '
        'txtApePRExcep
        '
        Me.txtApePRExcep.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtApePRExcep.Location = New System.Drawing.Point(295, 7)
        Me.txtApePRExcep.MaxLength = 40
        Me.txtApePRExcep.Name = "txtApePRExcep"
        Me.txtApePRExcep.Size = New System.Drawing.Size(133, 20)
        Me.txtApePRExcep.TabIndex = 1
        '
        'Label74
        '
        Me.Label74.AutoSize = true
        Me.Label74.Location = New System.Drawing.Point(226, 10)
        Me.Label74.Name = "Label74"
        Me.Label74.Size = New System.Drawing.Size(66, 13)
        Me.Label74.TabIndex = 10
        Me.Label74.Text = "Apellido Pat."
        '
        'txtNombreRExcep
        '
        Me.txtNombreRExcep.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtNombreRExcep.Location = New System.Drawing.Point(77, 7)
        Me.txtNombreRExcep.MaxLength = 20
        Me.txtNombreRExcep.Name = "txtNombreRExcep"
        Me.txtNombreRExcep.Size = New System.Drawing.Size(133, 20)
        Me.txtNombreRExcep.TabIndex = 0
        '
        'Label75
        '
        Me.Label75.AutoSize = true
        Me.Label75.Location = New System.Drawing.Point(3, 10)
        Me.Label75.Name = "Label75"
        Me.Label75.Size = New System.Drawing.Size(44, 13)
        Me.Label75.TabIndex = 8
        Me.Label75.Text = "Nombre"
        '
        'chkOtroResp
        '
        Me.chkOtroResp.AutoSize = true
        Me.chkOtroResp.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.chkOtroResp.Location = New System.Drawing.Point(10, 20)
        Me.chkOtroResp.Name = "chkOtroResp"
        Me.chkOtroResp.Size = New System.Drawing.Size(321, 17)
        Me.chkOtroResp.TabIndex = 0
        Me.chkOtroResp.Text = "El responsable es una persona diferente al paciente"
        Me.chkOtroResp.UseVisualStyleBackColor = true
        '
        'GroupBox38
        '
        Me.GroupBox38.Controls.Add(Me.txtObservaGesExcep)
        Me.GroupBox38.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox38.Location = New System.Drawing.Point(3, 155)
        Me.GroupBox38.Name = "GroupBox38"
        Me.GroupBox38.Size = New System.Drawing.Size(727, 46)
        Me.GroupBox38.TabIndex = 109
        Me.GroupBox38.TabStop = false
        Me.GroupBox38.Text = "Observaciones (complementar causal)"
        '
        'txtObservaGesExcep
        '
        Me.txtObservaGesExcep.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtObservaGesExcep.Location = New System.Drawing.Point(3, 16)
        Me.txtObservaGesExcep.MaxLength = 500
        Me.txtObservaGesExcep.Multiline = true
        Me.txtObservaGesExcep.Name = "txtObservaGesExcep"
        Me.txtObservaGesExcep.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtObservaGesExcep.Size = New System.Drawing.Size(721, 27)
        Me.txtObservaGesExcep.TabIndex = 0
        '
        'GroupBox39
        '
        Me.GroupBox39.Controls.Add(Me.txtDiagGesExcep)
        Me.GroupBox39.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox39.Location = New System.Drawing.Point(3, 3)
        Me.GroupBox39.Name = "GroupBox39"
        Me.GroupBox39.Size = New System.Drawing.Size(727, 46)
        Me.GroupBox39.TabIndex = 107
        Me.GroupBox39.TabStop = false
        Me.GroupBox39.Text = "Diagnostico"
        '
        'txtDiagGesExcep
        '
        Me.txtDiagGesExcep.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtDiagGesExcep.Location = New System.Drawing.Point(3, 16)
        Me.txtDiagGesExcep.Multiline = true
        Me.txtDiagGesExcep.Name = "txtDiagGesExcep"
        Me.txtDiagGesExcep.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtDiagGesExcep.Size = New System.Drawing.Size(721, 27)
        Me.txtDiagGesExcep.TabIndex = 0
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100!))
        Me.TableLayoutPanel1.Controls.Add(Me.GroupBox39, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.GroupBox43, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.GroupBox40, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.GroupBox38, 0, 2)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(3, 105)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 5
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(733, 375)
        Me.TableLayoutPanel1.TabIndex = 111
        '
        'GroupBox40
        '
        Me.GroupBox40.Controls.Add(Me.pnlInasistencia)
        Me.GroupBox40.Controls.Add(Me.cmbCausalExc)
        Me.GroupBox40.Controls.Add(Me.pnlOtraCausal)
        Me.GroupBox40.Controls.Add(Me.pnlPrestacion)
        Me.GroupBox40.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox40.Location = New System.Drawing.Point(3, 55)
        Me.GroupBox40.Name = "GroupBox40"
        Me.GroupBox40.Size = New System.Drawing.Size(727, 94)
        Me.GroupBox40.TabIndex = 108
        Me.GroupBox40.TabStop = false
        Me.GroupBox40.Text = "Causal de Excepción"
        '
        'pnlInasistencia
        '
        Me.pnlInasistencia.Controls.Add(Me.dtpFechaExcep)
        Me.pnlInasistencia.Controls.Add(Me.Label77)
        Me.pnlInasistencia.Controls.Add(Me.txtDiasExcep)
        Me.pnlInasistencia.Controls.Add(Me.Label76)
        Me.pnlInasistencia.Location = New System.Drawing.Point(332, 16)
        Me.pnlInasistencia.Name = "pnlInasistencia"
        Me.pnlInasistencia.Size = New System.Drawing.Size(388, 58)
        Me.pnlInasistencia.TabIndex = 96
        Me.pnlInasistencia.Visible = false
        '
        'dtpFechaExcep
        '
        Me.dtpFechaExcep.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFechaExcep.Location = New System.Drawing.Point(140, 30)
        Me.dtpFechaExcep.Name = "dtpFechaExcep"
        Me.dtpFechaExcep.Size = New System.Drawing.Size(90, 20)
        Me.dtpFechaExcep.TabIndex = 19
        '
        'Label77
        '
        Me.Label77.AutoSize = true
        Me.Label77.Location = New System.Drawing.Point(19, 34)
        Me.Label77.Name = "Label77"
        Me.Label77.Size = New System.Drawing.Size(98, 13)
        Me.Label77.TabIndex = 18
        Me.Label77.Text = "Fecha inasistencia:"
        '
        'txtDiasExcep
        '
        Me.txtDiasExcep.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtDiasExcep.Location = New System.Drawing.Point(140, 7)
        Me.txtDiasExcep.MaxLength = 3
        Me.txtDiasExcep.Name = "txtDiasExcep"
        Me.txtDiasExcep.Size = New System.Drawing.Size(90, 20)
        Me.txtDiasExcep.TabIndex = 17
        '
        'Label76
        '
        Me.Label76.AutoSize = true
        Me.Label76.Location = New System.Drawing.Point(19, 10)
        Me.Label76.Name = "Label76"
        Me.Label76.Size = New System.Drawing.Size(106, 13)
        Me.Label76.TabIndex = 16
        Me.Label76.Text = "Días de inasistencia:"
        '
        'cmbCausalExc
        '
        Me.cmbCausalExc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCausalExc.FormattingEnabled = true
        Me.cmbCausalExc.Location = New System.Drawing.Point(6, 19)
        Me.cmbCausalExc.Name = "cmbCausalExc"
        Me.cmbCausalExc.Size = New System.Drawing.Size(310, 21)
        Me.cmbCausalExc.TabIndex = 0
        '
        'pnlOtraCausal
        '
        Me.pnlOtraCausal.Controls.Add(Me.txtOtraCausal)
        Me.pnlOtraCausal.Controls.Add(Me.Label80)
        Me.pnlOtraCausal.Location = New System.Drawing.Point(332, 16)
        Me.pnlOtraCausal.Name = "pnlOtraCausal"
        Me.pnlOtraCausal.Size = New System.Drawing.Size(389, 58)
        Me.pnlOtraCausal.TabIndex = 5
        Me.pnlOtraCausal.Visible = false
        '
        'txtOtraCausal
        '
        Me.txtOtraCausal.Location = New System.Drawing.Point(76, 6)
        Me.txtOtraCausal.MaxLength = 200
        Me.txtOtraCausal.Multiline = true
        Me.txtOtraCausal.Name = "txtOtraCausal"
        Me.txtOtraCausal.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtOtraCausal.Size = New System.Drawing.Size(305, 47)
        Me.txtOtraCausal.TabIndex = 21
        '
        'Label80
        '
        Me.Label80.AutoSize = true
        Me.Label80.Location = New System.Drawing.Point(8, 10)
        Me.Label80.Name = "Label80"
        Me.Label80.Size = New System.Drawing.Size(66, 13)
        Me.Label80.TabIndex = 20
        Me.Label80.Text = "Descripción:"
        '
        'pnlPrestacion
        '
        Me.pnlPrestacion.Controls.Add(Me.txtDesPrestExc)
        Me.pnlPrestacion.Controls.Add(Me.Label79)
        Me.pnlPrestacion.Controls.Add(Me.txtCodPrestExc)
        Me.pnlPrestacion.Controls.Add(Me.Label78)
        Me.pnlPrestacion.Location = New System.Drawing.Point(331, 16)
        Me.pnlPrestacion.Name = "pnlPrestacion"
        Me.pnlPrestacion.Size = New System.Drawing.Size(389, 58)
        Me.pnlPrestacion.TabIndex = 4
        Me.pnlPrestacion.Visible = false
        '
        'txtDesPrestExc
        '
        Me.txtDesPrestExc.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtDesPrestExc.Location = New System.Drawing.Point(78, 28)
        Me.txtDesPrestExc.MaxLength = 200
        Me.txtDesPrestExc.Name = "txtDesPrestExc"
        Me.txtDesPrestExc.Size = New System.Drawing.Size(308, 20)
        Me.txtDesPrestExc.TabIndex = 19
        '
        'Label79
        '
        Me.Label79.AutoSize = true
        Me.Label79.Location = New System.Drawing.Point(6, 34)
        Me.Label79.Name = "Label79"
        Me.Label79.Size = New System.Drawing.Size(66, 13)
        Me.Label79.TabIndex = 18
        Me.Label79.Text = "Descripción:"
        '
        'txtCodPrestExc
        '
        Me.txtCodPrestExc.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCodPrestExc.Location = New System.Drawing.Point(163, 4)
        Me.txtCodPrestExc.MaxLength = 10
        Me.txtCodPrestExc.Name = "txtCodPrestExc"
        Me.txtCodPrestExc.Size = New System.Drawing.Size(100, 20)
        Me.txtCodPrestExc.TabIndex = 17
        '
        'Label78
        '
        Me.Label78.AutoSize = true
        Me.Label78.Location = New System.Drawing.Point(6, 10)
        Me.Label78.Name = "Label78"
        Me.Label78.Size = New System.Drawing.Size(154, 13)
        Me.Label78.TabIndex = 16
        Me.Label78.Text = "Código Prestación Rechazada:"
        '
        'pibImprimirConsGes
        '
        Me.pibImprimirConsGes.AccessibleDescription = "&Imprimir"
        Me.pibImprimirConsGes.AccessibleName = "&Imprimir"
        Me.pibImprimirConsGes.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.pibImprimirConsGes.BackColor = System.Drawing.Color.Transparent
        Me.pibImprimirConsGes.Image = CType(resources.GetObject("pibImprimirConsGes.Image"),System.Drawing.Image)
        Me.pibImprimirConsGes.Location = New System.Drawing.Point(742, 15)
        Me.pibImprimirConsGes.Name = "pibImprimirConsGes"
        Me.pibImprimirConsGes.Size = New System.Drawing.Size(50, 50)
        Me.pibImprimirConsGes.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pibImprimirConsGes.TabIndex = 112
        Me.pibImprimirConsGes.TabStop = false
        '
        'pbDebug
        '
        Me.pbDebug.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.pbDebug.Location = New System.Drawing.Point(774, 493)
        Me.pbDebug.Name = "pbDebug"
        Me.pbDebug.Size = New System.Drawing.Size(21, 24)
        Me.pbDebug.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbDebug.TabIndex = 154
        Me.pbDebug.TabStop = false
        Me.pbDebug.Visible = false
        '
        'BindingNavigator1
        '
        Me.BindingNavigator1.AddNewItem = Nothing
        Me.BindingNavigator1.CountItem = Me.BindingNavigatorCountItem
        Me.BindingNavigator1.DeleteItem = Nothing
        Me.BindingNavigator1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BindingNavigator1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2})
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 495)
        Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
        Me.BindingNavigator1.Size = New System.Drawing.Size(795, 25)
        Me.BindingNavigator1.TabIndex = 153
        Me.BindingNavigator1.Text = "BindingNavigator1"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(37, 22)
        Me.BindingNavigatorCountItem.Text = "de {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"),System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"),System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.AutoSize = false
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"),System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"),System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'BindingSource1
        '
        '
        'iconos
        '
        Me.iconos.ImageStream = CType(resources.GetObject("iconos.ImageStream"),System.Windows.Forms.ImageListStreamer)
        Me.iconos.TransparentColor = System.Drawing.Color.Transparent
        Me.iconos.Images.SetKeyName(0, "debug_ok")
        Me.iconos.Images.SetKeyName(1, "debug_no_ok")
        Me.iconos.Images.SetKeyName(2, "borrar_off")
        Me.iconos.Images.SetKeyName(3, "borrar_on")
        Me.iconos.Images.SetKeyName(4, "eliminar_off")
        Me.iconos.Images.SetKeyName(5, "eliminar_on")
        Me.iconos.Images.SetKeyName(6, "grabar_off")
        Me.iconos.Images.SetKeyName(7, "grabar_on")
        Me.iconos.Images.SetKeyName(8, "imprimir_off")
        Me.iconos.Images.SetKeyName(9, "imprimir_on")
        Me.iconos.Images.SetKeyName(10, "retroceso_off")
        Me.iconos.Images.SetKeyName(11, "retroceso_on")
        Me.iconos.Images.SetKeyName(12, "more_info_off")
        Me.iconos.Images.SetKeyName(13, "more_info_on")
        '
        'UC_GesExecpcion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pbDebug)
        Me.Controls.Add(Me.BindingNavigator1)
        Me.Controls.Add(Me.pibImprimirConsGes)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.GroupBox65)
        Me.Name = "UC_GesExecpcion"
        Me.Size = New System.Drawing.Size(795, 520)
        Me.GroupBox65.ResumeLayout(false)
        Me.GroupBox65.PerformLayout
        Me.GroupBox43.ResumeLayout(false)
        Me.GroupBox43.PerformLayout
        Me.pnlResponsable.ResumeLayout(false)
        Me.pnlResponsable.PerformLayout
        Me.GroupBox38.ResumeLayout(false)
        Me.GroupBox38.PerformLayout
        Me.GroupBox39.ResumeLayout(false)
        Me.GroupBox39.PerformLayout
        Me.TableLayoutPanel1.ResumeLayout(false)
        Me.GroupBox40.ResumeLayout(false)
        Me.pnlInasistencia.ResumeLayout(false)
        Me.pnlInasistencia.PerformLayout
        Me.pnlOtraCausal.ResumeLayout(false)
        Me.pnlOtraCausal.PerformLayout
        Me.pnlPrestacion.ResumeLayout(false)
        Me.pnlPrestacion.PerformLayout
        CType(Me.pibImprimirConsGes,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.pbDebug,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.BindingNavigator1,System.ComponentModel.ISupportInitialize).EndInit
        Me.BindingNavigator1.ResumeLayout(false)
        Me.BindingNavigator1.PerformLayout
        CType(Me.BindingSource1,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub
    Friend WithEvents GroupBox65 As System.Windows.Forms.GroupBox
    Friend WithEvents txtSubprobGesIPD As System.Windows.Forms.TextBox
    Friend WithEvents Label97 As System.Windows.Forms.Label
    Friend WithEvents cmbProblemaGesC As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox43 As System.Windows.Forms.GroupBox
    Friend WithEvents pnlResponsable As System.Windows.Forms.Panel
    Friend WithEvents txtRutRExcep As System.Windows.Forms.TextBox
    Friend WithEvents Label71 As System.Windows.Forms.Label
    Friend WithEvents txtApeMRExcep As System.Windows.Forms.TextBox
    Friend WithEvents Label72 As System.Windows.Forms.Label
    Friend WithEvents txtApePRExcep As System.Windows.Forms.TextBox
    Friend WithEvents Label74 As System.Windows.Forms.Label
    Friend WithEvents txtNombreRExcep As System.Windows.Forms.TextBox
    Friend WithEvents Label75 As System.Windows.Forms.Label
    Friend WithEvents chkOtroResp As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox38 As System.Windows.Forms.GroupBox
    Friend WithEvents txtObservaGesExcep As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox39 As System.Windows.Forms.GroupBox
    Friend WithEvents txtDiagGesExcep As System.Windows.Forms.TextBox
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents GroupBox40 As System.Windows.Forms.GroupBox
    Friend WithEvents pnlInasistencia As System.Windows.Forms.Panel
    Friend WithEvents dtpFechaExcep As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label77 As System.Windows.Forms.Label
    Friend WithEvents txtDiasExcep As System.Windows.Forms.TextBox
    Friend WithEvents Label76 As System.Windows.Forms.Label
    Friend WithEvents cmbCausalExc As System.Windows.Forms.ComboBox
    Friend WithEvents pnlOtraCausal As System.Windows.Forms.Panel
    Friend WithEvents txtOtraCausal As System.Windows.Forms.TextBox
    Friend WithEvents Label80 As System.Windows.Forms.Label
    Friend WithEvents pnlPrestacion As System.Windows.Forms.Panel
    Friend WithEvents txtDesPrestExc As System.Windows.Forms.TextBox
    Friend WithEvents Label79 As System.Windows.Forms.Label
    Friend WithEvents txtCodPrestExc As System.Windows.Forms.TextBox
    Friend WithEvents Label78 As System.Windows.Forms.Label
    Friend WithEvents pibImprimirConsGes As System.Windows.Forms.PictureBox
    Friend WithEvents pbDebug As System.Windows.Forms.PictureBox
    Friend WithEvents BindingNavigator1 As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents iconos As System.Windows.Forms.ImageList

End Class
