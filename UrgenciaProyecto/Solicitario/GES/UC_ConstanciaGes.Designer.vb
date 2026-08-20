<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_ConstanciaGes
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UC_ConstanciaGes))
        Me.GroupBox65 = New System.Windows.Forms.GroupBox
        Me.cmbProblemaGesC = New System.Windows.Forms.ComboBox
        Me.txtTelFijoOtroG = New System.Windows.Forms.TextBox
        Me.Label111 = New System.Windows.Forms.Label
        Me.txtMailOtroG = New System.Windows.Forms.TextBox
        Me.Label95 = New System.Windows.Forms.Label
        Me.txtTelOtroG = New System.Windows.Forms.TextBox
        Me.lblCelular = New System.Windows.Forms.Label
        Me.txtRutOtroG = New System.Windows.Forms.TextBox
        Me.txtNombreOtroG = New System.Windows.Forms.TextBox
        Me.Label64 = New System.Windows.Forms.Label
        Me.Label63 = New System.Windows.Forms.Label
        Me.Label62 = New System.Windows.Forms.Label
        Me.pibImprimirConsGes = New System.Windows.Forms.PictureBox
        Me.BindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.iconos = New System.Windows.Forms.ImageList(Me.components)
        Me.pbDebug = New System.Windows.Forms.PictureBox
        Me.GroupBox65.SuspendLayout()
        CType(Me.pibImprimirConsGes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNavigator1.SuspendLayout()
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox65
        '
        Me.GroupBox65.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox65.Controls.Add(Me.cmbProblemaGesC)
        Me.GroupBox65.Location = New System.Drawing.Point(3, 3)
        Me.GroupBox65.Name = "GroupBox65"
        Me.GroupBox65.Size = New System.Drawing.Size(458, 59)
        Me.GroupBox65.TabIndex = 103
        Me.GroupBox65.TabStop = False
        Me.GroupBox65.Text = "Problema de Salud GES:"
        '
        'cmbProblemaGesC
        '
        Me.cmbProblemaGesC.AccessibleDescription = ""
        Me.cmbProblemaGesC.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbProblemaGesC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProblemaGesC.FormattingEnabled = True
        Me.cmbProblemaGesC.Location = New System.Drawing.Point(6, 22)
        Me.cmbProblemaGesC.Name = "cmbProblemaGesC"
        Me.cmbProblemaGesC.Size = New System.Drawing.Size(445, 21)
        Me.cmbProblemaGesC.TabIndex = 65
        '
        'txtTelFijoOtroG
        '
        Me.txtTelFijoOtroG.Location = New System.Drawing.Point(62, 181)
        Me.txtTelFijoOtroG.MaxLength = 20
        Me.txtTelFijoOtroG.Name = "txtTelFijoOtroG"
        Me.txtTelFijoOtroG.Size = New System.Drawing.Size(306, 20)
        Me.txtTelFijoOtroG.TabIndex = 115
        '
        'Label111
        '
        Me.Label111.AutoSize = True
        Me.Label111.Location = New System.Drawing.Point(8, 184)
        Me.Label111.Name = "Label111"
        Me.Label111.Size = New System.Drawing.Size(52, 13)
        Me.Label111.TabIndex = 114
        Me.Label111.Text = "Teléfono:"
        '
        'txtMailOtroG
        '
        Me.txtMailOtroG.Location = New System.Drawing.Point(62, 212)
        Me.txtMailOtroG.MaxLength = 60
        Me.txtMailOtroG.Name = "txtMailOtroG"
        Me.txtMailOtroG.Size = New System.Drawing.Size(306, 20)
        Me.txtMailOtroG.TabIndex = 113
        '
        'Label95
        '
        Me.Label95.AutoSize = True
        Me.Label95.Location = New System.Drawing.Point(8, 215)
        Me.Label95.Name = "Label95"
        Me.Label95.Size = New System.Drawing.Size(38, 13)
        Me.Label95.TabIndex = 112
        Me.Label95.Text = "E-mail:"
        '
        'txtTelOtroG
        '
        Me.txtTelOtroG.Location = New System.Drawing.Point(62, 150)
        Me.txtTelOtroG.MaxLength = 20
        Me.txtTelOtroG.Name = "txtTelOtroG"
        Me.txtTelOtroG.Size = New System.Drawing.Size(306, 20)
        Me.txtTelOtroG.TabIndex = 111
        '
        'lblCelular
        '
        Me.lblCelular.AutoSize = True
        Me.lblCelular.Location = New System.Drawing.Point(8, 153)
        Me.lblCelular.Name = "lblCelular"
        Me.lblCelular.Size = New System.Drawing.Size(42, 13)
        Me.lblCelular.TabIndex = 110
        Me.lblCelular.Text = "Celular:"
        '
        'txtRutOtroG
        '
        Me.txtRutOtroG.Location = New System.Drawing.Point(62, 95)
        Me.txtRutOtroG.MaxLength = 10
        Me.txtRutOtroG.Name = "txtRutOtroG"
        Me.txtRutOtroG.Size = New System.Drawing.Size(80, 20)
        Me.txtRutOtroG.TabIndex = 105
        '
        'txtNombreOtroG
        '
        Me.txtNombreOtroG.Location = New System.Drawing.Point(62, 124)
        Me.txtNombreOtroG.MaxLength = 60
        Me.txtNombreOtroG.Name = "txtNombreOtroG"
        Me.txtNombreOtroG.Size = New System.Drawing.Size(306, 20)
        Me.txtNombreOtroG.TabIndex = 107
        '
        'Label64
        '
        Me.Label64.AutoSize = True
        Me.Label64.Location = New System.Drawing.Point(8, 98)
        Me.Label64.Name = "Label64"
        Me.Label64.Size = New System.Drawing.Size(42, 13)
        Me.Label64.TabIndex = 109
        Me.Label64.Text = "R.U.T.:"
        '
        'Label63
        '
        Me.Label63.AutoSize = True
        Me.Label63.Location = New System.Drawing.Point(8, 127)
        Me.Label63.Name = "Label63"
        Me.Label63.Size = New System.Drawing.Size(47, 13)
        Me.Label63.TabIndex = 108
        Me.Label63.Text = "Nombre:"
        '
        'Label62
        '
        Me.Label62.AutoSize = True
        Me.Label62.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label62.Location = New System.Drawing.Point(6, 75)
        Me.Label62.Name = "Label62"
        Me.Label62.Size = New System.Drawing.Size(453, 13)
        Me.Label62.TabIndex = 106
        Me.Label62.Text = "En caso que la persona que toma conocimiento no sea el paciente, identificar:"
        '
        'pibImprimirConsGes
        '
        Me.pibImprimirConsGes.AccessibleDescription = "&Imprimir"
        Me.pibImprimirConsGes.AccessibleName = "&Imprimir"
        Me.pibImprimirConsGes.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pibImprimirConsGes.BackColor = System.Drawing.Color.Transparent
        Me.pibImprimirConsGes.Image = CType(resources.GetObject("pibImprimirConsGes.Image"), System.Drawing.Image)
        Me.pibImprimirConsGes.Location = New System.Drawing.Point(467, 12)
        Me.pibImprimirConsGes.Name = "pibImprimirConsGes"
        Me.pibImprimirConsGes.Size = New System.Drawing.Size(50, 50)
        Me.pibImprimirConsGes.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pibImprimirConsGes.TabIndex = 90
        Me.pibImprimirConsGes.TabStop = False
        '
        'BindingNavigator1
        '
        Me.BindingNavigator1.AddNewItem = Nothing
        Me.BindingNavigator1.CountItem = Me.BindingNavigatorCountItem
        Me.BindingNavigator1.DeleteItem = Nothing
        Me.BindingNavigator1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BindingNavigator1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2})
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 248)
        Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
        Me.BindingNavigator1.Size = New System.Drawing.Size(527, 25)
        Me.BindingNavigator1.TabIndex = 119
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
        'pbDebug
        '
        Me.pbDebug.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pbDebug.Location = New System.Drawing.Point(506, 249)
        Me.pbDebug.Name = "pbDebug"
        Me.pbDebug.Size = New System.Drawing.Size(21, 24)
        Me.pbDebug.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbDebug.TabIndex = 150
        Me.pbDebug.TabStop = False
        Me.pbDebug.Visible = False
        '
        'UC_ConstanciaGes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pbDebug)
        Me.Controls.Add(Me.BindingNavigator1)
        Me.Controls.Add(Me.pibImprimirConsGes)
        Me.Controls.Add(Me.txtTelFijoOtroG)
        Me.Controls.Add(Me.Label111)
        Me.Controls.Add(Me.txtMailOtroG)
        Me.Controls.Add(Me.Label95)
        Me.Controls.Add(Me.txtTelOtroG)
        Me.Controls.Add(Me.lblCelular)
        Me.Controls.Add(Me.txtRutOtroG)
        Me.Controls.Add(Me.txtNombreOtroG)
        Me.Controls.Add(Me.Label64)
        Me.Controls.Add(Me.Label63)
        Me.Controls.Add(Me.Label62)
        Me.Controls.Add(Me.GroupBox65)
        Me.Name = "UC_ConstanciaGes"
        Me.Size = New System.Drawing.Size(527, 273)
        Me.GroupBox65.ResumeLayout(False)
        CType(Me.pibImprimirConsGes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNavigator1.ResumeLayout(False)
        Me.BindingNavigator1.PerformLayout()
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox65 As System.Windows.Forms.GroupBox
    Friend WithEvents cmbProblemaGesC As System.Windows.Forms.ComboBox
    Friend WithEvents txtTelFijoOtroG As System.Windows.Forms.TextBox
    Friend WithEvents Label111 As System.Windows.Forms.Label
    Friend WithEvents txtMailOtroG As System.Windows.Forms.TextBox
    Friend WithEvents Label95 As System.Windows.Forms.Label
    Friend WithEvents txtTelOtroG As System.Windows.Forms.TextBox
    Friend WithEvents lblCelular As System.Windows.Forms.Label
    Friend WithEvents txtRutOtroG As System.Windows.Forms.TextBox
    Friend WithEvents txtNombreOtroG As System.Windows.Forms.TextBox
    Friend WithEvents Label64 As System.Windows.Forms.Label
    Friend WithEvents Label63 As System.Windows.Forms.Label
    Friend WithEvents Label62 As System.Windows.Forms.Label
    Friend WithEvents pibImprimirConsGes As System.Windows.Forms.PictureBox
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
    Friend WithEvents iconos As System.Windows.Forms.ImageList
    Friend WithEvents pbDebug As System.Windows.Forms.PictureBox

End Class
