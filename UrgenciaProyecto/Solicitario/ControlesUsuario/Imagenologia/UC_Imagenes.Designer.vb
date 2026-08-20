Namespace ControlesUsuario.Imagenologia
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class SolicitudRayos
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
            Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SolicitudRayos))
            Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Me.lblIde = New System.Windows.Forms.Label()
            Me.lblFecha = New System.Windows.Forms.Label()
            Me.lblNombreMedico = New System.Windows.Forms.Label()
            Me.lblTituloMedico = New System.Windows.Forms.Label()
            Me.lblTituloFecha = New System.Windows.Forms.Label()
            Me.lbTitulolIde = New System.Windows.Forms.Label()
            Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
            Me.gbBuscar = New System.Windows.Forms.GroupBox()
            Me.clasificacionExamenes = New System.Windows.Forms.ComboBox()
            Me.Txt_DescExamenRayo = New System.Windows.Forms.TextBox()
            Me.grilla_DescExamenRayo = New System.Windows.Forms.DataGridView()
            Me.col_Codigo = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.col_Desc = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.pib_imprimirExamenRayo = New System.Windows.Forms.PictureBox()
            Me.pib_eliminarExamenPrestacion = New System.Windows.Forms.PictureBox()
            Me.pib_grabarSolPabellon = New System.Windows.Forms.PictureBox()
            Me.pib_agregarExamenRayo = New System.Windows.Forms.PictureBox()
            Me.gbSolicitados = New System.Windows.Forms.GroupBox()
            Me.DataGridViewExamenRayo = New System.Windows.Forms.DataGridView()
            Me.colCod = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colExamen = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.dgvExamenRayoDetalle = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.lblTitulo = New System.Windows.Forms.Label()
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
            Me.pbDebug = New System.Windows.Forms.PictureBox()
            Me.iconos = New System.Windows.Forms.ImageList(Me.components)
            Me.TableLayoutPanel1.SuspendLayout()
            Me.gbBuscar.SuspendLayout()
            CType(Me.grilla_DescExamenRayo, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.Panel1.SuspendLayout()
            CType(Me.pib_imprimirExamenRayo, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.pib_eliminarExamenPrestacion, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.pib_agregarExamenRayo, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.gbSolicitados.SuspendLayout()
            CType(Me.DataGridViewExamenRayo, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.BindingNavigator1.SuspendLayout()
            CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'lblIde
            '
            Me.lblIde.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblIde.AutoSize = True
            Me.lblIde.Location = New System.Drawing.Point(732, 23)
            Me.lblIde.Name = "lblIde"
            Me.lblIde.Size = New System.Drawing.Size(32, 13)
            Me.lblIde.TabIndex = 126
            Me.lblIde.Text = "lblIde"
            '
            'lblFecha
            '
            Me.lblFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblFecha.AutoSize = True
            Me.lblFecha.Location = New System.Drawing.Point(546, 23)
            Me.lblFecha.Name = "lblFecha"
            Me.lblFecha.Size = New System.Drawing.Size(47, 13)
            Me.lblFecha.TabIndex = 125
            Me.lblFecha.Text = "lblFecha"
            '
            'lblNombreMedico
            '
            Me.lblNombreMedico.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblNombreMedico.AutoSize = True
            Me.lblNombreMedico.Location = New System.Drawing.Point(546, 3)
            Me.lblNombreMedico.Name = "lblNombreMedico"
            Me.lblNombreMedico.Size = New System.Drawing.Size(52, 13)
            Me.lblNombreMedico.TabIndex = 124
            Me.lblNombreMedico.Text = "lblMedico"
            '
            'lblTituloMedico
            '
            Me.lblTituloMedico.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblTituloMedico.AutoSize = True
            Me.lblTituloMedico.Location = New System.Drawing.Point(495, 3)
            Me.lblTituloMedico.Name = "lblTituloMedico"
            Me.lblTituloMedico.Size = New System.Drawing.Size(45, 13)
            Me.lblTituloMedico.TabIndex = 123
            Me.lblTituloMedico.Text = "Medico:"
            '
            'lblTituloFecha
            '
            Me.lblTituloFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblTituloFecha.AutoSize = True
            Me.lblTituloFecha.Location = New System.Drawing.Point(495, 23)
            Me.lblTituloFecha.Name = "lblTituloFecha"
            Me.lblTituloFecha.Size = New System.Drawing.Size(40, 13)
            Me.lblTituloFecha.TabIndex = 122
            Me.lblTituloFecha.Text = "Fecha:"
            '
            'lbTitulolIde
            '
            Me.lbTitulolIde.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lbTitulolIde.AutoSize = True
            Me.lbTitulolIde.Location = New System.Drawing.Point(658, 23)
            Me.lbTitulolIde.Name = "lbTitulolIde"
            Me.lbTitulolIde.Size = New System.Drawing.Size(68, 13)
            Me.lbTitulolIde.TabIndex = 121
            Me.lbTitulolIde.Text = "Identificador:"
            '
            'TableLayoutPanel1
            '
            Me.TableLayoutPanel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.TableLayoutPanel1.ColumnCount = 3
            Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70.0!))
            Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 65.0!))
            Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
            Me.TableLayoutPanel1.Controls.Add(Me.gbBuscar, 2, 0)
            Me.TableLayoutPanel1.Controls.Add(Me.Panel1, 1, 0)
            Me.TableLayoutPanel1.Controls.Add(Me.gbSolicitados, 0, 0)
            Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 44)
            Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
            Me.TableLayoutPanel1.RowCount = 1
            Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.TableLayoutPanel1.Size = New System.Drawing.Size(841, 223)
            Me.TableLayoutPanel1.TabIndex = 120
            '
            'gbBuscar
            '
            Me.gbBuscar.BackColor = System.Drawing.Color.Transparent
            Me.gbBuscar.Controls.Add(Me.clasificacionExamenes)
            Me.gbBuscar.Controls.Add(Me.Txt_DescExamenRayo)
            Me.gbBuscar.Controls.Add(Me.grilla_DescExamenRayo)
            Me.gbBuscar.Dock = System.Windows.Forms.DockStyle.Fill
            Me.gbBuscar.Location = New System.Drawing.Point(611, 3)
            Me.gbBuscar.Name = "gbBuscar"
            Me.gbBuscar.Size = New System.Drawing.Size(227, 217)
            Me.gbBuscar.TabIndex = 66
            Me.gbBuscar.TabStop = False
            Me.gbBuscar.Text = "Buscar exámen"
            '
            'clasificacionExamenes
            '
            Me.clasificacionExamenes.FormattingEnabled = True
            Me.clasificacionExamenes.Location = New System.Drawing.Point(6, 15)
            Me.clasificacionExamenes.Name = "clasificacionExamenes"
            Me.clasificacionExamenes.Size = New System.Drawing.Size(121, 21)
            Me.clasificacionExamenes.TabIndex = 54
            '
            'Txt_DescExamenRayo
            '
            Me.Txt_DescExamenRayo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Txt_DescExamenRayo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
            Me.Txt_DescExamenRayo.Location = New System.Drawing.Point(133, 15)
            Me.Txt_DescExamenRayo.Name = "Txt_DescExamenRayo"
            Me.Txt_DescExamenRayo.Size = New System.Drawing.Size(88, 20)
            Me.Txt_DescExamenRayo.TabIndex = 0
            '
            'grilla_DescExamenRayo
            '
            Me.grilla_DescExamenRayo.AllowUserToAddRows = False
            Me.grilla_DescExamenRayo.AllowUserToDeleteRows = False
            Me.grilla_DescExamenRayo.AllowUserToResizeRows = False
            Me.grilla_DescExamenRayo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grilla_DescExamenRayo.BackgroundColor = System.Drawing.SystemColors.ControlLight
            DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
            DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
            DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
            Me.grilla_DescExamenRayo.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
            Me.grilla_DescExamenRayo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.grilla_DescExamenRayo.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.col_Codigo, Me.col_Desc})
            DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
            DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
            DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
            Me.grilla_DescExamenRayo.DefaultCellStyle = DataGridViewCellStyle2
            Me.grilla_DescExamenRayo.Location = New System.Drawing.Point(6, 43)
            Me.grilla_DescExamenRayo.MultiSelect = False
            Me.grilla_DescExamenRayo.Name = "grilla_DescExamenRayo"
            Me.grilla_DescExamenRayo.ReadOnly = True
            DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
            DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
            DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
            Me.grilla_DescExamenRayo.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
            Me.grilla_DescExamenRayo.RowHeadersVisible = False
            Me.grilla_DescExamenRayo.Size = New System.Drawing.Size(215, 168)
            Me.grilla_DescExamenRayo.TabIndex = 81
            '
            'col_Codigo
            '
            Me.col_Codigo.HeaderText = "Código"
            Me.col_Codigo.Name = "col_Codigo"
            Me.col_Codigo.ReadOnly = True
            Me.col_Codigo.Visible = False
            '
            'col_Desc
            '
            Me.col_Desc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.col_Desc.HeaderText = "Exámen Rayo"
            Me.col_Desc.Name = "col_Desc"
            Me.col_Desc.ReadOnly = True
            Me.col_Desc.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
            '
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.pib_imprimirExamenRayo)
            Me.Panel1.Controls.Add(Me.pib_eliminarExamenPrestacion)
            Me.Panel1.Controls.Add(Me.pib_grabarSolPabellon)
            Me.Panel1.Controls.Add(Me.pib_agregarExamenRayo)
            Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel1.Location = New System.Drawing.Point(546, 3)
            Me.Panel1.Name = "Panel1"
            Me.Panel1.Size = New System.Drawing.Size(59, 217)
            Me.Panel1.TabIndex = 86
            '
            'pib_imprimirExamenRayo
            '
            Me.pib_imprimirExamenRayo.AccessibleDescription = "&Imprimir"
            Me.pib_imprimirExamenRayo.AccessibleName = "&Imprimir"
            Me.pib_imprimirExamenRayo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pib_imprimirExamenRayo.BackColor = System.Drawing.Color.Transparent
            Me.pib_imprimirExamenRayo.Image = CType(resources.GetObject("pib_imprimirExamenRayo.Image"), System.Drawing.Image)
            Me.pib_imprimirExamenRayo.Location = New System.Drawing.Point(12, 126)
            Me.pib_imprimirExamenRayo.Name = "pib_imprimirExamenRayo"
            Me.pib_imprimirExamenRayo.Size = New System.Drawing.Size(35, 35)
            Me.pib_imprimirExamenRayo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
            Me.pib_imprimirExamenRayo.TabIndex = 87
            Me.pib_imprimirExamenRayo.TabStop = False
            '
            'pib_eliminarExamenPrestacion
            '
            Me.pib_eliminarExamenPrestacion.AccessibleDescription = "&Salir"
            Me.pib_eliminarExamenPrestacion.AccessibleName = "&Salir"
            Me.pib_eliminarExamenPrestacion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pib_eliminarExamenPrestacion.BackColor = System.Drawing.Color.Transparent
            Me.pib_eliminarExamenPrestacion.Cursor = System.Windows.Forms.Cursors.Hand
            Me.pib_eliminarExamenPrestacion.Image = CType(resources.GetObject("pib_eliminarExamenPrestacion.Image"), System.Drawing.Image)
            Me.pib_eliminarExamenPrestacion.Location = New System.Drawing.Point(12, 44)
            Me.pib_eliminarExamenPrestacion.Name = "pib_eliminarExamenPrestacion"
            Me.pib_eliminarExamenPrestacion.Size = New System.Drawing.Size(35, 35)
            Me.pib_eliminarExamenPrestacion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
            Me.pib_eliminarExamenPrestacion.TabIndex = 90
            Me.pib_eliminarExamenPrestacion.TabStop = False
            '
            'pib_grabarSolPabellon
            '
            Me.pib_grabarSolPabellon.AccessibleDescription = "&Grabar"
            Me.pib_grabarSolPabellon.AccessibleName = "&Grabar"
            Me.pib_grabarSolPabellon.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pib_grabarSolPabellon.BackColor = System.Drawing.Color.Transparent
            Me.pib_grabarSolPabellon.Image = CType(resources.GetObject("pib_grabarSolPabellon.Image"), System.Drawing.Image)
            Me.pib_grabarSolPabellon.Location = New System.Drawing.Point(12, 85)
            Me.pib_grabarSolPabellon.Name = "pib_grabarSolPabellon"
            Me.pib_grabarSolPabellon.Size = New System.Drawing.Size(35, 35)
            Me.pib_grabarSolPabellon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
            Me.pib_grabarSolPabellon.TabIndex = 89
            Me.pib_grabarSolPabellon.TabStop = False
            Me.pib_grabarSolPabellon.Tag = "&Grabar"
            '
            'pib_agregarExamenRayo
            '
            Me.pib_agregarExamenRayo.AccessibleDescription = "&Salir"
            Me.pib_agregarExamenRayo.AccessibleName = "&Salir"
            Me.pib_agregarExamenRayo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pib_agregarExamenRayo.BackColor = System.Drawing.Color.Transparent
            Me.pib_agregarExamenRayo.Image = CType(resources.GetObject("pib_agregarExamenRayo.Image"), System.Drawing.Image)
            Me.pib_agregarExamenRayo.Location = New System.Drawing.Point(12, 3)
            Me.pib_agregarExamenRayo.Name = "pib_agregarExamenRayo"
            Me.pib_agregarExamenRayo.Size = New System.Drawing.Size(35, 35)
            Me.pib_agregarExamenRayo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
            Me.pib_agregarExamenRayo.TabIndex = 85
            Me.pib_agregarExamenRayo.TabStop = False
            '
            'gbSolicitados
            '
            Me.gbSolicitados.Controls.Add(Me.DataGridViewExamenRayo)
            Me.gbSolicitados.Dock = System.Windows.Forms.DockStyle.Fill
            Me.gbSolicitados.Location = New System.Drawing.Point(3, 3)
            Me.gbSolicitados.Name = "gbSolicitados"
            Me.gbSolicitados.Size = New System.Drawing.Size(537, 217)
            Me.gbSolicitados.TabIndex = 84
            Me.gbSolicitados.TabStop = False
            Me.gbSolicitados.Text = "Exámenes solicitados:"
            '
            'DataGridViewExamenRayo
            '
            Me.DataGridViewExamenRayo.AllowUserToAddRows = False
            Me.DataGridViewExamenRayo.AllowUserToDeleteRows = False
            Me.DataGridViewExamenRayo.AllowUserToResizeRows = False
            Me.DataGridViewExamenRayo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.DataGridViewExamenRayo.BackgroundColor = System.Drawing.SystemColors.ControlLight
            DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
            DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
            DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
            Me.DataGridViewExamenRayo.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
            Me.DataGridViewExamenRayo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.DataGridViewExamenRayo.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colCod, Me.colExamen, Me.dgvExamenRayoDetalle})
            DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window
            DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black
            DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
            Me.DataGridViewExamenRayo.DefaultCellStyle = DataGridViewCellStyle5
            Me.DataGridViewExamenRayo.Location = New System.Drawing.Point(6, 19)
            Me.DataGridViewExamenRayo.Name = "DataGridViewExamenRayo"
            DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control
            DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
            DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
            Me.DataGridViewExamenRayo.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
            Me.DataGridViewExamenRayo.RowHeadersVisible = False
            Me.DataGridViewExamenRayo.Size = New System.Drawing.Size(525, 192)
            Me.DataGridViewExamenRayo.TabIndex = 82
            '
            'colCod
            '
            Me.colCod.HeaderText = "Código"
            Me.colCod.Name = "colCod"
            Me.colCod.Visible = False
            '
            'colExamen
            '
            Me.colExamen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colExamen.HeaderText = "Exámen Rayo"
            Me.colExamen.Name = "colExamen"
            Me.colExamen.ReadOnly = True
            Me.colExamen.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
            '
            'dgvExamenRayoDetalle
            '
            Me.dgvExamenRayoDetalle.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.dgvExamenRayoDetalle.HeaderText = "Observación"
            Me.dgvExamenRayoDetalle.Name = "dgvExamenRayoDetalle"
            '
            'lblTitulo
            '
            Me.lblTitulo.AutoSize = True
            Me.lblTitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTitulo.Location = New System.Drawing.Point(54, 3)
            Me.lblTitulo.Name = "lblTitulo"
            Me.lblTitulo.Size = New System.Drawing.Size(311, 25)
            Me.lblTitulo.TabIndex = 119
            Me.lblTitulo.Text = "SOLICITUD IMAGENOLOGÍA"
            '
            'BindingNavigator1
            '
            Me.BindingNavigator1.AddNewItem = Nothing
            Me.BindingNavigator1.CountItem = Me.BindingNavigatorCountItem
            Me.BindingNavigator1.DeleteItem = Nothing
            Me.BindingNavigator1.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.BindingNavigator1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2})
            Me.BindingNavigator1.Location = New System.Drawing.Point(0, 274)
            Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
            Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
            Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
            Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
            Me.BindingNavigator1.Name = "BindingNavigator1"
            Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
            Me.BindingNavigator1.Size = New System.Drawing.Size(844, 25)
            Me.BindingNavigator1.TabIndex = 118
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
            'pbDebug
            '
            Me.pbDebug.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pbDebug.Location = New System.Drawing.Point(823, 274)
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
            'SolicitudRayos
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
            Me.Controls.Add(Me.TableLayoutPanel1)
            Me.Controls.Add(Me.lblTitulo)
            Me.Controls.Add(Me.BindingNavigator1)
            Me.Name = "SolicitudRayos"
            Me.Size = New System.Drawing.Size(844, 299)
            Me.TableLayoutPanel1.ResumeLayout(False)
            Me.gbBuscar.ResumeLayout(False)
            Me.gbBuscar.PerformLayout()
            CType(Me.grilla_DescExamenRayo, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel1.ResumeLayout(False)
            CType(Me.pib_imprimirExamenRayo, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.pib_eliminarExamenPrestacion, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.pib_agregarExamenRayo, System.ComponentModel.ISupportInitialize).EndInit()
            Me.gbSolicitados.ResumeLayout(False)
            CType(Me.DataGridViewExamenRayo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingNavigator1,System.ComponentModel.ISupportInitialize).EndInit
        Me.BindingNavigator1.ResumeLayout(false)
        Me.BindingNavigator1.PerformLayout
        CType(Me.BindingSource1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.pbDebug,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub
        Friend WithEvents lblIde As System.Windows.Forms.Label
        Friend WithEvents lblFecha As System.Windows.Forms.Label
        Friend WithEvents lblNombreMedico As System.Windows.Forms.Label
        Friend WithEvents lblTituloMedico As System.Windows.Forms.Label
        Friend WithEvents lblTituloFecha As System.Windows.Forms.Label
        Friend WithEvents lbTitulolIde As System.Windows.Forms.Label
        Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents gbSolicitados As System.Windows.Forms.GroupBox
        Friend WithEvents DataGridViewExamenRayo As System.Windows.Forms.DataGridView
        Friend WithEvents gbBuscar As System.Windows.Forms.GroupBox
        Friend WithEvents clasificacionExamenes As System.Windows.Forms.ComboBox
        Friend WithEvents Txt_DescExamenRayo As System.Windows.Forms.TextBox
        Friend WithEvents grilla_DescExamenRayo As System.Windows.Forms.DataGridView
        Friend WithEvents col_Codigo As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents col_Desc As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents pib_agregarExamenRayo As System.Windows.Forms.PictureBox
        Friend WithEvents pib_imprimirExamenRayo As System.Windows.Forms.PictureBox
        Friend WithEvents pib_grabarSolPabellon As System.Windows.Forms.PictureBox
        Friend WithEvents BindingSource1 As System.Windows.Forms.BindingSource
        Friend WithEvents lblTitulo As System.Windows.Forms.Label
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
        Friend WithEvents pbDebug As System.Windows.Forms.PictureBox
        Friend WithEvents iconos As System.Windows.Forms.ImageList
        Friend WithEvents pib_eliminarExamenPrestacion As PictureBox
        Friend WithEvents colCod As DataGridViewTextBoxColumn
        Friend WithEvents colExamen As DataGridViewTextBoxColumn
        Friend WithEvents dgvExamenRayoDetalle As DataGridViewTextBoxColumn
    End Class
End NameSpace