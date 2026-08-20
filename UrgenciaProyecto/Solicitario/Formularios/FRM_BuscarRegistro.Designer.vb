<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_BuscarRegistro
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Me.gbBuscador = New System.Windows.Forms.GroupBox
        Me.dgvResultados = New System.Windows.Forms.DataGridView
        Me.dgvcId = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.dgvcNombre = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.txtABuscar = New System.Windows.Forms.TextBox
        Me.gbBuscador.SuspendLayout()
        CType(Me.dgvResultados, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gbBuscador
        '
        Me.gbBuscador.Controls.Add(Me.dgvResultados)
        Me.gbBuscador.Controls.Add(Me.txtABuscar)
        Me.gbBuscador.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbBuscador.Location = New System.Drawing.Point(0, 0)
        Me.gbBuscador.Name = "gbBuscador"
        Me.gbBuscador.Size = New System.Drawing.Size(1070, 559)
        Me.gbBuscador.TabIndex = 0
        Me.gbBuscador.TabStop = False
        Me.gbBuscador.Text = "Buscador"
        '
        'dgvResultados
        '
        Me.dgvResultados.AllowUserToAddRows = False
        Me.dgvResultados.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvResultados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvResultados.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvcId, Me.dgvcNombre})
        Me.dgvResultados.Location = New System.Drawing.Point(6, 45)
        Me.dgvResultados.Name = "dgvResultados"
        Me.dgvResultados.ReadOnly = True
        Me.dgvResultados.Size = New System.Drawing.Size(1058, 508)
        Me.dgvResultados.TabIndex = 1
        '
        'dgvcId
        '
        Me.dgvcId.HeaderText = "Id"
        Me.dgvcId.Name = "dgvcId"
        Me.dgvcId.ReadOnly = True
        '
        'dgvcNombre
        '
        Me.dgvcNombre.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.dgvcNombre.HeaderText = "Nombre"
        Me.dgvcNombre.Name = "dgvcNombre"
        Me.dgvcNombre.ReadOnly = True
        '
        'txtABuscar
        '
        Me.txtABuscar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtABuscar.Location = New System.Drawing.Point(6, 19)
        Me.txtABuscar.Name = "txtABuscar"
        Me.txtABuscar.Size = New System.Drawing.Size(1058, 20)
        Me.txtABuscar.TabIndex = 0
        '
        'FRM_BuscarRegistro
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1070, 559)
        Me.Controls.Add(Me.gbBuscador)
        Me.Name = "FRM_BuscarRegistro"
        Me.Text = "Buscador"
        Me.gbBuscador.ResumeLayout(False)
        Me.gbBuscador.PerformLayout()
        CType(Me.dgvResultados, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gbBuscador As System.Windows.Forms.GroupBox
    Friend WithEvents txtABuscar As System.Windows.Forms.TextBox
    Friend WithEvents dgvResultados As System.Windows.Forms.DataGridView
    Friend WithEvents dgvcId As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvcNombre As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
