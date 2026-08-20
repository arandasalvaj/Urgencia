<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcSolicitudMicrobiologico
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UcSolicitudMicrobiologico))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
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
        Me.iconos = New System.Windows.Forms.ImageList(Me.components)
        Me.BindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.dgvExamenesBuscados = New System.Windows.Forms.DataGridView()
        Me.dgvExamenesBuscadosCodExamen = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvExamenesBuscadosCodMuestra = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvExamenesBuscadosExamen = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvExamenesBuscadosMuestra = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvExamenesBuscadosObservaciones = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cmbTipoEstudio = New System.Windows.Forms.ComboBox()
        Me.cmbTipoMuestra = New System.Windows.Forms.ComboBox()
        Me.txtNombreExamenBuscado = New System.Windows.Forms.TextBox()
        Me.pbDebug = New System.Windows.Forms.PictureBox()
        Me.gbPrioridad = New System.Windows.Forms.GroupBox()
        Me.cmbPrioridad = New System.Windows.Forms.ComboBox()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.DataGridViewExamenes = New System.Windows.Forms.DataGridView()
        Me.DataGridViewExamenesCodigoExamen = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewExamenesCodMuestra = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewExamenesExamen = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewExamenesMuestra = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewExamenesObservacion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gbTratamientoAntimicrobianoActual = New System.Windows.Forms.GroupBox()
        Me.cbSinTratamiento = New System.Windows.Forms.CheckBox()
        Me.txtTratamientoAntimicrobianoActual = New System.Windows.Forms.TextBox()
        Me.pnlBuscador = New System.Windows.Forms.Panel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.pib_imprimirComprobanteExLabor = New System.Windows.Forms.PictureBox()
        Me.pib_grabarSolPabellon = New System.Windows.Forms.PictureBox()
        Me.pib_eliminarExamenPrestacion = New System.Windows.Forms.PictureBox()
        Me.pib_agregarExamenPrestacion = New System.Windows.Forms.PictureBox()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.gbTipoExamenes = New System.Windows.Forms.GroupBox()
        Me.rbCOM = New System.Windows.Forms.RadioButton()
        Me.rbIAAS = New System.Windows.Forms.RadioButton()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lblIde = New System.Windows.Forms.Label()
        Me.lblFecha = New System.Windows.Forms.Label()
        Me.lblNombreMedico = New System.Windows.Forms.Label()
        Me.lblTituloMedico = New System.Windows.Forms.Label()
        Me.lblTituloFecha = New System.Windows.Forms.Label()
        Me.lbTitulolIde = New System.Windows.Forms.Label()
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.pibLabMoreInfo = New System.Windows.Forms.PictureBox()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNavigator1.SuspendLayout()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvExamenesBuscados, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbPrioridad.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        CType(Me.DataGridViewExamenes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbTratamientoAntimicrobianoActual.SuspendLayout()
        Me.pnlBuscador.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.pib_imprimirComprobanteExLabor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_eliminarExamenPrestacion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_agregarExamenPrestacion, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.gbTipoExamenes.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pibLabMoreInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BindingNavigator1
        '
        Me.BindingNavigator1.AddNewItem = Nothing
        Me.BindingNavigator1.CountItem = Me.BindingNavigatorCountItem
        Me.BindingNavigator1.DeleteItem = Nothing
        Me.BindingNavigator1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BindingNavigator1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2})
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 288)
        Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
        Me.BindingNavigator1.Size = New System.Drawing.Size(972, 25)
        Me.BindingNavigator1.TabIndex = 100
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
        'BindingSource1
        '
        '
        'dgvExamenesBuscados
        '
        Me.dgvExamenesBuscados.AllowUserToAddRows = False
        Me.dgvExamenesBuscados.AllowUserToDeleteRows = False
        Me.dgvExamenesBuscados.AllowUserToResizeColumns = False
        Me.dgvExamenesBuscados.AllowUserToResizeRows = False
        Me.dgvExamenesBuscados.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvExamenesBuscados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvExamenesBuscados.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvExamenesBuscadosCodExamen, Me.dgvExamenesBuscadosCodMuestra, Me.dgvExamenesBuscadosExamen, Me.dgvExamenesBuscadosMuestra, Me.dgvExamenesBuscadosObservaciones})
        Me.dgvExamenesBuscados.Location = New System.Drawing.Point(3, 59)
        Me.dgvExamenesBuscados.Name = "dgvExamenesBuscados"
        Me.dgvExamenesBuscados.ReadOnly = True
        Me.dgvExamenesBuscados.RowHeadersVisible = False
        Me.dgvExamenesBuscados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvExamenesBuscados.Size = New System.Drawing.Size(439, 125)
        Me.dgvExamenesBuscados.TabIndex = 101
        '
        'dgvExamenesBuscadosCodExamen
        '
        Me.dgvExamenesBuscadosCodExamen.HeaderText = "Código Examen"
        Me.dgvExamenesBuscadosCodExamen.Name = "dgvExamenesBuscadosCodExamen"
        Me.dgvExamenesBuscadosCodExamen.ReadOnly = True
        Me.dgvExamenesBuscadosCodExamen.Visible = False
        '
        'dgvExamenesBuscadosCodMuestra
        '
        Me.dgvExamenesBuscadosCodMuestra.HeaderText = "Código Muestra"
        Me.dgvExamenesBuscadosCodMuestra.Name = "dgvExamenesBuscadosCodMuestra"
        Me.dgvExamenesBuscadosCodMuestra.ReadOnly = True
        Me.dgvExamenesBuscadosCodMuestra.Visible = False
        '
        'dgvExamenesBuscadosExamen
        '
        Me.dgvExamenesBuscadosExamen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.dgvExamenesBuscadosExamen.HeaderText = "Examen"
        Me.dgvExamenesBuscadosExamen.Name = "dgvExamenesBuscadosExamen"
        Me.dgvExamenesBuscadosExamen.ReadOnly = True
        '
        'dgvExamenesBuscadosMuestra
        '
        Me.dgvExamenesBuscadosMuestra.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.dgvExamenesBuscadosMuestra.HeaderText = "Muestra"
        Me.dgvExamenesBuscadosMuestra.Name = "dgvExamenesBuscadosMuestra"
        Me.dgvExamenesBuscadosMuestra.ReadOnly = True
        '
        'dgvExamenesBuscadosObservaciones
        '
        Me.dgvExamenesBuscadosObservaciones.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.dgvExamenesBuscadosObservaciones.HeaderText = "Observaciones"
        Me.dgvExamenesBuscadosObservaciones.Name = "dgvExamenesBuscadosObservaciones"
        Me.dgvExamenesBuscadosObservaciones.ReadOnly = True
        '
        'cmbTipoEstudio
        '
        Me.cmbTipoEstudio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbTipoEstudio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTipoEstudio.FormattingEnabled = True
        Me.cmbTipoEstudio.Location = New System.Drawing.Point(3, 3)
        Me.cmbTipoEstudio.Name = "cmbTipoEstudio"
        Me.cmbTipoEstudio.Size = New System.Drawing.Size(439, 21)
        Me.cmbTipoEstudio.TabIndex = 102
        '
        'cmbTipoMuestra
        '
        Me.cmbTipoMuestra.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbTipoMuestra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTipoMuestra.Enabled = False
        Me.cmbTipoMuestra.FormattingEnabled = True
        Me.cmbTipoMuestra.Location = New System.Drawing.Point(3, 30)
        Me.cmbTipoMuestra.Name = "cmbTipoMuestra"
        Me.cmbTipoMuestra.Size = New System.Drawing.Size(62, 21)
        Me.cmbTipoMuestra.TabIndex = 103
        Me.cmbTipoMuestra.Visible = False
        '
        'txtNombreExamenBuscado
        '
        Me.txtNombreExamenBuscado.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtNombreExamenBuscado.Location = New System.Drawing.Point(0, 31)
        Me.txtNombreExamenBuscado.Name = "txtNombreExamenBuscado"
        Me.txtNombreExamenBuscado.Size = New System.Drawing.Size(439, 20)
        Me.txtNombreExamenBuscado.TabIndex = 104
        '
        'pbDebug
        '
        Me.pbDebug.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pbDebug.Location = New System.Drawing.Point(948, 286)
        Me.pbDebug.Name = "pbDebug"
        Me.pbDebug.Size = New System.Drawing.Size(21, 24)
        Me.pbDebug.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbDebug.TabIndex = 133
        Me.pbDebug.TabStop = False
        Me.pbDebug.Visible = False
        '
        'gbPrioridad
        '
        Me.gbPrioridad.Controls.Add(Me.cmbPrioridad)
        Me.gbPrioridad.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbPrioridad.Location = New System.Drawing.Point(3, 3)
        Me.gbPrioridad.Name = "gbPrioridad"
        Me.gbPrioridad.Size = New System.Drawing.Size(383, 38)
        Me.gbPrioridad.TabIndex = 135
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
        Me.cmbPrioridad.Size = New System.Drawing.Size(377, 21)
        Me.cmbPrioridad.TabIndex = 0
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.ColumnCount = 3
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 65.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.DataGridViewExamenes, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.gbTratamientoAntimicrobianoActual, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.pnlBuscador, 2, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.GroupBox1, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel3, 0, 0)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(3, 44)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 2
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 190.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(966, 240)
        Me.TableLayoutPanel1.TabIndex = 136
        '
        'DataGridViewExamenes
        '
        Me.DataGridViewExamenes.AllowUserToAddRows = False
        Me.DataGridViewExamenes.AllowUserToDeleteRows = False
        Me.DataGridViewExamenes.AllowUserToResizeColumns = False
        Me.DataGridViewExamenes.AllowUserToResizeRows = False
        Me.DataGridViewExamenes.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.DataGridViewExamenes.BackgroundColor = System.Drawing.SystemColors.ControlLight
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewExamenes.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridViewExamenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewExamenes.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewExamenesCodigoExamen, Me.DataGridViewExamenesCodMuestra, Me.DataGridViewExamenesExamen, Me.DataGridViewExamenesMuestra, Me.DataGridViewExamenesObservacion})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewExamenes.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewExamenes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridViewExamenes.Location = New System.Drawing.Point(3, 53)
        Me.DataGridViewExamenes.MultiSelect = False
        Me.DataGridViewExamenes.Name = "DataGridViewExamenes"
        Me.DataGridViewExamenes.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewExamenes.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridViewExamenes.RowHeadersVisible = False
        Me.DataGridViewExamenes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridViewExamenes.Size = New System.Drawing.Size(444, 184)
        Me.DataGridViewExamenes.TabIndex = 63
        '
        'DataGridViewExamenesCodigoExamen
        '
        Me.DataGridViewExamenesCodigoExamen.HeaderText = "Código Examen"
        Me.DataGridViewExamenesCodigoExamen.Name = "DataGridViewExamenesCodigoExamen"
        Me.DataGridViewExamenesCodigoExamen.ReadOnly = True
        Me.DataGridViewExamenesCodigoExamen.Visible = False
        '
        'DataGridViewExamenesCodMuestra
        '
        Me.DataGridViewExamenesCodMuestra.HeaderText = "Código Muestra"
        Me.DataGridViewExamenesCodMuestra.Name = "DataGridViewExamenesCodMuestra"
        Me.DataGridViewExamenesCodMuestra.ReadOnly = True
        Me.DataGridViewExamenesCodMuestra.Visible = False
        '
        'DataGridViewExamenesExamen
        '
        Me.DataGridViewExamenesExamen.HeaderText = "Exámen"
        Me.DataGridViewExamenesExamen.Name = "DataGridViewExamenesExamen"
        Me.DataGridViewExamenesExamen.ReadOnly = True
        Me.DataGridViewExamenesExamen.Width = 147
        '
        'DataGridViewExamenesMuestra
        '
        Me.DataGridViewExamenesMuestra.HeaderText = "Muestra"
        Me.DataGridViewExamenesMuestra.Name = "DataGridViewExamenesMuestra"
        Me.DataGridViewExamenesMuestra.ReadOnly = True
        Me.DataGridViewExamenesMuestra.Width = 147
        '
        'DataGridViewExamenesObservacion
        '
        Me.DataGridViewExamenesObservacion.HeaderText = "Observaciones"
        Me.DataGridViewExamenesObservacion.Name = "DataGridViewExamenesObservacion"
        Me.DataGridViewExamenesObservacion.ReadOnly = True
        Me.DataGridViewExamenesObservacion.Width = 147
        '
        'gbTratamientoAntimicrobianoActual
        '
        Me.gbTratamientoAntimicrobianoActual.Controls.Add(Me.cbSinTratamiento)
        Me.gbTratamientoAntimicrobianoActual.Controls.Add(Me.txtTratamientoAntimicrobianoActual)
        Me.gbTratamientoAntimicrobianoActual.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbTratamientoAntimicrobianoActual.Location = New System.Drawing.Point(518, 3)
        Me.gbTratamientoAntimicrobianoActual.Name = "gbTratamientoAntimicrobianoActual"
        Me.gbTratamientoAntimicrobianoActual.Size = New System.Drawing.Size(445, 44)
        Me.gbTratamientoAntimicrobianoActual.TabIndex = 0
        Me.gbTratamientoAntimicrobianoActual.TabStop = False
        Me.gbTratamientoAntimicrobianoActual.Text = "Tratamiento Antimicrobiano Actual"
        '
        'cbSinTratamiento
        '
        Me.cbSinTratamiento.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbSinTratamiento.AutoSize = True
        Me.cbSinTratamiento.Location = New System.Drawing.Point(345, 19)
        Me.cbSinTratamiento.Name = "cbSinTratamiento"
        Me.cbSinTratamiento.Size = New System.Drawing.Size(94, 17)
        Me.cbSinTratamiento.TabIndex = 1
        Me.cbSinTratamiento.Text = "S/Tratamiento"
        Me.cbSinTratamiento.UseVisualStyleBackColor = True
        '
        'txtTratamientoAntimicrobianoActual
        '
        Me.txtTratamientoAntimicrobianoActual.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtTratamientoAntimicrobianoActual.Location = New System.Drawing.Point(6, 19)
        Me.txtTratamientoAntimicrobianoActual.Name = "txtTratamientoAntimicrobianoActual"
        Me.txtTratamientoAntimicrobianoActual.Size = New System.Drawing.Size(333, 20)
        Me.txtTratamientoAntimicrobianoActual.TabIndex = 0
        '
        'pnlBuscador
        '
        Me.pnlBuscador.Controls.Add(Me.cmbTipoEstudio)
        Me.pnlBuscador.Controls.Add(Me.cmbTipoMuestra)
        Me.pnlBuscador.Controls.Add(Me.dgvExamenesBuscados)
        Me.pnlBuscador.Controls.Add(Me.txtNombreExamenBuscado)
        Me.pnlBuscador.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBuscador.Location = New System.Drawing.Point(518, 53)
        Me.pnlBuscador.Name = "pnlBuscador"
        Me.pnlBuscador.Size = New System.Drawing.Size(445, 184)
        Me.pnlBuscador.TabIndex = 136
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.pib_imprimirComprobanteExLabor)
        Me.GroupBox1.Controls.Add(Me.pib_grabarSolPabellon)
        Me.GroupBox1.Controls.Add(Me.pib_eliminarExamenPrestacion)
        Me.GroupBox1.Controls.Add(Me.pib_agregarExamenPrestacion)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(453, 53)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(59, 184)
        Me.GroupBox1.TabIndex = 141
        Me.GroupBox1.TabStop = False
        '
        'pib_imprimirComprobanteExLabor
        '
        Me.pib_imprimirComprobanteExLabor.AccessibleDescription = "&Imprimir"
        Me.pib_imprimirComprobanteExLabor.AccessibleName = "&Imprimir"
        Me.pib_imprimirComprobanteExLabor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_imprimirComprobanteExLabor.BackColor = System.Drawing.Color.Transparent
        Me.pib_imprimirComprobanteExLabor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pib_imprimirComprobanteExLabor.Image = CType(resources.GetObject("pib_imprimirComprobanteExLabor.Image"), System.Drawing.Image)
        Me.pib_imprimirComprobanteExLabor.Location = New System.Drawing.Point(10, 141)
        Me.pib_imprimirComprobanteExLabor.Name = "pib_imprimirComprobanteExLabor"
        Me.pib_imprimirComprobanteExLabor.Size = New System.Drawing.Size(35, 35)
        Me.pib_imprimirComprobanteExLabor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pib_imprimirComprobanteExLabor.TabIndex = 84
        Me.pib_imprimirComprobanteExLabor.TabStop = False
        '
        'pib_grabarSolPabellon
        '
        Me.pib_grabarSolPabellon.AccessibleDescription = "&Grabar"
        Me.pib_grabarSolPabellon.AccessibleName = "&Grabar"
        Me.pib_grabarSolPabellon.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_grabarSolPabellon.BackColor = System.Drawing.Color.Transparent
        Me.pib_grabarSolPabellon.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pib_grabarSolPabellon.Image = CType(resources.GetObject("pib_grabarSolPabellon.Image"), System.Drawing.Image)
        Me.pib_grabarSolPabellon.Location = New System.Drawing.Point(10, 100)
        Me.pib_grabarSolPabellon.Name = "pib_grabarSolPabellon"
        Me.pib_grabarSolPabellon.Size = New System.Drawing.Size(35, 35)
        Me.pib_grabarSolPabellon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pib_grabarSolPabellon.TabIndex = 85
        Me.pib_grabarSolPabellon.TabStop = False
        Me.pib_grabarSolPabellon.Tag = "&Grabar"
        '
        'pib_eliminarExamenPrestacion
        '
        Me.pib_eliminarExamenPrestacion.AccessibleDescription = "&Salir"
        Me.pib_eliminarExamenPrestacion.AccessibleName = "&Salir"
        Me.pib_eliminarExamenPrestacion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_eliminarExamenPrestacion.BackColor = System.Drawing.Color.Transparent
        Me.pib_eliminarExamenPrestacion.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pib_eliminarExamenPrestacion.Image = CType(resources.GetObject("pib_eliminarExamenPrestacion.Image"), System.Drawing.Image)
        Me.pib_eliminarExamenPrestacion.Location = New System.Drawing.Point(10, 59)
        Me.pib_eliminarExamenPrestacion.Name = "pib_eliminarExamenPrestacion"
        Me.pib_eliminarExamenPrestacion.Size = New System.Drawing.Size(35, 35)
        Me.pib_eliminarExamenPrestacion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pib_eliminarExamenPrestacion.TabIndex = 87
        Me.pib_eliminarExamenPrestacion.TabStop = False
        '
        'pib_agregarExamenPrestacion
        '
        Me.pib_agregarExamenPrestacion.AccessibleDescription = "&Salir"
        Me.pib_agregarExamenPrestacion.AccessibleName = "&Salir"
        Me.pib_agregarExamenPrestacion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_agregarExamenPrestacion.BackColor = System.Drawing.Color.Transparent
        Me.pib_agregarExamenPrestacion.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pib_agregarExamenPrestacion.Image = CType(resources.GetObject("pib_agregarExamenPrestacion.Image"), System.Drawing.Image)
        Me.pib_agregarExamenPrestacion.Location = New System.Drawing.Point(10, 16)
        Me.pib_agregarExamenPrestacion.Name = "pib_agregarExamenPrestacion"
        Me.pib_agregarExamenPrestacion.Size = New System.Drawing.Size(35, 35)
        Me.pib_agregarExamenPrestacion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pib_agregarExamenPrestacion.TabIndex = 86
        Me.pib_agregarExamenPrestacion.TabStop = False
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.ColumnCount = 2
        Me.TableLayoutPanel1.SetColumnSpan(Me.TableLayoutPanel3, 2)
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120.0!))
        Me.TableLayoutPanel3.Controls.Add(Me.gbTipoExamenes, 1, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.gbPrioridad, 0, 0)
        Me.TableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(3, 3)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 1
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(509, 44)
        Me.TableLayoutPanel3.TabIndex = 140
        '
        'gbTipoExamenes
        '
        Me.gbTipoExamenes.Controls.Add(Me.rbCOM)
        Me.gbTipoExamenes.Controls.Add(Me.rbIAAS)
        Me.gbTipoExamenes.Location = New System.Drawing.Point(392, 3)
        Me.gbTipoExamenes.Name = "gbTipoExamenes"
        Me.gbTipoExamenes.Size = New System.Drawing.Size(114, 38)
        Me.gbTipoExamenes.TabIndex = 1
        Me.gbTipoExamenes.TabStop = False
        Me.gbTipoExamenes.Text = "Tipo de Examen"
        '
        'rbCOM
        '
        Me.rbCOM.AutoSize = True
        Me.rbCOM.Location = New System.Drawing.Point(61, 18)
        Me.rbCOM.Name = "rbCOM"
        Me.rbCOM.Size = New System.Drawing.Size(49, 17)
        Me.rbCOM.TabIndex = 1
        Me.rbCOM.TabStop = True
        Me.rbCOM.Tag = "COM"
        Me.rbCOM.Text = "COM"
        Me.rbCOM.UseVisualStyleBackColor = True
        '
        'rbIAAS
        '
        Me.rbIAAS.AutoSize = True
        Me.rbIAAS.Location = New System.Drawing.Point(6, 18)
        Me.rbIAAS.Name = "rbIAAS"
        Me.rbIAAS.Size = New System.Drawing.Size(49, 17)
        Me.rbIAAS.TabIndex = 0
        Me.rbIAAS.TabStop = True
        Me.rbIAAS.Tag = "IAAS"
        Me.rbIAAS.Text = "IAAS"
        Me.rbIAAS.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(3, 3)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(47, 40)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 144
        Me.PictureBox1.TabStop = False
        '
        'lblIde
        '
        Me.lblIde.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblIde.AutoSize = True
        Me.lblIde.Location = New System.Drawing.Point(865, 28)
        Me.lblIde.Name = "lblIde"
        Me.lblIde.Size = New System.Drawing.Size(32, 13)
        Me.lblIde.TabIndex = 143
        Me.lblIde.Text = "lblIde"
        '
        'lblFecha
        '
        Me.lblFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Location = New System.Drawing.Point(679, 28)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(47, 13)
        Me.lblFecha.TabIndex = 142
        Me.lblFecha.Text = "lblFecha"
        '
        'lblNombreMedico
        '
        Me.lblNombreMedico.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNombreMedico.AutoSize = True
        Me.lblNombreMedico.Location = New System.Drawing.Point(679, 8)
        Me.lblNombreMedico.Name = "lblNombreMedico"
        Me.lblNombreMedico.Size = New System.Drawing.Size(52, 13)
        Me.lblNombreMedico.TabIndex = 141
        Me.lblNombreMedico.Text = "lblMedico"
        '
        'lblTituloMedico
        '
        Me.lblTituloMedico.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTituloMedico.AutoSize = True
        Me.lblTituloMedico.Location = New System.Drawing.Point(628, 8)
        Me.lblTituloMedico.Name = "lblTituloMedico"
        Me.lblTituloMedico.Size = New System.Drawing.Size(45, 13)
        Me.lblTituloMedico.TabIndex = 140
        Me.lblTituloMedico.Text = "Medico:"
        '
        'lblTituloFecha
        '
        Me.lblTituloFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTituloFecha.AutoSize = True
        Me.lblTituloFecha.Location = New System.Drawing.Point(628, 28)
        Me.lblTituloFecha.Name = "lblTituloFecha"
        Me.lblTituloFecha.Size = New System.Drawing.Size(40, 13)
        Me.lblTituloFecha.TabIndex = 139
        Me.lblTituloFecha.Text = "Fecha:"
        '
        'lbTitulolIde
        '
        Me.lbTitulolIde.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbTitulolIde.AutoSize = True
        Me.lbTitulolIde.Location = New System.Drawing.Point(791, 28)
        Me.lbTitulolIde.Name = "lbTitulolIde"
        Me.lbTitulolIde.Size = New System.Drawing.Size(68, 13)
        Me.lbTitulolIde.TabIndex = 138
        Me.lbTitulolIde.Text = "Identificador:"
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitulo.Location = New System.Drawing.Point(53, 18)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(357, 25)
        Me.lblTitulo.TabIndex = 137
        Me.lblTitulo.Text = "EXÁMENES MICROBIOLOGICOS"
        '
        'pibLabMoreInfo
        '
        Me.pibLabMoreInfo.BackColor = System.Drawing.Color.Transparent
        Me.pibLabMoreInfo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.pibLabMoreInfo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pibLabMoreInfo.Image = CType(resources.GetObject("pibLabMoreInfo.Image"), System.Drawing.Image)
        Me.pibLabMoreInfo.InitialImage = Nothing
        Me.pibLabMoreInfo.Location = New System.Drawing.Point(480, 8)
        Me.pibLabMoreInfo.Name = "pibLabMoreInfo"
        Me.pibLabMoreInfo.Size = New System.Drawing.Size(30, 30)
        Me.pibLabMoreInfo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pibLabMoreInfo.TabIndex = 65
        Me.pibLabMoreInfo.TabStop = False
        '
        'UcSolicitudMicrobiologico
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblIde)
        Me.Controls.Add(Me.lblFecha)
        Me.Controls.Add(Me.lblNombreMedico)
        Me.Controls.Add(Me.lblTituloMedico)
        Me.Controls.Add(Me.pibLabMoreInfo)
        Me.Controls.Add(Me.lblTituloFecha)
        Me.Controls.Add(Me.lbTitulolIde)
        Me.Controls.Add(Me.lblTitulo)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.pbDebug)
        Me.Controls.Add(Me.BindingNavigator1)
        Me.Name = "UcSolicitudMicrobiologico"
        Me.Size = New System.Drawing.Size(972, 313)
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNavigator1.ResumeLayout(False)
        Me.BindingNavigator1.PerformLayout()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvExamenesBuscados, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbPrioridad.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        CType(Me.DataGridViewExamenes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbTratamientoAntimicrobianoActual.ResumeLayout(False)
        Me.gbTratamientoAntimicrobianoActual.PerformLayout()
        Me.pnlBuscador.ResumeLayout(False)
        Me.pnlBuscador.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.pib_imprimirComprobanteExLabor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_eliminarExamenPrestacion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_agregarExamenPrestacion, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.gbTipoExamenes.ResumeLayout(False)
        Me.gbTipoExamenes.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pibLabMoreInfo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout

End Sub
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
    Friend WithEvents iconos As System.Windows.Forms.ImageList
    Friend WithEvents BindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents dgvExamenesBuscados As System.Windows.Forms.DataGridView
    Friend WithEvents cmbTipoEstudio As System.Windows.Forms.ComboBox
    Friend WithEvents cmbTipoMuestra As System.Windows.Forms.ComboBox
    Friend WithEvents txtNombreExamenBuscado As System.Windows.Forms.TextBox
    Friend WithEvents pbDebug As System.Windows.Forms.PictureBox
    Friend WithEvents gbPrioridad As System.Windows.Forms.GroupBox
    Friend WithEvents cmbPrioridad As System.Windows.Forms.ComboBox
    Friend WithEvents dgvExamenesBuscadosCodExamen As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvExamenesBuscadosCodMuestra As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvExamenesBuscadosExamen As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvExamenesBuscadosMuestra As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvExamenesBuscadosObservaciones As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlBuscador As System.Windows.Forms.Panel
    Friend WithEvents pib_grabarSolPabellon As System.Windows.Forms.PictureBox
    Friend WithEvents pib_imprimirComprobanteExLabor As System.Windows.Forms.PictureBox
    Friend WithEvents pib_agregarExamenPrestacion As System.Windows.Forms.PictureBox
    Friend WithEvents pib_eliminarExamenPrestacion As System.Windows.Forms.PictureBox
    Friend WithEvents gbTratamientoAntimicrobianoActual As System.Windows.Forms.GroupBox
    Friend WithEvents cbSinTratamiento As System.Windows.Forms.CheckBox
    Friend WithEvents txtTratamientoAntimicrobianoActual As System.Windows.Forms.TextBox
    Friend WithEvents gbTipoExamenes As System.Windows.Forms.GroupBox
    Friend WithEvents rbCOM As System.Windows.Forms.RadioButton
    Friend WithEvents rbIAAS As System.Windows.Forms.RadioButton
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents lblIde As System.Windows.Forms.Label
    Friend WithEvents lblFecha As System.Windows.Forms.Label
    Friend WithEvents lblNombreMedico As System.Windows.Forms.Label
    Friend WithEvents lblTituloMedico As System.Windows.Forms.Label
    Friend WithEvents lblTituloFecha As System.Windows.Forms.Label
    Friend WithEvents lbTitulolIde As System.Windows.Forms.Label
    Friend WithEvents lblTitulo As System.Windows.Forms.Label
    Friend WithEvents TableLayoutPanel3 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents DataGridViewExamenes As System.Windows.Forms.DataGridView
    Friend WithEvents DataGridViewExamenesCodigoExamen As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewExamenesCodMuestra As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewExamenesExamen As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewExamenesMuestra As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewExamenesObservacion As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents pibLabMoreInfo As System.Windows.Forms.PictureBox

End Class
