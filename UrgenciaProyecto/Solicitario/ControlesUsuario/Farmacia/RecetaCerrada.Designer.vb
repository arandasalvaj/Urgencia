Namespace ControlesUsuario.Farmacia
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class RecetaCerrada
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(RecetaCerrada))
            Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
            Me.Panel2 = New System.Windows.Forms.Panel()
            Me.pib_imprimirExamenRayo = New System.Windows.Forms.PictureBox()
            Me.btnImprimir = New System.Windows.Forms.PictureBox()
            Me.pib_eliminarReceta = New System.Windows.Forms.PictureBox()
            Me.pib_agregarReceta = New System.Windows.Forms.PictureBox()
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.GroupBox11 = New System.Windows.Forms.GroupBox()
            Me.pib_reutilizarReceta = New System.Windows.Forms.PictureBox()
            Me.dtpFechaDar = New System.Windows.Forms.DateTimePicker()
            Me.lblFechaEmision = New System.Windows.Forms.Label()
            Me.lblUnidadDeMedida = New System.Windows.Forms.Label()
            Me.lblTituloUnidadDeMedida = New System.Windows.Forms.Label()
            Me.DataGridViewFarmacos = New System.Windows.Forms.DataGridView()
            Me.cmbPatologiaCronica = New System.Windows.Forms.ComboBox()
            Me.Label2 = New System.Windows.Forms.Label()
            Me.rbTipoCronico = New System.Windows.Forms.RadioButton()
            Me.rbTipoMorbilidad = New System.Windows.Forms.RadioButton()
            Me.Label4 = New System.Windows.Forms.Label()
            Me.cmbClaseReceta = New System.Windows.Forms.ComboBox()
            Me.TxbCantDias = New System.Windows.Forms.TextBox()
            Me.LblCantidadDias = New System.Windows.Forms.Label()
            Me.TxbVentilacion = New System.Windows.Forms.TextBox()
            Me.LblVentilacion = New System.Windows.Forms.Label()
            Me.TxbRegimen = New System.Windows.Forms.TextBox()
            Me.TxbReposo = New System.Windows.Forms.TextBox()
            Me.LblRegimen = New System.Windows.Forms.Label()
            Me.LblReposo = New System.Windows.Forms.Label()
            Me.txt_numeroReceta = New System.Windows.Forms.TextBox()
            Me.lbl_numeroReceta = New System.Windows.Forms.Label()
            Me.lbl_nombreProfesionalReceta = New System.Windows.Forms.Label()
            Me.pib_validarReceta = New System.Windows.Forms.PictureBox()
            Me.GroupBox12 = New System.Windows.Forms.GroupBox()
            Me.pib_vademecum = New System.Windows.Forms.PictureBox()
            Me.dgv_materiales = New System.Windows.Forms.DataGridView()
            Me.col_codMaterial = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.col_desMaterial = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.col_codUnidad = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.txt_descripcionFarmaco = New System.Windows.Forms.TextBox()
            Me.Panel3 = New System.Windows.Forms.Panel()
            Me.DataGridViewRecetas = New System.Windows.Forms.DataGridView()
            Me.colFechaEntrega = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colNumReceta = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colCodFarmaco = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colDesFarmaco = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colCantDespachada = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colDosis = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colFracc = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colDias = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colTipo = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colDU = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.col_desFarmaco = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.col_dosis = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.Fracción = New System.Windows.Forms.DataGridViewComboBoxColumn()
            Me.col_dias = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.Vía = New System.Windows.Forms.DataGridViewComboBoxColumn()
            Me.col_fraccionNumero = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.col_codFarmaco = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.col_codUnidadFarmaco = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.col_codVia = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.detalle = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.TableLayoutPanel1.SuspendLayout()
            Me.Panel2.SuspendLayout()
            CType(Me.pib_imprimirExamenRayo, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.btnImprimir, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.pib_eliminarReceta, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.pib_agregarReceta, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.Panel1.SuspendLayout()
            Me.GroupBox11.SuspendLayout()
            CType(Me.pib_reutilizarReceta, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.DataGridViewFarmacos, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.pib_validarReceta, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox12.SuspendLayout()
            CType(Me.pib_vademecum, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dgv_materiales, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.Panel3.SuspendLayout()
            CType(Me.DataGridViewRecetas, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'TableLayoutPanel1
            '
            Me.TableLayoutPanel1.ColumnCount = 3
            Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70.0!))
            Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50.0!))
            Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
            Me.TableLayoutPanel1.Controls.Add(Me.Panel2, 1, 0)
            Me.TableLayoutPanel1.Controls.Add(Me.Panel1, 0, 0)
            Me.TableLayoutPanel1.Controls.Add(Me.GroupBox12, 2, 0)
            Me.TableLayoutPanel1.Controls.Add(Me.Panel3, 0, 1)
            Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
            Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
            Me.TableLayoutPanel1.RowCount = 2
            Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70.32258!))
            Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 29.67742!))
            Me.TableLayoutPanel1.Size = New System.Drawing.Size(885, 465)
            Me.TableLayoutPanel1.TabIndex = 101
            '
            'Panel2
            '
            Me.Panel2.Controls.Add(Me.pib_imprimirExamenRayo)
            Me.Panel2.Controls.Add(Me.btnImprimir)
            Me.Panel2.Controls.Add(Me.pib_eliminarReceta)
            Me.Panel2.Controls.Add(Me.pib_agregarReceta)
            Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel2.Location = New System.Drawing.Point(587, 3)
            Me.Panel2.Name = "Panel2"
            Me.Panel2.Size = New System.Drawing.Size(44, 320)
            Me.Panel2.TabIndex = 97
            '
            'pib_imprimirExamenRayo
            '
            Me.pib_imprimirExamenRayo.AccessibleDescription = "&Imprimir"
            Me.pib_imprimirExamenRayo.AccessibleName = "&Imprimir"
            Me.pib_imprimirExamenRayo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pib_imprimirExamenRayo.BackColor = System.Drawing.Color.Transparent
            Me.pib_imprimirExamenRayo.Image = CType(resources.GetObject("pib_imprimirExamenRayo.Image"), System.Drawing.Image)
            Me.pib_imprimirExamenRayo.Location = New System.Drawing.Point(4, 122)
            Me.pib_imprimirExamenRayo.Name = "pib_imprimirExamenRayo"
            Me.pib_imprimirExamenRayo.Size = New System.Drawing.Size(35, 35)
            Me.pib_imprimirExamenRayo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
            Me.pib_imprimirExamenRayo.TabIndex = 107
            Me.pib_imprimirExamenRayo.TabStop = False
            Me.pib_imprimirExamenRayo.Visible = False
            '
            'btnImprimir
            '
            Me.btnImprimir.AccessibleDescription = "&Grabar"
            Me.btnImprimir.AccessibleName = "&Grabar"
            Me.btnImprimir.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnImprimir.BackColor = System.Drawing.Color.Transparent
            Me.btnImprimir.Image = CType(resources.GetObject("btnImprimir.Image"), System.Drawing.Image)
            Me.btnImprimir.Location = New System.Drawing.Point(4, 83)
            Me.btnImprimir.Name = "btnImprimir"
            Me.btnImprimir.Size = New System.Drawing.Size(35, 35)
            Me.btnImprimir.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
            Me.btnImprimir.TabIndex = 108
            Me.btnImprimir.TabStop = False
            Me.btnImprimir.Tag = "&Grabar"
            '
            'pib_eliminarReceta
            '
            Me.pib_eliminarReceta.AccessibleDescription = "&Salir"
            Me.pib_eliminarReceta.AccessibleName = "&Salir"
            Me.pib_eliminarReceta.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pib_eliminarReceta.BackColor = System.Drawing.Color.Transparent
            Me.pib_eliminarReceta.Cursor = System.Windows.Forms.Cursors.Hand
            Me.pib_eliminarReceta.Image = CType(resources.GetObject("pib_eliminarReceta.Image"), System.Drawing.Image)
            Me.pib_eliminarReceta.Location = New System.Drawing.Point(4, 43)
            Me.pib_eliminarReceta.Name = "pib_eliminarReceta"
            Me.pib_eliminarReceta.Size = New System.Drawing.Size(35, 35)
            Me.pib_eliminarReceta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
            Me.pib_eliminarReceta.TabIndex = 106
            Me.pib_eliminarReceta.TabStop = False
            '
            'pib_agregarReceta
            '
            Me.pib_agregarReceta.AccessibleDescription = "&Salir"
            Me.pib_agregarReceta.AccessibleName = "&Salir"
            Me.pib_agregarReceta.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pib_agregarReceta.BackColor = System.Drawing.Color.Transparent
            Me.pib_agregarReceta.Image = CType(resources.GetObject("pib_agregarReceta.Image"), System.Drawing.Image)
            Me.pib_agregarReceta.Location = New System.Drawing.Point(4, 3)
            Me.pib_agregarReceta.Name = "pib_agregarReceta"
            Me.pib_agregarReceta.Size = New System.Drawing.Size(35, 35)
            Me.pib_agregarReceta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
            Me.pib_agregarReceta.TabIndex = 105
            Me.pib_agregarReceta.TabStop = False
            '
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.GroupBox11)
            Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel1.Location = New System.Drawing.Point(3, 3)
            Me.Panel1.Name = "Panel1"
            Me.Panel1.Size = New System.Drawing.Size(578, 320)
            Me.Panel1.TabIndex = 0
            '
            'GroupBox11
            '
            Me.GroupBox11.Controls.Add(Me.pib_reutilizarReceta)
            Me.GroupBox11.Controls.Add(Me.dtpFechaDar)
            Me.GroupBox11.Controls.Add(Me.lblFechaEmision)
            Me.GroupBox11.Controls.Add(Me.lblUnidadDeMedida)
            Me.GroupBox11.Controls.Add(Me.lblTituloUnidadDeMedida)
            Me.GroupBox11.Controls.Add(Me.DataGridViewFarmacos)
            Me.GroupBox11.Controls.Add(Me.cmbPatologiaCronica)
            Me.GroupBox11.Controls.Add(Me.Label2)
            Me.GroupBox11.Controls.Add(Me.rbTipoCronico)
            Me.GroupBox11.Controls.Add(Me.rbTipoMorbilidad)
            Me.GroupBox11.Controls.Add(Me.Label4)
            Me.GroupBox11.Controls.Add(Me.cmbClaseReceta)
            Me.GroupBox11.Controls.Add(Me.TxbCantDias)
            Me.GroupBox11.Controls.Add(Me.LblCantidadDias)
            Me.GroupBox11.Controls.Add(Me.TxbVentilacion)
            Me.GroupBox11.Controls.Add(Me.LblVentilacion)
            Me.GroupBox11.Controls.Add(Me.TxbRegimen)
            Me.GroupBox11.Controls.Add(Me.TxbReposo)
            Me.GroupBox11.Controls.Add(Me.LblRegimen)
            Me.GroupBox11.Controls.Add(Me.LblReposo)
            Me.GroupBox11.Controls.Add(Me.txt_numeroReceta)
            Me.GroupBox11.Controls.Add(Me.lbl_numeroReceta)
            Me.GroupBox11.Controls.Add(Me.lbl_nombreProfesionalReceta)
            Me.GroupBox11.Controls.Add(Me.pib_validarReceta)
            Me.GroupBox11.Dock = System.Windows.Forms.DockStyle.Fill
            Me.GroupBox11.Location = New System.Drawing.Point(0, 0)
            Me.GroupBox11.Name = "GroupBox11"
            Me.GroupBox11.Size = New System.Drawing.Size(578, 320)
            Me.GroupBox11.TabIndex = 60
            Me.GroupBox11.TabStop = False
            '
            'pib_reutilizarReceta
            '
            Me.pib_reutilizarReceta.AccessibleDescription = "&Grabar"
            Me.pib_reutilizarReceta.AccessibleName = "&Grabar"
            Me.pib_reutilizarReceta.BackColor = System.Drawing.Color.Transparent
            Me.pib_reutilizarReceta.Image = Global.Solicitario.My.Resources.Resources.btn_Actualizar_e
            Me.pib_reutilizarReceta.Location = New System.Drawing.Point(331, 12)
            Me.pib_reutilizarReceta.Name = "pib_reutilizarReceta"
            Me.pib_reutilizarReceta.Size = New System.Drawing.Size(35, 35)
            Me.pib_reutilizarReceta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
            Me.pib_reutilizarReceta.TabIndex = 109
            Me.pib_reutilizarReceta.TabStop = False
            Me.pib_reutilizarReceta.Tag = "&Grabar"
            '
            'dtpFechaDar
            '
            Me.dtpFechaDar.CustomFormat = "dd/MM/yyyy"
            Me.dtpFechaDar.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFechaDar.Location = New System.Drawing.Point(215, 17)
            Me.dtpFechaDar.Name = "dtpFechaDar"
            Me.dtpFechaDar.Size = New System.Drawing.Size(98, 20)
            Me.dtpFechaDar.TabIndex = 107
            '
            'lblFechaEmision
            '
            Me.lblFechaEmision.AutoSize = True
            Me.lblFechaEmision.Location = New System.Drawing.Point(172, 20)
            Me.lblFechaEmision.Name = "lblFechaEmision"
            Me.lblFechaEmision.Size = New System.Drawing.Size(37, 13)
            Me.lblFechaEmision.TabIndex = 106
            Me.lblFechaEmision.Text = "Fecha"
            '
            'lblUnidadDeMedida
            '
            Me.lblUnidadDeMedida.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblUnidadDeMedida.AutoSize = True
            Me.lblUnidadDeMedida.Location = New System.Drawing.Point(123, 298)
            Me.lblUnidadDeMedida.Name = "lblUnidadDeMedida"
            Me.lblUnidadDeMedida.Size = New System.Drawing.Size(41, 13)
            Me.lblUnidadDeMedida.TabIndex = 105
            Me.lblUnidadDeMedida.Text = "Unidad"
            '
            'lblTituloUnidadDeMedida
            '
            Me.lblTituloUnidadDeMedida.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblTituloUnidadDeMedida.AutoSize = True
            Me.lblTituloUnidadDeMedida.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTituloUnidadDeMedida.Location = New System.Drawing.Point(3, 298)
            Me.lblTituloUnidadDeMedida.Name = "lblTituloUnidadDeMedida"
            Me.lblTituloUnidadDeMedida.Size = New System.Drawing.Size(114, 13)
            Me.lblTituloUnidadDeMedida.TabIndex = 104
            Me.lblTituloUnidadDeMedida.Text = "Unidad de Medida:"
            '
            'DataGridViewFarmacos
            '
            Me.DataGridViewFarmacos.AllowUserToAddRows = False
            Me.DataGridViewFarmacos.AllowUserToDeleteRows = False
            Me.DataGridViewFarmacos.AllowUserToResizeRows = False
            Me.DataGridViewFarmacos.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.DataGridViewFarmacos.BackgroundColor = System.Drawing.SystemColors.ControlLight
            DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
            DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
            DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
            Me.DataGridViewFarmacos.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
            Me.DataGridViewFarmacos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.DataGridViewFarmacos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.col_desFarmaco, Me.col_dosis, Me.Fracción, Me.col_dias, Me.Vía, Me.col_fraccionNumero, Me.col_codFarmaco, Me.col_codUnidadFarmaco, Me.col_codVia, Me.detalle})
            DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
            DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
            DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
            Me.DataGridViewFarmacos.DefaultCellStyle = DataGridViewCellStyle2
            Me.DataGridViewFarmacos.Location = New System.Drawing.Point(0, 101)
            Me.DataGridViewFarmacos.Name = "DataGridViewFarmacos"
            DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
            DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
            DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
            Me.DataGridViewFarmacos.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
            Me.DataGridViewFarmacos.RowHeadersVisible = False
            Me.DataGridViewFarmacos.Size = New System.Drawing.Size(578, 192)
            Me.DataGridViewFarmacos.TabIndex = 56
            '
            'cmbPatologiaCronica
            '
            Me.cmbPatologiaCronica.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbPatologiaCronica.FormattingEnabled = True
            Me.cmbPatologiaCronica.Location = New System.Drawing.Point(213, 164)
            Me.cmbPatologiaCronica.Name = "cmbPatologiaCronica"
            Me.cmbPatologiaCronica.Size = New System.Drawing.Size(179, 21)
            Me.cmbPatologiaCronica.TabIndex = 100
            Me.cmbPatologiaCronica.Visible = False
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(6, 168)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(31, 13)
            Me.Label2.TabIndex = 99
            Me.Label2.Text = "Tipo:"
            Me.Label2.Visible = False
            '
            'rbTipoCronico
            '
            Me.rbTipoCronico.AutoSize = True
            Me.rbTipoCronico.Location = New System.Drawing.Point(146, 168)
            Me.rbTipoCronico.Name = "rbTipoCronico"
            Me.rbTipoCronico.Size = New System.Drawing.Size(61, 17)
            Me.rbTipoCronico.TabIndex = 98
            Me.rbTipoCronico.Text = "Crónico"
            Me.rbTipoCronico.UseVisualStyleBackColor = True
            Me.rbTipoCronico.Visible = False
            '
            'rbTipoMorbilidad
            '
            Me.rbTipoMorbilidad.AutoSize = True
            Me.rbTipoMorbilidad.Checked = True
            Me.rbTipoMorbilidad.Location = New System.Drawing.Point(67, 168)
            Me.rbTipoMorbilidad.Name = "rbTipoMorbilidad"
            Me.rbTipoMorbilidad.Size = New System.Drawing.Size(73, 17)
            Me.rbTipoMorbilidad.TabIndex = 97
            Me.rbTipoMorbilidad.TabStop = True
            Me.rbTipoMorbilidad.Text = "Morbilidad"
            Me.rbTipoMorbilidad.UseVisualStyleBackColor = True
            Me.rbTipoMorbilidad.Visible = False
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(6, 144)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(33, 13)
            Me.Label4.TabIndex = 96
            Me.Label4.Text = "Clase"
            '
            'cmbClaseReceta
            '
            Me.cmbClaseReceta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbClaseReceta.FormattingEnabled = True
            Me.cmbClaseReceta.Location = New System.Drawing.Point(67, 141)
            Me.cmbClaseReceta.Name = "cmbClaseReceta"
            Me.cmbClaseReceta.Size = New System.Drawing.Size(180, 21)
            Me.cmbClaseReceta.TabIndex = 95
            '
            'TxbCantDias
            '
            Me.TxbCantDias.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.TxbCantDias.Location = New System.Drawing.Point(511, 27)
            Me.TxbCantDias.Name = "TxbCantDias"
            Me.TxbCantDias.Size = New System.Drawing.Size(50, 20)
            Me.TxbCantDias.TabIndex = 69
            '
            'LblCantidadDias
            '
            Me.LblCantidadDias.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.LblCantidadDias.AutoSize = True
            Me.LblCantidadDias.Location = New System.Drawing.Point(442, 30)
            Me.LblCantidadDias.Name = "LblCantidadDias"
            Me.LblCantidadDias.Size = New System.Drawing.Size(61, 13)
            Me.LblCantidadDias.TabIndex = 68
            Me.LblCantidadDias.Text = "Cant.  Días"
            '
            'TxbVentilacion
            '
            Me.TxbVentilacion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.TxbVentilacion.Location = New System.Drawing.Point(345, 75)
            Me.TxbVentilacion.Name = "TxbVentilacion"
            Me.TxbVentilacion.Size = New System.Drawing.Size(227, 20)
            Me.TxbVentilacion.TabIndex = 67
            '
            'LblVentilacion
            '
            Me.LblVentilacion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.LblVentilacion.AutoSize = True
            Me.LblVentilacion.Location = New System.Drawing.Point(284, 78)
            Me.LblVentilacion.Name = "LblVentilacion"
            Me.LblVentilacion.Size = New System.Drawing.Size(59, 13)
            Me.LblVentilacion.TabIndex = 66
            Me.LblVentilacion.Text = "Ventilación"
            '
            'TxbRegimen
            '
            Me.TxbRegimen.Location = New System.Drawing.Point(69, 75)
            Me.TxbRegimen.Name = "TxbRegimen"
            Me.TxbRegimen.Size = New System.Drawing.Size(209, 20)
            Me.TxbRegimen.TabIndex = 65
            '
            'TxbReposo
            '
            Me.TxbReposo.Location = New System.Drawing.Point(68, 45)
            Me.TxbReposo.Name = "TxbReposo"
            Me.TxbReposo.Size = New System.Drawing.Size(209, 20)
            Me.TxbReposo.TabIndex = 64
            '
            'LblRegimen
            '
            Me.LblRegimen.AutoSize = True
            Me.LblRegimen.Location = New System.Drawing.Point(8, 79)
            Me.LblRegimen.Name = "LblRegimen"
            Me.LblRegimen.Size = New System.Drawing.Size(49, 13)
            Me.LblRegimen.TabIndex = 62
            Me.LblRegimen.Text = "Régimen"
            '
            'LblReposo
            '
            Me.LblReposo.AutoSize = True
            Me.LblReposo.Location = New System.Drawing.Point(8, 48)
            Me.LblReposo.Name = "LblReposo"
            Me.LblReposo.Size = New System.Drawing.Size(44, 13)
            Me.LblReposo.TabIndex = 61
            Me.LblReposo.Text = "Reposo"
            '
            'txt_numeroReceta
            '
            Me.txt_numeroReceta.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txt_numeroReceta.Location = New System.Drawing.Point(68, 17)
            Me.txt_numeroReceta.Name = "txt_numeroReceta"
            Me.txt_numeroReceta.Size = New System.Drawing.Size(101, 20)
            Me.txt_numeroReceta.TabIndex = 2
            '
            'lbl_numeroReceta
            '
            Me.lbl_numeroReceta.AutoSize = True
            Me.lbl_numeroReceta.Location = New System.Drawing.Point(7, 20)
            Me.lbl_numeroReceta.Name = "lbl_numeroReceta"
            Me.lbl_numeroReceta.Size = New System.Drawing.Size(57, 13)
            Me.lbl_numeroReceta.TabIndex = 1
            Me.lbl_numeroReceta.Text = "N° Receta"
            '
            'lbl_nombreProfesionalReceta
            '
            Me.lbl_nombreProfesionalReceta.AutoSize = True
            Me.lbl_nombreProfesionalReceta.Location = New System.Drawing.Point(5, 14)
            Me.lbl_nombreProfesionalReceta.Name = "lbl_nombreProfesionalReceta"
            Me.lbl_nombreProfesionalReceta.Size = New System.Drawing.Size(0, 13)
            Me.lbl_nombreProfesionalReceta.TabIndex = 0
            '
            'pib_validarReceta
            '
            Me.pib_validarReceta.BackColor = System.Drawing.Color.Transparent
            Me.pib_validarReceta.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
            Me.pib_validarReceta.Location = New System.Drawing.Point(173, 12)
            Me.pib_validarReceta.Name = "pib_validarReceta"
            Me.pib_validarReceta.Size = New System.Drawing.Size(50, 50)
            Me.pib_validarReceta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
            Me.pib_validarReceta.TabIndex = 95
            Me.pib_validarReceta.TabStop = False
            Me.pib_validarReceta.Visible = False
            '
            'GroupBox12
            '
            Me.GroupBox12.Controls.Add(Me.pib_vademecum)
            Me.GroupBox12.Controls.Add(Me.dgv_materiales)
            Me.GroupBox12.Controls.Add(Me.txt_descripcionFarmaco)
            Me.GroupBox12.Dock = System.Windows.Forms.DockStyle.Fill
            Me.GroupBox12.Location = New System.Drawing.Point(637, 3)
            Me.GroupBox12.Name = "GroupBox12"
            Me.GroupBox12.Size = New System.Drawing.Size(245, 320)
            Me.GroupBox12.TabIndex = 63
            Me.GroupBox12.TabStop = False
            Me.GroupBox12.Text = "Buscar Producto"
            '
            'pib_vademecum
            '
            Me.pib_vademecum.AccessibleDescription = "&Grabar"
            Me.pib_vademecum.AccessibleName = "&Grabar"
            Me.pib_vademecum.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pib_vademecum.BackColor = System.Drawing.Color.Transparent
            Me.pib_vademecum.Image = Global.Solicitario.My.Resources.Resources.btn_vademecum_e
            Me.pib_vademecum.Location = New System.Drawing.Point(189, 14)
            Me.pib_vademecum.Name = "pib_vademecum"
            Me.pib_vademecum.Size = New System.Drawing.Size(50, 50)
            Me.pib_vademecum.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
            Me.pib_vademecum.TabIndex = 110
            Me.pib_vademecum.TabStop = False
            Me.pib_vademecum.Tag = "&Grabar"
            '
            'dgv_materiales
            '
            Me.dgv_materiales.AllowUserToAddRows = False
            Me.dgv_materiales.AllowUserToDeleteRows = False
            Me.dgv_materiales.AllowUserToResizeRows = False
            Me.dgv_materiales.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.dgv_materiales.BackgroundColor = System.Drawing.SystemColors.ControlLight
            DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
            DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
            DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
            Me.dgv_materiales.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
            Me.dgv_materiales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.dgv_materiales.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.col_codMaterial, Me.col_desMaterial, Me.col_codUnidad})
            DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window
            DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black
            DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
            Me.dgv_materiales.DefaultCellStyle = DataGridViewCellStyle5
            Me.dgv_materiales.Location = New System.Drawing.Point(6, 81)
            Me.dgv_materiales.MultiSelect = False
            Me.dgv_materiales.Name = "dgv_materiales"
            Me.dgv_materiales.ReadOnly = True
            DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control
            DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
            DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
            Me.dgv_materiales.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
            Me.dgv_materiales.RowHeadersVisible = False
            Me.dgv_materiales.Size = New System.Drawing.Size(229, 233)
            Me.dgv_materiales.TabIndex = 55
            '
            'col_codMaterial
            '
            Me.col_codMaterial.HeaderText = "Codigo Material"
            Me.col_codMaterial.Name = "col_codMaterial"
            Me.col_codMaterial.ReadOnly = True
            Me.col_codMaterial.Visible = False
            '
            'col_desMaterial
            '
            Me.col_desMaterial.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.col_desMaterial.HeaderText = "Farmaco"
            Me.col_desMaterial.Name = "col_desMaterial"
            Me.col_desMaterial.ReadOnly = True
            '
            'col_codUnidad
            '
            Me.col_codUnidad.HeaderText = "Codigo Unidad"
            Me.col_codUnidad.Name = "col_codUnidad"
            Me.col_codUnidad.ReadOnly = True
            Me.col_codUnidad.Visible = False
            '
            'txt_descripcionFarmaco
            '
            Me.txt_descripcionFarmaco.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txt_descripcionFarmaco.Location = New System.Drawing.Point(10, 38)
            Me.txt_descripcionFarmaco.Name = "txt_descripcionFarmaco"
            Me.txt_descripcionFarmaco.Size = New System.Drawing.Size(173, 20)
            Me.txt_descripcionFarmaco.TabIndex = 55
            '
            'Panel3
            '
            Me.TableLayoutPanel1.SetColumnSpan(Me.Panel3, 3)
            Me.Panel3.Controls.Add(Me.DataGridViewRecetas)
            Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel3.Location = New System.Drawing.Point(3, 329)
            Me.Panel3.Name = "Panel3"
            Me.Panel3.Size = New System.Drawing.Size(879, 133)
            Me.Panel3.TabIndex = 98
            '
            'DataGridViewRecetas
            '
            Me.DataGridViewRecetas.AllowUserToAddRows = False
            Me.DataGridViewRecetas.AllowUserToDeleteRows = False
            Me.DataGridViewRecetas.AllowUserToOrderColumns = True
            Me.DataGridViewRecetas.AllowUserToResizeRows = False
            Me.DataGridViewRecetas.BackgroundColor = System.Drawing.SystemColors.ControlLight
            DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control
            DataGridViewCellStyle7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText
            DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
            Me.DataGridViewRecetas.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle7
            Me.DataGridViewRecetas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.DataGridViewRecetas.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colFechaEntrega, Me.colNumReceta, Me.colCodFarmaco, Me.colDesFarmaco, Me.colCantDespachada, Me.colDosis, Me.colFracc, Me.colDias, Me.colTipo, Me.colDU})
            DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window
            DataGridViewCellStyle8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black
            DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
            Me.DataGridViewRecetas.DefaultCellStyle = DataGridViewCellStyle8
            Me.DataGridViewRecetas.Dock = System.Windows.Forms.DockStyle.Fill
            Me.DataGridViewRecetas.Location = New System.Drawing.Point(0, 0)
            Me.DataGridViewRecetas.MultiSelect = False
            Me.DataGridViewRecetas.Name = "DataGridViewRecetas"
            Me.DataGridViewRecetas.ReadOnly = True
            DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control
            DataGridViewCellStyle9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText
            DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
            Me.DataGridViewRecetas.RowHeadersDefaultCellStyle = DataGridViewCellStyle9
            Me.DataGridViewRecetas.RowHeadersVisible = False
            Me.DataGridViewRecetas.Size = New System.Drawing.Size(879, 133)
            Me.DataGridViewRecetas.TabIndex = 61
            '
            'colFechaEntrega
            '
            Me.colFechaEntrega.HeaderText = "Fecha de Entrega"
            Me.colFechaEntrega.Name = "colFechaEntrega"
            Me.colFechaEntrega.ReadOnly = True
            '
            'colNumReceta
            '
            Me.colNumReceta.HeaderText = "Numero de Receta"
            Me.colNumReceta.Name = "colNumReceta"
            Me.colNumReceta.ReadOnly = True
            '
            'colCodFarmaco
            '
            Me.colCodFarmaco.HeaderText = "Cod. del Farmaco"
            Me.colCodFarmaco.Name = "colCodFarmaco"
            Me.colCodFarmaco.ReadOnly = True
            '
            'colDesFarmaco
            '
            Me.colDesFarmaco.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colDesFarmaco.HeaderText = "Descripción del Farmaco"
            Me.colDesFarmaco.Name = "colDesFarmaco"
            Me.colDesFarmaco.ReadOnly = True
            '
            'colCantDespachada
            '
            Me.colCantDespachada.HeaderText = "Cant. Despachada"
            Me.colCantDespachada.Name = "colCantDespachada"
            Me.colCantDespachada.ReadOnly = True
            '
            'colDosis
            '
            Me.colDosis.HeaderText = "Dosis"
            Me.colDosis.Name = "colDosis"
            Me.colDosis.ReadOnly = True
            '
            'colFracc
            '
            Me.colFracc.HeaderText = "Fracc"
            Me.colFracc.Name = "colFracc"
            Me.colFracc.ReadOnly = True
            '
            'colDias
            '
            Me.colDias.HeaderText = "N°Dias"
            Me.colDias.Name = "colDias"
            Me.colDias.ReadOnly = True
            '
            'colTipo
            '
            Me.colTipo.HeaderText = "Tipo Receta"
            Me.colTipo.Name = "colTipo"
            Me.colTipo.ReadOnly = True
            Me.colTipo.Visible = False
            '
            'colDU
            '
            Me.colDU.HeaderText = "Dosis Unitaria"
            Me.colDU.Name = "colDU"
            Me.colDU.ReadOnly = True
            '
            'col_desFarmaco
            '
            Me.col_desFarmaco.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.col_desFarmaco.HeaderText = "Descripción"
            Me.col_desFarmaco.Name = "col_desFarmaco"
            Me.col_desFarmaco.ReadOnly = True
            '
            'col_dosis
            '
            Me.col_dosis.HeaderText = "Dosis"
            Me.col_dosis.Name = "col_dosis"
            Me.col_dosis.Width = 40
            '
            'Fracción
            '
            Me.Fracción.HeaderText = "Fracción"
            Me.Fracción.Name = "Fracción"
            Me.Fracción.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
            Me.Fracción.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
            Me.Fracción.Width = 50
            '
            'col_dias
            '
            Me.col_dias.HeaderText = "Dias"
            Me.col_dias.Name = "col_dias"
            Me.col_dias.Visible = False
            Me.col_dias.Width = 60
            '
            'Vía
            '
            Me.Vía.HeaderText = "Vía"
            Me.Vía.Name = "Vía"
            Me.Vía.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
            Me.Vía.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
            Me.Vía.Width = 70
            '
            'col_fraccionNumero
            '
            Me.col_fraccionNumero.HeaderText = "N° fraccion"
            Me.col_fraccionNumero.Name = "col_fraccionNumero"
            Me.col_fraccionNumero.Visible = False
            '
            'col_codFarmaco
            '
            Me.col_codFarmaco.HeaderText = "Cod. Farmaco"
            Me.col_codFarmaco.Name = "col_codFarmaco"
            Me.col_codFarmaco.Visible = False
            '
            'col_codUnidadFarmaco
            '
            Me.col_codUnidadFarmaco.HeaderText = "Cod. Unidad"
            Me.col_codUnidadFarmaco.Name = "col_codUnidadFarmaco"
            Me.col_codUnidadFarmaco.Visible = False
            '
            'col_codVia
            '
            Me.col_codVia.HeaderText = "Cod. Via"
            Me.col_codVia.Name = "col_codVia"
            Me.col_codVia.Visible = False
            '
            'detalle
            '
            Me.detalle.HeaderText = "Detalle"
            Me.detalle.Name = "detalle"
            '
            'RecetaCerrada
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.TableLayoutPanel1)
            Me.Name = "RecetaCerrada"
            Me.Size = New System.Drawing.Size(885, 465)
            Me.TableLayoutPanel1.ResumeLayout(False)
            Me.Panel2.ResumeLayout(False)
            CType(Me.pib_imprimirExamenRayo, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.btnImprimir, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.pib_eliminarReceta, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.pib_agregarReceta, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel1.ResumeLayout(False)
            Me.GroupBox11.ResumeLayout(False)
            Me.GroupBox11.PerformLayout()
            CType(Me.pib_reutilizarReceta, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.DataGridViewFarmacos, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.pib_validarReceta, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox12.ResumeLayout(False)
            Me.GroupBox12.PerformLayout()
            CType(Me.pib_vademecum, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dgv_materiales, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel3.ResumeLayout(False)
            CType(Me.DataGridViewRecetas, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

End Sub

        Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
        Friend WithEvents Panel2 As Panel
        Friend WithEvents Panel1 As Panel
        Friend WithEvents GroupBox11 As GroupBox
        Friend WithEvents dtpFechaDar As DateTimePicker
        Friend WithEvents lblFechaEmision As Label
        Friend WithEvents lblUnidadDeMedida As Label
        Friend WithEvents lblTituloUnidadDeMedida As Label
        Friend WithEvents cmbPatologiaCronica As ComboBox
        Friend WithEvents Label2 As Label
        Friend WithEvents rbTipoCronico As RadioButton
        Friend WithEvents rbTipoMorbilidad As RadioButton
        Friend WithEvents Label4 As Label
        Friend WithEvents cmbClaseReceta As ComboBox
        Friend WithEvents TxbCantDias As TextBox
        Friend WithEvents LblCantidadDias As Label
        Friend WithEvents TxbVentilacion As TextBox
        Friend WithEvents LblVentilacion As Label
        Friend WithEvents TxbRegimen As TextBox
        Friend WithEvents TxbReposo As TextBox
        Friend WithEvents LblRegimen As Label
        Friend WithEvents LblReposo As Label
        Friend WithEvents txt_numeroReceta As TextBox
        Friend WithEvents lbl_numeroReceta As Label
        Friend WithEvents lbl_nombreProfesionalReceta As Label
        Friend WithEvents pib_validarReceta As PictureBox
        Friend WithEvents GroupBox12 As GroupBox
        Friend WithEvents dgv_materiales As DataGridView
        Friend WithEvents col_codMaterial As DataGridViewTextBoxColumn
        Friend WithEvents col_desMaterial As DataGridViewTextBoxColumn
        Friend WithEvents col_codUnidad As DataGridViewTextBoxColumn
        Friend WithEvents txt_descripcionFarmaco As TextBox
        Friend WithEvents Panel3 As Panel
        Friend WithEvents DataGridViewRecetas As DataGridView
        Friend WithEvents colFechaEntrega As DataGridViewTextBoxColumn
        Friend WithEvents colNumReceta As DataGridViewTextBoxColumn
        Friend WithEvents colCodFarmaco As DataGridViewTextBoxColumn
        Friend WithEvents colDesFarmaco As DataGridViewTextBoxColumn
        Friend WithEvents colCantDespachada As DataGridViewTextBoxColumn
        Friend WithEvents colDosis As DataGridViewTextBoxColumn
        Friend WithEvents colFracc As DataGridViewTextBoxColumn
        Friend WithEvents colDias As DataGridViewTextBoxColumn
        Friend WithEvents colTipo As DataGridViewTextBoxColumn
        Friend WithEvents colDU As DataGridViewTextBoxColumn
        Friend WithEvents pib_eliminarReceta As PictureBox
        Friend WithEvents pib_agregarReceta As PictureBox
        Friend WithEvents pib_imprimirExamenRayo As PictureBox
        Friend WithEvents btnImprimir As PictureBox
        Friend WithEvents pib_reutilizarReceta As PictureBox
        Friend WithEvents pib_vademecum As PictureBox
        Friend WithEvents DataGridViewFarmacos As System.Windows.Forms.DataGridView
        Friend WithEvents col_desFarmaco As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents col_dosis As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents Fracción As System.Windows.Forms.DataGridViewComboBoxColumn
        Friend WithEvents col_dias As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents Vía As System.Windows.Forms.DataGridViewComboBoxColumn
        Friend WithEvents col_fraccionNumero As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents col_codFarmaco As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents col_codUnidadFarmaco As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents col_codVia As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents detalle As System.Windows.Forms.DataGridViewTextBoxColumn
    End Class
End NameSpace