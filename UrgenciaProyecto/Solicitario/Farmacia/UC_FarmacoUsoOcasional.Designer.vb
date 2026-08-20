<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_FarmacoUsoOcasional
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UC_FarmacoUsoOcasional))
        Me.lblIde = New System.Windows.Forms.Label
        Me.lblFecha = New System.Windows.Forms.Label
        Me.lblNombreMedico = New System.Windows.Forms.Label
        Me.lblTituloMedico = New System.Windows.Forms.Label
        Me.lblTituloFecha = New System.Windows.Forms.Label
        Me.lbTitulolIde = New System.Windows.Forms.Label
        Me.lblTitulo = New System.Windows.Forms.Label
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
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel
        Me.gbNombre = New System.Windows.Forms.GroupBox
        Me.txtNombre = New System.Windows.Forms.TextBox
        Me.gbFormaFarmaceutica = New System.Windows.Forms.GroupBox
        Me.txtFormaFarmaceutica = New System.Windows.Forms.TextBox
        Me.gbPresentacion = New System.Windows.Forms.GroupBox
        Me.txtPresentacion = New System.Windows.Forms.TextBox
        Me.gbDosis = New System.Windows.Forms.GroupBox
        Me.lblCostoTotalTratamientoValue = New System.Windows.Forms.Label
        Me.lblDosisTotalValue = New System.Windows.Forms.Label
        Me.lblDosisTotal = New System.Windows.Forms.Label
        Me.lblCostoTotalTratamiento = New System.Windows.Forms.Label
        Me.nudCostoUnitario = New System.Windows.Forms.NumericUpDown
        Me.nudDias = New System.Windows.Forms.NumericUpDown
        Me.nudDosis = New System.Windows.Forms.NumericUpDown
        Me.lblCostoUnitario = New System.Windows.Forms.Label
        Me.lblDias = New System.Windows.Forms.Label
        Me.lblDosis = New System.Windows.Forms.Label
        Me.pnlBotonera = New System.Windows.Forms.Panel
        Me.btnImprimir = New System.Windows.Forms.PictureBox
        Me.pib_grabarSolPabellon = New System.Windows.Forms.PictureBox
        Me.BindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.iconos = New System.Windows.Forms.ImageList(Me.components)
        Me.pbDebug = New System.Windows.Forms.PictureBox
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNavigator1.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.gbNombre.SuspendLayout()
        Me.gbFormaFarmaceutica.SuspendLayout()
        Me.gbPresentacion.SuspendLayout()
        Me.gbDosis.SuspendLayout()
        CType(Me.nudCostoUnitario, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudDias, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudDosis, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBotonera.SuspendLayout()
        CType(Me.btnImprimir, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblIde
        '
        Me.lblIde.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblIde.AutoSize = True
        Me.lblIde.Location = New System.Drawing.Point(927, 26)
        Me.lblIde.Name = "lblIde"
        Me.lblIde.Size = New System.Drawing.Size(32, 13)
        Me.lblIde.TabIndex = 133
        Me.lblIde.Text = "lblIde"
        '
        'lblFecha
        '
        Me.lblFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Location = New System.Drawing.Point(741, 26)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(47, 13)
        Me.lblFecha.TabIndex = 132
        Me.lblFecha.Text = "lblFecha"
        '
        'lblNombreMedico
        '
        Me.lblNombreMedico.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNombreMedico.AutoSize = True
        Me.lblNombreMedico.Location = New System.Drawing.Point(741, 6)
        Me.lblNombreMedico.Name = "lblNombreMedico"
        Me.lblNombreMedico.Size = New System.Drawing.Size(52, 13)
        Me.lblNombreMedico.TabIndex = 131
        Me.lblNombreMedico.Text = "lblMedico"
        '
        'lblTituloMedico
        '
        Me.lblTituloMedico.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTituloMedico.AutoSize = True
        Me.lblTituloMedico.Location = New System.Drawing.Point(690, 6)
        Me.lblTituloMedico.Name = "lblTituloMedico"
        Me.lblTituloMedico.Size = New System.Drawing.Size(45, 13)
        Me.lblTituloMedico.TabIndex = 130
        Me.lblTituloMedico.Text = "Medico:"
        '
        'lblTituloFecha
        '
        Me.lblTituloFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTituloFecha.AutoSize = True
        Me.lblTituloFecha.Location = New System.Drawing.Point(690, 26)
        Me.lblTituloFecha.Name = "lblTituloFecha"
        Me.lblTituloFecha.Size = New System.Drawing.Size(40, 13)
        Me.lblTituloFecha.TabIndex = 129
        Me.lblTituloFecha.Text = "Fecha:"
        '
        'lbTitulolIde
        '
        Me.lbTitulolIde.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbTitulolIde.AutoSize = True
        Me.lbTitulolIde.Location = New System.Drawing.Point(853, 26)
        Me.lbTitulolIde.Name = "lbTitulolIde"
        Me.lbTitulolIde.Size = New System.Drawing.Size(68, 13)
        Me.lbTitulolIde.TabIndex = 128
        Me.lbTitulolIde.Text = "Identificador:"
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitulo.Location = New System.Drawing.Point(4, 6)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(518, 25)
        Me.lblTitulo.TabIndex = 127
        Me.lblTitulo.Text = "SOLICITUD DE FARMACO DE USO OCASIONAL"
        '
        'BindingNavigator1
        '
        Me.BindingNavigator1.AddNewItem = Nothing
        Me.BindingNavigator1.CountItem = Me.BindingNavigatorCountItem
        Me.BindingNavigator1.DeleteItem = Nothing
        Me.BindingNavigator1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BindingNavigator1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2})
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 541)
        Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
        Me.BindingNavigator1.Size = New System.Drawing.Size(1000, 25)
        Me.BindingNavigator1.TabIndex = 126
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
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.ColumnCount = 3
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.gbNombre, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.gbFormaFarmaceutica, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.gbPresentacion, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.gbDosis, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.pnlBotonera, 2, 0)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(3, 42)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 3
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(997, 490)
        Me.TableLayoutPanel1.TabIndex = 125
        '
        'gbNombre
        '
        Me.gbNombre.Controls.Add(Me.txtNombre)
        Me.gbNombre.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbNombre.Location = New System.Drawing.Point(3, 3)
        Me.gbNombre.Name = "gbNombre"
        Me.gbNombre.Size = New System.Drawing.Size(731, 157)
        Me.gbNombre.TabIndex = 0
        Me.gbNombre.TabStop = False
        Me.gbNombre.Text = "Nombre del Fármaco"
        '
        'txtNombre
        '
        Me.txtNombre.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtNombre.Location = New System.Drawing.Point(3, 16)
        Me.txtNombre.Multiline = True
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.Size = New System.Drawing.Size(725, 138)
        Me.txtNombre.TabIndex = 0
        '
        'gbFormaFarmaceutica
        '
        Me.gbFormaFarmaceutica.Controls.Add(Me.txtFormaFarmaceutica)
        Me.gbFormaFarmaceutica.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbFormaFarmaceutica.Location = New System.Drawing.Point(3, 166)
        Me.gbFormaFarmaceutica.Name = "gbFormaFarmaceutica"
        Me.gbFormaFarmaceutica.Size = New System.Drawing.Size(731, 157)
        Me.gbFormaFarmaceutica.TabIndex = 1
        Me.gbFormaFarmaceutica.TabStop = False
        Me.gbFormaFarmaceutica.Text = "Forma Farmacéutica"
        '
        'txtFormaFarmaceutica
        '
        Me.txtFormaFarmaceutica.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtFormaFarmaceutica.Location = New System.Drawing.Point(3, 16)
        Me.txtFormaFarmaceutica.Multiline = True
        Me.txtFormaFarmaceutica.Name = "txtFormaFarmaceutica"
        Me.txtFormaFarmaceutica.Size = New System.Drawing.Size(725, 138)
        Me.txtFormaFarmaceutica.TabIndex = 1
        '
        'gbPresentacion
        '
        Me.gbPresentacion.Controls.Add(Me.txtPresentacion)
        Me.gbPresentacion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbPresentacion.Location = New System.Drawing.Point(3, 329)
        Me.gbPresentacion.Name = "gbPresentacion"
        Me.gbPresentacion.Size = New System.Drawing.Size(731, 158)
        Me.gbPresentacion.TabIndex = 2
        Me.gbPresentacion.TabStop = False
        Me.gbPresentacion.Text = "Presentación"
        '
        'txtPresentacion
        '
        Me.txtPresentacion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtPresentacion.Location = New System.Drawing.Point(3, 16)
        Me.txtPresentacion.Multiline = True
        Me.txtPresentacion.Name = "txtPresentacion"
        Me.txtPresentacion.Size = New System.Drawing.Size(725, 139)
        Me.txtPresentacion.TabIndex = 2
        '
        'gbDosis
        '
        Me.gbDosis.Controls.Add(Me.lblCostoTotalTratamientoValue)
        Me.gbDosis.Controls.Add(Me.lblDosisTotalValue)
        Me.gbDosis.Controls.Add(Me.lblDosisTotal)
        Me.gbDosis.Controls.Add(Me.lblCostoTotalTratamiento)
        Me.gbDosis.Controls.Add(Me.nudCostoUnitario)
        Me.gbDosis.Controls.Add(Me.nudDias)
        Me.gbDosis.Controls.Add(Me.nudDosis)
        Me.gbDosis.Controls.Add(Me.lblCostoUnitario)
        Me.gbDosis.Controls.Add(Me.lblDias)
        Me.gbDosis.Controls.Add(Me.lblDosis)
        Me.gbDosis.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbDosis.Location = New System.Drawing.Point(740, 3)
        Me.gbDosis.Name = "gbDosis"
        Me.TableLayoutPanel1.SetRowSpan(Me.gbDosis, 3)
        Me.gbDosis.Size = New System.Drawing.Size(194, 484)
        Me.gbDosis.TabIndex = 3
        Me.gbDosis.TabStop = False
        Me.gbDosis.Text = "Dosis"
        '
        'lblCostoTotalTratamientoValue
        '
        Me.lblCostoTotalTratamientoValue.AutoSize = True
        Me.lblCostoTotalTratamientoValue.Location = New System.Drawing.Point(126, 118)
        Me.lblCostoTotalTratamientoValue.Name = "lblCostoTotalTratamientoValue"
        Me.lblCostoTotalTratamientoValue.Size = New System.Drawing.Size(10, 13)
        Me.lblCostoTotalTratamientoValue.TabIndex = 9
        Me.lblCostoTotalTratamientoValue.Text = "-"
        '
        'lblDosisTotalValue
        '
        Me.lblDosisTotalValue.AutoSize = True
        Me.lblDosisTotalValue.Location = New System.Drawing.Point(126, 96)
        Me.lblDosisTotalValue.Name = "lblDosisTotalValue"
        Me.lblDosisTotalValue.Size = New System.Drawing.Size(10, 13)
        Me.lblDosisTotalValue.TabIndex = 8
        Me.lblDosisTotalValue.Text = "-"
        '
        'lblDosisTotal
        '
        Me.lblDosisTotal.AutoSize = True
        Me.lblDosisTotal.Location = New System.Drawing.Point(6, 96)
        Me.lblDosisTotal.Name = "lblDosisTotal"
        Me.lblDosisTotal.Size = New System.Drawing.Size(60, 13)
        Me.lblDosisTotal.TabIndex = 7
        Me.lblDosisTotal.Text = "Dosis Total"
        '
        'lblCostoTotalTratamiento
        '
        Me.lblCostoTotalTratamiento.AutoSize = True
        Me.lblCostoTotalTratamiento.Location = New System.Drawing.Point(6, 118)
        Me.lblCostoTotalTratamiento.Name = "lblCostoTotalTratamiento"
        Me.lblCostoTotalTratamiento.Size = New System.Drawing.Size(120, 13)
        Me.lblCostoTotalTratamiento.TabIndex = 6
        Me.lblCostoTotalTratamiento.Text = "Costo Total Tratamiento"
        '
        'nudCostoUnitario
        '
        Me.nudCostoUnitario.Location = New System.Drawing.Point(116, 64)
        Me.nudCostoUnitario.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.nudCostoUnitario.Name = "nudCostoUnitario"
        Me.nudCostoUnitario.Size = New System.Drawing.Size(78, 20)
        Me.nudCostoUnitario.TabIndex = 5
        Me.nudCostoUnitario.ThousandsSeparator = True
        '
        'nudDias
        '
        Me.nudDias.Location = New System.Drawing.Point(116, 38)
        Me.nudDias.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.nudDias.Name = "nudDias"
        Me.nudDias.Size = New System.Drawing.Size(78, 20)
        Me.nudDias.TabIndex = 4
        Me.nudDias.ThousandsSeparator = True
        '
        'nudDosis
        '
        Me.nudDosis.Location = New System.Drawing.Point(116, 12)
        Me.nudDosis.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.nudDosis.Name = "nudDosis"
        Me.nudDosis.Size = New System.Drawing.Size(78, 20)
        Me.nudDosis.TabIndex = 3
        Me.nudDosis.ThousandsSeparator = True
        '
        'lblCostoUnitario
        '
        Me.lblCostoUnitario.AutoSize = True
        Me.lblCostoUnitario.Location = New System.Drawing.Point(6, 66)
        Me.lblCostoUnitario.Name = "lblCostoUnitario"
        Me.lblCostoUnitario.Size = New System.Drawing.Size(73, 13)
        Me.lblCostoUnitario.TabIndex = 2
        Me.lblCostoUnitario.Text = "Costo Unitario"
        '
        'lblDias
        '
        Me.lblDias.AutoSize = True
        Me.lblDias.Location = New System.Drawing.Point(7, 40)
        Me.lblDias.Name = "lblDias"
        Me.lblDias.Size = New System.Drawing.Size(30, 13)
        Me.lblDias.TabIndex = 1
        Me.lblDias.Text = "Días"
        '
        'lblDosis
        '
        Me.lblDosis.AutoSize = True
        Me.lblDosis.Location = New System.Drawing.Point(7, 14)
        Me.lblDosis.Name = "lblDosis"
        Me.lblDosis.Size = New System.Drawing.Size(61, 13)
        Me.lblDosis.TabIndex = 0
        Me.lblDosis.Text = "Dosis diaria"
        '
        'pnlBotonera
        '
        Me.pnlBotonera.Controls.Add(Me.btnImprimir)
        Me.pnlBotonera.Controls.Add(Me.pib_grabarSolPabellon)
        Me.pnlBotonera.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBotonera.Location = New System.Drawing.Point(940, 3)
        Me.pnlBotonera.Name = "pnlBotonera"
        Me.TableLayoutPanel1.SetRowSpan(Me.pnlBotonera, 3)
        Me.pnlBotonera.Size = New System.Drawing.Size(54, 484)
        Me.pnlBotonera.TabIndex = 4
        '
        'btnImprimir
        '
        Me.btnImprimir.AccessibleDescription = "&Imprimir"
        Me.btnImprimir.AccessibleName = "&Imprimir"
        Me.btnImprimir.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnImprimir.BackColor = System.Drawing.Color.Transparent
        Me.btnImprimir.Image = CType(resources.GetObject("btnImprimir.Image"), System.Drawing.Image)
        Me.btnImprimir.Location = New System.Drawing.Point(3, 59)
        Me.btnImprimir.Name = "btnImprimir"
        Me.btnImprimir.Size = New System.Drawing.Size(50, 50)
        Me.btnImprimir.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.btnImprimir.TabIndex = 90
        Me.btnImprimir.TabStop = False
        '
        'pib_grabarSolPabellon
        '
        Me.pib_grabarSolPabellon.AccessibleDescription = "&Grabar"
        Me.pib_grabarSolPabellon.AccessibleName = "&Grabar"
        Me.pib_grabarSolPabellon.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pib_grabarSolPabellon.BackColor = System.Drawing.Color.Transparent
        Me.pib_grabarSolPabellon.Image = CType(resources.GetObject("pib_grabarSolPabellon.Image"), System.Drawing.Image)
        Me.pib_grabarSolPabellon.Location = New System.Drawing.Point(3, 3)
        Me.pib_grabarSolPabellon.Name = "pib_grabarSolPabellon"
        Me.pib_grabarSolPabellon.Size = New System.Drawing.Size(50, 50)
        Me.pib_grabarSolPabellon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pib_grabarSolPabellon.TabIndex = 91
        Me.pib_grabarSolPabellon.TabStop = False
        Me.pib_grabarSolPabellon.Tag = "&Grabar"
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
        'pbDebug
        '
        Me.pbDebug.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pbDebug.Location = New System.Drawing.Point(976, 541)
        Me.pbDebug.Name = "pbDebug"
        Me.pbDebug.Size = New System.Drawing.Size(21, 24)
        Me.pbDebug.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbDebug.TabIndex = 150
        Me.pbDebug.TabStop = False
        Me.pbDebug.Visible = False
        '
        'UC_FarmacoUsoOcasional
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
        Me.Controls.Add(Me.lblTitulo)
        Me.Controls.Add(Me.BindingNavigator1)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Name = "UC_FarmacoUsoOcasional"
        Me.Size = New System.Drawing.Size(1000, 566)
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNavigator1.ResumeLayout(False)
        Me.BindingNavigator1.PerformLayout()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.gbNombre.ResumeLayout(False)
        Me.gbNombre.PerformLayout()
        Me.gbFormaFarmaceutica.ResumeLayout(False)
        Me.gbFormaFarmaceutica.PerformLayout()
        Me.gbPresentacion.ResumeLayout(False)
        Me.gbPresentacion.PerformLayout()
        Me.gbDosis.ResumeLayout(False)
        Me.gbDosis.PerformLayout()
        CType(Me.nudCostoUnitario, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudDias, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudDosis, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBotonera.ResumeLayout(False)
        Me.pnlBotonera.PerformLayout()
        CType(Me.btnImprimir, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pib_grabarSolPabellon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblIde As System.Windows.Forms.Label
    Friend WithEvents lblFecha As System.Windows.Forms.Label
    Friend WithEvents lblNombreMedico As System.Windows.Forms.Label
    Friend WithEvents lblTituloMedico As System.Windows.Forms.Label
    Friend WithEvents lblTituloFecha As System.Windows.Forms.Label
    Friend WithEvents lbTitulolIde As System.Windows.Forms.Label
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
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents gbNombre As System.Windows.Forms.GroupBox
    Friend WithEvents txtNombre As System.Windows.Forms.TextBox
    Friend WithEvents gbFormaFarmaceutica As System.Windows.Forms.GroupBox
    Friend WithEvents txtFormaFarmaceutica As System.Windows.Forms.TextBox
    Friend WithEvents gbPresentacion As System.Windows.Forms.GroupBox
    Friend WithEvents txtPresentacion As System.Windows.Forms.TextBox
    Friend WithEvents gbDosis As System.Windows.Forms.GroupBox
    Friend WithEvents lblCostoTotalTratamientoValue As System.Windows.Forms.Label
    Friend WithEvents lblDosisTotalValue As System.Windows.Forms.Label
    Friend WithEvents lblDosisTotal As System.Windows.Forms.Label
    Friend WithEvents lblCostoTotalTratamiento As System.Windows.Forms.Label
    Friend WithEvents nudCostoUnitario As System.Windows.Forms.NumericUpDown
    Friend WithEvents nudDias As System.Windows.Forms.NumericUpDown
    Friend WithEvents nudDosis As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblCostoUnitario As System.Windows.Forms.Label
    Friend WithEvents lblDias As System.Windows.Forms.Label
    Friend WithEvents lblDosis As System.Windows.Forms.Label
    Friend WithEvents pnlBotonera As System.Windows.Forms.Panel
    Friend WithEvents btnImprimir As System.Windows.Forms.PictureBox
    Friend WithEvents pib_grabarSolPabellon As System.Windows.Forms.PictureBox
    Friend WithEvents BindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents iconos As System.Windows.Forms.ImageList
    Friend WithEvents pbDebug As System.Windows.Forms.PictureBox

End Class
