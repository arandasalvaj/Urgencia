<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_Traslado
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UC_Traslado))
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
        Me.tlpTrasladoPpal = New System.Windows.Forms.TableLayoutPanel
        Me.tabCtrIngresos = New System.Windows.Forms.TabControl
        Me.TbpDiagPresuntivo = New System.Windows.Forms.TabPage
        Me.richTxtBoxDiagnosticoPresuntivo = New System.Windows.Forms.RichTextBox
        Me.TbpPrinSinto = New System.Windows.Forms.TabPage
        Me.txtPrincipalSintomatologia = New System.Windows.Forms.RichTextBox
        Me.TbpExamenClinico = New System.Windows.Forms.TabPage
        Me.txtExamenClinico = New System.Windows.Forms.RichTextBox
        Me.TbpExamenPracticado = New System.Windows.Forms.TabPage
        Me.txtExamenApoyoPracticado = New System.Windows.Forms.RichTextBox
        Me.lblExamenApoyo = New System.Windows.Forms.Label
        Me.TbpTratamientos = New System.Windows.Forms.TabPage
        Me.txtTratamientoRealizado = New System.Windows.Forms.RichTextBox
        Me.lblTratamientoRealizado = New System.Windows.Forms.Label
        Me.TbpMotivoTraslado = New System.Windows.Forms.TabPage
        Me.txtMotivoTraslado = New System.Windows.Forms.RichTextBox
        Me.gbTrasladoControl = New System.Windows.Forms.GroupBox
        Me.lblOtroControl = New System.Windows.Forms.Label
        Me.txtOtrosControles = New System.Windows.Forms.TextBox
        Me.lblTituloDiagnosticoControl = New System.Windows.Forms.Label
        Me.rtxtDiagnostico = New System.Windows.Forms.RichTextBox
        Me.cbOtrosFechas = New System.Windows.Forms.CheckBox
        Me.dtpOtrosFechas = New System.Windows.Forms.DateTimePicker
        Me.cbQuimio = New System.Windows.Forms.CheckBox
        Me.dtpQuimio = New System.Windows.Forms.DateTimePicker
        Me.cbTomaExamen = New System.Windows.Forms.CheckBox
        Me.dtpTomaExamen = New System.Windows.Forms.DateTimePicker
        Me.cbControl = New System.Windows.Forms.CheckBox
        Me.dtpControl = New System.Windows.Forms.DateTimePicker
        Me.grpBoxDatosPaciente = New System.Windows.Forms.GroupBox
        Me.lblCentroAcogida = New System.Windows.Forms.Label
        Me.txtCentroAcogida = New System.Windows.Forms.TextBox
        Me.cmbHoraVuelta = New System.Windows.Forms.ComboBox
        Me.cmbHoraIda = New System.Windows.Forms.ComboBox
        Me.dtpFechaVuelta = New System.Windows.Forms.DateTimePicker
        Me.Label3 = New System.Windows.Forms.Label
        Me.lblRutAcompanante = New System.Windows.Forms.Label
        Me.txtRutAcompanante = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.rbHospitalizado = New System.Windows.Forms.RadioButton
        Me.rbAmbulatoria = New System.Windows.Forms.RadioButton
        Me.lblHoverViaTrsalado = New System.Windows.Forms.Label
        Me.lblHoverTieneAcompaniante = New System.Windows.Forms.Label
        Me.txtMotivoViaTraslado = New System.Windows.Forms.TextBox
        Me.cmbRegion = New System.Windows.Forms.ComboBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtRazonAcompaniante = New System.Windows.Forms.TextBox
        Me.cbAcompanante = New System.Windows.Forms.CheckBox
        Me.cbUrgente = New System.Windows.Forms.CheckBox
        Me.cmbBoxViaTraslado = New System.Windows.Forms.ComboBox
        Me.lblViaTraslado = New System.Windows.Forms.Label
        Me.cmbServicio = New System.Windows.Forms.ComboBox
        Me.lblServicioTraslado = New System.Windows.Forms.Label
        Me.cbHospital = New System.Windows.Forms.ComboBox
        Me.lblHospitalTraslado = New System.Windows.Forms.Label
        Me.dtpFechaTraslado = New System.Windows.Forms.DateTimePicker
        Me.lblFechaTraslado = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.rbTrasladoALaRed = New System.Windows.Forms.RadioButton
        Me.rbTrasladoControl = New System.Windows.Forms.RadioButton
        Me.gbFirmaConforme = New System.Windows.Forms.GroupBox
        Me.lblNombreRecibeConforme = New System.Windows.Forms.Label
        Me.lblRutRecibeConforme = New System.Windows.Forms.Label
        Me.txtNombreRecibeConforme = New System.Windows.Forms.TextBox
        Me.txtRutRecibeConforme = New System.Windows.Forms.TextBox
        Me.grpBoxBotones = New System.Windows.Forms.GroupBox
        Me.pib_imprimirExamenRayo = New System.Windows.Forms.PictureBox
        Me.pib_grabarSolPabellon = New System.Windows.Forms.PictureBox
        Me.pbDebug = New System.Windows.Forms.PictureBox
        Me.BindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.iconos = New System.Windows.Forms.ImageList(Me.components)
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNavigator1.SuspendLayout()
        Me.tlpTrasladoPpal.SuspendLayout()
        Me.tabCtrIngresos.SuspendLayout()
        Me.TbpDiagPresuntivo.SuspendLayout()
        Me.TbpPrinSinto.SuspendLayout()
        Me.TbpExamenClinico.SuspendLayout()
        Me.TbpExamenPracticado.SuspendLayout()
        Me.TbpTratamientos.SuspendLayout()
        Me.TbpMotivoTraslado.SuspendLayout()
        Me.gbTrasladoControl.SuspendLayout()
        Me.grpBoxDatosPaciente.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.gbFirmaConforme.SuspendLayout()
        Me.grpBoxBotones.SuspendLayout()
        CType(Me.pib_imprimirExamenRayo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BindingNavigator1
        '
        Me.BindingNavigator1.AddNewItem = Nothing
        Me.BindingNavigator1.CountItem = Me.BindingNavigatorCountItem
        Me.BindingNavigator1.DeleteItem = Nothing
        Me.BindingNavigator1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BindingNavigator1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2})
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 542)
        Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
        Me.BindingNavigator1.Size = New System.Drawing.Size(1142, 25)
        Me.BindingNavigator1.TabIndex = 11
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
        'tlpTrasladoPpal
        '
        Me.tlpTrasladoPpal.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tlpTrasladoPpal.ColumnCount = 1
        Me.tlpTrasladoPpal.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpTrasladoPpal.Controls.Add(Me.tabCtrIngresos, 0, 2)
        Me.tlpTrasladoPpal.Controls.Add(Me.gbTrasladoControl, 0, 3)
        Me.tlpTrasladoPpal.Controls.Add(Me.grpBoxDatosPaciente, 0, 0)
        Me.tlpTrasladoPpal.Controls.Add(Me.GroupBox2, 0, 1)
        Me.tlpTrasladoPpal.Controls.Add(Me.gbFirmaConforme, 0, 4)
        Me.tlpTrasladoPpal.Location = New System.Drawing.Point(0, -1)
        Me.tlpTrasladoPpal.Name = "tlpTrasladoPpal"
        Me.tlpTrasladoPpal.RowCount = 5
        Me.tlpTrasladoPpal.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 200.0!))
        Me.tlpTrasladoPpal.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70.0!))
        Me.tlpTrasladoPpal.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpTrasladoPpal.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpTrasladoPpal.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50.0!))
        Me.tlpTrasladoPpal.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpTrasladoPpal.Size = New System.Drawing.Size(1071, 540)
        Me.tlpTrasladoPpal.TabIndex = 12
        '
        'tabCtrIngresos
        '
        Me.tabCtrIngresos.Controls.Add(Me.TbpDiagPresuntivo)
        Me.tabCtrIngresos.Controls.Add(Me.TbpPrinSinto)
        Me.tabCtrIngresos.Controls.Add(Me.TbpExamenClinico)
        Me.tabCtrIngresos.Controls.Add(Me.TbpExamenPracticado)
        Me.tabCtrIngresos.Controls.Add(Me.TbpTratamientos)
        Me.tabCtrIngresos.Controls.Add(Me.TbpMotivoTraslado)
        Me.tabCtrIngresos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabCtrIngresos.Location = New System.Drawing.Point(3, 273)
        Me.tabCtrIngresos.Name = "tabCtrIngresos"
        Me.tabCtrIngresos.SelectedIndex = 0
        Me.tabCtrIngresos.Size = New System.Drawing.Size(1065, 104)
        Me.tabCtrIngresos.TabIndex = 93
        '
        'TbpDiagPresuntivo
        '
        Me.TbpDiagPresuntivo.Controls.Add(Me.richTxtBoxDiagnosticoPresuntivo)
        Me.TbpDiagPresuntivo.Location = New System.Drawing.Point(4, 22)
        Me.TbpDiagPresuntivo.Name = "TbpDiagPresuntivo"
        Me.TbpDiagPresuntivo.Padding = New System.Windows.Forms.Padding(3)
        Me.TbpDiagPresuntivo.Size = New System.Drawing.Size(1057, 78)
        Me.TbpDiagPresuntivo.TabIndex = 0
        Me.TbpDiagPresuntivo.Text = "Diagnóstico Presuntivo"
        Me.TbpDiagPresuntivo.UseVisualStyleBackColor = True
        '
        'richTxtBoxDiagnosticoPresuntivo
        '
        Me.richTxtBoxDiagnosticoPresuntivo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.richTxtBoxDiagnosticoPresuntivo.Location = New System.Drawing.Point(3, 3)
        Me.richTxtBoxDiagnosticoPresuntivo.Name = "richTxtBoxDiagnosticoPresuntivo"
        Me.richTxtBoxDiagnosticoPresuntivo.Size = New System.Drawing.Size(1051, 72)
        Me.richTxtBoxDiagnosticoPresuntivo.TabIndex = 0
        Me.richTxtBoxDiagnosticoPresuntivo.Text = ""
        '
        'TbpPrinSinto
        '
        Me.TbpPrinSinto.Controls.Add(Me.txtPrincipalSintomatologia)
        Me.TbpPrinSinto.Location = New System.Drawing.Point(4, 22)
        Me.TbpPrinSinto.Name = "TbpPrinSinto"
        Me.TbpPrinSinto.Padding = New System.Windows.Forms.Padding(3)
        Me.TbpPrinSinto.Size = New System.Drawing.Size(1057, 78)
        Me.TbpPrinSinto.TabIndex = 1
        Me.TbpPrinSinto.Text = "Principal Sintomatología"
        Me.TbpPrinSinto.UseVisualStyleBackColor = True
        '
        'txtPrincipalSintomatologia
        '
        Me.txtPrincipalSintomatologia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtPrincipalSintomatologia.Location = New System.Drawing.Point(3, 3)
        Me.txtPrincipalSintomatologia.Name = "txtPrincipalSintomatologia"
        Me.txtPrincipalSintomatologia.Size = New System.Drawing.Size(1051, 72)
        Me.txtPrincipalSintomatologia.TabIndex = 0
        Me.txtPrincipalSintomatologia.Text = ""
        '
        'TbpExamenClinico
        '
        Me.TbpExamenClinico.Controls.Add(Me.txtExamenClinico)
        Me.TbpExamenClinico.Location = New System.Drawing.Point(4, 22)
        Me.TbpExamenClinico.Name = "TbpExamenClinico"
        Me.TbpExamenClinico.Padding = New System.Windows.Forms.Padding(3)
        Me.TbpExamenClinico.Size = New System.Drawing.Size(1057, 78)
        Me.TbpExamenClinico.TabIndex = 2
        Me.TbpExamenClinico.Text = "Examen Clínico"
        Me.TbpExamenClinico.UseVisualStyleBackColor = True
        '
        'txtExamenClinico
        '
        Me.txtExamenClinico.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtExamenClinico.Location = New System.Drawing.Point(3, 3)
        Me.txtExamenClinico.Name = "txtExamenClinico"
        Me.txtExamenClinico.Size = New System.Drawing.Size(1051, 72)
        Me.txtExamenClinico.TabIndex = 0
        Me.txtExamenClinico.Text = ""
        '
        'TbpExamenPracticado
        '
        Me.TbpExamenPracticado.Controls.Add(Me.txtExamenApoyoPracticado)
        Me.TbpExamenPracticado.Controls.Add(Me.lblExamenApoyo)
        Me.TbpExamenPracticado.Location = New System.Drawing.Point(4, 22)
        Me.TbpExamenPracticado.Name = "TbpExamenPracticado"
        Me.TbpExamenPracticado.Padding = New System.Windows.Forms.Padding(3)
        Me.TbpExamenPracticado.Size = New System.Drawing.Size(1057, 78)
        Me.TbpExamenPracticado.TabIndex = 3
        Me.TbpExamenPracticado.Text = "Exámenes de Apoyo Practicados"
        Me.TbpExamenPracticado.UseVisualStyleBackColor = True
        '
        'txtExamenApoyoPracticado
        '
        Me.txtExamenApoyoPracticado.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtExamenApoyoPracticado.Location = New System.Drawing.Point(6, 19)
        Me.txtExamenApoyoPracticado.Name = "txtExamenApoyoPracticado"
        Me.txtExamenApoyoPracticado.Size = New System.Drawing.Size(1048, 72)
        Me.txtExamenApoyoPracticado.TabIndex = 3
        Me.txtExamenApoyoPracticado.Text = ""
        '
        'lblExamenApoyo
        '
        Me.lblExamenApoyo.AutoSize = True
        Me.lblExamenApoyo.ForeColor = System.Drawing.Color.Maroon
        Me.lblExamenApoyo.Location = New System.Drawing.Point(6, 3)
        Me.lblExamenApoyo.Name = "lblExamenApoyo"
        Me.lblExamenApoyo.Size = New System.Drawing.Size(131, 13)
        Me.lblExamenApoyo.TabIndex = 2
        Me.lblExamenApoyo.Text = "Indicar Fecha y Resultado"
        '
        'TbpTratamientos
        '
        Me.TbpTratamientos.Controls.Add(Me.txtTratamientoRealizado)
        Me.TbpTratamientos.Controls.Add(Me.lblTratamientoRealizado)
        Me.TbpTratamientos.Location = New System.Drawing.Point(4, 22)
        Me.TbpTratamientos.Name = "TbpTratamientos"
        Me.TbpTratamientos.Padding = New System.Windows.Forms.Padding(3)
        Me.TbpTratamientos.Size = New System.Drawing.Size(1057, 78)
        Me.TbpTratamientos.TabIndex = 4
        Me.TbpTratamientos.Text = "Tratamientos Realizados"
        Me.TbpTratamientos.UseVisualStyleBackColor = True
        '
        'txtTratamientoRealizado
        '
        Me.txtTratamientoRealizado.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtTratamientoRealizado.Location = New System.Drawing.Point(6, 19)
        Me.txtTratamientoRealizado.Name = "txtTratamientoRealizado"
        Me.txtTratamientoRealizado.Size = New System.Drawing.Size(1048, 72)
        Me.txtTratamientoRealizado.TabIndex = 5
        Me.txtTratamientoRealizado.Text = ""
        '
        'lblTratamientoRealizado
        '
        Me.lblTratamientoRealizado.AutoSize = True
        Me.lblTratamientoRealizado.ForeColor = System.Drawing.Color.Maroon
        Me.lblTratamientoRealizado.Location = New System.Drawing.Point(6, 3)
        Me.lblTratamientoRealizado.Name = "lblTratamientoRealizado"
        Me.lblTratamientoRealizado.Size = New System.Drawing.Size(237, 13)
        Me.lblTratamientoRealizado.TabIndex = 4
        Me.lblTratamientoRealizado.Text = "Indicaciones, medicamentos, dosis y vías admin."
        '
        'TbpMotivoTraslado
        '
        Me.TbpMotivoTraslado.Controls.Add(Me.txtMotivoTraslado)
        Me.TbpMotivoTraslado.Location = New System.Drawing.Point(4, 22)
        Me.TbpMotivoTraslado.Name = "TbpMotivoTraslado"
        Me.TbpMotivoTraslado.Padding = New System.Windows.Forms.Padding(3)
        Me.TbpMotivoTraslado.Size = New System.Drawing.Size(1057, 78)
        Me.TbpMotivoTraslado.TabIndex = 6
        Me.TbpMotivoTraslado.Text = "Motivo Traslado"
        Me.TbpMotivoTraslado.UseVisualStyleBackColor = True
        '
        'txtMotivoTraslado
        '
        Me.txtMotivoTraslado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtMotivoTraslado.Location = New System.Drawing.Point(3, 3)
        Me.txtMotivoTraslado.Name = "txtMotivoTraslado"
        Me.txtMotivoTraslado.Size = New System.Drawing.Size(1051, 72)
        Me.txtMotivoTraslado.TabIndex = 0
        Me.txtMotivoTraslado.Text = ""
        '
        'gbTrasladoControl
        '
        Me.gbTrasladoControl.Controls.Add(Me.lblOtroControl)
        Me.gbTrasladoControl.Controls.Add(Me.txtOtrosControles)
        Me.gbTrasladoControl.Controls.Add(Me.lblTituloDiagnosticoControl)
        Me.gbTrasladoControl.Controls.Add(Me.rtxtDiagnostico)
        Me.gbTrasladoControl.Controls.Add(Me.cbOtrosFechas)
        Me.gbTrasladoControl.Controls.Add(Me.dtpOtrosFechas)
        Me.gbTrasladoControl.Controls.Add(Me.cbQuimio)
        Me.gbTrasladoControl.Controls.Add(Me.dtpQuimio)
        Me.gbTrasladoControl.Controls.Add(Me.cbTomaExamen)
        Me.gbTrasladoControl.Controls.Add(Me.dtpTomaExamen)
        Me.gbTrasladoControl.Controls.Add(Me.cbControl)
        Me.gbTrasladoControl.Controls.Add(Me.dtpControl)
        Me.gbTrasladoControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbTrasladoControl.Location = New System.Drawing.Point(3, 383)
        Me.gbTrasladoControl.Name = "gbTrasladoControl"
        Me.gbTrasladoControl.Size = New System.Drawing.Size(1065, 104)
        Me.gbTrasladoControl.TabIndex = 8
        Me.gbTrasladoControl.TabStop = False
        '
        'lblOtroControl
        '
        Me.lblOtroControl.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblOtroControl.AutoSize = True
        Me.lblOtroControl.ForeColor = System.Drawing.SystemColors.ButtonShadow
        Me.lblOtroControl.Location = New System.Drawing.Point(932, 112)
        Me.lblOtroControl.Name = "lblOtroControl"
        Me.lblOtroControl.Size = New System.Drawing.Size(51, 13)
        Me.lblOtroControl.TabIndex = 84
        Me.lblOtroControl.Text = "Controles"
        Me.lblOtroControl.Visible = False
        '
        'txtOtrosControles
        '
        Me.txtOtrosControles.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtOtrosControles.Location = New System.Drawing.Point(926, 108)
        Me.txtOtrosControles.Name = "txtOtrosControles"
        Me.txtOtrosControles.Size = New System.Drawing.Size(132, 20)
        Me.txtOtrosControles.TabIndex = 78
        Me.txtOtrosControles.Visible = False
        '
        'lblTituloDiagnosticoControl
        '
        Me.lblTituloDiagnosticoControl.AutoSize = True
        Me.lblTituloDiagnosticoControl.Location = New System.Drawing.Point(6, 16)
        Me.lblTituloDiagnosticoControl.Name = "lblTituloDiagnosticoControl"
        Me.lblTituloDiagnosticoControl.Size = New System.Drawing.Size(63, 13)
        Me.lblTituloDiagnosticoControl.TabIndex = 80
        Me.lblTituloDiagnosticoControl.Text = "Diagnostico"
        '
        'rtxtDiagnostico
        '
        Me.rtxtDiagnostico.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rtxtDiagnostico.Location = New System.Drawing.Point(6, 32)
        Me.rtxtDiagnostico.Name = "rtxtDiagnostico"
        Me.rtxtDiagnostico.Size = New System.Drawing.Size(784, 56)
        Me.rtxtDiagnostico.TabIndex = 79
        Me.rtxtDiagnostico.Text = ""
        '
        'cbOtrosFechas
        '
        Me.cbOtrosFechas.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbOtrosFechas.AutoSize = True
        Me.cbOtrosFechas.Location = New System.Drawing.Point(797, 92)
        Me.cbOtrosFechas.Name = "cbOtrosFechas"
        Me.cbOtrosFechas.Size = New System.Drawing.Size(51, 17)
        Me.cbOtrosFechas.TabIndex = 78
        Me.cbOtrosFechas.Text = "Otros"
        Me.cbOtrosFechas.UseVisualStyleBackColor = True
        '
        'dtpOtrosFechas
        '
        Me.dtpOtrosFechas.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtpOtrosFechas.CustomFormat = "dd/MM/yyyy hh:mm"
        Me.dtpOtrosFechas.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpOtrosFechas.Location = New System.Drawing.Point(926, 89)
        Me.dtpOtrosFechas.Name = "dtpOtrosFechas"
        Me.dtpOtrosFechas.Size = New System.Drawing.Size(132, 20)
        Me.dtpOtrosFechas.TabIndex = 77
        Me.dtpOtrosFechas.Visible = False
        '
        'cbQuimio
        '
        Me.cbQuimio.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbQuimio.AutoSize = True
        Me.cbQuimio.Location = New System.Drawing.Point(797, 68)
        Me.cbQuimio.Name = "cbQuimio"
        Me.cbQuimio.Size = New System.Drawing.Size(90, 17)
        Me.cbQuimio.TabIndex = 76
        Me.cbQuimio.Text = "Quimioterapia"
        Me.cbQuimio.UseVisualStyleBackColor = True
        '
        'dtpQuimio
        '
        Me.dtpQuimio.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtpQuimio.CustomFormat = "dd/MM/yyyy hh:mm"
        Me.dtpQuimio.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpQuimio.Location = New System.Drawing.Point(926, 65)
        Me.dtpQuimio.Name = "dtpQuimio"
        Me.dtpQuimio.Size = New System.Drawing.Size(132, 20)
        Me.dtpQuimio.TabIndex = 75
        Me.dtpQuimio.Visible = False
        '
        'cbTomaExamen
        '
        Me.cbTomaExamen.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbTomaExamen.AutoSize = True
        Me.cbTomaExamen.Location = New System.Drawing.Point(797, 45)
        Me.cbTomaExamen.Name = "cbTomaExamen"
        Me.cbTomaExamen.Size = New System.Drawing.Size(122, 17)
        Me.cbTomaExamen.TabIndex = 74
        Me.cbTomaExamen.Text = "Toma De Exámenes"
        Me.cbTomaExamen.UseVisualStyleBackColor = True
        '
        'dtpTomaExamen
        '
        Me.dtpTomaExamen.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtpTomaExamen.CustomFormat = "dd/MM/yyyy hh:mm"
        Me.dtpTomaExamen.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpTomaExamen.Location = New System.Drawing.Point(926, 42)
        Me.dtpTomaExamen.Name = "dtpTomaExamen"
        Me.dtpTomaExamen.Size = New System.Drawing.Size(132, 20)
        Me.dtpTomaExamen.TabIndex = 73
        Me.dtpTomaExamen.Visible = False
        '
        'cbControl
        '
        Me.cbControl.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbControl.AutoSize = True
        Me.cbControl.Location = New System.Drawing.Point(797, 22)
        Me.cbControl.Name = "cbControl"
        Me.cbControl.Size = New System.Drawing.Size(59, 17)
        Me.cbControl.TabIndex = 72
        Me.cbControl.Text = "Control"
        Me.cbControl.UseVisualStyleBackColor = True
        '
        'dtpControl
        '
        Me.dtpControl.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtpControl.CustomFormat = "dd/MM/yyyy hh:mm"
        Me.dtpControl.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpControl.Location = New System.Drawing.Point(926, 19)
        Me.dtpControl.Name = "dtpControl"
        Me.dtpControl.Size = New System.Drawing.Size(132, 20)
        Me.dtpControl.TabIndex = 71
        Me.dtpControl.Visible = False
        '
        'grpBoxDatosPaciente
        '
        Me.grpBoxDatosPaciente.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpBoxDatosPaciente.Controls.Add(Me.lblCentroAcogida)
        Me.grpBoxDatosPaciente.Controls.Add(Me.txtCentroAcogida)
        Me.grpBoxDatosPaciente.Controls.Add(Me.cmbHoraVuelta)
        Me.grpBoxDatosPaciente.Controls.Add(Me.cmbHoraIda)
        Me.grpBoxDatosPaciente.Controls.Add(Me.dtpFechaVuelta)
        Me.grpBoxDatosPaciente.Controls.Add(Me.Label3)
        Me.grpBoxDatosPaciente.Controls.Add(Me.lblRutAcompanante)
        Me.grpBoxDatosPaciente.Controls.Add(Me.txtRutAcompanante)
        Me.grpBoxDatosPaciente.Controls.Add(Me.Label2)
        Me.grpBoxDatosPaciente.Controls.Add(Me.rbHospitalizado)
        Me.grpBoxDatosPaciente.Controls.Add(Me.rbAmbulatoria)
        Me.grpBoxDatosPaciente.Controls.Add(Me.lblHoverViaTrsalado)
        Me.grpBoxDatosPaciente.Controls.Add(Me.lblHoverTieneAcompaniante)
        Me.grpBoxDatosPaciente.Controls.Add(Me.txtMotivoViaTraslado)
        Me.grpBoxDatosPaciente.Controls.Add(Me.cmbRegion)
        Me.grpBoxDatosPaciente.Controls.Add(Me.Label1)
        Me.grpBoxDatosPaciente.Controls.Add(Me.txtRazonAcompaniante)
        Me.grpBoxDatosPaciente.Controls.Add(Me.cbAcompanante)
        Me.grpBoxDatosPaciente.Controls.Add(Me.cbUrgente)
        Me.grpBoxDatosPaciente.Controls.Add(Me.cmbBoxViaTraslado)
        Me.grpBoxDatosPaciente.Controls.Add(Me.lblViaTraslado)
        Me.grpBoxDatosPaciente.Controls.Add(Me.cmbServicio)
        Me.grpBoxDatosPaciente.Controls.Add(Me.lblServicioTraslado)
        Me.grpBoxDatosPaciente.Controls.Add(Me.cbHospital)
        Me.grpBoxDatosPaciente.Controls.Add(Me.lblHospitalTraslado)
        Me.grpBoxDatosPaciente.Controls.Add(Me.dtpFechaTraslado)
        Me.grpBoxDatosPaciente.Controls.Add(Me.lblFechaTraslado)
        Me.grpBoxDatosPaciente.Location = New System.Drawing.Point(3, 3)
        Me.grpBoxDatosPaciente.Name = "grpBoxDatosPaciente"
        Me.grpBoxDatosPaciente.Size = New System.Drawing.Size(1065, 194)
        Me.grpBoxDatosPaciente.TabIndex = 4
        Me.grpBoxDatosPaciente.TabStop = False
        Me.grpBoxDatosPaciente.Text = "DERIVACIÓN"
        '
        'lblCentroAcogida
        '
        Me.lblCentroAcogida.AutoSize = True
        Me.lblCentroAcogida.ForeColor = System.Drawing.SystemColors.ButtonShadow
        Me.lblCentroAcogida.Location = New System.Drawing.Point(14, 174)
        Me.lblCentroAcogida.Name = "lblCentroAcogida"
        Me.lblCentroAcogida.Size = New System.Drawing.Size(95, 13)
        Me.lblCentroAcogida.TabIndex = 83
        Me.lblCentroAcogida.Text = "Centro de Acogida"
        '
        'txtCentroAcogida
        '
        Me.txtCentroAcogida.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCentroAcogida.Location = New System.Drawing.Point(6, 171)
        Me.txtCentroAcogida.Name = "txtCentroAcogida"
        Me.txtCentroAcogida.Size = New System.Drawing.Size(1055, 20)
        Me.txtCentroAcogida.TabIndex = 82
        '
        'cmbHoraVuelta
        '
        Me.cmbHoraVuelta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbHoraVuelta.FormattingEnabled = True
        Me.cmbHoraVuelta.Location = New System.Drawing.Point(183, 148)
        Me.cmbHoraVuelta.Name = "cmbHoraVuelta"
        Me.cmbHoraVuelta.Size = New System.Drawing.Size(118, 21)
        Me.cmbHoraVuelta.TabIndex = 81
        '
        'cmbHoraIda
        '
        Me.cmbHoraIda.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbHoraIda.FormattingEnabled = True
        Me.cmbHoraIda.Location = New System.Drawing.Point(183, 122)
        Me.cmbHoraIda.Name = "cmbHoraIda"
        Me.cmbHoraIda.Size = New System.Drawing.Size(118, 21)
        Me.cmbHoraIda.TabIndex = 80
        '
        'dtpFechaVuelta
        '
        Me.dtpFechaVuelta.CustomFormat = "dd/MM/yyyy"
        Me.dtpFechaVuelta.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFechaVuelta.Location = New System.Drawing.Point(82, 148)
        Me.dtpFechaVuelta.Name = "dtpFechaVuelta"
        Me.dtpFechaVuelta.Size = New System.Drawing.Size(95, 20)
        Me.dtpFechaVuelta.TabIndex = 79
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 150)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(70, 13)
        Me.Label3.TabIndex = 78
        Me.Label3.Text = "Fecha Vuelta"
        '
        'lblRutAcompanante
        '
        Me.lblRutAcompanante.AutoSize = True
        Me.lblRutAcompanante.ForeColor = System.Drawing.SystemColors.ButtonShadow
        Me.lblRutAcompanante.Location = New System.Drawing.Point(203, 100)
        Me.lblRutAcompanante.Name = "lblRutAcompanante"
        Me.lblRutAcompanante.Size = New System.Drawing.Size(87, 13)
        Me.lblRutAcompanante.TabIndex = 77
        Me.lblRutAcompanante.Text = "rut acompañante"
        Me.lblRutAcompanante.Visible = False
        '
        'txtRutAcompanante
        '
        Me.txtRutAcompanante.Location = New System.Drawing.Point(197, 98)
        Me.txtRutAcompanante.Name = "txtRutAcompanante"
        Me.txtRutAcompanante.Size = New System.Drawing.Size(104, 20)
        Me.txtRutAcompanante.TabIndex = 76
        Me.txtRutAcompanante.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(313, 152)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(80, 13)
        Me.Label2.TabIndex = 75
        Me.Label2.Text = "Derivación Por:"
        '
        'rbHospitalizado
        '
        Me.rbHospitalizado.AutoSize = True
        Me.rbHospitalizado.Location = New System.Drawing.Point(485, 151)
        Me.rbHospitalizado.Name = "rbHospitalizado"
        Me.rbHospitalizado.Size = New System.Drawing.Size(79, 17)
        Me.rbHospitalizado.TabIndex = 74
        Me.rbHospitalizado.TabStop = True
        Me.rbHospitalizado.Text = "Hospitalizar"
        Me.rbHospitalizado.UseVisualStyleBackColor = True
        '
        'rbAmbulatoria
        '
        Me.rbAmbulatoria.AutoSize = True
        Me.rbAmbulatoria.Location = New System.Drawing.Point(399, 150)
        Me.rbAmbulatoria.Name = "rbAmbulatoria"
        Me.rbAmbulatoria.Size = New System.Drawing.Size(80, 17)
        Me.rbAmbulatoria.TabIndex = 73
        Me.rbAmbulatoria.TabStop = True
        Me.rbAmbulatoria.Text = "Ambulatorio"
        Me.rbAmbulatoria.UseVisualStyleBackColor = True
        '
        'lblHoverViaTrsalado
        '
        Me.lblHoverViaTrsalado.AutoSize = True
        Me.lblHoverViaTrsalado.ForeColor = System.Drawing.SystemColors.ButtonShadow
        Me.lblHoverViaTrsalado.Location = New System.Drawing.Point(537, 125)
        Me.lblHoverViaTrsalado.Name = "lblHoverViaTrsalado"
        Me.lblHoverViaTrsalado.Size = New System.Drawing.Size(210, 13)
        Me.lblHoverViaTrsalado.TabIndex = 72
        Me.lblHoverViaTrsalado.Text = "Indique por qué necesita avión ambulancia"
        '
        'lblHoverTieneAcompaniante
        '
        Me.lblHoverTieneAcompaniante.AutoSize = True
        Me.lblHoverTieneAcompaniante.ForeColor = System.Drawing.SystemColors.ButtonShadow
        Me.lblHoverTieneAcompaniante.Location = New System.Drawing.Point(313, 100)
        Me.lblHoverTieneAcompaniante.Name = "lblHoverTieneAcompaniante"
        Me.lblHoverTieneAcompaniante.Size = New System.Drawing.Size(192, 13)
        Me.lblHoverTieneAcompaniante.TabIndex = 71
        Me.lblHoverTieneAcompaniante.Text = "Indique por qué necesita acompañante"
        Me.lblHoverTieneAcompaniante.Visible = False
        '
        'txtMotivoViaTraslado
        '
        Me.txtMotivoViaTraslado.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtMotivoViaTraslado.Location = New System.Drawing.Point(531, 122)
        Me.txtMotivoViaTraslado.Name = "txtMotivoViaTraslado"
        Me.txtMotivoViaTraslado.Size = New System.Drawing.Size(530, 20)
        Me.txtMotivoViaTraslado.TabIndex = 70
        '
        'cmbRegion
        '
        Me.cmbRegion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbRegion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRegion.FormattingEnabled = True
        Me.cmbRegion.Location = New System.Drawing.Point(116, 19)
        Me.cmbRegion.Name = "cmbRegion"
        Me.cmbRegion.Size = New System.Drawing.Size(945, 21)
        Me.cmbRegion.TabIndex = 69
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(41, 13)
        Me.Label1.TabIndex = 68
        Me.Label1.Text = "Región"
        '
        'txtRazonAcompaniante
        '
        Me.txtRazonAcompaniante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtRazonAcompaniante.Location = New System.Drawing.Point(307, 98)
        Me.txtRazonAcompaniante.Name = "txtRazonAcompaniante"
        Me.txtRazonAcompaniante.Size = New System.Drawing.Size(754, 20)
        Me.txtRazonAcompaniante.TabIndex = 67
        Me.txtRazonAcompaniante.Visible = False
        '
        'cbAcompanante
        '
        Me.cbAcompanante.AutoSize = True
        Me.cbAcompanante.Location = New System.Drawing.Point(76, 100)
        Me.cbAcompanante.Name = "cbAcompanante"
        Me.cbAcompanante.Size = New System.Drawing.Size(121, 17)
        Me.cbAcompanante.TabIndex = 65
        Me.cbAcompanante.Text = "Tiene acompañante"
        Me.cbAcompanante.UseVisualStyleBackColor = True
        '
        'cbUrgente
        '
        Me.cbUrgente.AutoSize = True
        Me.cbUrgente.ForeColor = System.Drawing.Color.Red
        Me.cbUrgente.Location = New System.Drawing.Point(6, 100)
        Me.cbUrgente.Name = "cbUrgente"
        Me.cbUrgente.Size = New System.Drawing.Size(64, 17)
        Me.cbUrgente.TabIndex = 62
        Me.cbUrgente.Text = "Urgente"
        Me.cbUrgente.UseVisualStyleBackColor = True
        '
        'cmbBoxViaTraslado
        '
        Me.cmbBoxViaTraslado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBoxViaTraslado.FormattingEnabled = True
        Me.cmbBoxViaTraslado.Location = New System.Drawing.Point(387, 122)
        Me.cmbBoxViaTraslado.Name = "cmbBoxViaTraslado"
        Me.cmbBoxViaTraslado.Size = New System.Drawing.Size(138, 21)
        Me.cmbBoxViaTraslado.TabIndex = 61
        '
        'lblViaTraslado
        '
        Me.lblViaTraslado.AutoSize = True
        Me.lblViaTraslado.Location = New System.Drawing.Point(313, 127)
        Me.lblViaTraslado.Name = "lblViaTraslado"
        Me.lblViaTraslado.Size = New System.Drawing.Size(68, 13)
        Me.lblViaTraslado.TabIndex = 60
        Me.lblViaTraslado.Text = "Vía Traslado"
        '
        'cmbServicio
        '
        Me.cmbServicio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbServicio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbServicio.FormattingEnabled = True
        Me.cmbServicio.Location = New System.Drawing.Point(116, 73)
        Me.cmbServicio.Name = "cmbServicio"
        Me.cmbServicio.Size = New System.Drawing.Size(945, 21)
        Me.cmbServicio.TabIndex = 58
        '
        'lblServicioTraslado
        '
        Me.lblServicioTraslado.AutoSize = True
        Me.lblServicioTraslado.Location = New System.Drawing.Point(6, 76)
        Me.lblServicioTraslado.Name = "lblServicioTraslado"
        Me.lblServicioTraslado.Size = New System.Drawing.Size(45, 13)
        Me.lblServicioTraslado.TabIndex = 57
        Me.lblServicioTraslado.Text = "Servicio"
        '
        'cbHospital
        '
        Me.cbHospital.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbHospital.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbHospital.FormattingEnabled = True
        Me.cbHospital.Location = New System.Drawing.Point(116, 46)
        Me.cbHospital.Name = "cbHospital"
        Me.cbHospital.Size = New System.Drawing.Size(945, 21)
        Me.cbHospital.TabIndex = 56
        '
        'lblHospitalTraslado
        '
        Me.lblHospitalTraslado.AutoSize = True
        Me.lblHospitalTraslado.Location = New System.Drawing.Point(6, 49)
        Me.lblHospitalTraslado.Name = "lblHospitalTraslado"
        Me.lblHospitalTraslado.Size = New System.Drawing.Size(91, 13)
        Me.lblHospitalTraslado.TabIndex = 55
        Me.lblHospitalTraslado.Text = "Hospital a Derivar"
        '
        'dtpFechaTraslado
        '
        Me.dtpFechaTraslado.CustomFormat = "dd/MM/yyyy"
        Me.dtpFechaTraslado.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFechaTraslado.Location = New System.Drawing.Point(82, 122)
        Me.dtpFechaTraslado.Name = "dtpFechaTraslado"
        Me.dtpFechaTraslado.Size = New System.Drawing.Size(95, 20)
        Me.dtpFechaTraslado.TabIndex = 52
        '
        'lblFechaTraslado
        '
        Me.lblFechaTraslado.AutoSize = True
        Me.lblFechaTraslado.Location = New System.Drawing.Point(6, 127)
        Me.lblFechaTraslado.Name = "lblFechaTraslado"
        Me.lblFechaTraslado.Size = New System.Drawing.Size(55, 13)
        Me.lblFechaTraslado.TabIndex = 51
        Me.lblFechaTraslado.Text = "Fecha Ida"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.rbTrasladoALaRed)
        Me.GroupBox2.Controls.Add(Me.rbTrasladoControl)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.Location = New System.Drawing.Point(3, 203)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(1065, 64)
        Me.GroupBox2.TabIndex = 94
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Tipo de Documento"
        '
        'rbTrasladoALaRed
        '
        Me.rbTrasladoALaRed.AutoSize = True
        Me.rbTrasladoALaRed.Location = New System.Drawing.Point(9, 19)
        Me.rbTrasladoALaRed.Name = "rbTrasladoALaRed"
        Me.rbTrasladoALaRed.Size = New System.Drawing.Size(269, 17)
        Me.rbTrasladoALaRed.TabIndex = 1
        Me.rbTrasladoALaRed.TabStop = True
        Me.rbTrasladoALaRed.Tag = "1"
        Me.rbTrasladoALaRed.Text = "Formulario de Traslado a Hospital de la Red Pública"
        Me.rbTrasladoALaRed.UseVisualStyleBackColor = True
        '
        'rbTrasladoControl
        '
        Me.rbTrasladoControl.AutoSize = True
        Me.rbTrasladoControl.Location = New System.Drawing.Point(9, 42)
        Me.rbTrasladoControl.Name = "rbTrasladoControl"
        Me.rbTrasladoControl.Size = New System.Drawing.Size(320, 17)
        Me.rbTrasladoControl.TabIndex = 0
        Me.rbTrasladoControl.TabStop = True
        Me.rbTrasladoControl.Tag = "2"
        Me.rbTrasladoControl.Text = "Formulario de Traslado a Control en Hospital de la Red Pública"
        Me.rbTrasladoControl.UseVisualStyleBackColor = True
        '
        'gbFirmaConforme
        '
        Me.gbFirmaConforme.Controls.Add(Me.lblNombreRecibeConforme)
        Me.gbFirmaConforme.Controls.Add(Me.lblRutRecibeConforme)
        Me.gbFirmaConforme.Controls.Add(Me.txtNombreRecibeConforme)
        Me.gbFirmaConforme.Controls.Add(Me.txtRutRecibeConforme)
        Me.gbFirmaConforme.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbFirmaConforme.Location = New System.Drawing.Point(3, 493)
        Me.gbFirmaConforme.Name = "gbFirmaConforme"
        Me.gbFirmaConforme.Size = New System.Drawing.Size(1065, 44)
        Me.gbFirmaConforme.TabIndex = 95
        Me.gbFirmaConforme.TabStop = False
        Me.gbFirmaConforme.Text = "Recibe Conforme"
        '
        'lblNombreRecibeConforme
        '
        Me.lblNombreRecibeConforme.AutoSize = True
        Me.lblNombreRecibeConforme.ForeColor = System.Drawing.SystemColors.ButtonShadow
        Me.lblNombreRecibeConforme.Location = New System.Drawing.Point(119, 22)
        Me.lblNombreRecibeConforme.Name = "lblNombreRecibeConforme"
        Me.lblNombreRecibeConforme.Size = New System.Drawing.Size(44, 13)
        Me.lblNombreRecibeConforme.TabIndex = 83
        Me.lblNombreRecibeConforme.Text = "Nombre"
        '
        'lblRutRecibeConforme
        '
        Me.lblRutRecibeConforme.AutoSize = True
        Me.lblRutRecibeConforme.ForeColor = System.Drawing.SystemColors.ButtonShadow
        Me.lblRutRecibeConforme.Location = New System.Drawing.Point(11, 22)
        Me.lblRutRecibeConforme.Name = "lblRutRecibeConforme"
        Me.lblRutRecibeConforme.Size = New System.Drawing.Size(24, 13)
        Me.lblRutRecibeConforme.TabIndex = 82
        Me.lblRutRecibeConforme.Text = "Rut"
        '
        'txtNombreRecibeConforme
        '
        Me.txtNombreRecibeConforme.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtNombreRecibeConforme.Location = New System.Drawing.Point(115, 19)
        Me.txtNombreRecibeConforme.Name = "txtNombreRecibeConforme"
        Me.txtNombreRecibeConforme.Size = New System.Drawing.Size(943, 20)
        Me.txtNombreRecibeConforme.TabIndex = 1
        '
        'txtRutRecibeConforme
        '
        Me.txtRutRecibeConforme.Location = New System.Drawing.Point(9, 19)
        Me.txtRutRecibeConforme.Name = "txtRutRecibeConforme"
        Me.txtRutRecibeConforme.Size = New System.Drawing.Size(100, 20)
        Me.txtRutRecibeConforme.TabIndex = 0
        '
        'grpBoxBotones
        '
        Me.grpBoxBotones.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpBoxBotones.Controls.Add(Me.pib_imprimirExamenRayo)
        Me.grpBoxBotones.Controls.Add(Me.pib_grabarSolPabellon)
        Me.grpBoxBotones.Location = New System.Drawing.Point(1077, 3)
        Me.grpBoxBotones.Name = "grpBoxBotones"
        Me.grpBoxBotones.Size = New System.Drawing.Size(62, 536)
        Me.grpBoxBotones.TabIndex = 13
        Me.grpBoxBotones.TabStop = False
        '
        'pib_imprimirExamenRayo
        '
        Me.pib_imprimirExamenRayo.AccessibleDescription = "&Imprimir"
        Me.pib_imprimirExamenRayo.AccessibleName = "&Imprimir"
        Me.pib_imprimirExamenRayo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_imprimirExamenRayo.BackColor = System.Drawing.Color.Transparent
        Me.pib_imprimirExamenRayo.Image = CType(resources.GetObject("pib_imprimirExamenRayo.Image"), System.Drawing.Image)
        Me.pib_imprimirExamenRayo.Location = New System.Drawing.Point(6, 67)
        Me.pib_imprimirExamenRayo.Name = "pib_imprimirExamenRayo"
        Me.pib_imprimirExamenRayo.Size = New System.Drawing.Size(50, 50)
        Me.pib_imprimirExamenRayo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pib_imprimirExamenRayo.TabIndex = 90
        Me.pib_imprimirExamenRayo.TabStop = False
        '
        'pib_grabarSolPabellon
        '
        Me.pib_grabarSolPabellon.AccessibleDescription = "&Grabar"
        Me.pib_grabarSolPabellon.AccessibleName = "&Grabar"
        Me.pib_grabarSolPabellon.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_grabarSolPabellon.BackColor = System.Drawing.Color.Transparent
        Me.pib_grabarSolPabellon.Image = CType(resources.GetObject("pib_grabarSolPabellon.Image"), System.Drawing.Image)
        Me.pib_grabarSolPabellon.Location = New System.Drawing.Point(6, 11)
        Me.pib_grabarSolPabellon.Name = "pib_grabarSolPabellon"
        Me.pib_grabarSolPabellon.Size = New System.Drawing.Size(50, 50)
        Me.pib_grabarSolPabellon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pib_grabarSolPabellon.TabIndex = 91
        Me.pib_grabarSolPabellon.TabStop = False
        Me.pib_grabarSolPabellon.Tag = "&Grabar"
        '
        'pbDebug
        '
        Me.pbDebug.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pbDebug.Location = New System.Drawing.Point(1118, 542)
        Me.pbDebug.Name = "pbDebug"
        Me.pbDebug.Size = New System.Drawing.Size(21, 24)
        Me.pbDebug.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbDebug.TabIndex = 150
        Me.pbDebug.TabStop = False
        Me.pbDebug.Visible = False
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
        'UC_Traslado
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pbDebug)
        Me.Controls.Add(Me.grpBoxBotones)
        Me.Controls.Add(Me.tlpTrasladoPpal)
        Me.Controls.Add(Me.BindingNavigator1)
        Me.Name = "UC_Traslado"
        Me.Size = New System.Drawing.Size(1142, 567)
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNavigator1.ResumeLayout(False)
        Me.BindingNavigator1.PerformLayout()
        Me.tlpTrasladoPpal.ResumeLayout(False)
        Me.tabCtrIngresos.ResumeLayout(False)
        Me.TbpDiagPresuntivo.ResumeLayout(False)
        Me.TbpPrinSinto.ResumeLayout(False)
        Me.TbpExamenClinico.ResumeLayout(False)
        Me.TbpExamenPracticado.ResumeLayout(False)
        Me.TbpExamenPracticado.PerformLayout()
        Me.TbpTratamientos.ResumeLayout(False)
        Me.TbpTratamientos.PerformLayout()
        Me.TbpMotivoTraslado.ResumeLayout(False)
        Me.gbTrasladoControl.ResumeLayout(False)
        Me.gbTrasladoControl.PerformLayout()
        Me.grpBoxDatosPaciente.ResumeLayout(False)
        Me.grpBoxDatosPaciente.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.gbFirmaConforme.ResumeLayout(False)
        Me.gbFirmaConforme.PerformLayout()
        Me.grpBoxBotones.ResumeLayout(False)
        Me.grpBoxBotones.PerformLayout()
        CType(Me.pib_imprimirExamenRayo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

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
    Friend WithEvents tlpTrasladoPpal As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents tabCtrIngresos As System.Windows.Forms.TabControl
    Friend WithEvents TbpDiagPresuntivo As System.Windows.Forms.TabPage
    Friend WithEvents richTxtBoxDiagnosticoPresuntivo As System.Windows.Forms.RichTextBox
    Friend WithEvents TbpPrinSinto As System.Windows.Forms.TabPage
    Friend WithEvents txtPrincipalSintomatologia As System.Windows.Forms.RichTextBox
    Friend WithEvents TbpExamenClinico As System.Windows.Forms.TabPage
    Friend WithEvents txtExamenClinico As System.Windows.Forms.RichTextBox
    Friend WithEvents TbpExamenPracticado As System.Windows.Forms.TabPage
    Friend WithEvents txtExamenApoyoPracticado As System.Windows.Forms.RichTextBox
    Friend WithEvents lblExamenApoyo As System.Windows.Forms.Label
    Friend WithEvents TbpTratamientos As System.Windows.Forms.TabPage
    Friend WithEvents txtTratamientoRealizado As System.Windows.Forms.RichTextBox
    Friend WithEvents lblTratamientoRealizado As System.Windows.Forms.Label
    Friend WithEvents TbpMotivoTraslado As System.Windows.Forms.TabPage
    Friend WithEvents txtMotivoTraslado As System.Windows.Forms.RichTextBox
    Friend WithEvents gbTrasladoControl As System.Windows.Forms.GroupBox
    Friend WithEvents lblOtroControl As System.Windows.Forms.Label
    Friend WithEvents txtOtrosControles As System.Windows.Forms.TextBox
    Friend WithEvents lblTituloDiagnosticoControl As System.Windows.Forms.Label
    Friend WithEvents rtxtDiagnostico As System.Windows.Forms.RichTextBox
    Friend WithEvents cbOtrosFechas As System.Windows.Forms.CheckBox
    Friend WithEvents dtpOtrosFechas As System.Windows.Forms.DateTimePicker
    Friend WithEvents cbQuimio As System.Windows.Forms.CheckBox
    Friend WithEvents dtpQuimio As System.Windows.Forms.DateTimePicker
    Friend WithEvents cbTomaExamen As System.Windows.Forms.CheckBox
    Friend WithEvents dtpTomaExamen As System.Windows.Forms.DateTimePicker
    Friend WithEvents cbControl As System.Windows.Forms.CheckBox
    Friend WithEvents dtpControl As System.Windows.Forms.DateTimePicker
    Friend WithEvents grpBoxDatosPaciente As System.Windows.Forms.GroupBox
    Friend WithEvents lblCentroAcogida As System.Windows.Forms.Label
    Friend WithEvents txtCentroAcogida As System.Windows.Forms.TextBox
    Friend WithEvents cmbHoraVuelta As System.Windows.Forms.ComboBox
    Friend WithEvents cmbHoraIda As System.Windows.Forms.ComboBox
    Friend WithEvents dtpFechaVuelta As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents lblRutAcompanante As System.Windows.Forms.Label
    Friend WithEvents txtRutAcompanante As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents rbHospitalizado As System.Windows.Forms.RadioButton
    Friend WithEvents rbAmbulatoria As System.Windows.Forms.RadioButton
    Friend WithEvents lblHoverViaTrsalado As System.Windows.Forms.Label
    Friend WithEvents lblHoverTieneAcompaniante As System.Windows.Forms.Label
    Friend WithEvents txtMotivoViaTraslado As System.Windows.Forms.TextBox
    Friend WithEvents cmbRegion As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtRazonAcompaniante As System.Windows.Forms.TextBox
    Friend WithEvents cbAcompanante As System.Windows.Forms.CheckBox
    Friend WithEvents cbUrgente As System.Windows.Forms.CheckBox
    Friend WithEvents cmbBoxViaTraslado As System.Windows.Forms.ComboBox
    Friend WithEvents lblViaTraslado As System.Windows.Forms.Label
    Friend WithEvents cmbServicio As System.Windows.Forms.ComboBox
    Friend WithEvents lblServicioTraslado As System.Windows.Forms.Label
    Friend WithEvents cbHospital As System.Windows.Forms.ComboBox
    Friend WithEvents lblHospitalTraslado As System.Windows.Forms.Label
    Friend WithEvents dtpFechaTraslado As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblFechaTraslado As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents rbTrasladoALaRed As System.Windows.Forms.RadioButton
    Friend WithEvents rbTrasladoControl As System.Windows.Forms.RadioButton
    Friend WithEvents gbFirmaConforme As System.Windows.Forms.GroupBox
    Friend WithEvents lblNombreRecibeConforme As System.Windows.Forms.Label
    Friend WithEvents lblRutRecibeConforme As System.Windows.Forms.Label
    Friend WithEvents txtNombreRecibeConforme As System.Windows.Forms.TextBox
    Friend WithEvents txtRutRecibeConforme As System.Windows.Forms.TextBox
    Friend WithEvents grpBoxBotones As System.Windows.Forms.GroupBox
    Friend WithEvents pbDebug As System.Windows.Forms.PictureBox
    Friend WithEvents BindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents iconos As System.Windows.Forms.ImageList
    Friend WithEvents pib_imprimirExamenRayo As System.Windows.Forms.PictureBox
    Friend WithEvents pib_grabarSolPabellon As System.Windows.Forms.PictureBox

End Class
