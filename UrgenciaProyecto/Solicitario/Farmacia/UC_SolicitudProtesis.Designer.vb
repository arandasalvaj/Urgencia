<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_SolicitudProtesis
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UC_SolicitudProtesis))
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel
        Me.gbInformeSocial = New System.Windows.Forms.GroupBox
        Me.txtInformeSocial = New System.Windows.Forms.TextBox
        Me.gbDiagnosticoProtesis = New System.Windows.Forms.GroupBox
        Me.txtDiagnosticoProtesis = New System.Windows.Forms.TextBox
        Me.gbTipoProtesisSolicitada = New System.Windows.Forms.GroupBox
        Me.txtTipoProtesisSolicitada = New System.Windows.Forms.TextBox
        Me.btnImprimirSolicitudProtesis = New System.Windows.Forms.PictureBox
        Me.btnGrabarSolicitudProtesis = New System.Windows.Forms.PictureBox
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
        Me.TableLayoutPanel2.SuspendLayout()
        Me.gbInformeSocial.SuspendLayout()
        Me.gbDiagnosticoProtesis.SuspendLayout()
        Me.gbTipoProtesisSolicitada.SuspendLayout()
        CType(Me.btnImprimirSolicitudProtesis, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnGrabarSolicitudProtesis, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNavigator1.SuspendLayout()
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel2.ColumnCount = 1
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel2.Controls.Add(Me.gbInformeSocial, 0, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.gbDiagnosticoProtesis, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.gbTipoProtesisSolicitada, 0, 0)
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(3, 3)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 3
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(660, 481)
        Me.TableLayoutPanel2.TabIndex = 95
        '
        'gbInformeSocial
        '
        Me.gbInformeSocial.Controls.Add(Me.txtInformeSocial)
        Me.gbInformeSocial.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbInformeSocial.Location = New System.Drawing.Point(3, 323)
        Me.gbInformeSocial.Name = "gbInformeSocial"
        Me.gbInformeSocial.Size = New System.Drawing.Size(654, 155)
        Me.gbInformeSocial.TabIndex = 1
        Me.gbInformeSocial.TabStop = False
        Me.gbInformeSocial.Text = "INFORME SOCIAL"
        '
        'txtInformeSocial
        '
        Me.txtInformeSocial.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtInformeSocial.Location = New System.Drawing.Point(3, 16)
        Me.txtInformeSocial.Multiline = True
        Me.txtInformeSocial.Name = "txtInformeSocial"
        Me.txtInformeSocial.Size = New System.Drawing.Size(648, 136)
        Me.txtInformeSocial.TabIndex = 4
        '
        'gbDiagnosticoProtesis
        '
        Me.gbDiagnosticoProtesis.Controls.Add(Me.txtDiagnosticoProtesis)
        Me.gbDiagnosticoProtesis.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbDiagnosticoProtesis.Location = New System.Drawing.Point(3, 163)
        Me.gbDiagnosticoProtesis.Name = "gbDiagnosticoProtesis"
        Me.gbDiagnosticoProtesis.Size = New System.Drawing.Size(654, 154)
        Me.gbDiagnosticoProtesis.TabIndex = 1
        Me.gbDiagnosticoProtesis.TabStop = False
        Me.gbDiagnosticoProtesis.Text = "DIAGNOSTICO"
        '
        'txtDiagnosticoProtesis
        '
        Me.txtDiagnosticoProtesis.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtDiagnosticoProtesis.Location = New System.Drawing.Point(3, 16)
        Me.txtDiagnosticoProtesis.Multiline = True
        Me.txtDiagnosticoProtesis.Name = "txtDiagnosticoProtesis"
        Me.txtDiagnosticoProtesis.Size = New System.Drawing.Size(648, 135)
        Me.txtDiagnosticoProtesis.TabIndex = 0
        '
        'gbTipoProtesisSolicitada
        '
        Me.gbTipoProtesisSolicitada.Controls.Add(Me.txtTipoProtesisSolicitada)
        Me.gbTipoProtesisSolicitada.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbTipoProtesisSolicitada.Location = New System.Drawing.Point(3, 3)
        Me.gbTipoProtesisSolicitada.Name = "gbTipoProtesisSolicitada"
        Me.gbTipoProtesisSolicitada.Size = New System.Drawing.Size(654, 154)
        Me.gbTipoProtesisSolicitada.TabIndex = 0
        Me.gbTipoProtesisSolicitada.TabStop = False
        Me.gbTipoProtesisSolicitada.Text = "TIPO DE PROTESIS"
        '
        'txtTipoProtesisSolicitada
        '
        Me.txtTipoProtesisSolicitada.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtTipoProtesisSolicitada.Location = New System.Drawing.Point(3, 16)
        Me.txtTipoProtesisSolicitada.Multiline = True
        Me.txtTipoProtesisSolicitada.Name = "txtTipoProtesisSolicitada"
        Me.txtTipoProtesisSolicitada.Size = New System.Drawing.Size(648, 135)
        Me.txtTipoProtesisSolicitada.TabIndex = 1
        '
        'btnImprimirSolicitudProtesis
        '
        Me.btnImprimirSolicitudProtesis.AccessibleDescription = "&Imprimir"
        Me.btnImprimirSolicitudProtesis.AccessibleName = "&Imprimir"
        Me.btnImprimirSolicitudProtesis.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnImprimirSolicitudProtesis.BackColor = System.Drawing.Color.Transparent
        Me.btnImprimirSolicitudProtesis.Image = CType(resources.GetObject("btnImprimirSolicitudProtesis.Image"), System.Drawing.Image)
        Me.btnImprimirSolicitudProtesis.Location = New System.Drawing.Point(669, 62)
        Me.btnImprimirSolicitudProtesis.Name = "btnImprimirSolicitudProtesis"
        Me.btnImprimirSolicitudProtesis.Size = New System.Drawing.Size(50, 50)
        Me.btnImprimirSolicitudProtesis.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.btnImprimirSolicitudProtesis.TabIndex = 94
        Me.btnImprimirSolicitudProtesis.TabStop = False
        '
        'btnGrabarSolicitudProtesis
        '
        Me.btnGrabarSolicitudProtesis.AccessibleDescription = "&Grabar"
        Me.btnGrabarSolicitudProtesis.AccessibleName = "&Grabar"
        Me.btnGrabarSolicitudProtesis.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnGrabarSolicitudProtesis.BackColor = System.Drawing.Color.Transparent
        Me.btnGrabarSolicitudProtesis.Image = CType(resources.GetObject("btnGrabarSolicitudProtesis.Image"), System.Drawing.Image)
        Me.btnGrabarSolicitudProtesis.Location = New System.Drawing.Point(669, 6)
        Me.btnGrabarSolicitudProtesis.Name = "btnGrabarSolicitudProtesis"
        Me.btnGrabarSolicitudProtesis.Size = New System.Drawing.Size(50, 50)
        Me.btnGrabarSolicitudProtesis.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.btnGrabarSolicitudProtesis.TabIndex = 92
        Me.btnGrabarSolicitudProtesis.TabStop = False
        Me.btnGrabarSolicitudProtesis.Tag = "&Grabar"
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
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 487)
        Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
        Me.BindingNavigator1.Size = New System.Drawing.Size(722, 25)
        Me.BindingNavigator1.TabIndex = 96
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
        Me.pbDebug.Location = New System.Drawing.Point(701, 487)
        Me.pbDebug.Name = "pbDebug"
        Me.pbDebug.Size = New System.Drawing.Size(21, 24)
        Me.pbDebug.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbDebug.TabIndex = 149
        Me.pbDebug.TabStop = False
        Me.pbDebug.Visible = False
        '
        'UC_SolicitudProtesis
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pbDebug)
        Me.Controls.Add(Me.BindingNavigator1)
        Me.Controls.Add(Me.TableLayoutPanel2)
        Me.Controls.Add(Me.btnImprimirSolicitudProtesis)
        Me.Controls.Add(Me.btnGrabarSolicitudProtesis)
        Me.Name = "UC_SolicitudProtesis"
        Me.Size = New System.Drawing.Size(722, 512)
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.gbInformeSocial.ResumeLayout(False)
        Me.gbInformeSocial.PerformLayout()
        Me.gbDiagnosticoProtesis.ResumeLayout(False)
        Me.gbDiagnosticoProtesis.PerformLayout()
        Me.gbTipoProtesisSolicitada.ResumeLayout(False)
        Me.gbTipoProtesisSolicitada.PerformLayout()
        CType(Me.btnImprimirSolicitudProtesis, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnGrabarSolicitudProtesis, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNavigator1.ResumeLayout(False)
        Me.BindingNavigator1.PerformLayout()
        CType(Me.pbDebug, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TableLayoutPanel2 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents gbInformeSocial As System.Windows.Forms.GroupBox
    Friend WithEvents txtInformeSocial As System.Windows.Forms.TextBox
    Friend WithEvents gbDiagnosticoProtesis As System.Windows.Forms.GroupBox
    Friend WithEvents txtDiagnosticoProtesis As System.Windows.Forms.TextBox
    Friend WithEvents gbTipoProtesisSolicitada As System.Windows.Forms.GroupBox
    Friend WithEvents txtTipoProtesisSolicitada As System.Windows.Forms.TextBox
    Friend WithEvents btnImprimirSolicitudProtesis As System.Windows.Forms.PictureBox
    Friend WithEvents btnGrabarSolicitudProtesis As System.Windows.Forms.PictureBox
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
