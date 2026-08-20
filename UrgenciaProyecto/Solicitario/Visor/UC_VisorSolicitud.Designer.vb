<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_VisorSolicitud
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UC_VisorSolicitud))
        Me.BindingNavigator1 = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.dgvSolicitudes = New System.Windows.Forms.DataGridView
        Me.btnImprimirResultado = New System.Windows.Forms.ToolStripButton
        Me.btnImprimirSolicitud = New System.Windows.Forms.ToolStripButton
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNavigator1.SuspendLayout()
        CType(Me.dgvSolicitudes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BindingNavigator1
        '
        Me.BindingNavigator1.AddNewItem = Nothing
        Me.BindingNavigator1.CountItem = Nothing
        Me.BindingNavigator1.DeleteItem = Nothing
        Me.BindingNavigator1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BindingNavigator1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorSeparator, Me.btnImprimirSolicitud, Me.btnImprimirResultado})
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 577)
        Me.BindingNavigator1.MoveFirstItem = Nothing
        Me.BindingNavigator1.MoveLastItem = Nothing
        Me.BindingNavigator1.MoveNextItem = Nothing
        Me.BindingNavigator1.MovePreviousItem = Nothing
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.PositionItem = Nothing
        Me.BindingNavigator1.Size = New System.Drawing.Size(1115, 25)
        Me.BindingNavigator1.TabIndex = 101
        Me.BindingNavigator1.Text = "BindingNavigator1"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 25)
        '
        'dgvSolicitudes
        '
        Me.dgvSolicitudes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSolicitudes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvSolicitudes.Location = New System.Drawing.Point(0, 0)
        Me.dgvSolicitudes.Name = "dgvSolicitudes"
        Me.dgvSolicitudes.ReadOnly = True
        Me.dgvSolicitudes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSolicitudes.Size = New System.Drawing.Size(1115, 577)
        Me.dgvSolicitudes.TabIndex = 102
        '
        'btnImprimirResultado
        '
        Me.btnImprimirResultado.Image = CType(resources.GetObject("btnImprimirResultado.Image"), System.Drawing.Image)
        Me.btnImprimirResultado.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnImprimirResultado.Name = "btnImprimirResultado"
        Me.btnImprimirResultado.Size = New System.Drawing.Size(128, 22)
        Me.btnImprimirResultado.Text = "Imprimir Resultado"
        '
        'btnImprimirSolicitud
        '
        Me.btnImprimirSolicitud.Image = CType(resources.GetObject("btnImprimirSolicitud.Image"), System.Drawing.Image)
        Me.btnImprimirSolicitud.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnImprimirSolicitud.Name = "btnImprimirSolicitud"
        Me.btnImprimirSolicitud.Size = New System.Drawing.Size(122, 22)
        Me.btnImprimirSolicitud.Text = "Imprimir Solicitud"
        '
        'UC_VisorSolicitud
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.dgvSolicitudes)
        Me.Controls.Add(Me.BindingNavigator1)
        Me.Name = "UC_VisorSolicitud"
        Me.Size = New System.Drawing.Size(1115, 602)
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNavigator1.ResumeLayout(False)
        Me.BindingNavigator1.PerformLayout()
        CType(Me.dgvSolicitudes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents BindingNavigator1 As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents dgvSolicitudes As System.Windows.Forms.DataGridView
    Friend WithEvents btnImprimirSolicitud As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnImprimirResultado As System.Windows.Forms.ToolStripButton

End Class
