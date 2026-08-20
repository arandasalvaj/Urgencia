<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_Diagnostico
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TXT_Descripcio = New System.Windows.Forms.TextBox()
        Me.grilla_resultado = New System.Windows.Forms.DataGridView()
        Me.ID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_rexrad_codigo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_rexrad_examen = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.dgCieHijo = New System.Windows.Forms.DataGridView()
        Me.Cod_Hijo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Desc_Hijo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.grilla_resultado, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.dgCieHijo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(63, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Descripcion"
        '
        'TXT_Descripcio
        '
        Me.TXT_Descripcio.Location = New System.Drawing.Point(81, 12)
        Me.TXT_Descripcio.Name = "TXT_Descripcio"
        Me.TXT_Descripcio.Size = New System.Drawing.Size(361, 20)
        Me.TXT_Descripcio.TabIndex = 1
        '
        'grilla_resultado
        '
        Me.grilla_resultado.AllowUserToAddRows = False
        Me.grilla_resultado.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grilla_resultado.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.grilla_resultado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grilla_resultado.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ID, Me.gr_rexrad_codigo, Me.gr_rexrad_examen})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grilla_resultado.DefaultCellStyle = DataGridViewCellStyle2
        Me.grilla_resultado.Location = New System.Drawing.Point(6, 19)
        Me.grilla_resultado.Name = "grilla_resultado"
        Me.grilla_resultado.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grilla_resultado.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.grilla_resultado.RowHeadersVisible = False
        Me.grilla_resultado.Size = New System.Drawing.Size(604, 129)
        Me.grilla_resultado.TabIndex = 6
        '
        'ID
        '
        Me.ID.HeaderText = "Id"
        Me.ID.Name = "ID"
        Me.ID.ReadOnly = True
        Me.ID.Visible = False
        '
        'gr_rexrad_codigo
        '
        Me.gr_rexrad_codigo.HeaderText = "Código"
        Me.gr_rexrad_codigo.Name = "gr_rexrad_codigo"
        Me.gr_rexrad_codigo.ReadOnly = True
        Me.gr_rexrad_codigo.Width = 80
        '
        'gr_rexrad_examen
        '
        Me.gr_rexrad_examen.HeaderText = "Descripcion"
        Me.gr_rexrad_examen.Name = "gr_rexrad_examen"
        Me.gr_rexrad_examen.ReadOnly = True
        Me.gr_rexrad_examen.Width = 500
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.grilla_resultado)
        Me.GroupBox1.Location = New System.Drawing.Point(11, 431)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(616, 164)
        Me.GroupBox1.TabIndex = 7
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Diagnóstico Cabecera"
        Me.GroupBox1.Visible = False
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.dgCieHijo)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 38)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(803, 364)
        Me.GroupBox2.TabIndex = 8
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Diagnóstico"
        '
        'dgCieHijo
        '
        Me.dgCieHijo.AllowUserToAddRows = False
        Me.dgCieHijo.AllowUserToDeleteRows = False
        Me.dgCieHijo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgCieHijo.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Cod_Hijo, Me.Desc_Hijo})
        Me.dgCieHijo.Location = New System.Drawing.Point(5, 20)
        Me.dgCieHijo.Name = "dgCieHijo"
        Me.dgCieHijo.ReadOnly = True
        Me.dgCieHijo.RowHeadersVisible = False
        Me.dgCieHijo.Size = New System.Drawing.Size(790, 338)
        Me.dgCieHijo.TabIndex = 0
        '
        'Cod_Hijo
        '
        Me.Cod_Hijo.HeaderText = "Código"
        Me.Cod_Hijo.Name = "Cod_Hijo"
        Me.Cod_Hijo.ReadOnly = True
        '
        'Desc_Hijo
        '
        Me.Desc_Hijo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Desc_Hijo.HeaderText = "Descripción"
        Me.Desc_Hijo.Name = "Desc_Hijo"
        Me.Desc_Hijo.ReadOnly = True
        '
        'FRM_Diagnostico
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(815, 409)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.TXT_Descripcio)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FRM_Diagnostico"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Diagnostico"
        CType(Me.grilla_resultado, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.dgCieHijo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TXT_Descripcio As System.Windows.Forms.TextBox
    Friend WithEvents grilla_resultado As System.Windows.Forms.DataGridView
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents gr_rexrad_codigo As DataGridViewTextBoxColumn
    Friend WithEvents gr_rexrad_examen As DataGridViewTextBoxColumn
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents dgCieHijo As DataGridView
    Friend WithEvents Cod_Hijo As DataGridViewTextBoxColumn
    Friend WithEvents Desc_Hijo As DataGridViewTextBoxColumn
End Class
