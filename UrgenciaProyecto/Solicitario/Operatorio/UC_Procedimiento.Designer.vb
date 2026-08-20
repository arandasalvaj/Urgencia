<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_Procedimiento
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
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UC_Procedimiento))
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.lblIde = New System.Windows.Forms.Label
        Me.lblFecha = New System.Windows.Forms.Label
        Me.lblNombreMedico = New System.Windows.Forms.Label
        Me.lblTituloMedico = New System.Windows.Forms.Label
        Me.lblTituloFecha = New System.Windows.Forms.Label
        Me.lbTitulolIde = New System.Windows.Forms.Label
        Me.BindingNavigator1 = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator
        Me.lblTitulo = New System.Windows.Forms.Label
        Me.gbbusquedaProcedimiento = New System.Windows.Forms.GroupBox
        Me.Txt_DescProced = New System.Windows.Forms.TextBox
        Me.grilla_DescProcedimiento = New System.Windows.Forms.DataGridView
        Me.col_Codigo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.col_Desc = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.gbProcedimientosRegistrados = New System.Windows.Forms.GroupBox
        Me.DataGridViewProcedimientos = New System.Windows.Forms.DataGridView
        Me.colCod = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.colExamen = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.consentimientoInformado = New System.Windows.Forms.DataGridViewButtonColumn
        Me.gbProcedimientosRecurrentes = New System.Windows.Forms.GroupBox
        Me.clb_procedimientos = New System.Windows.Forms.CheckedListBox
        Me.pib_grabarSolPabellon = New System.Windows.Forms.PictureBox
        Me.pib_imprimirProcedimiento = New System.Windows.Forms.PictureBox
        Me.pib_eliminarProcedimiento = New System.Windows.Forms.PictureBox
        Me.pib_agregarProcedimiento = New System.Windows.Forms.PictureBox
        Me.pib_LimpiarProcedimiento = New System.Windows.Forms.PictureBox
        Me.pbDebug = New System.Windows.Forms.PictureBox
        Me.BindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.iconos = New System.Windows.Forms.ImageList(Me.components)
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNavigator1.SuspendLayout()
        Me.gbbusquedaProcedimiento.SuspendLayout()
        CType(Me.grilla_DescProcedimiento, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbProcedimientosRegistrados.SuspendLayout()
        CType(Me.DataGridViewProcedimientos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbProcedimientosRecurrentes.SuspendLayout()
        CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_imprimirProcedimiento, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_eliminarProcedimiento, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_agregarProcedimiento, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_LimpiarProcedimiento, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblIde
        '
        Me.lblIde.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblIde.AutoSize = True
        Me.lblIde.Location = New System.Drawing.Point(752, 33)
        Me.lblIde.Name = "lblIde"
        Me.lblIde.Size = New System.Drawing.Size(32, 13)
        Me.lblIde.TabIndex = 127
        Me.lblIde.Text = "lblIde"
        '
        'lblFecha
        '
        Me.lblFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Location = New System.Drawing.Point(566, 33)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(47, 13)
        Me.lblFecha.TabIndex = 126
        Me.lblFecha.Text = "lblFecha"
        '
        'lblNombreMedico
        '
        Me.lblNombreMedico.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNombreMedico.AutoSize = True
        Me.lblNombreMedico.Location = New System.Drawing.Point(566, 13)
        Me.lblNombreMedico.Name = "lblNombreMedico"
        Me.lblNombreMedico.Size = New System.Drawing.Size(52, 13)
        Me.lblNombreMedico.TabIndex = 125
        Me.lblNombreMedico.Text = "lblMedico"
        '
        'lblTituloMedico
        '
        Me.lblTituloMedico.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTituloMedico.AutoSize = True
        Me.lblTituloMedico.Location = New System.Drawing.Point(515, 13)
        Me.lblTituloMedico.Name = "lblTituloMedico"
        Me.lblTituloMedico.Size = New System.Drawing.Size(45, 13)
        Me.lblTituloMedico.TabIndex = 124
        Me.lblTituloMedico.Text = "Medico:"
        '
        'lblTituloFecha
        '
        Me.lblTituloFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTituloFecha.AutoSize = True
        Me.lblTituloFecha.Location = New System.Drawing.Point(515, 33)
        Me.lblTituloFecha.Name = "lblTituloFecha"
        Me.lblTituloFecha.Size = New System.Drawing.Size(40, 13)
        Me.lblTituloFecha.TabIndex = 123
        Me.lblTituloFecha.Text = "Fecha:"
        '
        'lbTitulolIde
        '
        Me.lbTitulolIde.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbTitulolIde.AutoSize = True
        Me.lbTitulolIde.Location = New System.Drawing.Point(678, 33)
        Me.lbTitulolIde.Name = "lbTitulolIde"
        Me.lbTitulolIde.Size = New System.Drawing.Size(68, 13)
        Me.lbTitulolIde.TabIndex = 122
        Me.lbTitulolIde.Text = "Identificador:"
        '
        'BindingNavigator1
        '
        Me.BindingNavigator1.AddNewItem = Nothing
        Me.BindingNavigator1.CountItem = Me.BindingNavigatorCountItem
        Me.BindingNavigator1.DeleteItem = Nothing
        Me.BindingNavigator1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BindingNavigator1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2})
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 519)
        Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
        Me.BindingNavigator1.Size = New System.Drawing.Size(844, 25)
        Me.BindingNavigator1.TabIndex = 121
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
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitulo.Location = New System.Drawing.Point(58, 4)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(215, 25)
        Me.lblTitulo.TabIndex = 120
        Me.lblTitulo.Text = "PROCEDIMIENTOS"
        '
        'gbbusquedaProcedimiento
        '
        Me.gbbusquedaProcedimiento.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbbusquedaProcedimiento.Controls.Add(Me.Txt_DescProced)
        Me.gbbusquedaProcedimiento.Controls.Add(Me.grilla_DescProcedimiento)
        Me.gbbusquedaProcedimiento.Location = New System.Drawing.Point(515, 49)
        Me.gbbusquedaProcedimiento.Name = "gbbusquedaProcedimiento"
        Me.gbbusquedaProcedimiento.Size = New System.Drawing.Size(323, 458)
        Me.gbbusquedaProcedimiento.TabIndex = 119
        Me.gbbusquedaProcedimiento.TabStop = False
        Me.gbbusquedaProcedimiento.Text = "Buscador"
        '
        'Txt_DescProced
        '
        Me.Txt_DescProced.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.Txt_DescProced.Dock = System.Windows.Forms.DockStyle.Top
        Me.Txt_DescProced.Location = New System.Drawing.Point(3, 16)
        Me.Txt_DescProced.Name = "Txt_DescProced"
        Me.Txt_DescProced.Size = New System.Drawing.Size(317, 20)
        Me.Txt_DescProced.TabIndex = 0
        '
        'grilla_DescProcedimiento
        '
        Me.grilla_DescProcedimiento.AllowUserToAddRows = False
        Me.grilla_DescProcedimiento.AllowUserToDeleteRows = False
        Me.grilla_DescProcedimiento.AllowUserToResizeColumns = False
        Me.grilla_DescProcedimiento.AllowUserToResizeRows = False
        Me.grilla_DescProcedimiento.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grilla_DescProcedimiento.BackgroundColor = System.Drawing.SystemColors.ControlLight
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grilla_DescProcedimiento.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle7
        Me.grilla_DescProcedimiento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grilla_DescProcedimiento.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.col_Codigo, Me.col_Desc})
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grilla_DescProcedimiento.DefaultCellStyle = DataGridViewCellStyle8
        Me.grilla_DescProcedimiento.Location = New System.Drawing.Point(3, 42)
        Me.grilla_DescProcedimiento.MultiSelect = False
        Me.grilla_DescProcedimiento.Name = "grilla_DescProcedimiento"
        Me.grilla_DescProcedimiento.ReadOnly = True
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grilla_DescProcedimiento.RowHeadersDefaultCellStyle = DataGridViewCellStyle9
        Me.grilla_DescProcedimiento.RowHeadersVisible = False
        Me.grilla_DescProcedimiento.Size = New System.Drawing.Size(317, 410)
        Me.grilla_DescProcedimiento.TabIndex = 71
        '
        'col_Codigo
        '
        Me.col_Codigo.HeaderText = "Codigo Procedimiento"
        Me.col_Codigo.Name = "col_Codigo"
        Me.col_Codigo.ReadOnly = True
        Me.col_Codigo.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.col_Codigo.Visible = False
        Me.col_Codigo.Width = 320
        '
        'col_Desc
        '
        Me.col_Desc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.col_Desc.HeaderText = "Procedimientos buscados"
        Me.col_Desc.Name = "col_Desc"
        Me.col_Desc.ReadOnly = True
        '
        'gbProcedimientosRegistrados
        '
        Me.gbProcedimientosRegistrados.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbProcedimientosRegistrados.Controls.Add(Me.DataGridViewProcedimientos)
        Me.gbProcedimientosRegistrados.Location = New System.Drawing.Point(7, 227)
        Me.gbProcedimientosRegistrados.Name = "gbProcedimientosRegistrados"
        Me.gbProcedimientosRegistrados.Size = New System.Drawing.Size(446, 280)
        Me.gbProcedimientosRegistrados.TabIndex = 118
        Me.gbProcedimientosRegistrados.TabStop = False
        Me.gbProcedimientosRegistrados.Text = "Procedimientos Registrados"
        '
        'DataGridViewProcedimientos
        '
        Me.DataGridViewProcedimientos.AllowUserToAddRows = False
        Me.DataGridViewProcedimientos.AllowUserToDeleteRows = False
        Me.DataGridViewProcedimientos.AllowUserToResizeColumns = False
        Me.DataGridViewProcedimientos.AllowUserToResizeRows = False
        Me.DataGridViewProcedimientos.BackgroundColor = System.Drawing.SystemColors.ControlLight
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewProcedimientos.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle10
        Me.DataGridViewProcedimientos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewProcedimientos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colCod, Me.colExamen, Me.consentimientoInformado})
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewProcedimientos.DefaultCellStyle = DataGridViewCellStyle11
        Me.DataGridViewProcedimientos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridViewProcedimientos.Location = New System.Drawing.Point(3, 16)
        Me.DataGridViewProcedimientos.Name = "DataGridViewProcedimientos"
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewProcedimientos.RowHeadersDefaultCellStyle = DataGridViewCellStyle12
        Me.DataGridViewProcedimientos.RowHeadersVisible = False
        Me.DataGridViewProcedimientos.Size = New System.Drawing.Size(440, 261)
        Me.DataGridViewProcedimientos.TabIndex = 72
        '
        'colCod
        '
        Me.colCod.HeaderText = "Codigo"
        Me.colCod.Name = "colCod"
        Me.colCod.ReadOnly = True
        Me.colCod.Visible = False
        '
        'colExamen
        '
        Me.colExamen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.colExamen.HeaderText = "Procedimientos registrados"
        Me.colExamen.Name = "colExamen"
        Me.colExamen.ReadOnly = True
        '
        'consentimientoInformado
        '
        Me.consentimientoInformado.HeaderText = "Consentimiento"
        Me.consentimientoInformado.Name = "consentimientoInformado"
        Me.consentimientoInformado.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.consentimientoInformado.Text = "Generar"
        Me.consentimientoInformado.Visible = False
        Me.consentimientoInformado.Width = 80
        '
        'gbProcedimientosRecurrentes
        '
        Me.gbProcedimientosRecurrentes.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbProcedimientosRecurrentes.Controls.Add(Me.clb_procedimientos)
        Me.gbProcedimientosRecurrentes.Location = New System.Drawing.Point(7, 49)
        Me.gbProcedimientosRecurrentes.Name = "gbProcedimientosRecurrentes"
        Me.gbProcedimientosRecurrentes.Size = New System.Drawing.Size(446, 172)
        Me.gbProcedimientosRecurrentes.TabIndex = 117
        Me.gbProcedimientosRecurrentes.TabStop = False
        Me.gbProcedimientosRecurrentes.Text = "Prodecimientos recurrentes:"
        '
        'clb_procedimientos
        '
        Me.clb_procedimientos.BackColor = System.Drawing.SystemColors.Control
        Me.clb_procedimientos.CheckOnClick = True
        Me.clb_procedimientos.ColumnWidth = 220
        Me.clb_procedimientos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.clb_procedimientos.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.clb_procedimientos.FormattingEnabled = True
        Me.clb_procedimientos.HorizontalScrollbar = True
        Me.clb_procedimientos.Location = New System.Drawing.Point(3, 16)
        Me.clb_procedimientos.Name = "clb_procedimientos"
        Me.clb_procedimientos.Size = New System.Drawing.Size(440, 139)
        Me.clb_procedimientos.Sorted = True
        Me.clb_procedimientos.TabIndex = 69
        '
        'pib_grabarSolPabellon
        '
        Me.pib_grabarSolPabellon.AccessibleDescription = "&Grabar"
        Me.pib_grabarSolPabellon.AccessibleName = "&Grabar"
        Me.pib_grabarSolPabellon.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_grabarSolPabellon.BackColor = System.Drawing.Color.Transparent
        Me.pib_grabarSolPabellon.Image = CType(resources.GetObject("pib_grabarSolPabellon.Image"), System.Drawing.Image)
        Me.pib_grabarSolPabellon.Location = New System.Drawing.Point(459, 401)
        Me.pib_grabarSolPabellon.Name = "pib_grabarSolPabellon"
        Me.pib_grabarSolPabellon.Size = New System.Drawing.Size(50, 50)
        Me.pib_grabarSolPabellon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pib_grabarSolPabellon.TabIndex = 116
        Me.pib_grabarSolPabellon.TabStop = False
        Me.pib_grabarSolPabellon.Tag = "&Grabar"
        '
        'pib_imprimirProcedimiento
        '
        Me.pib_imprimirProcedimiento.AccessibleDescription = "&Imprimir"
        Me.pib_imprimirProcedimiento.AccessibleName = "&Imprimir"
        Me.pib_imprimirProcedimiento.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_imprimirProcedimiento.BackColor = System.Drawing.Color.Transparent
        Me.pib_imprimirProcedimiento.Image = CType(resources.GetObject("pib_imprimirProcedimiento.Image"), System.Drawing.Image)
        Me.pib_imprimirProcedimiento.Location = New System.Drawing.Point(459, 457)
        Me.pib_imprimirProcedimiento.Name = "pib_imprimirProcedimiento"
        Me.pib_imprimirProcedimiento.Size = New System.Drawing.Size(50, 50)
        Me.pib_imprimirProcedimiento.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pib_imprimirProcedimiento.TabIndex = 115
        Me.pib_imprimirProcedimiento.TabStop = False
        '
        'pib_eliminarProcedimiento
        '
        Me.pib_eliminarProcedimiento.AccessibleDescription = "&Salir"
        Me.pib_eliminarProcedimiento.AccessibleName = "&Salir"
        Me.pib_eliminarProcedimiento.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_eliminarProcedimiento.BackColor = System.Drawing.Color.Transparent
        Me.pib_eliminarProcedimiento.Image = CType(resources.GetObject("pib_eliminarProcedimiento.Image"), System.Drawing.Image)
        Me.pib_eliminarProcedimiento.Location = New System.Drawing.Point(459, 296)
        Me.pib_eliminarProcedimiento.Name = "pib_eliminarProcedimiento"
        Me.pib_eliminarProcedimiento.Size = New System.Drawing.Size(50, 50)
        Me.pib_eliminarProcedimiento.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pib_eliminarProcedimiento.TabIndex = 114
        Me.pib_eliminarProcedimiento.TabStop = False
        '
        'pib_agregarProcedimiento
        '
        Me.pib_agregarProcedimiento.AccessibleDescription = "&Salir"
        Me.pib_agregarProcedimiento.AccessibleName = "&Salir"
        Me.pib_agregarProcedimiento.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_agregarProcedimiento.BackColor = System.Drawing.Color.Transparent
        Me.pib_agregarProcedimiento.Image = CType(resources.GetObject("pib_agregarProcedimiento.Image"), System.Drawing.Image)
        Me.pib_agregarProcedimiento.Location = New System.Drawing.Point(459, 240)
        Me.pib_agregarProcedimiento.Name = "pib_agregarProcedimiento"
        Me.pib_agregarProcedimiento.Size = New System.Drawing.Size(50, 50)
        Me.pib_agregarProcedimiento.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pib_agregarProcedimiento.TabIndex = 113
        Me.pib_agregarProcedimiento.TabStop = False
        '
        'pib_LimpiarProcedimiento
        '
        Me.pib_LimpiarProcedimiento.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_LimpiarProcedimiento.BackColor = System.Drawing.Color.Transparent
        Me.pib_LimpiarProcedimiento.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.pib_LimpiarProcedimiento.Image = CType(resources.GetObject("pib_LimpiarProcedimiento.Image"), System.Drawing.Image)
        Me.pib_LimpiarProcedimiento.InitialImage = Nothing
        Me.pib_LimpiarProcedimiento.Location = New System.Drawing.Point(459, 49)
        Me.pib_LimpiarProcedimiento.Name = "pib_LimpiarProcedimiento"
        Me.pib_LimpiarProcedimiento.Size = New System.Drawing.Size(50, 50)
        Me.pib_LimpiarProcedimiento.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pib_LimpiarProcedimiento.TabIndex = 112
        Me.pib_LimpiarProcedimiento.TabStop = False
        '
        'pbDebug
        '
        Me.pbDebug.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pbDebug.Location = New System.Drawing.Point(823, 520)
        Me.pbDebug.Name = "pbDebug"
        Me.pbDebug.Size = New System.Drawing.Size(21, 24)
        Me.pbDebug.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbDebug.TabIndex = 149
        Me.pbDebug.TabStop = False
        Me.pbDebug.Visible = False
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
        'UC_Procedimiento
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pbDebug)
        Me.Controls.Add(Me.lblIde)
        Me.Controls.Add(Me.lblFecha)
        Me.Controls.Add(Me.lblNombreMedico)
        Me.Controls.Add(Me.lblTituloMedico)
        Me.Controls.Add(Me.lblTituloFecha)
        Me.Controls.Add(Me.lbTitulolIde)
        Me.Controls.Add(Me.BindingNavigator1)
        Me.Controls.Add(Me.lblTitulo)
        Me.Controls.Add(Me.gbbusquedaProcedimiento)
        Me.Controls.Add(Me.gbProcedimientosRegistrados)
        Me.Controls.Add(Me.gbProcedimientosRecurrentes)
        Me.Controls.Add(Me.pib_grabarSolPabellon)
        Me.Controls.Add(Me.pib_imprimirProcedimiento)
        Me.Controls.Add(Me.pib_eliminarProcedimiento)
        Me.Controls.Add(Me.pib_agregarProcedimiento)
        Me.Controls.Add(Me.pib_LimpiarProcedimiento)
        Me.Name = "UC_Procedimiento"
        Me.Size = New System.Drawing.Size(844, 544)
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNavigator1.ResumeLayout(False)
        Me.BindingNavigator1.PerformLayout()
        Me.gbbusquedaProcedimiento.ResumeLayout(False)
        Me.gbbusquedaProcedimiento.PerformLayout()
        CType(Me.grilla_DescProcedimiento, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbProcedimientosRegistrados.ResumeLayout(False)
        CType(Me.DataGridViewProcedimientos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbProcedimientosRecurrentes.ResumeLayout(False)
        CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_imprimirProcedimiento, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_eliminarProcedimiento, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_agregarProcedimiento, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_LimpiarProcedimiento, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblIde As System.Windows.Forms.Label
    Friend WithEvents lblFecha As System.Windows.Forms.Label
    Friend WithEvents lblNombreMedico As System.Windows.Forms.Label
    Friend WithEvents lblTituloMedico As System.Windows.Forms.Label
    Friend WithEvents lblTituloFecha As System.Windows.Forms.Label
    Friend WithEvents lbTitulolIde As System.Windows.Forms.Label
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
    Friend WithEvents lblTitulo As System.Windows.Forms.Label
    Friend WithEvents gbbusquedaProcedimiento As System.Windows.Forms.GroupBox
    Friend WithEvents Txt_DescProced As System.Windows.Forms.TextBox
    Friend WithEvents grilla_DescProcedimiento As System.Windows.Forms.DataGridView
    Friend WithEvents col_Codigo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents col_Desc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gbProcedimientosRegistrados As System.Windows.Forms.GroupBox
    Friend WithEvents DataGridViewProcedimientos As System.Windows.Forms.DataGridView
    Friend WithEvents colCod As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colExamen As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents consentimientoInformado As System.Windows.Forms.DataGridViewButtonColumn
    Friend WithEvents gbProcedimientosRecurrentes As System.Windows.Forms.GroupBox
    Friend WithEvents clb_procedimientos As System.Windows.Forms.CheckedListBox
    Friend WithEvents pib_grabarSolPabellon As System.Windows.Forms.PictureBox
    Friend WithEvents pib_imprimirProcedimiento As System.Windows.Forms.PictureBox
    Friend WithEvents pib_eliminarProcedimiento As System.Windows.Forms.PictureBox
    Friend WithEvents pib_agregarProcedimiento As System.Windows.Forms.PictureBox
    Friend WithEvents pib_LimpiarProcedimiento As System.Windows.Forms.PictureBox
    Friend WithEvents pbDebug As System.Windows.Forms.PictureBox
    Friend WithEvents BindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents iconos As System.Windows.Forms.ImageList

End Class
