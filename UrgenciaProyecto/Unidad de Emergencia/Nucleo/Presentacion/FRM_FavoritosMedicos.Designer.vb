<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FRM_FavoritosMedicos
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_FavoritosMedicos))
        Me.dgvFavorito = New System.Windows.Forms.DataGridView()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblmaxCaracteres = New System.Windows.Forms.Label()
        Me.cbArea = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.tbDescrion = New System.Windows.Forms.TextBox()
        Me.tbTitulo = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lbTitulo = New System.Windows.Forms.Label()
        Me.btn_Salir = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btn_Grabar = New System.Windows.Forms.Button()
        Me.btn_ExportarFav = New System.Windows.Forms.Button()
        Me.btn_limpiar = New System.Windows.Forms.Button()
        Me.dgv_codigo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgv_titulo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgv_descripcion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgv_area = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.dgvFavorito, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvFavorito
        '
        Me.dgvFavorito.AllowUserToAddRows = False
        Me.dgvFavorito.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvFavorito.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvFavorito.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvFavorito.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgv_codigo, Me.dgv_titulo, Me.dgv_descripcion, Me.dgv_area})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvFavorito.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvFavorito.Location = New System.Drawing.Point(12, 37)
        Me.dgvFavorito.Name = "dgvFavorito"
        Me.dgvFavorito.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvFavorito.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvFavorito.RowHeadersVisible = False
        Me.dgvFavorito.Size = New System.Drawing.Size(857, 180)
        Me.dgvFavorito.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblmaxCaracteres)
        Me.GroupBox1.Controls.Add(Me.cbArea)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.tbDescrion)
        Me.GroupBox1.Controls.Add(Me.tbTitulo)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 225)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(857, 229)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Nuevo Favorito"
        '
        'lblmaxCaracteres
        '
        Me.lblmaxCaracteres.AutoSize = True
        Me.lblmaxCaracteres.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmaxCaracteres.Location = New System.Drawing.Point(582, 33)
        Me.lblmaxCaracteres.Name = "lblmaxCaracteres"
        Me.lblmaxCaracteres.Size = New System.Drawing.Size(0, 13)
        Me.lblmaxCaracteres.TabIndex = 68
        '
        'cbArea
        '
        Me.cbArea.FormattingEnabled = True
        Me.cbArea.Items.AddRange(New Object() {"--INGRESE AREA--", "ALTA", "ANAMNESIS", "EXAMEN FISICO", "MEDICAMENTOS"})
        Me.cbArea.Location = New System.Drawing.Point(392, 27)
        Me.cbArea.Name = "cbArea"
        Me.cbArea.Size = New System.Drawing.Size(184, 21)
        Me.cbArea.TabIndex = 64
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(342, 30)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(32, 13)
        Me.Label3.TabIndex = 63
        Me.Label3.Text = "Área:"
        '
        'tbDescrion
        '
        Me.tbDescrion.Location = New System.Drawing.Point(101, 56)
        Me.tbDescrion.MaxLength = 3000
        Me.tbDescrion.Multiline = True
        Me.tbDescrion.Name = "tbDescrion"
        Me.tbDescrion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.tbDescrion.Size = New System.Drawing.Size(741, 156)
        Me.tbDescrion.TabIndex = 62
        '
        'tbTitulo
        '
        Me.tbTitulo.CausesValidation = False
        Me.tbTitulo.Location = New System.Drawing.Point(101, 26)
        Me.tbTitulo.Name = "tbTitulo"
        Me.tbTitulo.Size = New System.Drawing.Size(226, 20)
        Me.tbTitulo.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(10, 59)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(66, 13)
        Me.Label2.TabIndex = 60
        Me.Label2.Text = "Descripción:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(36, 13)
        Me.Label1.TabIndex = 59
        Me.Label1.Text = "Titulo:"
        '
        'lbTitulo
        '
        Me.lbTitulo.AutoSize = True
        Me.lbTitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTitulo.Location = New System.Drawing.Point(12, 11)
        Me.lbTitulo.Name = "lbTitulo"
        Me.lbTitulo.Size = New System.Drawing.Size(85, 16)
        Me.lbTitulo.TabIndex = 69
        Me.lbTitulo.Text = "FAVORITOS"
        '
        'btn_Salir
        '
        Me.btn_Salir.BackColor = System.Drawing.SystemColors.Window
        Me.btn_Salir.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_Salir.Image = CType(resources.GetObject("btn_Salir.Image"), System.Drawing.Image)
        Me.btn_Salir.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btn_Salir.Location = New System.Drawing.Point(757, 460)
        Me.btn_Salir.Name = "btn_Salir"
        Me.btn_Salir.Size = New System.Drawing.Size(112, 45)
        Me.btn_Salir.TabIndex = 66
        Me.btn_Salir.Text = "SALIR"
        Me.btn_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_Salir.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.SystemColors.Window
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Image = CType(resources.GetObject("btnDelete.Image"), System.Drawing.Image)
        Me.btnDelete.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnDelete.Location = New System.Drawing.Point(403, 460)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(112, 45)
        Me.btnDelete.TabIndex = 67
        Me.btnDelete.Text = "ELIMINAR"
        Me.btnDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btn_Grabar
        '
        Me.btn_Grabar.BackColor = System.Drawing.SystemColors.Window
        Me.btn_Grabar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_Grabar.Image = CType(resources.GetObject("btn_Grabar.Image"), System.Drawing.Image)
        Me.btn_Grabar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btn_Grabar.Location = New System.Drawing.Point(639, 460)
        Me.btn_Grabar.Name = "btn_Grabar"
        Me.btn_Grabar.Size = New System.Drawing.Size(112, 45)
        Me.btn_Grabar.TabIndex = 58
        Me.btn_Grabar.Text = "GRABAR"
        Me.btn_Grabar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_Grabar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_Grabar.UseVisualStyleBackColor = False
        '
        'btn_ExportarFav
        '
        Me.btn_ExportarFav.BackColor = System.Drawing.SystemColors.Window
        Me.btn_ExportarFav.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_ExportarFav.Image = CType(resources.GetObject("btn_ExportarFav.Image"), System.Drawing.Image)
        Me.btn_ExportarFav.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btn_ExportarFav.Location = New System.Drawing.Point(521, 460)
        Me.btn_ExportarFav.Name = "btn_ExportarFav"
        Me.btn_ExportarFav.Size = New System.Drawing.Size(112, 45)
        Me.btn_ExportarFav.TabIndex = 65
        Me.btn_ExportarFav.Text = "EXPORTAR"
        Me.btn_ExportarFav.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_ExportarFav.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_ExportarFav.UseVisualStyleBackColor = False
        '
        'btn_limpiar
        '
        Me.btn_limpiar.BackColor = System.Drawing.SystemColors.Window
        Me.btn_limpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_limpiar.ForeColor = System.Drawing.Color.Black
        Me.btn_limpiar.Image = CType(resources.GetObject("btn_limpiar.Image"), System.Drawing.Image)
        Me.btn_limpiar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btn_limpiar.Location = New System.Drawing.Point(285, 460)
        Me.btn_limpiar.Name = "btn_limpiar"
        Me.btn_limpiar.Size = New System.Drawing.Size(112, 45)
        Me.btn_limpiar.TabIndex = 68
        Me.btn_limpiar.Text = "LIMPIAR CAMPOS"
        Me.btn_limpiar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_limpiar.UseVisualStyleBackColor = False
        '
        'dgv_codigo
        '
        Me.dgv_codigo.HeaderText = "Código"
        Me.dgv_codigo.Name = "dgv_codigo"
        Me.dgv_codigo.ReadOnly = True
        Me.dgv_codigo.Width = 50
        '
        'dgv_titulo
        '
        Me.dgv_titulo.HeaderText = "Titulo"
        Me.dgv_titulo.Name = "dgv_titulo"
        Me.dgv_titulo.ReadOnly = True
        Me.dgv_titulo.Width = 150
        '
        'dgv_descripcion
        '
        Me.dgv_descripcion.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.dgv_descripcion.HeaderText = "Descripción"
        Me.dgv_descripcion.Name = "dgv_descripcion"
        Me.dgv_descripcion.ReadOnly = True
        '
        'dgv_area
        '
        Me.dgv_area.HeaderText = "Área"
        Me.dgv_area.Name = "dgv_area"
        Me.dgv_area.ReadOnly = True
        Me.dgv_area.Width = 150
        '
        'FRM_FavoritosMedicos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PaleGoldenrod
        Me.ClientSize = New System.Drawing.Size(889, 517)
        Me.ControlBox = False
        Me.Controls.Add(Me.btn_ExportarFav)
        Me.Controls.Add(Me.btn_Grabar)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btn_Salir)
        Me.Controls.Add(Me.lbTitulo)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btn_limpiar)
        Me.Controls.Add(Me.dgvFavorito)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_FavoritosMedicos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Lista de Favoritos"
        CType(Me.dgvFavorito, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvFavorito As DataGridView
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblmaxCaracteres As Label
    Friend WithEvents cbArea As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents tbDescrion As TextBox
    Friend WithEvents tbTitulo As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnDelete As Button
    Friend WithEvents btn_Salir As Button
    Friend WithEvents btn_ExportarFav As Button
    Friend WithEvents btn_Grabar As Button
    Friend WithEvents lbTitulo As Label
    Friend WithEvents btn_limpiar As Button
    Friend WithEvents dgv_codigo As DataGridViewTextBoxColumn
    Friend WithEvents dgv_titulo As DataGridViewTextBoxColumn
    Friend WithEvents dgv_descripcion As DataGridViewTextBoxColumn
    Friend WithEvents dgv_area As DataGridViewTextBoxColumn
End Class
