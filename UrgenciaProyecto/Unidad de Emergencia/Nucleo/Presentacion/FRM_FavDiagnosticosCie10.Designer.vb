<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_FavDiagnosticosCie10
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_FavDiagnosticosCie10))
        Me.btn_Cie10 = New System.Windows.Forms.Button()
        Me.btn_deleteCie = New System.Windows.Forms.Button()
        Me.btn_egreso = New System.Windows.Forms.Button()
        Me.dgv_FavCie10 = New System.Windows.Forms.DataGridView()
        Me.dgv_ciecodigo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgv_cieDetalle = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btn_adjuntar = New System.Windows.Forms.Button()
        Me.lbTitulo = New System.Windows.Forms.Label()
        Me.btn_salir = New System.Windows.Forms.Button()
        CType(Me.dgv_FavCie10, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btn_Cie10
        '
        Me.btn_Cie10.BackColor = System.Drawing.Color.SteelBlue
        Me.btn_Cie10.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_Cie10.ForeColor = System.Drawing.Color.White
        Me.btn_Cie10.Location = New System.Drawing.Point(19, 425)
        Me.btn_Cie10.Name = "btn_Cie10"
        Me.btn_Cie10.Size = New System.Drawing.Size(79, 44)
        Me.btn_Cie10.TabIndex = 70
        Me.btn_Cie10.Text = "FAVORITO CIE 10"
        Me.btn_Cie10.UseVisualStyleBackColor = False
        '
        'btn_deleteCie
        '
        Me.btn_deleteCie.BackColor = System.Drawing.Color.Red
        Me.btn_deleteCie.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_deleteCie.ForeColor = System.Drawing.Color.White
        Me.btn_deleteCie.Location = New System.Drawing.Point(434, 425)
        Me.btn_deleteCie.Name = "btn_deleteCie"
        Me.btn_deleteCie.Size = New System.Drawing.Size(97, 44)
        Me.btn_deleteCie.TabIndex = 73
        Me.btn_deleteCie.Text = "ELIMINAR REGISTRO"
        Me.btn_deleteCie.UseVisualStyleBackColor = False
        '
        'btn_egreso
        '
        Me.btn_egreso.BackColor = System.Drawing.Color.SteelBlue
        Me.btn_egreso.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_egreso.ForeColor = System.Drawing.Color.White
        Me.btn_egreso.Location = New System.Drawing.Point(537, 425)
        Me.btn_egreso.Name = "btn_egreso"
        Me.btn_egreso.Size = New System.Drawing.Size(97, 44)
        Me.btn_egreso.TabIndex = 74
        Me.btn_egreso.Text = "ADJUNTAR EN EGRESO"
        Me.btn_egreso.UseVisualStyleBackColor = False
        '
        'dgv_FavCie10
        '
        Me.dgv_FavCie10.AllowUserToAddRows = False
        Me.dgv_FavCie10.AllowUserToDeleteRows = False
        Me.dgv_FavCie10.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_FavCie10.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgv_ciecodigo, Me.dgv_cieDetalle})
        Me.dgv_FavCie10.Location = New System.Drawing.Point(19, 37)
        Me.dgv_FavCie10.Name = "dgv_FavCie10"
        Me.dgv_FavCie10.ReadOnly = True
        Me.dgv_FavCie10.RowHeadersVisible = False
        Me.dgv_FavCie10.Size = New System.Drawing.Size(803, 382)
        Me.dgv_FavCie10.TabIndex = 71
        '
        'dgv_ciecodigo
        '
        Me.dgv_ciecodigo.HeaderText = "Codigo"
        Me.dgv_ciecodigo.Name = "dgv_ciecodigo"
        Me.dgv_ciecodigo.ReadOnly = True
        '
        'dgv_cieDetalle
        '
        Me.dgv_cieDetalle.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.dgv_cieDetalle.HeaderText = "Descripción"
        Me.dgv_cieDetalle.Name = "dgv_cieDetalle"
        Me.dgv_cieDetalle.ReadOnly = True
        '
        'btn_adjuntar
        '
        Me.btn_adjuntar.BackColor = System.Drawing.Color.SteelBlue
        Me.btn_adjuntar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_adjuntar.ForeColor = System.Drawing.Color.White
        Me.btn_adjuntar.Location = New System.Drawing.Point(640, 425)
        Me.btn_adjuntar.Name = "btn_adjuntar"
        Me.btn_adjuntar.Size = New System.Drawing.Size(97, 44)
        Me.btn_adjuntar.TabIndex = 72
        Me.btn_adjuntar.Text = "ADJUNTAR EN DIAGNOSTICO"
        Me.btn_adjuntar.UseVisualStyleBackColor = False
        '
        'lbTitulo
        '
        Me.lbTitulo.AutoSize = True
        Me.lbTitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTitulo.Location = New System.Drawing.Point(16, 10)
        Me.lbTitulo.Name = "lbTitulo"
        Me.lbTitulo.Size = New System.Drawing.Size(85, 16)
        Me.lbTitulo.TabIndex = 77
        Me.lbTitulo.Text = "FAVORITOS"
        '
        'btn_salir
        '
        Me.btn_salir.BackColor = System.Drawing.Color.SteelBlue
        Me.btn_salir.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_salir.ForeColor = System.Drawing.Color.White
        Me.btn_salir.Location = New System.Drawing.Point(743, 425)
        Me.btn_salir.Name = "btn_salir"
        Me.btn_salir.Size = New System.Drawing.Size(79, 44)
        Me.btn_salir.TabIndex = 78
        Me.btn_salir.Text = "SALIR"
        Me.btn_salir.UseVisualStyleBackColor = False
        '
        'FRM_FavDiagnosticosCie10
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PaleGoldenrod
        Me.ClientSize = New System.Drawing.Size(841, 480)
        Me.ControlBox = False
        Me.Controls.Add(Me.btn_salir)
        Me.Controls.Add(Me.btn_deleteCie)
        Me.Controls.Add(Me.btn_Cie10)
        Me.Controls.Add(Me.btn_egreso)
        Me.Controls.Add(Me.lbTitulo)
        Me.Controls.Add(Me.btn_adjuntar)
        Me.Controls.Add(Me.dgv_FavCie10)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "FRM_FavDiagnosticosCie10"
        Me.RightToLeftLayout = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FAVORITOS DIAGNOSTICO CIE 10"
        CType(Me.dgv_FavCie10, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btn_Cie10 As Button
    Friend WithEvents btn_deleteCie As Button
    Friend WithEvents btn_egreso As Button
    Friend WithEvents dgv_FavCie10 As DataGridView
    Friend WithEvents dgv_ciecodigo As DataGridViewTextBoxColumn
    Friend WithEvents dgv_cieDetalle As DataGridViewTextBoxColumn
    Friend WithEvents btn_adjuntar As Button
    Friend WithEvents lbTitulo As Label
    Friend WithEvents btn_salir As Button
End Class
