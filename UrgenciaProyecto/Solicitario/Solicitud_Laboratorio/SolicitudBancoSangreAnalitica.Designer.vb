<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SolicitudBancoSangreAnalitica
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SolicitudBancoSangreAnalitica))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.BindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.iconos = New System.Windows.Forms.ImageList(Me.components)
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.gbPrioridad = New System.Windows.Forms.GroupBox()
        Me.cmbPrioridad = New System.Windows.Forms.ComboBox()
        Me.lblIde = New System.Windows.Forms.Label()
        Me.lblFecha = New System.Windows.Forms.Label()
        Me.lblNombreMedico = New System.Windows.Forms.Label()
        Me.lblTituloMedico = New System.Windows.Forms.Label()
        Me.lblTituloFecha = New System.Windows.Forms.Label()
        Me.lbTitulolIde = New System.Windows.Forms.Label()
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.DataGridViewExamenes = New System.Windows.Forms.DataGridView()
        Me.colCod = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colExamen = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gbBuscar = New System.Windows.Forms.GroupBox()
        Me.Txt_DescExamen = New System.Windows.Forms.TextBox()
        Me.grilla_DescExamenes = New System.Windows.Forms.DataGridView()
        Me.col_Codigo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.col_Desc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.pib_agregarExamenPrestacion = New System.Windows.Forms.PictureBox()
        Me.pib_eliminarExamenPrestacion = New System.Windows.Forms.PictureBox()
        Me.pib_grabarSolPabellon = New System.Windows.Forms.PictureBox()
        Me.pib_imprimirComprobanteExLabor = New System.Windows.Forms.PictureBox()
        Me.pibLabMoreInfo = New System.Windows.Forms.PictureBox()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNavigator1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbPrioridad.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.DataGridViewExamenes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbBuscar.SuspendLayout()
        CType(Me.grilla_DescExamenes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.pib_agregarExamenPrestacion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_eliminarExamenPrestacion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_imprimirComprobanteExLabor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pibLabMoreInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BindingSource1
        '
        '
        'BindingNavigator1
        '
        Me.BindingNavigator1.AddNewItem = Nothing
        Me.BindingNavigator1.CountItem = Me.BindingNavigatorCountItem
        Me.BindingNavigator1.DeleteItem = Nothing
        Me.BindingNavigator1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BindingNavigator1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2})
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 295)
        Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
        Me.BindingNavigator1.Size = New System.Drawing.Size(844, 25)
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
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(18, 3)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(47, 40)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 142
        Me.PictureBox1.TabStop = False
        '
        'gbPrioridad
        '
        Me.gbPrioridad.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbPrioridad.Controls.Add(Me.cmbPrioridad)
        Me.gbPrioridad.Location = New System.Drawing.Point(7, 42)
        Me.gbPrioridad.Name = "gbPrioridad"
        Me.gbPrioridad.Size = New System.Drawing.Size(834, 40)
        Me.gbPrioridad.TabIndex = 141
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
        Me.cmbPrioridad.Size = New System.Drawing.Size(828, 21)
        Me.cmbPrioridad.TabIndex = 0
        '
        'lblIde
        '
        Me.lblIde.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblIde.AutoSize = True
        Me.lblIde.Location = New System.Drawing.Point(766, 28)
        Me.lblIde.Name = "lblIde"
        Me.lblIde.Size = New System.Drawing.Size(32, 13)
        Me.lblIde.TabIndex = 140
        Me.lblIde.Text = "lblIde"
        '
        'lblFecha
        '
        Me.lblFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Location = New System.Drawing.Point(580, 28)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(47, 13)
        Me.lblFecha.TabIndex = 139
        Me.lblFecha.Text = "lblFecha"
        '
        'lblNombreMedico
        '
        Me.lblNombreMedico.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNombreMedico.AutoSize = True
        Me.lblNombreMedico.Location = New System.Drawing.Point(580, 8)
        Me.lblNombreMedico.Name = "lblNombreMedico"
        Me.lblNombreMedico.Size = New System.Drawing.Size(52, 13)
        Me.lblNombreMedico.TabIndex = 138
        Me.lblNombreMedico.Text = "lblMedico"
        '
        'lblTituloMedico
        '
        Me.lblTituloMedico.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTituloMedico.AutoSize = True
        Me.lblTituloMedico.Location = New System.Drawing.Point(529, 8)
        Me.lblTituloMedico.Name = "lblTituloMedico"
        Me.lblTituloMedico.Size = New System.Drawing.Size(45, 13)
        Me.lblTituloMedico.TabIndex = 137
        Me.lblTituloMedico.Text = "Medico:"
        '
        'lblTituloFecha
        '
        Me.lblTituloFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTituloFecha.AutoSize = True
        Me.lblTituloFecha.Location = New System.Drawing.Point(529, 28)
        Me.lblTituloFecha.Name = "lblTituloFecha"
        Me.lblTituloFecha.Size = New System.Drawing.Size(40, 13)
        Me.lblTituloFecha.TabIndex = 136
        Me.lblTituloFecha.Text = "Fecha:"
        '
        'lbTitulolIde
        '
        Me.lbTitulolIde.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbTitulolIde.AutoSize = True
        Me.lbTitulolIde.Location = New System.Drawing.Point(692, 28)
        Me.lbTitulolIde.Name = "lbTitulolIde"
        Me.lbTitulolIde.Size = New System.Drawing.Size(68, 13)
        Me.lbTitulolIde.TabIndex = 135
        Me.lbTitulolIde.Text = "Identificador:"
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitulo.Location = New System.Drawing.Point(68, 18)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(324, 25)
        Me.lblTitulo.TabIndex = 134
        Me.lblTitulo.Text = "EXÁMENES BANCO SANGRE"
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel2.ColumnCount = 3
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 65.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel2.Controls.Add(Me.GroupBox2, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.gbBuscar, 2, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.Panel2, 1, 0)
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(3, 88)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 2
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 96.0199!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 3.980099!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(834, 201)
        Me.TableLayoutPanel2.TabIndex = 143
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.DataGridViewExamenes)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.Location = New System.Drawing.Point(3, 3)
        Me.GroupBox2.Name = "GroupBox2"
        Me.TableLayoutPanel2.SetRowSpan(Me.GroupBox2, 2)
        Me.GroupBox2.Size = New System.Drawing.Size(378, 195)
        Me.GroupBox2.TabIndex = 84
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Exámenes solicitados:"
        '
        'DataGridViewExamenes
        '
        Me.DataGridViewExamenes.AllowUserToAddRows = False
        Me.DataGridViewExamenes.AllowUserToDeleteRows = False
        Me.DataGridViewExamenes.AllowUserToResizeColumns = False
        Me.DataGridViewExamenes.AllowUserToResizeRows = False
        Me.DataGridViewExamenes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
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
        Me.DataGridViewExamenes.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colCod, Me.colExamen})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewExamenes.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewExamenes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridViewExamenes.Location = New System.Drawing.Point(3, 16)
        Me.DataGridViewExamenes.MultiSelect = False
        Me.DataGridViewExamenes.Name = "DataGridViewExamenes"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewExamenes.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridViewExamenes.RowHeadersVisible = False
        Me.DataGridViewExamenes.Size = New System.Drawing.Size(372, 176)
        Me.DataGridViewExamenes.TabIndex = 62
        '
        'colCod
        '
        Me.colCod.HeaderText = "Código"
        Me.colCod.Name = "colCod"
        Me.colCod.ReadOnly = True
        Me.colCod.Visible = False
        '
        'colExamen
        '
        Me.colExamen.HeaderText = "Exámen"
        Me.colExamen.Name = "colExamen"
        Me.colExamen.ReadOnly = True
        '
        'gbBuscar
        '
        Me.gbBuscar.BackColor = System.Drawing.Color.Transparent
        Me.gbBuscar.Controls.Add(Me.Txt_DescExamen)
        Me.gbBuscar.Controls.Add(Me.grilla_DescExamenes)
        Me.gbBuscar.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbBuscar.Location = New System.Drawing.Point(452, 3)
        Me.gbBuscar.Name = "gbBuscar"
        Me.TableLayoutPanel2.SetRowSpan(Me.gbBuscar, 2)
        Me.gbBuscar.Size = New System.Drawing.Size(379, 195)
        Me.gbBuscar.TabIndex = 66
        Me.gbBuscar.TabStop = False
        Me.gbBuscar.Text = "Buscar exámen"
        '
        'Txt_DescExamen
        '
        Me.Txt_DescExamen.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Txt_DescExamen.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.Txt_DescExamen.Location = New System.Drawing.Point(6, 16)
        Me.Txt_DescExamen.Name = "Txt_DescExamen"
        Me.Txt_DescExamen.Size = New System.Drawing.Size(367, 20)
        Me.Txt_DescExamen.TabIndex = 0
        '
        'grilla_DescExamenes
        '
        Me.grilla_DescExamenes.AllowUserToAddRows = False
        Me.grilla_DescExamenes.AllowUserToDeleteRows = False
        Me.grilla_DescExamenes.AllowUserToResizeColumns = False
        Me.grilla_DescExamenes.AllowUserToResizeRows = False
        Me.grilla_DescExamenes.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grilla_DescExamenes.BackgroundColor = System.Drawing.SystemColors.ControlLight
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grilla_DescExamenes.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.grilla_DescExamenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grilla_DescExamenes.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.col_Codigo, Me.col_Desc})
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grilla_DescExamenes.DefaultCellStyle = DataGridViewCellStyle5
        Me.grilla_DescExamenes.Location = New System.Drawing.Point(0, 42)
        Me.grilla_DescExamenes.MultiSelect = False
        Me.grilla_DescExamenes.Name = "grilla_DescExamenes"
        Me.grilla_DescExamenes.ReadOnly = True
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grilla_DescExamenes.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.grilla_DescExamenes.RowHeadersVisible = False
        Me.grilla_DescExamenes.Size = New System.Drawing.Size(373, 150)
        Me.grilla_DescExamenes.TabIndex = 61
        '
        'col_Codigo
        '
        Me.col_Codigo.HeaderText = "Código Examen"
        Me.col_Codigo.Name = "col_Codigo"
        Me.col_Codigo.ReadOnly = True
        Me.col_Codigo.Visible = False
        '
        'col_Desc
        '
        Me.col_Desc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.col_Desc.HeaderText = "Exámen"
        Me.col_Desc.Name = "col_Desc"
        Me.col_Desc.ReadOnly = True
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.pib_agregarExamenPrestacion)
        Me.Panel2.Controls.Add(Me.pib_eliminarExamenPrestacion)
        Me.Panel2.Controls.Add(Me.pib_grabarSolPabellon)
        Me.Panel2.Controls.Add(Me.pib_imprimirComprobanteExLabor)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(387, 3)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(59, 186)
        Me.Panel2.TabIndex = 87
        '
        'pib_agregarExamenPrestacion
        '
        Me.pib_agregarExamenPrestacion.AccessibleDescription = "&Salir"
        Me.pib_agregarExamenPrestacion.AccessibleName = "&Salir"
        Me.pib_agregarExamenPrestacion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_agregarExamenPrestacion.BackColor = System.Drawing.Color.Transparent
        Me.pib_agregarExamenPrestacion.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pib_agregarExamenPrestacion.Image = CType(resources.GetObject("pib_agregarExamenPrestacion.Image"), System.Drawing.Image)
        Me.pib_agregarExamenPrestacion.Location = New System.Drawing.Point(12, 3)
        Me.pib_agregarExamenPrestacion.Name = "pib_agregarExamenPrestacion"
        Me.pib_agregarExamenPrestacion.Size = New System.Drawing.Size(35, 35)
        Me.pib_agregarExamenPrestacion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pib_agregarExamenPrestacion.TabIndex = 63
        Me.pib_agregarExamenPrestacion.TabStop = False
        '
        'pib_eliminarExamenPrestacion
        '
        Me.pib_eliminarExamenPrestacion.AccessibleDescription = "&Salir"
        Me.pib_eliminarExamenPrestacion.AccessibleName = "&Salir"
        Me.pib_eliminarExamenPrestacion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_eliminarExamenPrestacion.BackColor = System.Drawing.Color.Transparent
        Me.pib_eliminarExamenPrestacion.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pib_eliminarExamenPrestacion.Image = CType(resources.GetObject("pib_eliminarExamenPrestacion.Image"), System.Drawing.Image)
        Me.pib_eliminarExamenPrestacion.Location = New System.Drawing.Point(12, 46)
        Me.pib_eliminarExamenPrestacion.Name = "pib_eliminarExamenPrestacion"
        Me.pib_eliminarExamenPrestacion.Size = New System.Drawing.Size(35, 35)
        Me.pib_eliminarExamenPrestacion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pib_eliminarExamenPrestacion.TabIndex = 64
        Me.pib_eliminarExamenPrestacion.TabStop = False
        '
        'pib_grabarSolPabellon
        '
        Me.pib_grabarSolPabellon.AccessibleDescription = "&Grabar"
        Me.pib_grabarSolPabellon.AccessibleName = "&Grabar"
        Me.pib_grabarSolPabellon.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_grabarSolPabellon.BackColor = System.Drawing.Color.Transparent
        Me.pib_grabarSolPabellon.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pib_grabarSolPabellon.Image = CType(resources.GetObject("pib_grabarSolPabellon.Image"), System.Drawing.Image)
        Me.pib_grabarSolPabellon.Location = New System.Drawing.Point(12, 87)
        Me.pib_grabarSolPabellon.Name = "pib_grabarSolPabellon"
        Me.pib_grabarSolPabellon.Size = New System.Drawing.Size(35, 35)
        Me.pib_grabarSolPabellon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pib_grabarSolPabellon.TabIndex = 83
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
        Me.pib_imprimirComprobanteExLabor.Location = New System.Drawing.Point(12, 128)
        Me.pib_imprimirComprobanteExLabor.Name = "pib_imprimirComprobanteExLabor"
        Me.pib_imprimirComprobanteExLabor.Size = New System.Drawing.Size(35, 35)
        Me.pib_imprimirComprobanteExLabor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pib_imprimirComprobanteExLabor.TabIndex = 65
        Me.pib_imprimirComprobanteExLabor.TabStop = False
        Me.pib_imprimirComprobanteExLabor.Visible = False
        '
        'pibLabMoreInfo
        '
        Me.pibLabMoreInfo.BackColor = System.Drawing.Color.Transparent
        Me.pibLabMoreInfo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.pibLabMoreInfo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pibLabMoreInfo.Image = CType(resources.GetObject("pibLabMoreInfo.Image"), System.Drawing.Image)
        Me.pibLabMoreInfo.InitialImage = Nothing
        Me.pibLabMoreInfo.Location = New System.Drawing.Point(440, 8)
        Me.pibLabMoreInfo.Name = "pibLabMoreInfo"
        Me.pibLabMoreInfo.Size = New System.Drawing.Size(35, 35)
        Me.pibLabMoreInfo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pibLabMoreInfo.TabIndex = 65
        Me.pibLabMoreInfo.TabStop = False
        '
        'SolicitudBancoSangreAnalitica
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pibLabMoreInfo)
        Me.Controls.Add(Me.TableLayoutPanel2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.gbPrioridad)
        Me.Controls.Add(Me.lblIde)
        Me.Controls.Add(Me.lblFecha)
        Me.Controls.Add(Me.lblNombreMedico)
        Me.Controls.Add(Me.lblTituloMedico)
        Me.Controls.Add(Me.lblTituloFecha)
        Me.Controls.Add(Me.lbTitulolIde)
        Me.Controls.Add(Me.lblTitulo)
        Me.Controls.Add(Me.BindingNavigator1)
        Me.Name = "SolicitudBancoSangreAnalitica"
        Me.Size = New System.Drawing.Size(844, 320)
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNavigator1.ResumeLayout(False)
        Me.BindingNavigator1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbPrioridad.ResumeLayout(False)
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.DataGridViewExamenes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbBuscar.ResumeLayout(False)
        Me.gbBuscar.PerformLayout()
        CType(Me.grilla_DescExamenes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.pib_agregarExamenPrestacion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_eliminarExamenPrestacion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_imprimirComprobanteExLabor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pibLabMoreInfo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout

End Sub

    Friend WithEvents BindingSource1 As BindingSource
    Friend WithEvents BindingNavigator1 As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents iconos As ImageList
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents gbPrioridad As GroupBox
    Friend WithEvents cmbPrioridad As ComboBox
    Friend WithEvents lblIde As Label
    Friend WithEvents lblFecha As Label
    Friend WithEvents lblNombreMedico As Label
    Friend WithEvents lblTituloMedico As Label
    Friend WithEvents lblTituloFecha As Label
    Friend WithEvents lbTitulolIde As Label
    Friend WithEvents lblTitulo As Label
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents DataGridViewExamenes As DataGridView
    Friend WithEvents colCod As DataGridViewTextBoxColumn
    Friend WithEvents colExamen As DataGridViewTextBoxColumn
    Friend WithEvents gbBuscar As GroupBox
    Friend WithEvents Txt_DescExamen As TextBox
    Friend WithEvents grilla_DescExamenes As DataGridView
    Friend WithEvents col_Codigo As DataGridViewTextBoxColumn
    Friend WithEvents col_Desc As DataGridViewTextBoxColumn
    Friend WithEvents pibLabMoreInfo As PictureBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pib_agregarExamenPrestacion As PictureBox
    Friend WithEvents pib_eliminarExamenPrestacion As PictureBox
    Friend WithEvents pib_grabarSolPabellon As PictureBox
    Friend WithEvents pib_imprimirComprobanteExLabor As PictureBox
End Class
