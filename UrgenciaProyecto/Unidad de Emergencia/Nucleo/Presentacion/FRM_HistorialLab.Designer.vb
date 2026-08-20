<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_HistorialLab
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.DataGrid_ExRealiLab = New System.Windows.Forms.DataGridView()
        Me.gr_exlab_numero = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_exlab_fecha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_exlab_hora = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_exlab_examen = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_exlab_profesional = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DataGrid_ExRealiLab, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGrid_ExRealiLab
        '
        Me.DataGrid_ExRealiLab.AllowUserToAddRows = False
        Me.DataGrid_ExRealiLab.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGrid_ExRealiLab.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGrid_ExRealiLab.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGrid_ExRealiLab.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.gr_exlab_numero, Me.gr_exlab_fecha, Me.gr_exlab_hora, Me.gr_exlab_examen, Me.gr_exlab_profesional})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGrid_ExRealiLab.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGrid_ExRealiLab.Location = New System.Drawing.Point(12, 12)
        Me.DataGrid_ExRealiLab.Name = "DataGrid_ExRealiLab"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGrid_ExRealiLab.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.DataGrid_ExRealiLab.RowHeadersVisible = False
        Me.DataGrid_ExRealiLab.Size = New System.Drawing.Size(600, 237)
        Me.DataGrid_ExRealiLab.TabIndex = 1
        '
        'gr_exlab_numero
        '
        Me.gr_exlab_numero.HeaderText = "Numero"
        Me.gr_exlab_numero.Name = "gr_exlab_numero"
        Me.gr_exlab_numero.ReadOnly = True
        Me.gr_exlab_numero.Visible = False
        '
        'gr_exlab_fecha
        '
        Me.gr_exlab_fecha.HeaderText = "Fecha"
        Me.gr_exlab_fecha.Name = "gr_exlab_fecha"
        Me.gr_exlab_fecha.ReadOnly = True
        Me.gr_exlab_fecha.Width = 80
        '
        'gr_exlab_hora
        '
        Me.gr_exlab_hora.HeaderText = "Hora"
        Me.gr_exlab_hora.Name = "gr_exlab_hora"
        Me.gr_exlab_hora.ReadOnly = True
        Me.gr_exlab_hora.Width = 60
        '
        'gr_exlab_examen
        '
        Me.gr_exlab_examen.HeaderText = "Examen"
        Me.gr_exlab_examen.Name = "gr_exlab_examen"
        Me.gr_exlab_examen.ReadOnly = True
        Me.gr_exlab_examen.Width = 260
        '
        'gr_exlab_profesional
        '
        Me.gr_exlab_profesional.HeaderText = "Profesional"
        Me.gr_exlab_profesional.Name = "gr_exlab_profesional"
        Me.gr_exlab_profesional.ReadOnly = True
        Me.gr_exlab_profesional.Width = 184
        '
        'FRM_HistorialLab
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(624, 261)
        Me.Controls.Add(Me.DataGrid_ExRealiLab)
        Me.Name = "FRM_HistorialLab"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Examenes Realizados Laboratorio"
        CType(Me.DataGrid_ExRealiLab, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DataGrid_ExRealiLab As System.Windows.Forms.DataGridView
    Friend WithEvents gr_exlab_numero As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_exlab_fecha As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_exlab_hora As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_exlab_examen As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_exlab_profesional As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
