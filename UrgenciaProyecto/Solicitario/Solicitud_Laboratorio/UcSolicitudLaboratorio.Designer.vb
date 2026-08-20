<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcSolicitudLaboratorio
    Inherits System.Windows.Forms.UserControl

    'UserControl1 reemplaza a Dispose para limpiar la lista de componentes.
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UcSolicitudLaboratorio))
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.DataGridViewExamenes = New System.Windows.Forms.DataGridView()
        Me.colCod = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colExamen = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.pib_agregarExamenPrestacion = New System.Windows.Forms.PictureBox()
        Me.pib_eliminarExamenPrestacion = New System.Windows.Forms.PictureBox()
        Me.pib_grabarSolPabellon = New System.Windows.Forms.PictureBox()
        Me.pib_imprimirComprobanteExLabor = New System.Windows.Forms.PictureBox()
        Me.gbBuscar = New System.Windows.Forms.GroupBox()
        Me.Txt_DescExamen = New System.Windows.Forms.TextBox()
        Me.grilla_DescExamenes = New System.Windows.Forms.DataGridView()
        Me.col_Codigo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.col_Desc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pibLabMoreInfo = New System.Windows.Forms.PictureBox()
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
        Me.lblIde = New System.Windows.Forms.Label()
        Me.lblFecha = New System.Windows.Forms.Label()
        Me.lblNombreMedico = New System.Windows.Forms.Label()
        Me.lblTituloMedico = New System.Windows.Forms.Label()
        Me.lblTituloFecha = New System.Windows.Forms.Label()
        Me.lbTitulolIde = New System.Windows.Forms.Label()
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.gbPrioridad = New System.Windows.Forms.GroupBox()
        Me.cmbPrioridad = New System.Windows.Forms.ComboBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.pbDebug = New System.Windows.Forms.PictureBox()
        Me.iconos = New System.Windows.Forms.ImageList(Me.components)
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.TabControl2 = New System.Windows.Forms.TabControl()
        Me.tpSolicitudExamenTipo1 = New System.Windows.Forms.TabPage()
        Me.pnlFavoritosLab = New System.Windows.Forms.Panel()
        Me.flwpnlTiposExamenesLab = New System.Windows.Forms.FlowLayoutPanel()
        Me.flwpnlExamenesBioquimicos = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnlTituloExamenesBioquimicos = New System.Windows.Forms.Panel()
        Me.lblSubtituloExemenesBioquimicos = New System.Windows.Forms.Label()
        Me.lblTituloExemenesBioquimicos = New System.Windows.Forms.Label()
        Me.flwpnlExamenesUrinaria = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnlTituloExamenesUrinaria = New System.Windows.Forms.Panel()
        Me.lblTituloExemenesUrinaria = New System.Windows.Forms.Label()
        Me.flwpnlExamenesBioquimica = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnlTituloExamenesBioquimica = New System.Windows.Forms.Panel()
        Me.lblTituloExemenesBioquimica = New System.Windows.Forms.Label()
        Me.flwpnlExamenesHormonales = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnlTituloExamenesHormonales = New System.Windows.Forms.Panel()
        Me.lblSubtituloExemenesHormonales = New System.Windows.Forms.Label()
        Me.lblTituloExemenesHormonales = New System.Windows.Forms.Label()
        Me.flwpnlExamenesInmunoquimicos = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnlTituloExamenesInmunoquimicos = New System.Windows.Forms.Panel()
        Me.lblSubtituloExemenesInmunoquimicos = New System.Windows.Forms.Label()
        Me.lblTituloExemenesInmunoquimicos = New System.Windows.Forms.Label()
        Me.flwpnlExamenesHematologicos = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnlTituloExamenesHematologicos = New System.Windows.Forms.Panel()
        Me.lblSubtituloExemenesHematologicos = New System.Windows.Forms.Label()
        Me.lblTituloExemenesHematologicos = New System.Windows.Forms.Label()
        Me.flwpnlExamenesBancoSangre = New System.Windows.Forms.FlowLayoutPanel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.lblSubtituloExemenesBancoSangre = New System.Windows.Forms.Label()
        Me.lblTituloExemenesBancoSangre = New System.Windows.Forms.Label()
        Me.tpSolicitudExamenTipo2 = New System.Windows.Forms.TabPage()
        Me.clb_examenLaboratorio = New System.Windows.Forms.CheckedListBox()
        Me.BindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.TableLayoutPanel2.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.DataGridViewExamenes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.pib_agregarExamenPrestacion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_eliminarExamenPrestacion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_imprimirComprobanteExLabor, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbBuscar.SuspendLayout()
        CType(Me.grilla_DescExamenes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pibLabMoreInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNavigator1.SuspendLayout()
        Me.gbPrioridad.SuspendLayout()
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl2.SuspendLayout()
        Me.tpSolicitudExamenTipo1.SuspendLayout()
        Me.pnlFavoritosLab.SuspendLayout()
        Me.flwpnlTiposExamenesLab.SuspendLayout()
        Me.flwpnlExamenesBioquimicos.SuspendLayout()
        Me.pnlTituloExamenesBioquimicos.SuspendLayout()
        Me.flwpnlExamenesUrinaria.SuspendLayout()
        Me.pnlTituloExamenesUrinaria.SuspendLayout()
        Me.flwpnlExamenesBioquimica.SuspendLayout()
        Me.pnlTituloExamenesBioquimica.SuspendLayout()
        Me.flwpnlExamenesHormonales.SuspendLayout()
        Me.pnlTituloExamenesHormonales.SuspendLayout()
        Me.flwpnlExamenesInmunoquimicos.SuspendLayout()
        Me.pnlTituloExamenesInmunoquimicos.SuspendLayout()
        Me.flwpnlExamenesHematologicos.SuspendLayout()
        Me.pnlTituloExamenesHematologicos.SuspendLayout()
        Me.flwpnlExamenesBancoSangre.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.tpSolicitudExamenTipo2.SuspendLayout()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        Me.TableLayoutPanel2.Controls.Add(Me.Panel2, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.gbBuscar, 2, 0)
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(5, 88)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 2
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(1129, 459)
        Me.TableLayoutPanel2.TabIndex = 98
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.DataGridViewExamenes)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.Location = New System.Drawing.Point(3, 3)
        Me.GroupBox2.Name = "GroupBox2"
        Me.TableLayoutPanel2.SetRowSpan(Me.GroupBox2, 2)
        Me.GroupBox2.Size = New System.Drawing.Size(526, 453)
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
        Me.DataGridViewExamenes.Size = New System.Drawing.Size(520, 434)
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
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.pib_agregarExamenPrestacion)
        Me.Panel2.Controls.Add(Me.pib_eliminarExamenPrestacion)
        Me.Panel2.Controls.Add(Me.pib_grabarSolPabellon)
        Me.Panel2.Controls.Add(Me.pib_imprimirComprobanteExLabor)
        Me.Panel2.Location = New System.Drawing.Point(535, 3)
        Me.Panel2.Name = "Panel2"
        Me.TableLayoutPanel2.SetRowSpan(Me.Panel2, 2)
        Me.Panel2.Size = New System.Drawing.Size(59, 355)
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
        Me.pib_eliminarExamenPrestacion.Location = New System.Drawing.Point(12, 45)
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
        Me.pib_imprimirComprobanteExLabor.Location = New System.Drawing.Point(12, 129)
        Me.pib_imprimirComprobanteExLabor.Name = "pib_imprimirComprobanteExLabor"
        Me.pib_imprimirComprobanteExLabor.Size = New System.Drawing.Size(35, 35)
        Me.pib_imprimirComprobanteExLabor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pib_imprimirComprobanteExLabor.TabIndex = 65
        Me.pib_imprimirComprobanteExLabor.TabStop = False
        '
        'gbBuscar
        '
        Me.gbBuscar.BackColor = System.Drawing.Color.Transparent
        Me.gbBuscar.Controls.Add(Me.Txt_DescExamen)
        Me.gbBuscar.Controls.Add(Me.grilla_DescExamenes)
        Me.gbBuscar.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbBuscar.Location = New System.Drawing.Point(600, 3)
        Me.gbBuscar.Name = "gbBuscar"
        Me.TableLayoutPanel2.SetRowSpan(Me.gbBuscar, 2)
        Me.gbBuscar.Size = New System.Drawing.Size(526, 453)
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
        Me.Txt_DescExamen.Size = New System.Drawing.Size(514, 20)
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
        Me.grilla_DescExamenes.Size = New System.Drawing.Size(520, 408)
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
        'pibLabMoreInfo
        '
        Me.pibLabMoreInfo.BackColor = System.Drawing.Color.Transparent
        Me.pibLabMoreInfo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.pibLabMoreInfo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pibLabMoreInfo.Image = CType(resources.GetObject("pibLabMoreInfo.Image"), System.Drawing.Image)
        Me.pibLabMoreInfo.InitialImage = Nothing
        Me.pibLabMoreInfo.Location = New System.Drawing.Point(540, 6)
        Me.pibLabMoreInfo.Name = "pibLabMoreInfo"
        Me.pibLabMoreInfo.Size = New System.Drawing.Size(35, 35)
        Me.pibLabMoreInfo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pibLabMoreInfo.TabIndex = 65
        Me.pibLabMoreInfo.TabStop = False
        '
        'BindingNavigator1
        '
        Me.BindingNavigator1.AddNewItem = Nothing
        Me.BindingNavigator1.CountItem = Me.BindingNavigatorCountItem
        Me.BindingNavigator1.DeleteItem = Nothing
        Me.BindingNavigator1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BindingNavigator1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2})
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 553)
        Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
        Me.BindingNavigator1.Size = New System.Drawing.Size(1139, 25)
        Me.BindingNavigator1.TabIndex = 99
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
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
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
        'lblIde
        '
        Me.lblIde.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblIde.AutoSize = True
        Me.lblIde.Location = New System.Drawing.Point(1061, 28)
        Me.lblIde.Name = "lblIde"
        Me.lblIde.Size = New System.Drawing.Size(32, 13)
        Me.lblIde.TabIndex = 130
        Me.lblIde.Text = "lblIde"
        '
        'lblFecha
        '
        Me.lblFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Location = New System.Drawing.Point(875, 28)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(47, 13)
        Me.lblFecha.TabIndex = 129
        Me.lblFecha.Text = "lblFecha"
        '
        'lblNombreMedico
        '
        Me.lblNombreMedico.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNombreMedico.AutoSize = True
        Me.lblNombreMedico.Location = New System.Drawing.Point(875, 8)
        Me.lblNombreMedico.Name = "lblNombreMedico"
        Me.lblNombreMedico.Size = New System.Drawing.Size(52, 13)
        Me.lblNombreMedico.TabIndex = 128
        Me.lblNombreMedico.Text = "lblMedico"
        '
        'lblTituloMedico
        '
        Me.lblTituloMedico.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTituloMedico.AutoSize = True
        Me.lblTituloMedico.Location = New System.Drawing.Point(824, 8)
        Me.lblTituloMedico.Name = "lblTituloMedico"
        Me.lblTituloMedico.Size = New System.Drawing.Size(45, 13)
        Me.lblTituloMedico.TabIndex = 127
        Me.lblTituloMedico.Text = "Medico:"
        '
        'lblTituloFecha
        '
        Me.lblTituloFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTituloFecha.AutoSize = True
        Me.lblTituloFecha.Location = New System.Drawing.Point(824, 28)
        Me.lblTituloFecha.Name = "lblTituloFecha"
        Me.lblTituloFecha.Size = New System.Drawing.Size(40, 13)
        Me.lblTituloFecha.TabIndex = 126
        Me.lblTituloFecha.Text = "Fecha:"
        '
        'lbTitulolIde
        '
        Me.lbTitulolIde.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbTitulolIde.AutoSize = True
        Me.lbTitulolIde.Location = New System.Drawing.Point(987, 28)
        Me.lbTitulolIde.Name = "lbTitulolIde"
        Me.lbTitulolIde.Size = New System.Drawing.Size(68, 13)
        Me.lbTitulolIde.TabIndex = 125
        Me.lbTitulolIde.Text = "Identificador:"
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitulo.Location = New System.Drawing.Point(68, 18)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(305, 25)
        Me.lblTitulo.TabIndex = 124
        Me.lblTitulo.Text = "EXÁMENES LABORATORIO"
        '
        'gbPrioridad
        '
        Me.gbPrioridad.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbPrioridad.Controls.Add(Me.cmbPrioridad)
        Me.gbPrioridad.Location = New System.Drawing.Point(7, 42)
        Me.gbPrioridad.Name = "gbPrioridad"
        Me.gbPrioridad.Size = New System.Drawing.Size(1129, 40)
        Me.gbPrioridad.TabIndex = 131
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
        Me.cmbPrioridad.Size = New System.Drawing.Size(1123, 21)
        Me.cmbPrioridad.TabIndex = 0
        '
        'pbDebug
        '
        Me.pbDebug.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pbDebug.Location = New System.Drawing.Point(1113, 601)
        Me.pbDebug.Name = "pbDebug"
        Me.pbDebug.Size = New System.Drawing.Size(21, 24)
        Me.pbDebug.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbDebug.TabIndex = 132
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
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(18, 3)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(47, 40)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 133
        Me.PictureBox1.TabStop = False
        '
        'TabControl2
        '
        Me.TabControl2.Controls.Add(Me.tpSolicitudExamenTipo1)
        Me.TabControl2.Controls.Add(Me.tpSolicitudExamenTipo2)
        Me.TabControl2.Enabled = False
        Me.TabControl2.Location = New System.Drawing.Point(398, 8)
        Me.TabControl2.Name = "TabControl2"
        Me.TabControl2.SelectedIndex = 0
        Me.TabControl2.Size = New System.Drawing.Size(53, 28)
        Me.TabControl2.TabIndex = 134
        Me.TabControl2.Visible = False
        '
        'tpSolicitudExamenTipo1
        '
        Me.tpSolicitudExamenTipo1.Controls.Add(Me.pnlFavoritosLab)
        Me.tpSolicitudExamenTipo1.Location = New System.Drawing.Point(4, 22)
        Me.tpSolicitudExamenTipo1.Name = "tpSolicitudExamenTipo1"
        Me.tpSolicitudExamenTipo1.Padding = New System.Windows.Forms.Padding(3)
        Me.tpSolicitudExamenTipo1.Size = New System.Drawing.Size(45, 2)
        Me.tpSolicitudExamenTipo1.TabIndex = 0
        Me.tpSolicitudExamenTipo1.Text = "General"
        Me.tpSolicitudExamenTipo1.UseVisualStyleBackColor = True
        '
        'pnlFavoritosLab
        '
        Me.pnlFavoritosLab.AutoScroll = True
        Me.pnlFavoritosLab.Controls.Add(Me.flwpnlTiposExamenesLab)
        Me.pnlFavoritosLab.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlFavoritosLab.Location = New System.Drawing.Point(3, 3)
        Me.pnlFavoritosLab.Name = "pnlFavoritosLab"
        Me.pnlFavoritosLab.Size = New System.Drawing.Size(39, 0)
        Me.pnlFavoritosLab.TabIndex = 61
        '
        'flwpnlTiposExamenesLab
        '
        Me.flwpnlTiposExamenesLab.AutoSize = True
        Me.flwpnlTiposExamenesLab.Controls.Add(Me.flwpnlExamenesBioquimicos)
        Me.flwpnlTiposExamenesLab.Controls.Add(Me.flwpnlExamenesUrinaria)
        Me.flwpnlTiposExamenesLab.Controls.Add(Me.flwpnlExamenesBioquimica)
        Me.flwpnlTiposExamenesLab.Controls.Add(Me.flwpnlExamenesHormonales)
        Me.flwpnlTiposExamenesLab.Controls.Add(Me.flwpnlExamenesInmunoquimicos)
        Me.flwpnlTiposExamenesLab.Controls.Add(Me.flwpnlExamenesHematologicos)
        Me.flwpnlTiposExamenesLab.Controls.Add(Me.flwpnlExamenesBancoSangre)
        Me.flwpnlTiposExamenesLab.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flwpnlTiposExamenesLab.Location = New System.Drawing.Point(0, 3)
        Me.flwpnlTiposExamenesLab.Name = "flwpnlTiposExamenesLab"
        Me.flwpnlTiposExamenesLab.Size = New System.Drawing.Size(498, 332)
        Me.flwpnlTiposExamenesLab.TabIndex = 0
        '
        'flwpnlExamenesBioquimicos
        '
        Me.flwpnlExamenesBioquimicos.AutoSize = True
        Me.flwpnlExamenesBioquimicos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.flwpnlExamenesBioquimicos.Controls.Add(Me.pnlTituloExamenesBioquimicos)
        Me.flwpnlExamenesBioquimicos.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flwpnlExamenesBioquimicos.Location = New System.Drawing.Point(3, 3)
        Me.flwpnlExamenesBioquimicos.MaximumSize = New System.Drawing.Size(415, 2000000)
        Me.flwpnlExamenesBioquimicos.Name = "flwpnlExamenesBioquimicos"
        Me.flwpnlExamenesBioquimicos.Size = New System.Drawing.Size(415, 46)
        Me.flwpnlExamenesBioquimicos.TabIndex = 0
        '
        'pnlTituloExamenesBioquimicos
        '
        Me.pnlTituloExamenesBioquimicos.Controls.Add(Me.lblSubtituloExemenesBioquimicos)
        Me.pnlTituloExamenesBioquimicos.Controls.Add(Me.lblTituloExemenesBioquimicos)
        Me.pnlTituloExamenesBioquimicos.Location = New System.Drawing.Point(3, 3)
        Me.pnlTituloExamenesBioquimicos.Name = "pnlTituloExamenesBioquimicos"
        Me.pnlTituloExamenesBioquimicos.Size = New System.Drawing.Size(407, 38)
        Me.pnlTituloExamenesBioquimicos.TabIndex = 0
        '
        'lblSubtituloExemenesBioquimicos
        '
        Me.lblSubtituloExemenesBioquimicos.Location = New System.Drawing.Point(0, 19)
        Me.lblSubtituloExemenesBioquimicos.Name = "lblSubtituloExemenesBioquimicos"
        Me.lblSubtituloExemenesBioquimicos.Size = New System.Drawing.Size(407, 23)
        Me.lblSubtituloExemenesBioquimicos.TabIndex = 1
        Me.lblSubtituloExemenesBioquimicos.Text = "(TUBO VERDE, ROJO O AMARILLO, EXCEPTO SI DICE LO CONTRARIO)"
        Me.lblSubtituloExemenesBioquimicos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTituloExemenesBioquimicos
        '
        Me.lblTituloExemenesBioquimicos.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloExemenesBioquimicos.Location = New System.Drawing.Point(0, 6)
        Me.lblTituloExemenesBioquimicos.Name = "lblTituloExemenesBioquimicos"
        Me.lblTituloExemenesBioquimicos.Size = New System.Drawing.Size(407, 23)
        Me.lblTituloExemenesBioquimicos.TabIndex = 0
        Me.lblTituloExemenesBioquimicos.Text = "EXÁMENES BIOQUÍMICOS"
        Me.lblTituloExemenesBioquimicos.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'flwpnlExamenesUrinaria
        '
        Me.flwpnlExamenesUrinaria.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.flwpnlExamenesUrinaria.Controls.Add(Me.pnlTituloExamenesUrinaria)
        Me.flwpnlExamenesUrinaria.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flwpnlExamenesUrinaria.Location = New System.Drawing.Point(3, 55)
        Me.flwpnlExamenesUrinaria.MaximumSize = New System.Drawing.Size(415, 2000000)
        Me.flwpnlExamenesUrinaria.Name = "flwpnlExamenesUrinaria"
        Me.flwpnlExamenesUrinaria.Size = New System.Drawing.Size(415, 30)
        Me.flwpnlExamenesUrinaria.TabIndex = 4
        '
        'pnlTituloExamenesUrinaria
        '
        Me.pnlTituloExamenesUrinaria.Controls.Add(Me.lblTituloExemenesUrinaria)
        Me.pnlTituloExamenesUrinaria.Location = New System.Drawing.Point(3, 3)
        Me.pnlTituloExamenesUrinaria.Name = "pnlTituloExamenesUrinaria"
        Me.pnlTituloExamenesUrinaria.Size = New System.Drawing.Size(407, 22)
        Me.pnlTituloExamenesUrinaria.TabIndex = 2
        '
        'lblTituloExemenesUrinaria
        '
        Me.lblTituloExemenesUrinaria.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloExemenesUrinaria.Location = New System.Drawing.Point(0, 3)
        Me.lblTituloExemenesUrinaria.Name = "lblTituloExemenesUrinaria"
        Me.lblTituloExemenesUrinaria.Size = New System.Drawing.Size(407, 19)
        Me.lblTituloExemenesUrinaria.TabIndex = 0
        Me.lblTituloExemenesUrinaria.Text = "BIOQUIMICA URINARIA"
        Me.lblTituloExemenesUrinaria.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'flwpnlExamenesBioquimica
        '
        Me.flwpnlExamenesBioquimica.AutoSize = True
        Me.flwpnlExamenesBioquimica.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.flwpnlExamenesBioquimica.Controls.Add(Me.pnlTituloExamenesBioquimica)
        Me.flwpnlExamenesBioquimica.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flwpnlExamenesBioquimica.Location = New System.Drawing.Point(3, 91)
        Me.flwpnlExamenesBioquimica.MaximumSize = New System.Drawing.Size(415, 2000000)
        Me.flwpnlExamenesBioquimica.Name = "flwpnlExamenesBioquimica"
        Me.flwpnlExamenesBioquimica.Size = New System.Drawing.Size(415, 30)
        Me.flwpnlExamenesBioquimica.TabIndex = 1
        '
        'pnlTituloExamenesBioquimica
        '
        Me.pnlTituloExamenesBioquimica.Controls.Add(Me.lblTituloExemenesBioquimica)
        Me.pnlTituloExamenesBioquimica.Location = New System.Drawing.Point(3, 3)
        Me.pnlTituloExamenesBioquimica.Name = "pnlTituloExamenesBioquimica"
        Me.pnlTituloExamenesBioquimica.Size = New System.Drawing.Size(407, 22)
        Me.pnlTituloExamenesBioquimica.TabIndex = 3
        '
        'lblTituloExemenesBioquimica
        '
        Me.lblTituloExemenesBioquimica.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloExemenesBioquimica.Location = New System.Drawing.Point(0, 3)
        Me.lblTituloExemenesBioquimica.Name = "lblTituloExemenesBioquimica"
        Me.lblTituloExemenesBioquimica.Size = New System.Drawing.Size(407, 19)
        Me.lblTituloExemenesBioquimica.TabIndex = 0
        Me.lblTituloExemenesBioquimica.Text = "PERFILES BIOQUIMICA"
        Me.lblTituloExemenesBioquimica.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'flwpnlExamenesHormonales
        '
        Me.flwpnlExamenesHormonales.AutoSize = True
        Me.flwpnlExamenesHormonales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.flwpnlExamenesHormonales.Controls.Add(Me.pnlTituloExamenesHormonales)
        Me.flwpnlExamenesHormonales.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flwpnlExamenesHormonales.Location = New System.Drawing.Point(3, 127)
        Me.flwpnlExamenesHormonales.MaximumSize = New System.Drawing.Size(415, 2000000)
        Me.flwpnlExamenesHormonales.Name = "flwpnlExamenesHormonales"
        Me.flwpnlExamenesHormonales.Size = New System.Drawing.Size(415, 46)
        Me.flwpnlExamenesHormonales.TabIndex = 2
        '
        'pnlTituloExamenesHormonales
        '
        Me.pnlTituloExamenesHormonales.Controls.Add(Me.lblSubtituloExemenesHormonales)
        Me.pnlTituloExamenesHormonales.Controls.Add(Me.lblTituloExemenesHormonales)
        Me.pnlTituloExamenesHormonales.Location = New System.Drawing.Point(3, 3)
        Me.pnlTituloExamenesHormonales.Name = "pnlTituloExamenesHormonales"
        Me.pnlTituloExamenesHormonales.Size = New System.Drawing.Size(407, 38)
        Me.pnlTituloExamenesHormonales.TabIndex = 4
        '
        'lblSubtituloExemenesHormonales
        '
        Me.lblSubtituloExemenesHormonales.Location = New System.Drawing.Point(0, 16)
        Me.lblSubtituloExemenesHormonales.Name = "lblSubtituloExemenesHormonales"
        Me.lblSubtituloExemenesHormonales.Size = New System.Drawing.Size(407, 22)
        Me.lblSubtituloExemenesHormonales.TabIndex = 2
        Me.lblSubtituloExemenesHormonales.Text = "(TUBO VERDE, ROJO O AMARILLO, EXCEPTO SI DICE LO CONTRARIO)"
        Me.lblSubtituloExemenesHormonales.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblTituloExemenesHormonales
        '
        Me.lblTituloExemenesHormonales.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloExemenesHormonales.Location = New System.Drawing.Point(3, 0)
        Me.lblTituloExemenesHormonales.Name = "lblTituloExemenesHormonales"
        Me.lblTituloExemenesHormonales.Size = New System.Drawing.Size(404, 16)
        Me.lblTituloExemenesHormonales.TabIndex = 0
        Me.lblTituloExemenesHormonales.Text = "EXÁMENES HORMONALES"
        Me.lblTituloExemenesHormonales.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'flwpnlExamenesInmunoquimicos
        '
        Me.flwpnlExamenesInmunoquimicos.AutoSize = True
        Me.flwpnlExamenesInmunoquimicos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.flwpnlExamenesInmunoquimicos.Controls.Add(Me.pnlTituloExamenesInmunoquimicos)
        Me.flwpnlExamenesInmunoquimicos.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flwpnlExamenesInmunoquimicos.Location = New System.Drawing.Point(3, 179)
        Me.flwpnlExamenesInmunoquimicos.MaximumSize = New System.Drawing.Size(415, 2000000)
        Me.flwpnlExamenesInmunoquimicos.Name = "flwpnlExamenesInmunoquimicos"
        Me.flwpnlExamenesInmunoquimicos.Size = New System.Drawing.Size(415, 46)
        Me.flwpnlExamenesInmunoquimicos.TabIndex = 5
        '
        'pnlTituloExamenesInmunoquimicos
        '
        Me.pnlTituloExamenesInmunoquimicos.Controls.Add(Me.lblSubtituloExemenesInmunoquimicos)
        Me.pnlTituloExamenesInmunoquimicos.Controls.Add(Me.lblTituloExemenesInmunoquimicos)
        Me.pnlTituloExamenesInmunoquimicos.Location = New System.Drawing.Point(3, 3)
        Me.pnlTituloExamenesInmunoquimicos.Name = "pnlTituloExamenesInmunoquimicos"
        Me.pnlTituloExamenesInmunoquimicos.Size = New System.Drawing.Size(407, 38)
        Me.pnlTituloExamenesInmunoquimicos.TabIndex = 5
        '
        'lblSubtituloExemenesInmunoquimicos
        '
        Me.lblSubtituloExemenesInmunoquimicos.Location = New System.Drawing.Point(0, 16)
        Me.lblSubtituloExemenesInmunoquimicos.Name = "lblSubtituloExemenesInmunoquimicos"
        Me.lblSubtituloExemenesInmunoquimicos.Size = New System.Drawing.Size(407, 22)
        Me.lblSubtituloExemenesInmunoquimicos.TabIndex = 3
        Me.lblSubtituloExemenesInmunoquimicos.Text = "(TUBO VERDE, ROJO O AMARILLO, EXCEPTO SI DICE LO CONTRARIO)"
        Me.lblSubtituloExemenesInmunoquimicos.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblTituloExemenesInmunoquimicos
        '
        Me.lblTituloExemenesInmunoquimicos.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloExemenesInmunoquimicos.Location = New System.Drawing.Point(0, 3)
        Me.lblTituloExemenesInmunoquimicos.Name = "lblTituloExemenesInmunoquimicos"
        Me.lblTituloExemenesInmunoquimicos.Size = New System.Drawing.Size(407, 13)
        Me.lblTituloExemenesInmunoquimicos.TabIndex = 0
        Me.lblTituloExemenesInmunoquimicos.Text = "EXÁMENES INMUNOQUÍMICOS"
        Me.lblTituloExemenesInmunoquimicos.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'flwpnlExamenesHematologicos
        '
        Me.flwpnlExamenesHematologicos.AutoSize = True
        Me.flwpnlExamenesHematologicos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.flwpnlExamenesHematologicos.Controls.Add(Me.pnlTituloExamenesHematologicos)
        Me.flwpnlExamenesHematologicos.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flwpnlExamenesHematologicos.Location = New System.Drawing.Point(3, 231)
        Me.flwpnlExamenesHematologicos.MaximumSize = New System.Drawing.Size(415, 2000000)
        Me.flwpnlExamenesHematologicos.Name = "flwpnlExamenesHematologicos"
        Me.flwpnlExamenesHematologicos.Size = New System.Drawing.Size(415, 46)
        Me.flwpnlExamenesHematologicos.TabIndex = 6
        '
        'pnlTituloExamenesHematologicos
        '
        Me.pnlTituloExamenesHematologicos.Controls.Add(Me.lblSubtituloExemenesHematologicos)
        Me.pnlTituloExamenesHematologicos.Controls.Add(Me.lblTituloExemenesHematologicos)
        Me.pnlTituloExamenesHematologicos.Location = New System.Drawing.Point(3, 3)
        Me.pnlTituloExamenesHematologicos.Name = "pnlTituloExamenesHematologicos"
        Me.pnlTituloExamenesHematologicos.Size = New System.Drawing.Size(407, 38)
        Me.pnlTituloExamenesHematologicos.TabIndex = 6
        '
        'lblSubtituloExemenesHematologicos
        '
        Me.lblSubtituloExemenesHematologicos.Location = New System.Drawing.Point(0, 16)
        Me.lblSubtituloExemenesHematologicos.Name = "lblSubtituloExemenesHematologicos"
        Me.lblSubtituloExemenesHematologicos.Size = New System.Drawing.Size(407, 22)
        Me.lblSubtituloExemenesHematologicos.TabIndex = 4
        Me.lblSubtituloExemenesHematologicos.Text = "(TUBO LILA K2 EXCEPTO SI DICE LO CONTRARIO)"
        Me.lblSubtituloExemenesHematologicos.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblTituloExemenesHematologicos
        '
        Me.lblTituloExemenesHematologicos.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloExemenesHematologicos.Location = New System.Drawing.Point(6, 3)
        Me.lblTituloExemenesHematologicos.Name = "lblTituloExemenesHematologicos"
        Me.lblTituloExemenesHematologicos.Size = New System.Drawing.Size(401, 13)
        Me.lblTituloExemenesHematologicos.TabIndex = 0
        Me.lblTituloExemenesHematologicos.Text = "EXÁMENES HEMATÓLOGICOS"
        Me.lblTituloExemenesHematologicos.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'flwpnlExamenesBancoSangre
        '
        Me.flwpnlExamenesBancoSangre.AutoSize = True
        Me.flwpnlExamenesBancoSangre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.flwpnlExamenesBancoSangre.Controls.Add(Me.Panel3)
        Me.flwpnlExamenesBancoSangre.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flwpnlExamenesBancoSangre.Location = New System.Drawing.Point(3, 283)
        Me.flwpnlExamenesBancoSangre.MaximumSize = New System.Drawing.Size(415, 2000000)
        Me.flwpnlExamenesBancoSangre.Name = "flwpnlExamenesBancoSangre"
        Me.flwpnlExamenesBancoSangre.Size = New System.Drawing.Size(415, 46)
        Me.flwpnlExamenesBancoSangre.TabIndex = 3
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.lblSubtituloExemenesBancoSangre)
        Me.Panel3.Controls.Add(Me.lblTituloExemenesBancoSangre)
        Me.Panel3.Location = New System.Drawing.Point(3, 3)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(407, 38)
        Me.Panel3.TabIndex = 1
        '
        'lblSubtituloExemenesBancoSangre
        '
        Me.lblSubtituloExemenesBancoSangre.Location = New System.Drawing.Point(0, 19)
        Me.lblSubtituloExemenesBancoSangre.Name = "lblSubtituloExemenesBancoSangre"
        Me.lblSubtituloExemenesBancoSangre.Size = New System.Drawing.Size(407, 19)
        Me.lblSubtituloExemenesBancoSangre.TabIndex = 1
        Me.lblSubtituloExemenesBancoSangre.Text = "(INCLUIR TUBO LILA 4 ML / MENORES DE 6 MESES 0.5 ML)"
        Me.lblSubtituloExemenesBancoSangre.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblTituloExemenesBancoSangre
        '
        Me.lblTituloExemenesBancoSangre.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloExemenesBancoSangre.Location = New System.Drawing.Point(0, 6)
        Me.lblTituloExemenesBancoSangre.Name = "lblTituloExemenesBancoSangre"
        Me.lblTituloExemenesBancoSangre.Size = New System.Drawing.Size(407, 13)
        Me.lblTituloExemenesBancoSangre.TabIndex = 0
        Me.lblTituloExemenesBancoSangre.Text = "EXÁMENES BANCO DE SANGRE"
        Me.lblTituloExemenesBancoSangre.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'tpSolicitudExamenTipo2
        '
        Me.tpSolicitudExamenTipo2.Controls.Add(Me.clb_examenLaboratorio)
        Me.tpSolicitudExamenTipo2.Location = New System.Drawing.Point(4, 22)
        Me.tpSolicitudExamenTipo2.Name = "tpSolicitudExamenTipo2"
        Me.tpSolicitudExamenTipo2.Padding = New System.Windows.Forms.Padding(3)
        Me.tpSolicitudExamenTipo2.Size = New System.Drawing.Size(45, 2)
        Me.tpSolicitudExamenTipo2.TabIndex = 1
        Me.tpSolicitudExamenTipo2.Text = "Por Especialidad"
        Me.tpSolicitudExamenTipo2.UseVisualStyleBackColor = True
        '
        'clb_examenLaboratorio
        '
        Me.clb_examenLaboratorio.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.clb_examenLaboratorio.BackColor = System.Drawing.SystemColors.Control
        Me.clb_examenLaboratorio.CheckOnClick = True
        Me.clb_examenLaboratorio.ColumnWidth = 220
        Me.clb_examenLaboratorio.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.clb_examenLaboratorio.FormattingEnabled = True
        Me.clb_examenLaboratorio.HorizontalScrollbar = True
        Me.clb_examenLaboratorio.Location = New System.Drawing.Point(0, 0)
        Me.clb_examenLaboratorio.Name = "clb_examenLaboratorio"
        Me.clb_examenLaboratorio.Size = New System.Drawing.Size(368, 154)
        Me.clb_examenLaboratorio.Sorted = True
        Me.clb_examenLaboratorio.TabIndex = 59
        '
        'BindingSource1
        '
        '
        'UcSolicitudLaboratorio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pibLabMoreInfo)
        Me.Controls.Add(Me.TabControl2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.pbDebug)
        Me.Controls.Add(Me.gbPrioridad)
        Me.Controls.Add(Me.lblIde)
        Me.Controls.Add(Me.lblFecha)
        Me.Controls.Add(Me.lblNombreMedico)
        Me.Controls.Add(Me.lblTituloMedico)
        Me.Controls.Add(Me.lblTituloFecha)
        Me.Controls.Add(Me.lbTitulolIde)
        Me.Controls.Add(Me.lblTitulo)
        Me.Controls.Add(Me.BindingNavigator1)
        Me.Controls.Add(Me.TableLayoutPanel2)
        Me.Name = "UcSolicitudLaboratorio"
        Me.Size = New System.Drawing.Size(1139, 578)
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.DataGridViewExamenes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.pib_agregarExamenPrestacion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_eliminarExamenPrestacion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_imprimirComprobanteExLabor, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbBuscar.ResumeLayout(False)
        Me.gbBuscar.PerformLayout()
        CType(Me.grilla_DescExamenes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pibLabMoreInfo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNavigator1.ResumeLayout(False)
        Me.BindingNavigator1.PerformLayout()
        Me.gbPrioridad.ResumeLayout(False)
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl2.ResumeLayout(False)
        Me.tpSolicitudExamenTipo1.ResumeLayout(False)
        Me.pnlFavoritosLab.ResumeLayout(False)
        Me.pnlFavoritosLab.PerformLayout()
        Me.flwpnlTiposExamenesLab.ResumeLayout(False)
        Me.flwpnlTiposExamenesLab.PerformLayout()
        Me.flwpnlExamenesBioquimicos.ResumeLayout(False)
        Me.pnlTituloExamenesBioquimicos.ResumeLayout(False)
        Me.flwpnlExamenesUrinaria.ResumeLayout(False)
        Me.pnlTituloExamenesUrinaria.ResumeLayout(False)
        Me.flwpnlExamenesBioquimica.ResumeLayout(False)
        Me.pnlTituloExamenesBioquimica.ResumeLayout(False)
        Me.flwpnlExamenesHormonales.ResumeLayout(False)
        Me.pnlTituloExamenesHormonales.ResumeLayout(False)
        Me.flwpnlExamenesInmunoquimicos.ResumeLayout(False)
        Me.pnlTituloExamenesInmunoquimicos.ResumeLayout(False)
        Me.flwpnlExamenesHematologicos.ResumeLayout(False)
        Me.pnlTituloExamenesHematologicos.ResumeLayout(False)
        Me.flwpnlExamenesBancoSangre.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.tpSolicitudExamenTipo2.ResumeLayout(False)
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout

End Sub
    Friend WithEvents BindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents TableLayoutPanel2 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents DataGridViewExamenes As System.Windows.Forms.DataGridView
    Friend WithEvents colCod As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colExamen As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gbBuscar As System.Windows.Forms.GroupBox
    Friend WithEvents Txt_DescExamen As System.Windows.Forms.TextBox
    Friend WithEvents grilla_DescExamenes As System.Windows.Forms.DataGridView
    Friend WithEvents col_Codigo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents col_Desc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents pibLabMoreInfo As System.Windows.Forms.PictureBox
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents pib_agregarExamenPrestacion As System.Windows.Forms.PictureBox
    Friend WithEvents pib_eliminarExamenPrestacion As System.Windows.Forms.PictureBox
    Friend WithEvents pib_grabarSolPabellon As System.Windows.Forms.PictureBox
    Friend WithEvents pib_imprimirComprobanteExLabor As System.Windows.Forms.PictureBox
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
    Friend WithEvents lblIde As System.Windows.Forms.Label
    Friend WithEvents lblFecha As System.Windows.Forms.Label
    Friend WithEvents lblNombreMedico As System.Windows.Forms.Label
    Friend WithEvents lblTituloMedico As System.Windows.Forms.Label
    Friend WithEvents lblTituloFecha As System.Windows.Forms.Label
    Friend WithEvents lbTitulolIde As System.Windows.Forms.Label
    Friend WithEvents lblTitulo As System.Windows.Forms.Label
    Friend WithEvents gbPrioridad As System.Windows.Forms.GroupBox
    Friend WithEvents cmbPrioridad As System.Windows.Forms.ComboBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents pbDebug As System.Windows.Forms.PictureBox
    Friend WithEvents iconos As System.Windows.Forms.ImageList
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents TabControl2 As System.Windows.Forms.TabControl
    Friend WithEvents tpSolicitudExamenTipo1 As System.Windows.Forms.TabPage
    Friend WithEvents pnlFavoritosLab As System.Windows.Forms.Panel
    Friend WithEvents flwpnlTiposExamenesLab As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents flwpnlExamenesBioquimicos As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents pnlTituloExamenesBioquimicos As System.Windows.Forms.Panel
    Friend WithEvents lblSubtituloExemenesBioquimicos As System.Windows.Forms.Label
    Friend WithEvents lblTituloExemenesBioquimicos As System.Windows.Forms.Label
    Friend WithEvents flwpnlExamenesUrinaria As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents pnlTituloExamenesUrinaria As System.Windows.Forms.Panel
    Friend WithEvents lblTituloExemenesUrinaria As System.Windows.Forms.Label
    Friend WithEvents flwpnlExamenesBioquimica As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents pnlTituloExamenesBioquimica As System.Windows.Forms.Panel
    Friend WithEvents lblTituloExemenesBioquimica As System.Windows.Forms.Label
    Friend WithEvents flwpnlExamenesHormonales As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents pnlTituloExamenesHormonales As System.Windows.Forms.Panel
    Friend WithEvents lblSubtituloExemenesHormonales As System.Windows.Forms.Label
    Friend WithEvents lblTituloExemenesHormonales As System.Windows.Forms.Label
    Friend WithEvents flwpnlExamenesInmunoquimicos As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents pnlTituloExamenesInmunoquimicos As System.Windows.Forms.Panel
    Friend WithEvents lblSubtituloExemenesInmunoquimicos As System.Windows.Forms.Label
    Friend WithEvents lblTituloExemenesInmunoquimicos As System.Windows.Forms.Label
    Friend WithEvents flwpnlExamenesHematologicos As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents pnlTituloExamenesHematologicos As System.Windows.Forms.Panel
    Friend WithEvents lblSubtituloExemenesHematologicos As System.Windows.Forms.Label
    Friend WithEvents lblTituloExemenesHematologicos As System.Windows.Forms.Label
    Friend WithEvents flwpnlExamenesBancoSangre As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents lblSubtituloExemenesBancoSangre As System.Windows.Forms.Label
    Friend WithEvents lblTituloExemenesBancoSangre As System.Windows.Forms.Label
    Friend WithEvents tpSolicitudExamenTipo2 As System.Windows.Forms.TabPage
    Friend WithEvents clb_examenLaboratorio As System.Windows.Forms.CheckedListBox

End Class
