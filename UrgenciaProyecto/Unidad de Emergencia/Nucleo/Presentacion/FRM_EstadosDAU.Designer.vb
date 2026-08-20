<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_EstadosDAU
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_EstadosDAU))
        Me.GridEstado = New System.Windows.Forms.DataGridView()
        Me.estadosdau_estado = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.estadosdau_hora = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.estadosdau_fecha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.estadosdau_motivo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.estadosdau_obs = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.estadosdau_usuario = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Cmd_Cerrar = New System.Windows.Forms.Button()
        CType(Me.GridEstado, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GridEstado
        '
        Me.GridEstado.AllowUserToAddRows = False
        Me.GridEstado.AllowUserToDeleteRows = False
        Me.GridEstado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.GridEstado.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.estadosdau_estado, Me.estadosdau_hora, Me.estadosdau_fecha, Me.estadosdau_motivo, Me.estadosdau_obs, Me.estadosdau_usuario})
        Me.GridEstado.Location = New System.Drawing.Point(12, 12)
        Me.GridEstado.Name = "GridEstado"
        Me.GridEstado.ReadOnly = True
        Me.GridEstado.RowHeadersVisible = False
        Me.GridEstado.Size = New System.Drawing.Size(587, 195)
        Me.GridEstado.TabIndex = 0
        '
        'estadosdau_estado
        '
        Me.estadosdau_estado.HeaderText = "Estado"
        Me.estadosdau_estado.Name = "estadosdau_estado"
        Me.estadosdau_estado.ReadOnly = True
        Me.estadosdau_estado.Width = 50
        '
        'estadosdau_hora
        '
        Me.estadosdau_hora.HeaderText = "Hora"
        Me.estadosdau_hora.Name = "estadosdau_hora"
        Me.estadosdau_hora.ReadOnly = True
        Me.estadosdau_hora.Width = 50
        '
        'estadosdau_fecha
        '
        Me.estadosdau_fecha.HeaderText = "Fecha"
        Me.estadosdau_fecha.Name = "estadosdau_fecha"
        Me.estadosdau_fecha.ReadOnly = True
        Me.estadosdau_fecha.Width = 70
        '
        'estadosdau_motivo
        '
        Me.estadosdau_motivo.HeaderText = "Motivo"
        Me.estadosdau_motivo.Name = "estadosdau_motivo"
        Me.estadosdau_motivo.ReadOnly = True
        Me.estadosdau_motivo.Width = 120
        '
        'estadosdau_obs
        '
        Me.estadosdau_obs.HeaderText = "Observación"
        Me.estadosdau_obs.Name = "estadosdau_obs"
        Me.estadosdau_obs.ReadOnly = True
        Me.estadosdau_obs.Width = 150
        '
        'estadosdau_usuario
        '
        Me.estadosdau_usuario.HeaderText = "Usuario"
        Me.estadosdau_usuario.Name = "estadosdau_usuario"
        Me.estadosdau_usuario.ReadOnly = True
        Me.estadosdau_usuario.Width = 80
        '
        'Cmd_Cerrar
        '
        Me.Cmd_Cerrar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Delete
        Me.Cmd_Cerrar.Location = New System.Drawing.Point(538, 213)
        Me.Cmd_Cerrar.Name = "Cmd_Cerrar"
        Me.Cmd_Cerrar.Size = New System.Drawing.Size(61, 59)
        Me.Cmd_Cerrar.TabIndex = 39
        Me.Cmd_Cerrar.Text = "Salir"
        Me.Cmd_Cerrar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Cerrar.UseVisualStyleBackColor = True
        '
        'FRM_EstadosDAU
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(611, 281)
        Me.Controls.Add(Me.Cmd_Cerrar)
        Me.Controls.Add(Me.GridEstado)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_EstadosDAU"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Estados del DAU"
        CType(Me.GridEstado, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GridEstado As System.Windows.Forms.DataGridView
    Friend WithEvents Cmd_Cerrar As System.Windows.Forms.Button
    Friend WithEvents estadosdau_estado As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents estadosdau_hora As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents estadosdau_fecha As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents estadosdau_motivo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents estadosdau_obs As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents estadosdau_usuario As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
