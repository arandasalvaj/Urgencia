<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_GesCierre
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UC_GesCierre))
        Me.BindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.iconos = New System.Windows.Forms.ImageList(Me.components)
        Me.pibImprimirConsGes = New System.Windows.Forms.PictureBox()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.GroupBox46 = New System.Windows.Forms.GroupBox()
        Me.pnlGesCierre = New System.Windows.Forms.Panel()
        Me.dtpCierreGes = New System.Windows.Forms.DateTimePicker()
        Me.lblFechaPAoD = New System.Windows.Forms.Label()
        Me.txtSemCierreGes = New System.Windows.Forms.TextBox()
        Me.lblSemGest = New System.Windows.Forms.Label()
        Me.cmbCausalCierre = New System.Windows.Forms.ComboBox()
        Me.pnlGesDoc = New System.Windows.Forms.Panel()
        Me.rdbGCNo = New System.Windows.Forms.RadioButton()
        Me.rdbGCSi = New System.Windows.Forms.RadioButton()
        Me.Label87 = New System.Windows.Forms.Label()
        Me.GroupBox47 = New System.Windows.Forms.GroupBox()
        Me.lblRespCierreGes = New System.Windows.Forms.Label()
        Me.GroupBox39 = New System.Windows.Forms.GroupBox()
        Me.txtDiagGesExcep = New System.Windows.Forms.TextBox()
        Me.GroupBox38 = New System.Windows.Forms.GroupBox()
        Me.txtObservaGesExcep = New System.Windows.Forms.TextBox()
        Me.GroupBox65 = New System.Windows.Forms.GroupBox()
        Me.txtSubprobGesIPD = New System.Windows.Forms.TextBox()
        Me.Label97 = New System.Windows.Forms.Label()
        Me.cmbProblemaGesC = New System.Windows.Forms.ComboBox()
        Me.txtRutCierreGes = New System.Windows.Forms.TextBox()
        Me.Label81 = New System.Windows.Forms.Label()
        CType(Me.BindingSource1,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.pbDebug,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.BindingNavigator1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.BindingNavigator1.SuspendLayout
        CType(Me.pibImprimirConsGes,System.ComponentModel.ISupportInitialize).BeginInit
        Me.TableLayoutPanel1.SuspendLayout
        Me.GroupBox46.SuspendLayout
        Me.pnlGesCierre.SuspendLayout
        Me.pnlGesDoc.SuspendLayout
        Me.GroupBox47.SuspendLayout
        Me.GroupBox39.SuspendLayout
        Me.GroupBox38.SuspendLayout
        Me.GroupBox65.SuspendLayout
        Me.SuspendLayout
        '
        'BindingSource1
        '
        '
        'pbDebug
        '
        Me.pbDebug.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.pbDebug.Location = New System.Drawing.Point(771, 552)
        Me.pbDebug.Name = "pbDebug"
        Me.pbDebug.Size = New System.Drawing.Size(21, 24)
        Me.pbDebug.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbDebug.TabIndex = 159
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
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 551)
        Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
        Me.BindingNavigator1.Size = New System.Drawing.Size(795, 25)
        Me.BindingNavigator1.TabIndex = 158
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
        'pibImprimirConsGes
        '
        Me.pibImprimirConsGes.AccessibleDescription = "&Imprimir"
        Me.pibImprimirConsGes.AccessibleName = "&Imprimir"
        Me.pibImprimirConsGes.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.pibImprimirConsGes.BackColor = System.Drawing.Color.Transparent
        Me.pibImprimirConsGes.Image = CType(resources.GetObject("pibImprimirConsGes.Image"),System.Drawing.Image)
        Me.pibImprimirConsGes.Location = New System.Drawing.Point(742, 13)
        Me.pibImprimirConsGes.Name = "pibImprimirConsGes"
        Me.pibImprimirConsGes.Size = New System.Drawing.Size(50, 50)
        Me.pibImprimirConsGes.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pibImprimirConsGes.TabIndex = 157
        Me.pibImprimirConsGes.TabStop = false
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100!))
        Me.TableLayoutPanel1.Controls.Add(Me.GroupBox46, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.GroupBox47, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.GroupBox39, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.GroupBox38, 0, 2)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(3, 138)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 5
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 85!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(729, 410)
        Me.TableLayoutPanel1.TabIndex = 156
        '
        'GroupBox46
        '
        Me.GroupBox46.Controls.Add(Me.pnlGesCierre)
        Me.GroupBox46.Controls.Add(Me.cmbCausalCierre)
        Me.GroupBox46.Controls.Add(Me.pnlGesDoc)
        Me.GroupBox46.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox46.Location = New System.Drawing.Point(3, 60)
        Me.GroupBox46.Name = "GroupBox46"
        Me.GroupBox46.Size = New System.Drawing.Size(723, 79)
        Me.GroupBox46.TabIndex = 100
        Me.GroupBox46.TabStop = false
        Me.GroupBox46.Text = "Causa del Cierre del caso"
        '
        'pnlGesCierre
        '
        Me.pnlGesCierre.Controls.Add(Me.dtpCierreGes)
        Me.pnlGesCierre.Controls.Add(Me.lblFechaPAoD)
        Me.pnlGesCierre.Controls.Add(Me.txtSemCierreGes)
        Me.pnlGesCierre.Controls.Add(Me.lblSemGest)
        Me.pnlGesCierre.Location = New System.Drawing.Point(331, 16)
        Me.pnlGesCierre.Name = "pnlGesCierre"
        Me.pnlGesCierre.Size = New System.Drawing.Size(388, 58)
        Me.pnlGesCierre.TabIndex = 96
        Me.pnlGesCierre.Visible = false
        '
        'dtpCierreGes
        '
        Me.dtpCierreGes.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpCierreGes.Location = New System.Drawing.Point(149, 7)
        Me.dtpCierreGes.Name = "dtpCierreGes"
        Me.dtpCierreGes.Size = New System.Drawing.Size(90, 20)
        Me.dtpCierreGes.TabIndex = 19
        '
        'lblFechaPAoD
        '
        Me.lblFechaPAoD.AutoSize = true
        Me.lblFechaPAoD.Location = New System.Drawing.Point(19, 11)
        Me.lblFechaPAoD.Name = "lblFechaPAoD"
        Me.lblFechaPAoD.Size = New System.Drawing.Size(126, 13)
        Me.lblFechaPAoD.TabIndex = 18
        Me.lblFechaPAoD.Text = "Fecha del parto o aborto:"
        '
        'txtSemCierreGes
        '
        Me.txtSemCierreGes.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtSemCierreGes.Location = New System.Drawing.Point(149, 32)
        Me.txtSemCierreGes.MaxLength = 3
        Me.txtSemCierreGes.Name = "txtSemCierreGes"
        Me.txtSemCierreGes.Size = New System.Drawing.Size(90, 20)
        Me.txtSemCierreGes.TabIndex = 17
        '
        'lblSemGest
        '
        Me.lblSemGest.AutoSize = true
        Me.lblSemGest.Location = New System.Drawing.Point(19, 35)
        Me.lblSemGest.Name = "lblSemGest"
        Me.lblSemGest.Size = New System.Drawing.Size(117, 13)
        Me.lblSemGest.TabIndex = 16
        Me.lblSemGest.Text = "Semanas de Gestación"
        '
        'cmbCausalCierre
        '
        Me.cmbCausalCierre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCausalCierre.FormattingEnabled = true
        Me.cmbCausalCierre.Location = New System.Drawing.Point(6, 19)
        Me.cmbCausalCierre.Name = "cmbCausalCierre"
        Me.cmbCausalCierre.Size = New System.Drawing.Size(310, 21)
        Me.cmbCausalCierre.TabIndex = 0
        '
        'pnlGesDoc
        '
        Me.pnlGesDoc.Controls.Add(Me.rdbGCNo)
        Me.pnlGesDoc.Controls.Add(Me.rdbGCSi)
        Me.pnlGesDoc.Controls.Add(Me.Label87)
        Me.pnlGesDoc.Location = New System.Drawing.Point(331, 16)
        Me.pnlGesDoc.Name = "pnlGesDoc"
        Me.pnlGesDoc.Size = New System.Drawing.Size(389, 58)
        Me.pnlGesDoc.TabIndex = 4
        Me.pnlGesDoc.Visible = false
        '
        'rdbGCNo
        '
        Me.rdbGCNo.AutoSize = true
        Me.rdbGCNo.Location = New System.Drawing.Point(205, 28)
        Me.rdbGCNo.Name = "rdbGCNo"
        Me.rdbGCNo.Size = New System.Drawing.Size(41, 17)
        Me.rdbGCNo.TabIndex = 18
        Me.rdbGCNo.TabStop = true
        Me.rdbGCNo.Text = "NO"
        Me.rdbGCNo.UseVisualStyleBackColor = true
        '
        'rdbGCSi
        '
        Me.rdbGCSi.AutoSize = true
        Me.rdbGCSi.Location = New System.Drawing.Point(144, 29)
        Me.rdbGCSi.Name = "rdbGCSi"
        Me.rdbGCSi.Size = New System.Drawing.Size(35, 17)
        Me.rdbGCSi.TabIndex = 17
        Me.rdbGCSi.TabStop = true
        Me.rdbGCSi.Text = "SI"
        Me.rdbGCSi.UseVisualStyleBackColor = true
        '
        'Label87
        '
        Me.Label87.AutoSize = true
        Me.Label87.Location = New System.Drawing.Point(6, 10)
        Me.Label87.Name = "Label87"
        Me.Label87.Size = New System.Drawing.Size(129, 13)
        Me.Label87.TabIndex = 16
        Me.Label87.Text = "Acompañada documento:"
        '
        'GroupBox47
        '
        Me.GroupBox47.Controls.Add(Me.lblRespCierreGes)
        Me.GroupBox47.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox47.Location = New System.Drawing.Point(3, 202)
        Me.GroupBox47.Name = "GroupBox47"
        Me.GroupBox47.Size = New System.Drawing.Size(723, 54)
        Me.GroupBox47.TabIndex = 110
        Me.GroupBox47.TabStop = false
        Me.GroupBox47.Text = "Responsable del Cierre Caso GES"
        '
        'lblRespCierreGes
        '
        Me.lblRespCierreGes.AutoSize = true
        Me.lblRespCierreGes.Location = New System.Drawing.Point(9, 26)
        Me.lblRespCierreGes.Name = "lblRespCierreGes"
        Me.lblRespCierreGes.Size = New System.Drawing.Size(67, 13)
        Me.lblRespCierreGes.TabIndex = 0
        Me.lblRespCierreGes.Text = "12345678-9 "
        '
        'GroupBox39
        '
        Me.GroupBox39.Controls.Add(Me.txtDiagGesExcep)
        Me.GroupBox39.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox39.Location = New System.Drawing.Point(3, 3)
        Me.GroupBox39.Name = "GroupBox39"
        Me.GroupBox39.Size = New System.Drawing.Size(723, 51)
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
        Me.txtDiagGesExcep.Size = New System.Drawing.Size(717, 32)
        Me.txtDiagGesExcep.TabIndex = 0
        '
        'GroupBox38
        '
        Me.GroupBox38.Controls.Add(Me.txtObservaGesExcep)
        Me.GroupBox38.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox38.Location = New System.Drawing.Point(3, 145)
        Me.GroupBox38.Name = "GroupBox38"
        Me.GroupBox38.Size = New System.Drawing.Size(723, 51)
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
        Me.txtObservaGesExcep.Size = New System.Drawing.Size(717, 32)
        Me.txtObservaGesExcep.TabIndex = 0
        '
        'GroupBox65
        '
        Me.GroupBox65.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox65.Controls.Add(Me.txtSubprobGesIPD)
        Me.GroupBox65.Controls.Add(Me.Label97)
        Me.GroupBox65.Controls.Add(Me.cmbProblemaGesC)
        Me.GroupBox65.Location = New System.Drawing.Point(3, 36)
        Me.GroupBox65.Name = "GroupBox65"
        Me.GroupBox65.Size = New System.Drawing.Size(729, 96)
        Me.GroupBox65.TabIndex = 155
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
        Me.txtSubprobGesIPD.Size = New System.Drawing.Size(716, 20)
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
        Me.cmbProblemaGesC.Size = New System.Drawing.Size(716, 21)
        Me.cmbProblemaGesC.TabIndex = 65
        '
        'txtRutCierreGes
        '
        Me.txtRutCierreGes.Location = New System.Drawing.Point(288, 10)
        Me.txtRutCierreGes.MaxLength = 10
        Me.txtRutCierreGes.Name = "txtRutCierreGes"
        Me.txtRutCierreGes.Size = New System.Drawing.Size(103, 20)
        Me.txtRutCierreGes.TabIndex = 68
        '
        'Label81
        '
        Me.Label81.AutoSize = true
        Me.Label81.Location = New System.Drawing.Point(3, 13)
        Me.Label81.Name = "Label81"
        Me.Label81.Size = New System.Drawing.Size(272, 13)
        Me.Label81.TabIndex = 69
        Me.Label81.Text = "Si es recien nacido, RUT de padre o madre beneficiario:"
        '
        'UC_GesCierre
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.txtRutCierreGes)
        Me.Controls.Add(Me.pbDebug)
        Me.Controls.Add(Me.Label81)
        Me.Controls.Add(Me.BindingNavigator1)
        Me.Controls.Add(Me.pibImprimirConsGes)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.GroupBox65)
        Me.Name = "UC_GesCierre"
        Me.Size = New System.Drawing.Size(795, 576)
        CType(Me.BindingSource1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.pbDebug,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.BindingNavigator1,System.ComponentModel.ISupportInitialize).EndInit
        Me.BindingNavigator1.ResumeLayout(false)
        Me.BindingNavigator1.PerformLayout
        CType(Me.pibImprimirConsGes,System.ComponentModel.ISupportInitialize).EndInit
        Me.TableLayoutPanel1.ResumeLayout(false)
        Me.GroupBox46.ResumeLayout(false)
        Me.pnlGesCierre.ResumeLayout(false)
        Me.pnlGesCierre.PerformLayout
        Me.pnlGesDoc.ResumeLayout(false)
        Me.pnlGesDoc.PerformLayout
        Me.GroupBox47.ResumeLayout(false)
        Me.GroupBox47.PerformLayout
        Me.GroupBox39.ResumeLayout(false)
        Me.GroupBox39.PerformLayout
        Me.GroupBox38.ResumeLayout(false)
        Me.GroupBox38.PerformLayout
        Me.GroupBox65.ResumeLayout(false)
        Me.GroupBox65.PerformLayout
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub
    Friend WithEvents BindingSource1 As System.Windows.Forms.BindingSource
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
    Friend WithEvents iconos As System.Windows.Forms.ImageList
    Friend WithEvents pibImprimirConsGes As System.Windows.Forms.PictureBox
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents GroupBox39 As System.Windows.Forms.GroupBox
    Friend WithEvents txtDiagGesExcep As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox38 As System.Windows.Forms.GroupBox
    Friend WithEvents txtObservaGesExcep As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox65 As System.Windows.Forms.GroupBox
    Friend WithEvents txtSubprobGesIPD As System.Windows.Forms.TextBox
    Friend WithEvents Label97 As System.Windows.Forms.Label
    Friend WithEvents cmbProblemaGesC As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox47 As System.Windows.Forms.GroupBox
    Friend WithEvents lblRespCierreGes As System.Windows.Forms.Label
    Friend WithEvents GroupBox46 As System.Windows.Forms.GroupBox
    Friend WithEvents pnlGesCierre As System.Windows.Forms.Panel
    Friend WithEvents dtpCierreGes As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblFechaPAoD As System.Windows.Forms.Label
    Friend WithEvents txtSemCierreGes As System.Windows.Forms.TextBox
    Friend WithEvents lblSemGest As System.Windows.Forms.Label
    Friend WithEvents cmbCausalCierre As System.Windows.Forms.ComboBox
    Friend WithEvents pnlGesDoc As System.Windows.Forms.Panel
    Friend WithEvents rdbGCNo As System.Windows.Forms.RadioButton
    Friend WithEvents rdbGCSi As System.Windows.Forms.RadioButton
    Friend WithEvents Label87 As System.Windows.Forms.Label
    Friend WithEvents txtRutCierreGes As System.Windows.Forms.TextBox
    Friend WithEvents Label81 As System.Windows.Forms.Label

End Class
