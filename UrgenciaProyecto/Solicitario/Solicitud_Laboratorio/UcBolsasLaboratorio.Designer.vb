<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcBolsasLaboratorio
    Inherits System.Windows.Forms.UserControl

    'UserControl reemplaza a Dispose para limpiar la lista de componentes.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UcBolsasLaboratorio))
        Me.nudVolumen = New System.Windows.Forms.NumericUpDown()
        Me.dtpFechaSolicitada = New System.Windows.Forms.DateTimePicker()
        Me.cbUnidadMedida = New System.Windows.Forms.ComboBox()
        Me.btnAgregarRegistro = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lblIde = New System.Windows.Forms.Label()
        Me.lblFecha = New System.Windows.Forms.Label()
        Me.lblNombreMedico = New System.Windows.Forms.Label()
        Me.lblTituloMedico = New System.Windows.Forms.Label()
        Me.lbTitulolIde = New System.Windows.Forms.Label()
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.lblTituloFecha = New System.Windows.Forms.Label()
        Me.gbAgregarBolsa = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbTratamiento = New System.Windows.Forms.ComboBox()
        Me.lblComponente = New System.Windows.Forms.Label()
        Me.cbComponente = New System.Windows.Forms.ComboBox()
        Me.lblFechaSolicitada = New System.Windows.Forms.Label()
        Me.lblUnidadMedida = New System.Windows.Forms.Label()
        Me.lblVolumen = New System.Windows.Forms.Label()
        Me.gbSolicitudActual = New System.Windows.Forms.GroupBox()
        Me.dgvBolsas = New System.Windows.Forms.DataGridView()
        Me.dgvBolsasCVolumen = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvBolsasCTratamientoId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvBolsasCTratamiento = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvBolsasCUnidadMedida = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvBolsasCComponente = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvBolsasCFechaSolicitada = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvBolsasCIdUnidadMedida = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvBolsasCComponenteId = New System.Windows.Forms.DataGridViewTextBoxColumn()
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
        Me.pib_grabarSolPabellon = New System.Windows.Forms.PictureBox()
        Me.pib_imprimirComprobanteExLabor = New System.Windows.Forms.PictureBox()
        Me.gbMenu = New System.Windows.Forms.GroupBox()
        Me.pbDebug = New System.Windows.Forms.PictureBox()
        Me.gbPrioridad = New System.Windows.Forms.GroupBox()
        Me.cmbPrioridad = New System.Windows.Forms.ComboBox()
        Me.gbConsentimiento = New System.Windows.Forms.GroupBox()
        Me.rbConsentimientoNo = New System.Windows.Forms.RadioButton()
        Me.rbConsentimientoSi = New System.Windows.Forms.RadioButton()
        CType(Me.nudVolumen, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbAgregarBolsa.SuspendLayout()
        Me.gbSolicitudActual.SuspendLayout()
        CType(Me.dgvBolsas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNavigator1.SuspendLayout()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_imprimirComprobanteExLabor, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbMenu.SuspendLayout()
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbPrioridad.SuspendLayout()
        Me.gbConsentimiento.SuspendLayout()
        Me.SuspendLayout()
        '
        'nudVolumen
        '
        Me.nudVolumen.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.nudVolumen.DecimalPlaces = 2
        Me.nudVolumen.Location = New System.Drawing.Point(12, 43)
        Me.nudVolumen.Name = "nudVolumen"
        Me.nudVolumen.Size = New System.Drawing.Size(71, 20)
        Me.nudVolumen.TabIndex = 1
        '
        'dtpFechaSolicitada
        '
        Me.dtpFechaSolicitada.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtpFechaSolicitada.CustomFormat = "dd/MM/yyyy HH:mm"
        Me.dtpFechaSolicitada.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFechaSolicitada.Location = New System.Drawing.Point(408, 42)
        Me.dtpFechaSolicitada.Name = "dtpFechaSolicitada"
        Me.dtpFechaSolicitada.Size = New System.Drawing.Size(131, 20)
        Me.dtpFechaSolicitada.TabIndex = 2
        '
        'cbUnidadMedida
        '
        Me.cbUnidadMedida.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.cbUnidadMedida.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbUnidadMedida.FormattingEnabled = True
        Me.cbUnidadMedida.Location = New System.Drawing.Point(89, 42)
        Me.cbUnidadMedida.Name = "cbUnidadMedida"
        Me.cbUnidadMedida.Size = New System.Drawing.Size(80, 21)
        Me.cbUnidadMedida.TabIndex = 3
        '
        'btnAgregarRegistro
        '
        Me.btnAgregarRegistro.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAgregarRegistro.Location = New System.Drawing.Point(545, 39)
        Me.btnAgregarRegistro.Name = "btnAgregarRegistro"
        Me.btnAgregarRegistro.Size = New System.Drawing.Size(75, 23)
        Me.btnAgregarRegistro.TabIndex = 4
        Me.btnAgregarRegistro.Text = "Agregar"
        Me.btnAgregarRegistro.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(9, 11)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(47, 40)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 163
        Me.PictureBox1.TabStop = False
        '
        'lblIde
        '
        Me.lblIde.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblIde.AutoSize = True
        Me.lblIde.Location = New System.Drawing.Point(622, 38)
        Me.lblIde.Name = "lblIde"
        Me.lblIde.Size = New System.Drawing.Size(32, 13)
        Me.lblIde.TabIndex = 162
        Me.lblIde.Text = "lblIde"
        '
        'lblFecha
        '
        Me.lblFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Location = New System.Drawing.Point(436, 38)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(47, 13)
        Me.lblFecha.TabIndex = 161
        Me.lblFecha.Text = "lblFecha"
        '
        'lblNombreMedico
        '
        Me.lblNombreMedico.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNombreMedico.AutoSize = True
        Me.lblNombreMedico.Location = New System.Drawing.Point(436, 18)
        Me.lblNombreMedico.Name = "lblNombreMedico"
        Me.lblNombreMedico.Size = New System.Drawing.Size(52, 13)
        Me.lblNombreMedico.TabIndex = 160
        Me.lblNombreMedico.Text = "lblMedico"
        '
        'lblTituloMedico
        '
        Me.lblTituloMedico.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTituloMedico.AutoSize = True
        Me.lblTituloMedico.Location = New System.Drawing.Point(385, 18)
        Me.lblTituloMedico.Name = "lblTituloMedico"
        Me.lblTituloMedico.Size = New System.Drawing.Size(45, 13)
        Me.lblTituloMedico.TabIndex = 159
        Me.lblTituloMedico.Text = "Medico:"
        '
        'lbTitulolIde
        '
        Me.lbTitulolIde.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbTitulolIde.AutoSize = True
        Me.lbTitulolIde.Location = New System.Drawing.Point(548, 38)
        Me.lbTitulolIde.Name = "lbTitulolIde"
        Me.lbTitulolIde.Size = New System.Drawing.Size(68, 13)
        Me.lbTitulolIde.TabIndex = 157
        Me.lbTitulolIde.Text = "Identificador:"
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitulo.Location = New System.Drawing.Point(59, 26)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(198, 25)
        Me.lblTitulo.TabIndex = 156
        Me.lblTitulo.Text = "Bolsas de Sangre"
        '
        'lblTituloFecha
        '
        Me.lblTituloFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTituloFecha.AutoSize = True
        Me.lblTituloFecha.Location = New System.Drawing.Point(385, 38)
        Me.lblTituloFecha.Name = "lblTituloFecha"
        Me.lblTituloFecha.Size = New System.Drawing.Size(40, 13)
        Me.lblTituloFecha.TabIndex = 158
        Me.lblTituloFecha.Text = "Fecha:"
        '
        'gbAgregarBolsa
        '
        Me.gbAgregarBolsa.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbAgregarBolsa.Controls.Add(Me.Label1)
        Me.gbAgregarBolsa.Controls.Add(Me.cmbTratamiento)
        Me.gbAgregarBolsa.Controls.Add(Me.lblComponente)
        Me.gbAgregarBolsa.Controls.Add(Me.cbComponente)
        Me.gbAgregarBolsa.Controls.Add(Me.lblFechaSolicitada)
        Me.gbAgregarBolsa.Controls.Add(Me.lblUnidadMedida)
        Me.gbAgregarBolsa.Controls.Add(Me.lblVolumen)
        Me.gbAgregarBolsa.Controls.Add(Me.nudVolumen)
        Me.gbAgregarBolsa.Controls.Add(Me.cbUnidadMedida)
        Me.gbAgregarBolsa.Controls.Add(Me.dtpFechaSolicitada)
        Me.gbAgregarBolsa.Controls.Add(Me.btnAgregarRegistro)
        Me.gbAgregarBolsa.Location = New System.Drawing.Point(3, 112)
        Me.gbAgregarBolsa.Name = "gbAgregarBolsa"
        Me.gbAgregarBolsa.Size = New System.Drawing.Size(626, 70)
        Me.gbAgregarBolsa.TabIndex = 165
        Me.gbAgregarBolsa.TabStop = False
        Me.gbAgregarBolsa.Text = "Solicitud Bolsa"
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.Location = New System.Drawing.Point(315, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(87, 20)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Tratamiento"
        '
        'cmbTratamiento
        '
        Me.cmbTratamiento.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbTratamiento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTratamiento.FormattingEnabled = True
        Me.cmbTratamiento.Location = New System.Drawing.Point(315, 42)
        Me.cmbTratamiento.Name = "cmbTratamiento"
        Me.cmbTratamiento.Size = New System.Drawing.Size(87, 21)
        Me.cmbTratamiento.TabIndex = 0
        '
        'lblComponente
        '
        Me.lblComponente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblComponente.Location = New System.Drawing.Point(175, 21)
        Me.lblComponente.Name = "lblComponente"
        Me.lblComponente.Size = New System.Drawing.Size(134, 20)
        Me.lblComponente.TabIndex = 9
        Me.lblComponente.Text = "Componente"
        '
        'cbComponente
        '
        Me.cbComponente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbComponente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbComponente.FormattingEnabled = True
        Me.cbComponente.Location = New System.Drawing.Point(175, 42)
        Me.cbComponente.Name = "cbComponente"
        Me.cbComponente.Size = New System.Drawing.Size(134, 21)
        Me.cbComponente.TabIndex = 8
        '
        'lblFechaSolicitada
        '
        Me.lblFechaSolicitada.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblFechaSolicitada.Location = New System.Drawing.Point(408, 21)
        Me.lblFechaSolicitada.Name = "lblFechaSolicitada"
        Me.lblFechaSolicitada.Size = New System.Drawing.Size(131, 20)
        Me.lblFechaSolicitada.TabIndex = 7
        Me.lblFechaSolicitada.Text = "Fecha de Uso"
        '
        'lblUnidadMedida
        '
        Me.lblUnidadMedida.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblUnidadMedida.Location = New System.Drawing.Point(86, 15)
        Me.lblUnidadMedida.Name = "lblUnidadMedida"
        Me.lblUnidadMedida.Size = New System.Drawing.Size(80, 24)
        Me.lblUnidadMedida.TabIndex = 6
        Me.lblUnidadMedida.Text = "Unidad de" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Medida"
        '
        'lblVolumen
        '
        Me.lblVolumen.Location = New System.Drawing.Point(12, 20)
        Me.lblVolumen.Name = "lblVolumen"
        Me.lblVolumen.Size = New System.Drawing.Size(120, 20)
        Me.lblVolumen.TabIndex = 5
        Me.lblVolumen.Text = "Volumen"
        '
        'gbSolicitudActual
        '
        Me.gbSolicitudActual.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbSolicitudActual.Controls.Add(Me.dgvBolsas)
        Me.gbSolicitudActual.Location = New System.Drawing.Point(3, 188)
        Me.gbSolicitudActual.Name = "gbSolicitudActual"
        Me.gbSolicitudActual.Size = New System.Drawing.Size(626, 196)
        Me.gbSolicitudActual.TabIndex = 166
        Me.gbSolicitudActual.TabStop = False
        Me.gbSolicitudActual.Text = "Bolsas Solicitadas"
        '
        'dgvBolsas
        '
        Me.dgvBolsas.AllowUserToAddRows = False
        Me.dgvBolsas.AllowUserToDeleteRows = False
        Me.dgvBolsas.AllowUserToResizeColumns = False
        Me.dgvBolsas.AllowUserToResizeRows = False
        Me.dgvBolsas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBolsas.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvBolsasCVolumen, Me.dgvBolsasCTratamientoId, Me.dgvBolsasCTratamiento, Me.dgvBolsasCUnidadMedida, Me.dgvBolsasCComponente, Me.dgvBolsasCFechaSolicitada, Me.dgvBolsasCIdUnidadMedida, Me.dgvBolsasCComponenteId})
        Me.dgvBolsas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvBolsas.Location = New System.Drawing.Point(3, 16)
        Me.dgvBolsas.Name = "dgvBolsas"
        Me.dgvBolsas.ReadOnly = True
        Me.dgvBolsas.Size = New System.Drawing.Size(620, 177)
        Me.dgvBolsas.TabIndex = 164
        '
        'dgvBolsasCVolumen
        '
        Me.dgvBolsasCVolumen.HeaderText = "Volumen"
        Me.dgvBolsasCVolumen.Name = "dgvBolsasCVolumen"
        Me.dgvBolsasCVolumen.ReadOnly = True
        Me.dgvBolsasCVolumen.Width = 120
        '
        'dgvBolsasCTratamientoId
        '
        Me.dgvBolsasCTratamientoId.HeaderText = "Id Tratamiento"
        Me.dgvBolsasCTratamientoId.Name = "dgvBolsasCTratamientoId"
        Me.dgvBolsasCTratamientoId.ReadOnly = True
        Me.dgvBolsasCTratamientoId.Visible = False
        '
        'dgvBolsasCTratamiento
        '
        Me.dgvBolsasCTratamiento.HeaderText = "Tratamiento"
        Me.dgvBolsasCTratamiento.Name = "dgvBolsasCTratamiento"
        Me.dgvBolsasCTratamiento.ReadOnly = True
        '
        'dgvBolsasCUnidadMedida
        '
        Me.dgvBolsasCUnidadMedida.HeaderText = "Unidad de Medida"
        Me.dgvBolsasCUnidadMedida.Name = "dgvBolsasCUnidadMedida"
        Me.dgvBolsasCUnidadMedida.ReadOnly = True
        '
        'dgvBolsasCComponente
        '
        Me.dgvBolsasCComponente.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.dgvBolsasCComponente.HeaderText = "Componente"
        Me.dgvBolsasCComponente.Name = "dgvBolsasCComponente"
        Me.dgvBolsasCComponente.ReadOnly = True
        '
        'dgvBolsasCFechaSolicitada
        '
        Me.dgvBolsasCFechaSolicitada.HeaderText = "FechaSolicitada"
        Me.dgvBolsasCFechaSolicitada.Name = "dgvBolsasCFechaSolicitada"
        Me.dgvBolsasCFechaSolicitada.ReadOnly = True
        Me.dgvBolsasCFechaSolicitada.Width = 130
        '
        'dgvBolsasCIdUnidadMedida
        '
        Me.dgvBolsasCIdUnidadMedida.HeaderText = "U Medida"
        Me.dgvBolsasCIdUnidadMedida.Name = "dgvBolsasCIdUnidadMedida"
        Me.dgvBolsasCIdUnidadMedida.ReadOnly = True
        Me.dgvBolsasCIdUnidadMedida.Visible = False
        '
        'dgvBolsasCComponenteId
        '
        Me.dgvBolsasCComponenteId.HeaderText = "Id componente"
        Me.dgvBolsasCComponenteId.Name = "dgvBolsasCComponenteId"
        Me.dgvBolsasCComponenteId.ReadOnly = True
        Me.dgvBolsasCComponenteId.Visible = False
        '
        'BindingNavigator1
        '
        Me.BindingNavigator1.AddNewItem = Nothing
        Me.BindingNavigator1.CountItem = Me.BindingNavigatorCountItem
        Me.BindingNavigator1.DeleteItem = Nothing
        Me.BindingNavigator1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BindingNavigator1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2})
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 424)
        Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
        Me.BindingNavigator1.Size = New System.Drawing.Size(706, 25)
        Me.BindingNavigator1.TabIndex = 167
        Me.BindingNavigator1.Text = "BindingNavigator1"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(35, 22)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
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
        Me.BindingNavigatorPositionItem.AutoSize = False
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
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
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
        Me.iconos.ImageStream = CType(resources.GetObject("iconos.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
        'pib_grabarSolPabellon
        '
        Me.pib_grabarSolPabellon.AccessibleDescription = "&Grabar"
        Me.pib_grabarSolPabellon.AccessibleName = "&Grabar"
        Me.pib_grabarSolPabellon.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_grabarSolPabellon.BackColor = System.Drawing.Color.Transparent
        Me.pib_grabarSolPabellon.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pib_grabarSolPabellon.Image = CType(resources.GetObject("pib_grabarSolPabellon.Image"), System.Drawing.Image)
        Me.pib_grabarSolPabellon.Location = New System.Drawing.Point(6, 13)
        Me.pib_grabarSolPabellon.Name = "pib_grabarSolPabellon"
        Me.pib_grabarSolPabellon.Size = New System.Drawing.Size(50, 50)
        Me.pib_grabarSolPabellon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pib_grabarSolPabellon.TabIndex = 87
        Me.pib_grabarSolPabellon.TabStop = False
        Me.pib_grabarSolPabellon.Tag = "&Grabar"
        '
        'pib_imprimirComprobanteExLabor
        '
        Me.pib_imprimirComprobanteExLabor.AccessibleDescription = "&Imprimir"
        Me.pib_imprimirComprobanteExLabor.AccessibleName = "&Imprimir"
        Me.pib_imprimirComprobanteExLabor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_imprimirComprobanteExLabor.BackColor = System.Drawing.Color.Transparent
        Me.pib_imprimirComprobanteExLabor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pib_imprimirComprobanteExLabor.Image = CType(resources.GetObject("pib_imprimirComprobanteExLabor.Image"), System.Drawing.Image)
        Me.pib_imprimirComprobanteExLabor.Location = New System.Drawing.Point(6, 69)
        Me.pib_imprimirComprobanteExLabor.Name = "pib_imprimirComprobanteExLabor"
        Me.pib_imprimirComprobanteExLabor.Size = New System.Drawing.Size(50, 50)
        Me.pib_imprimirComprobanteExLabor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pib_imprimirComprobanteExLabor.TabIndex = 86
        Me.pib_imprimirComprobanteExLabor.TabStop = False
        Me.pib_imprimirComprobanteExLabor.Visible = False
        '
        'gbMenu
        '
        Me.gbMenu.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbMenu.Controls.Add(Me.pib_grabarSolPabellon)
        Me.gbMenu.Controls.Add(Me.pib_imprimirComprobanteExLabor)
        Me.gbMenu.Location = New System.Drawing.Point(635, 57)
        Me.gbMenu.Name = "gbMenu"
        Me.gbMenu.Size = New System.Drawing.Size(62, 327)
        Me.gbMenu.TabIndex = 168
        Me.gbMenu.TabStop = False
        '
        'pbDebug
        '
        Me.pbDebug.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pbDebug.Location = New System.Drawing.Point(682, 425)
        Me.pbDebug.Name = "pbDebug"
        Me.pbDebug.Size = New System.Drawing.Size(21, 24)
        Me.pbDebug.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbDebug.TabIndex = 147
        Me.pbDebug.TabStop = False
        Me.pbDebug.Visible = False
        '
        'gbPrioridad
        '
        Me.gbPrioridad.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbPrioridad.Controls.Add(Me.cmbPrioridad)
        Me.gbPrioridad.Location = New System.Drawing.Point(3, 62)
        Me.gbPrioridad.Name = "gbPrioridad"
        Me.gbPrioridad.Size = New System.Drawing.Size(498, 44)
        Me.gbPrioridad.TabIndex = 169
        Me.gbPrioridad.TabStop = False
        Me.gbPrioridad.Text = "Prioridad"
        '
        'cmbPrioridad
        '
        Me.cmbPrioridad.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbPrioridad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPrioridad.FormattingEnabled = True
        Me.cmbPrioridad.Location = New System.Drawing.Point(3, 16)
        Me.cmbPrioridad.Name = "cmbPrioridad"
        Me.cmbPrioridad.Size = New System.Drawing.Size(492, 21)
        Me.cmbPrioridad.TabIndex = 0
        '
        'gbConsentimiento
        '
        Me.gbConsentimiento.Controls.Add(Me.rbConsentimientoNo)
        Me.gbConsentimiento.Controls.Add(Me.rbConsentimientoSi)
        Me.gbConsentimiento.Location = New System.Drawing.Point(507, 62)
        Me.gbConsentimiento.Name = "gbConsentimiento"
        Me.gbConsentimiento.Size = New System.Drawing.Size(123, 44)
        Me.gbConsentimiento.TabIndex = 170
        Me.gbConsentimiento.TabStop = False
        Me.gbConsentimiento.Text = "Firma Consentimiento"
        '
        'rbConsentimientoNo
        '
        Me.rbConsentimientoNo.AutoSize = True
        Me.rbConsentimientoNo.Location = New System.Drawing.Point(51, 18)
        Me.rbConsentimientoNo.Name = "rbConsentimientoNo"
        Me.rbConsentimientoNo.Size = New System.Drawing.Size(39, 17)
        Me.rbConsentimientoNo.TabIndex = 1
        Me.rbConsentimientoNo.TabStop = True
        Me.rbConsentimientoNo.Text = "No"
        Me.rbConsentimientoNo.UseVisualStyleBackColor = True
        '
        'rbConsentimientoSi
        '
        Me.rbConsentimientoSi.AutoSize = True
        Me.rbConsentimientoSi.Location = New System.Drawing.Point(9, 18)
        Me.rbConsentimientoSi.Name = "rbConsentimientoSi"
        Me.rbConsentimientoSi.Size = New System.Drawing.Size(36, 17)
        Me.rbConsentimientoSi.TabIndex = 0
        Me.rbConsentimientoSi.TabStop = True
        Me.rbConsentimientoSi.Text = "Sí"
        Me.rbConsentimientoSi.UseVisualStyleBackColor = True
        '
        'UcBolsasLaboratorio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.gbPrioridad)
        Me.Controls.Add(Me.gbConsentimiento)
        Me.Controls.Add(Me.pbDebug)
        Me.Controls.Add(Me.gbMenu)
        Me.Controls.Add(Me.BindingNavigator1)
        Me.Controls.Add(Me.gbSolicitudActual)
        Me.Controls.Add(Me.gbAgregarBolsa)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblIde)
        Me.Controls.Add(Me.lblFecha)
        Me.Controls.Add(Me.lblNombreMedico)
        Me.Controls.Add(Me.lblTituloMedico)
        Me.Controls.Add(Me.lbTitulolIde)
        Me.Controls.Add(Me.lblTitulo)
        Me.Controls.Add(Me.lblTituloFecha)
        Me.Name = "UcBolsasLaboratorio"
        Me.Size = New System.Drawing.Size(706, 449)
        CType(Me.nudVolumen, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbAgregarBolsa.ResumeLayout(False)
        Me.gbSolicitudActual.ResumeLayout(False)
        CType(Me.dgvBolsas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNavigator1.ResumeLayout(False)
        Me.BindingNavigator1.PerformLayout()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_imprimirComprobanteExLabor, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbMenu.ResumeLayout(False)
        Me.gbMenu.PerformLayout()
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbPrioridad.ResumeLayout(False)
        Me.gbConsentimiento.ResumeLayout(False)
        Me.gbConsentimiento.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout

End Sub
    Friend WithEvents nudVolumen As System.Windows.Forms.NumericUpDown
    Friend WithEvents dtpFechaSolicitada As System.Windows.Forms.DateTimePicker
    Friend WithEvents cbUnidadMedida As System.Windows.Forms.ComboBox
    Friend WithEvents btnAgregarRegistro As System.Windows.Forms.Button
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents lblIde As System.Windows.Forms.Label
    Friend WithEvents lblFecha As System.Windows.Forms.Label
    Friend WithEvents lblNombreMedico As System.Windows.Forms.Label
    Friend WithEvents lblTituloMedico As System.Windows.Forms.Label
    Friend WithEvents lbTitulolIde As System.Windows.Forms.Label
    Friend WithEvents lblTitulo As System.Windows.Forms.Label
    Friend WithEvents lblTituloFecha As System.Windows.Forms.Label
    Friend WithEvents gbAgregarBolsa As System.Windows.Forms.GroupBox
    Friend WithEvents gbSolicitudActual As System.Windows.Forms.GroupBox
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
    Friend WithEvents lblVolumen As System.Windows.Forms.Label
    Friend WithEvents lblFechaSolicitada As System.Windows.Forms.Label
    Friend WithEvents lblUnidadMedida As System.Windows.Forms.Label
    Friend WithEvents pib_grabarSolPabellon As System.Windows.Forms.PictureBox
    Friend WithEvents pib_imprimirComprobanteExLabor As System.Windows.Forms.PictureBox
    Friend WithEvents gbMenu As System.Windows.Forms.GroupBox
    Friend WithEvents pbDebug As System.Windows.Forms.PictureBox
    Friend WithEvents gbPrioridad As System.Windows.Forms.GroupBox
    Friend WithEvents cmbPrioridad As System.Windows.Forms.ComboBox
    Friend WithEvents lblComponente As System.Windows.Forms.Label
    Friend WithEvents cbComponente As System.Windows.Forms.ComboBox
    Friend WithEvents gbConsentimiento As GroupBox
    Friend WithEvents rbConsentimientoNo As RadioButton
    Friend WithEvents rbConsentimientoSi As RadioButton
    Friend WithEvents cmbTratamiento As ComboBox
    Friend WithEvents dgvBolsas As DataGridView
    Friend WithEvents dgvBolsasCVolumen As DataGridViewTextBoxColumn
    Friend WithEvents dgvBolsasCTratamientoId As DataGridViewTextBoxColumn
    Friend WithEvents dgvBolsasCTratamiento As DataGridViewTextBoxColumn
    Friend WithEvents dgvBolsasCUnidadMedida As DataGridViewTextBoxColumn
    Friend WithEvents dgvBolsasCComponente As DataGridViewTextBoxColumn
    Friend WithEvents dgvBolsasCFechaSolicitada As DataGridViewTextBoxColumn
    Friend WithEvents dgvBolsasCIdUnidadMedida As DataGridViewTextBoxColumn
    Friend WithEvents dgvBolsasCComponenteId As DataGridViewTextBoxColumn
    Friend WithEvents Label1 As Label
End Class
