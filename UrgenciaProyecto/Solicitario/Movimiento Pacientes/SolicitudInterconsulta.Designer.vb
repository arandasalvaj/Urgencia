<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SolicitudInterconsulta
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SolicitudInterconsulta))
        Me.grpBoxPrincipal = New System.Windows.Forms.GroupBox()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.grpBoxExamenesRealizados = New System.Windows.Forms.GroupBox()
        Me.richTxtBoxExamenesRealizados = New System.Windows.Forms.RichTextBox()
        Me.grpBoxDerivacion = New System.Windows.Forms.GroupBox()
        Me.cmbRegion = New System.Windows.Forms.ComboBox()
        Me.lblRegion = New System.Windows.Forms.Label()
        Me.cmbBoxEspecialidad = New System.Windows.Forms.ComboBox()
        Me.cmbBoxEstablecimiento = New System.Windows.Forms.ComboBox()
        Me.lblEspecialidad = New System.Windows.Forms.Label()
        Me.lblEstablecimiento = New System.Windows.Forms.Label()
        Me.grpBoxMotivoDerivacion = New System.Windows.Forms.GroupBox()
        Me.txtBoxMotivoDerivacionOtro = New System.Windows.Forms.TextBox()
        Me.radioBtnOtro = New System.Windows.Forms.RadioButton()
        Me.radioBtnSeguimiento = New System.Windows.Forms.RadioButton()
        Me.radioBtnRealizarTratamiento = New System.Windows.Forms.RadioButton()
        Me.radioBtnConfirmacionDiagnostica = New System.Windows.Forms.RadioButton()
        Me.grpBoxFundamentoDiagnostico = New System.Windows.Forms.GroupBox()
        Me.richTxtBoxFundamentoDiagnostico = New System.Windows.Forms.RichTextBox()
        Me.grpBoxBotones = New System.Windows.Forms.GroupBox()
        Me.pib_grabarSolPabellon = New System.Windows.Forms.PictureBox()
        Me.pib_imprimirComprobanteExLabor = New System.Windows.Forms.PictureBox()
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
        Me.pbDebug = New System.Windows.Forms.PictureBox()
        Me.iconos = New System.Windows.Forms.ImageList(Me.components)
        Me.gbDiagnostico = New System.Windows.Forms.GroupBox()
        Me.txtDiagnostico = New System.Windows.Forms.RichTextBox()
        Me.gbProblemaGes = New System.Windows.Forms.GroupBox()
        Me.cmbProblemaGesC = New System.Windows.Forms.ComboBox()
        Me.grpBoxPrincipal.SuspendLayout
        Me.TableLayoutPanel1.SuspendLayout
        Me.grpBoxExamenesRealizados.SuspendLayout
        Me.grpBoxDerivacion.SuspendLayout
        Me.grpBoxMotivoDerivacion.SuspendLayout
        Me.grpBoxFundamentoDiagnostico.SuspendLayout
        Me.grpBoxBotones.SuspendLayout
        CType(Me.pib_grabarSolPabellon,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.pib_imprimirComprobanteExLabor,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.BindingSource1,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.BindingNavigator1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.BindingNavigator1.SuspendLayout
        CType(Me.pbDebug,System.ComponentModel.ISupportInitialize).BeginInit
        Me.gbDiagnostico.SuspendLayout
        Me.gbProblemaGes.SuspendLayout
        Me.SuspendLayout
        '
        'grpBoxPrincipal
        '
        Me.grpBoxPrincipal.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grpBoxPrincipal.Controls.Add(Me.TableLayoutPanel1)
        Me.grpBoxPrincipal.Location = New System.Drawing.Point(3, 3)
        Me.grpBoxPrincipal.Name = "grpBoxPrincipal"
        Me.grpBoxPrincipal.Size = New System.Drawing.Size(845, 534)
        Me.grpBoxPrincipal.TabIndex = 0
        Me.grpBoxPrincipal.TabStop = false
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel1.Controls.Add(Me.gbProblemaGes, 0, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.gbDiagnostico, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.grpBoxExamenesRealizados, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.grpBoxDerivacion, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.grpBoxMotivoDerivacion, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.grpBoxFundamentoDiagnostico, 0, 2)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(3, 16)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 6
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 105!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(839, 515)
        Me.TableLayoutPanel1.TabIndex = 89
        '
        'grpBoxExamenesRealizados
        '
        Me.TableLayoutPanel1.SetColumnSpan(Me.grpBoxExamenesRealizados, 2)
        Me.grpBoxExamenesRealizados.Controls.Add(Me.richTxtBoxExamenesRealizados)
        Me.grpBoxExamenesRealizados.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpBoxExamenesRealizados.ForeColor = System.Drawing.Color.Maroon
        Me.grpBoxExamenesRealizados.Location = New System.Drawing.Point(3, 374)
        Me.grpBoxExamenesRealizados.Name = "grpBoxExamenesRealizados"
        Me.grpBoxExamenesRealizados.Size = New System.Drawing.Size(833, 85)
        Me.grpBoxExamenesRealizados.TabIndex = 3
        Me.grpBoxExamenesRealizados.TabStop = false
        Me.grpBoxExamenesRealizados.Text = "EXAMENES REALIZADOS"
        '
        'richTxtBoxExamenesRealizados
        '
        Me.richTxtBoxExamenesRealizados.Dock = System.Windows.Forms.DockStyle.Fill
        Me.richTxtBoxExamenesRealizados.Location = New System.Drawing.Point(3, 16)
        Me.richTxtBoxExamenesRealizados.Name = "richTxtBoxExamenesRealizados"
        Me.richTxtBoxExamenesRealizados.Size = New System.Drawing.Size(827, 66)
        Me.richTxtBoxExamenesRealizados.TabIndex = 0
        Me.richTxtBoxExamenesRealizados.Text = ""
        '
        'grpBoxDerivacion
        '
        Me.TableLayoutPanel1.SetColumnSpan(Me.grpBoxDerivacion, 2)
        Me.grpBoxDerivacion.Controls.Add(Me.cmbRegion)
        Me.grpBoxDerivacion.Controls.Add(Me.lblRegion)
        Me.grpBoxDerivacion.Controls.Add(Me.cmbBoxEspecialidad)
        Me.grpBoxDerivacion.Controls.Add(Me.cmbBoxEstablecimiento)
        Me.grpBoxDerivacion.Controls.Add(Me.lblEspecialidad)
        Me.grpBoxDerivacion.Controls.Add(Me.lblEstablecimiento)
        Me.grpBoxDerivacion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpBoxDerivacion.ForeColor = System.Drawing.Color.Maroon
        Me.grpBoxDerivacion.Location = New System.Drawing.Point(3, 3)
        Me.grpBoxDerivacion.Name = "grpBoxDerivacion"
        Me.grpBoxDerivacion.Size = New System.Drawing.Size(833, 99)
        Me.grpBoxDerivacion.TabIndex = 0
        Me.grpBoxDerivacion.TabStop = false
        Me.grpBoxDerivacion.Text = "SE DERIVA PARA ATENCIÓN EN"
        '
        'cmbRegion
        '
        Me.cmbRegion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.cmbRegion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRegion.FormattingEnabled = true
        Me.cmbRegion.Location = New System.Drawing.Point(121, 19)
        Me.cmbRegion.Name = "cmbRegion"
        Me.cmbRegion.Size = New System.Drawing.Size(706, 21)
        Me.cmbRegion.TabIndex = 5
        '
        'lblRegion
        '
        Me.lblRegion.AutoSize = true
        Me.lblRegion.ForeColor = System.Drawing.Color.Black
        Me.lblRegion.Location = New System.Drawing.Point(6, 22)
        Me.lblRegion.Name = "lblRegion"
        Me.lblRegion.Size = New System.Drawing.Size(41, 13)
        Me.lblRegion.TabIndex = 4
        Me.lblRegion.Text = "Región"
        '
        'cmbBoxEspecialidad
        '
        Me.cmbBoxEspecialidad.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.cmbBoxEspecialidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBoxEspecialidad.FormattingEnabled = true
        Me.cmbBoxEspecialidad.Location = New System.Drawing.Point(121, 73)
        Me.cmbBoxEspecialidad.Name = "cmbBoxEspecialidad"
        Me.cmbBoxEspecialidad.Size = New System.Drawing.Size(706, 21)
        Me.cmbBoxEspecialidad.TabIndex = 3
        '
        'cmbBoxEstablecimiento
        '
        Me.cmbBoxEstablecimiento.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.cmbBoxEstablecimiento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBoxEstablecimiento.FormattingEnabled = true
        Me.cmbBoxEstablecimiento.Location = New System.Drawing.Point(121, 46)
        Me.cmbBoxEstablecimiento.Name = "cmbBoxEstablecimiento"
        Me.cmbBoxEstablecimiento.Size = New System.Drawing.Size(706, 21)
        Me.cmbBoxEstablecimiento.TabIndex = 2
        '
        'lblEspecialidad
        '
        Me.lblEspecialidad.AutoSize = true
        Me.lblEspecialidad.ForeColor = System.Drawing.Color.Black
        Me.lblEspecialidad.Location = New System.Drawing.Point(6, 76)
        Me.lblEspecialidad.Name = "lblEspecialidad"
        Me.lblEspecialidad.Size = New System.Drawing.Size(67, 13)
        Me.lblEspecialidad.TabIndex = 1
        Me.lblEspecialidad.Text = "Especialidad"
        '
        'lblEstablecimiento
        '
        Me.lblEstablecimiento.AutoSize = true
        Me.lblEstablecimiento.ForeColor = System.Drawing.Color.Black
        Me.lblEstablecimiento.Location = New System.Drawing.Point(6, 49)
        Me.lblEstablecimiento.Name = "lblEstablecimiento"
        Me.lblEstablecimiento.Size = New System.Drawing.Size(81, 13)
        Me.lblEstablecimiento.TabIndex = 0
        Me.lblEstablecimiento.Text = "Establecimiento"
        '
        'grpBoxMotivoDerivacion
        '
        Me.TableLayoutPanel1.SetColumnSpan(Me.grpBoxMotivoDerivacion, 2)
        Me.grpBoxMotivoDerivacion.Controls.Add(Me.txtBoxMotivoDerivacionOtro)
        Me.grpBoxMotivoDerivacion.Controls.Add(Me.radioBtnOtro)
        Me.grpBoxMotivoDerivacion.Controls.Add(Me.radioBtnSeguimiento)
        Me.grpBoxMotivoDerivacion.Controls.Add(Me.radioBtnRealizarTratamiento)
        Me.grpBoxMotivoDerivacion.Controls.Add(Me.radioBtnConfirmacionDiagnostica)
        Me.grpBoxMotivoDerivacion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpBoxMotivoDerivacion.ForeColor = System.Drawing.Color.Maroon
        Me.grpBoxMotivoDerivacion.Location = New System.Drawing.Point(3, 108)
        Me.grpBoxMotivoDerivacion.Name = "grpBoxMotivoDerivacion"
        Me.grpBoxMotivoDerivacion.Size = New System.Drawing.Size(833, 78)
        Me.grpBoxMotivoDerivacion.TabIndex = 1
        Me.grpBoxMotivoDerivacion.TabStop = false
        Me.grpBoxMotivoDerivacion.Text = "SE ENVÍA A CONSULTA PARA"
        '
        'txtBoxMotivoDerivacionOtro
        '
        Me.txtBoxMotivoDerivacionOtro.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.txtBoxMotivoDerivacionOtro.Enabled = false
        Me.txtBoxMotivoDerivacionOtro.Location = New System.Drawing.Point(60, 42)
        Me.txtBoxMotivoDerivacionOtro.Name = "txtBoxMotivoDerivacionOtro"
        Me.txtBoxMotivoDerivacionOtro.Size = New System.Drawing.Size(767, 20)
        Me.txtBoxMotivoDerivacionOtro.TabIndex = 4
        '
        'radioBtnOtro
        '
        Me.radioBtnOtro.AutoSize = true
        Me.radioBtnOtro.ForeColor = System.Drawing.Color.Black
        Me.radioBtnOtro.Location = New System.Drawing.Point(9, 42)
        Me.radioBtnOtro.Name = "radioBtnOtro"
        Me.radioBtnOtro.Size = New System.Drawing.Size(45, 17)
        Me.radioBtnOtro.TabIndex = 3
        Me.radioBtnOtro.Text = "Otro"
        Me.radioBtnOtro.UseVisualStyleBackColor = true
        '
        'radioBtnSeguimiento
        '
        Me.radioBtnSeguimiento.AutoSize = true
        Me.radioBtnSeguimiento.ForeColor = System.Drawing.Color.Black
        Me.radioBtnSeguimiento.Location = New System.Drawing.Point(288, 19)
        Me.radioBtnSeguimiento.Name = "radioBtnSeguimiento"
        Me.radioBtnSeguimiento.Size = New System.Drawing.Size(83, 17)
        Me.radioBtnSeguimiento.TabIndex = 2
        Me.radioBtnSeguimiento.Text = "Seguimiento"
        Me.radioBtnSeguimiento.UseVisualStyleBackColor = true
        '
        'radioBtnRealizarTratamiento
        '
        Me.radioBtnRealizarTratamiento.AutoSize = true
        Me.radioBtnRealizarTratamiento.ForeColor = System.Drawing.Color.Black
        Me.radioBtnRealizarTratamiento.Location = New System.Drawing.Point(160, 19)
        Me.radioBtnRealizarTratamiento.Name = "radioBtnRealizarTratamiento"
        Me.radioBtnRealizarTratamiento.Size = New System.Drawing.Size(122, 17)
        Me.radioBtnRealizarTratamiento.TabIndex = 1
        Me.radioBtnRealizarTratamiento.Text = "Realizar Tratamiento"
        Me.radioBtnRealizarTratamiento.UseVisualStyleBackColor = true
        '
        'radioBtnConfirmacionDiagnostica
        '
        Me.radioBtnConfirmacionDiagnostica.AutoSize = true
        Me.radioBtnConfirmacionDiagnostica.ForeColor = System.Drawing.Color.Black
        Me.radioBtnConfirmacionDiagnostica.Location = New System.Drawing.Point(9, 19)
        Me.radioBtnConfirmacionDiagnostica.Name = "radioBtnConfirmacionDiagnostica"
        Me.radioBtnConfirmacionDiagnostica.Size = New System.Drawing.Size(145, 17)
        Me.radioBtnConfirmacionDiagnostica.TabIndex = 0
        Me.radioBtnConfirmacionDiagnostica.Text = "Confirmación Diagnóstica"
        Me.radioBtnConfirmacionDiagnostica.UseVisualStyleBackColor = true
        '
        'grpBoxFundamentoDiagnostico
        '
        Me.TableLayoutPanel1.SetColumnSpan(Me.grpBoxFundamentoDiagnostico, 2)
        Me.grpBoxFundamentoDiagnostico.Controls.Add(Me.richTxtBoxFundamentoDiagnostico)
        Me.grpBoxFundamentoDiagnostico.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpBoxFundamentoDiagnostico.ForeColor = System.Drawing.Color.Maroon
        Me.grpBoxFundamentoDiagnostico.Location = New System.Drawing.Point(3, 283)
        Me.grpBoxFundamentoDiagnostico.Name = "grpBoxFundamentoDiagnostico"
        Me.grpBoxFundamentoDiagnostico.Size = New System.Drawing.Size(833, 85)
        Me.grpBoxFundamentoDiagnostico.TabIndex = 2
        Me.grpBoxFundamentoDiagnostico.TabStop = false
        Me.grpBoxFundamentoDiagnostico.Text = "FUNDAMENTO DEL DIAGNÓSTICO"
        '
        'richTxtBoxFundamentoDiagnostico
        '
        Me.richTxtBoxFundamentoDiagnostico.Dock = System.Windows.Forms.DockStyle.Fill
        Me.richTxtBoxFundamentoDiagnostico.Location = New System.Drawing.Point(3, 16)
        Me.richTxtBoxFundamentoDiagnostico.Name = "richTxtBoxFundamentoDiagnostico"
        Me.richTxtBoxFundamentoDiagnostico.Size = New System.Drawing.Size(827, 66)
        Me.richTxtBoxFundamentoDiagnostico.TabIndex = 1
        Me.richTxtBoxFundamentoDiagnostico.Text = ""
        '
        'grpBoxBotones
        '
        Me.grpBoxBotones.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grpBoxBotones.Controls.Add(Me.pib_grabarSolPabellon)
        Me.grpBoxBotones.Controls.Add(Me.pib_imprimirComprobanteExLabor)
        Me.grpBoxBotones.Location = New System.Drawing.Point(854, 3)
        Me.grpBoxBotones.Name = "grpBoxBotones"
        Me.grpBoxBotones.Size = New System.Drawing.Size(62, 534)
        Me.grpBoxBotones.TabIndex = 86
        Me.grpBoxBotones.TabStop = false
        '
        'pib_grabarSolPabellon
        '
        Me.pib_grabarSolPabellon.AccessibleDescription = "&Grabar"
        Me.pib_grabarSolPabellon.AccessibleName = "&Grabar"
        Me.pib_grabarSolPabellon.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.pib_grabarSolPabellon.BackColor = System.Drawing.Color.Transparent
        Me.pib_grabarSolPabellon.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pib_grabarSolPabellon.Image = CType(resources.GetObject("pib_grabarSolPabellon.Image"),System.Drawing.Image)
        Me.pib_grabarSolPabellon.Location = New System.Drawing.Point(6, 19)
        Me.pib_grabarSolPabellon.Name = "pib_grabarSolPabellon"
        Me.pib_grabarSolPabellon.Size = New System.Drawing.Size(50, 50)
        Me.pib_grabarSolPabellon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pib_grabarSolPabellon.TabIndex = 89
        Me.pib_grabarSolPabellon.TabStop = false
        Me.pib_grabarSolPabellon.Tag = "&Grabar"
        '
        'pib_imprimirComprobanteExLabor
        '
        Me.pib_imprimirComprobanteExLabor.AccessibleDescription = "&Imprimir"
        Me.pib_imprimirComprobanteExLabor.AccessibleName = "&Imprimir"
        Me.pib_imprimirComprobanteExLabor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.pib_imprimirComprobanteExLabor.BackColor = System.Drawing.Color.Transparent
        Me.pib_imprimirComprobanteExLabor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pib_imprimirComprobanteExLabor.Image = CType(resources.GetObject("pib_imprimirComprobanteExLabor.Image"),System.Drawing.Image)
        Me.pib_imprimirComprobanteExLabor.Location = New System.Drawing.Point(6, 75)
        Me.pib_imprimirComprobanteExLabor.Name = "pib_imprimirComprobanteExLabor"
        Me.pib_imprimirComprobanteExLabor.Size = New System.Drawing.Size(50, 50)
        Me.pib_imprimirComprobanteExLabor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pib_imprimirComprobanteExLabor.TabIndex = 88
        Me.pib_imprimirComprobanteExLabor.TabStop = false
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
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 554)
        Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
        Me.BindingNavigator1.Size = New System.Drawing.Size(919, 25)
        Me.BindingNavigator1.TabIndex = 88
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
        'pbDebug
        '
        Me.pbDebug.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.pbDebug.Location = New System.Drawing.Point(895, 555)
        Me.pbDebug.Name = "pbDebug"
        Me.pbDebug.Size = New System.Drawing.Size(21, 24)
        Me.pbDebug.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbDebug.TabIndex = 148
        Me.pbDebug.TabStop = false
        Me.pbDebug.Visible = false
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
        'gbDiagnostico
        '
        Me.TableLayoutPanel1.SetColumnSpan(Me.gbDiagnostico, 2)
        Me.gbDiagnostico.Controls.Add(Me.txtDiagnostico)
        Me.gbDiagnostico.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbDiagnostico.ForeColor = System.Drawing.Color.Maroon
        Me.gbDiagnostico.Location = New System.Drawing.Point(3, 192)
        Me.gbDiagnostico.Name = "gbDiagnostico"
        Me.gbDiagnostico.Size = New System.Drawing.Size(833, 85)
        Me.gbDiagnostico.TabIndex = 4
        Me.gbDiagnostico.TabStop = false
        Me.gbDiagnostico.Text = "DIAGNOSTICO"
        '
        'txtDiagnostico
        '
        Me.txtDiagnostico.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtDiagnostico.Location = New System.Drawing.Point(3, 16)
        Me.txtDiagnostico.Name = "txtDiagnostico"
        Me.txtDiagnostico.Size = New System.Drawing.Size(827, 66)
        Me.txtDiagnostico.TabIndex = 0
        Me.txtDiagnostico.Text = ""
        '
        'gbProblemaGes
        '
        Me.TableLayoutPanel1.SetColumnSpan(Me.gbProblemaGes, 2)
        Me.gbProblemaGes.Controls.Add(Me.cmbProblemaGesC)
        Me.gbProblemaGes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbProblemaGes.ForeColor = System.Drawing.Color.Maroon
        Me.gbProblemaGes.Location = New System.Drawing.Point(3, 465)
        Me.gbProblemaGes.Name = "gbProblemaGes"
        Me.gbProblemaGes.Size = New System.Drawing.Size(833, 47)
        Me.gbProblemaGes.TabIndex = 5
        Me.gbProblemaGes.TabStop = false
        Me.gbProblemaGes.Text = "PROBLEMA GES"
        '
        'cmbProblemaGesC
        '
        Me.cmbProblemaGesC.AccessibleDescription = ""
        Me.cmbProblemaGesC.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbProblemaGesC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProblemaGesC.FormattingEnabled = true
        Me.cmbProblemaGesC.Location = New System.Drawing.Point(3, 16)
        Me.cmbProblemaGesC.Name = "cmbProblemaGesC"
        Me.cmbProblemaGesC.Size = New System.Drawing.Size(827, 21)
        Me.cmbProblemaGesC.TabIndex = 66
        '
        'SolicitudInterconsulta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.pbDebug)
        Me.Controls.Add(Me.BindingNavigator1)
        Me.Controls.Add(Me.grpBoxBotones)
        Me.Controls.Add(Me.grpBoxPrincipal)
        Me.Name = "SolicitudInterconsulta"
        Me.Size = New System.Drawing.Size(919, 579)
        Me.grpBoxPrincipal.ResumeLayout(false)
        Me.TableLayoutPanel1.ResumeLayout(false)
        Me.grpBoxExamenesRealizados.ResumeLayout(false)
        Me.grpBoxDerivacion.ResumeLayout(false)
        Me.grpBoxDerivacion.PerformLayout
        Me.grpBoxMotivoDerivacion.ResumeLayout(false)
        Me.grpBoxMotivoDerivacion.PerformLayout
        Me.grpBoxFundamentoDiagnostico.ResumeLayout(false)
        Me.grpBoxBotones.ResumeLayout(false)
        Me.grpBoxBotones.PerformLayout
        CType(Me.pib_grabarSolPabellon,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.pib_imprimirComprobanteExLabor,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.BindingSource1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.BindingNavigator1,System.ComponentModel.ISupportInitialize).EndInit
        Me.BindingNavigator1.ResumeLayout(false)
        Me.BindingNavigator1.PerformLayout
        CType(Me.pbDebug,System.ComponentModel.ISupportInitialize).EndInit
        Me.gbDiagnostico.ResumeLayout(false)
        Me.gbProblemaGes.ResumeLayout(false)
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub
    Friend WithEvents grpBoxPrincipal As System.Windows.Forms.GroupBox
    Friend WithEvents grpBoxExamenesRealizados As System.Windows.Forms.GroupBox
    Friend WithEvents grpBoxFundamentoDiagnostico As System.Windows.Forms.GroupBox
    Friend WithEvents grpBoxMotivoDerivacion As System.Windows.Forms.GroupBox
    Friend WithEvents grpBoxDerivacion As System.Windows.Forms.GroupBox
    Friend WithEvents lblEstablecimiento As System.Windows.Forms.Label
    Friend WithEvents lblEspecialidad As System.Windows.Forms.Label
    Friend WithEvents cmbBoxEspecialidad As System.Windows.Forms.ComboBox
    Friend WithEvents cmbBoxEstablecimiento As System.Windows.Forms.ComboBox
    Friend WithEvents radioBtnConfirmacionDiagnostica As System.Windows.Forms.RadioButton
    Friend WithEvents radioBtnOtro As System.Windows.Forms.RadioButton
    Friend WithEvents radioBtnSeguimiento As System.Windows.Forms.RadioButton
    Friend WithEvents radioBtnRealizarTratamiento As System.Windows.Forms.RadioButton
    Friend WithEvents txtBoxMotivoDerivacionOtro As System.Windows.Forms.TextBox
    Friend WithEvents richTxtBoxFundamentoDiagnostico As System.Windows.Forms.RichTextBox
    Friend WithEvents richTxtBoxExamenesRealizados As System.Windows.Forms.RichTextBox
    Friend WithEvents grpBoxBotones As System.Windows.Forms.GroupBox
    Friend WithEvents BindingSource1 As System.Windows.Forms.BindingSource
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
    Friend WithEvents lblRegion As System.Windows.Forms.Label
    Friend WithEvents cmbRegion As System.Windows.Forms.ComboBox
    Friend WithEvents pib_grabarSolPabellon As System.Windows.Forms.PictureBox
    Friend WithEvents pib_imprimirComprobanteExLabor As System.Windows.Forms.PictureBox
    Friend WithEvents pbDebug As System.Windows.Forms.PictureBox
    Friend WithEvents iconos As System.Windows.Forms.ImageList
    Friend WithEvents gbDiagnostico As GroupBox
    Friend WithEvents txtDiagnostico As RichTextBox
    Friend WithEvents gbProblemaGes As GroupBox
    Friend WithEvents cmbProblemaGesC As ComboBox
End Class
