<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_VisorLaboratorio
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
        Me.dgvRayos = New System.Windows.Forms.DataGridView()
        Me.dgvRayosCorrelativo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnImprimir = New System.Windows.Forms.Button()
        CType(Me.dgvRayos,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'dgvRayos
        '
        Me.dgvRayos.AllowUserToAddRows = false
        Me.dgvRayos.AllowUserToDeleteRows = false
        Me.dgvRayos.AllowUserToResizeColumns = false
        Me.dgvRayos.AllowUserToResizeRows = false
        Me.dgvRayos.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.dgvRayos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRayos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvRayosCorrelativo})
        Me.dgvRayos.Location = New System.Drawing.Point(3, 3)
        Me.dgvRayos.Name = "dgvRayos"
        Me.dgvRayos.RowHeadersVisible = false
        Me.dgvRayos.Size = New System.Drawing.Size(1146, 440)
        Me.dgvRayos.TabIndex = 1
        '
        'dgvRayosCorrelativo
        '
        Me.dgvRayosCorrelativo.HeaderText = "Correlativo"
        Me.dgvRayosCorrelativo.Name = "dgvRayosCorrelativo"
        Me.dgvRayosCorrelativo.ReadOnly = true
        '
        'btnImprimir
        '
        Me.btnImprimir.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.btnImprimir.Location = New System.Drawing.Point(3, 449)
        Me.btnImprimir.Name = "btnImprimir"
        Me.btnImprimir.Size = New System.Drawing.Size(1146, 23)
        Me.btnImprimir.TabIndex = 2
        Me.btnImprimir.Text = "Imprimir Seleccionados"
        Me.btnImprimir.UseVisualStyleBackColor = true
        '
        'UC_VisorLaboratorio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btnImprimir)
        Me.Controls.Add(Me.dgvRayos)
        Me.Name = "UC_VisorLaboratorio"
        Me.Size = New System.Drawing.Size(1152, 475)
        CType(Me.dgvRayos,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents dgvRayos As DataGridView
    Friend WithEvents dgvRayosCorrelativo As DataGridViewTextBoxColumn
    Friend WithEvents btnImprimir As Button
End Class
