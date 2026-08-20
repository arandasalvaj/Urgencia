<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FRM_ListaFavorito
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_ListaFavorito))
        Me.dg_Favorito = New System.Windows.Forms.DataGridView()
        Me.lbTitulo = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblmaxCaracteres = New System.Windows.Forms.Label()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btn_Salir = New System.Windows.Forms.Button()
        Me.btn_ExportarFav = New System.Windows.Forms.Button()
        Me.cbArea = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.tbDescrion = New System.Windows.Forms.TextBox()
        Me.tbTitulo = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btn_grEgreso = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.bt_buscarCIE = New System.Windows.Forms.Button()
        Me.dgvCie10 = New System.Windows.Forms.DataGridView()
        Me.codigo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.descripcion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lb_descripcion = New System.Windows.Forms.Label()
        Me.lb_codigo = New System.Windows.Forms.Label()
        CType(Me.dg_Favorito, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.dgvCie10, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dg_Favorito
        '
        Me.dg_Favorito.AllowUserToDeleteRows = False
        Me.dg_Favorito.AllowUserToResizeColumns = False
        Me.dg_Favorito.AllowUserToResizeRows = False
        Me.dg_Favorito.BackgroundColor = System.Drawing.SystemColors.ActiveCaption
        Me.dg_Favorito.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg_Favorito.GridColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.dg_Favorito.Location = New System.Drawing.Point(12, 28)
        Me.dg_Favorito.Name = "dg_Favorito"
        Me.dg_Favorito.ReadOnly = True
        Me.dg_Favorito.Size = New System.Drawing.Size(720, 180)
        Me.dg_Favorito.TabIndex = 100
        '
        'lbTitulo
        '
        Me.lbTitulo.AutoSize = True
        Me.lbTitulo.Location = New System.Drawing.Point(9, 9)
        Me.lbTitulo.Name = "lbTitulo"
        Me.lbTitulo.Size = New System.Drawing.Size(84, 16)
        Me.lbTitulo.TabIndex = 1
        Me.lbTitulo.Text = "FAVORITOS"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblmaxCaracteres)
        Me.GroupBox1.Controls.Add(Me.btnDelete)
        Me.GroupBox1.Controls.Add(Me.btn_Salir)
        Me.GroupBox1.Controls.Add(Me.btn_ExportarFav)
        Me.GroupBox1.Controls.Add(Me.cbArea)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.tbDescrion)
        Me.GroupBox1.Controls.Add(Me.tbTitulo)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.btn_grEgreso)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 214)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(717, 224)
        Me.GroupBox1.TabIndex = 2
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
        'btnDelete
        '
        Me.btnDelete.Image = CType(resources.GetObject("btnDelete.Image"), System.Drawing.Image)
        Me.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDelete.Location = New System.Drawing.Point(194, 163)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(120, 44)
        Me.btnDelete.TabIndex = 67
        Me.btnDelete.Text = "Eliminar"
        Me.btnDelete.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btn_Salir
        '
        Me.btn_Salir.Image = CType(resources.GetObject("btn_Salir.Image"), System.Drawing.Image)
        Me.btn_Salir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_Salir.Location = New System.Drawing.Point(563, 163)
        Me.btn_Salir.Name = "btn_Salir"
        Me.btn_Salir.Size = New System.Drawing.Size(120, 44)
        Me.btn_Salir.TabIndex = 66
        Me.btn_Salir.Text = "Salir"
        Me.btn_Salir.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_Salir.UseVisualStyleBackColor = True
        '
        'btn_ExportarFav
        '
        Me.btn_ExportarFav.Image = CType(resources.GetObject("btn_ExportarFav.Image"), System.Drawing.Image)
        Me.btn_ExportarFav.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_ExportarFav.Location = New System.Drawing.Point(317, 163)
        Me.btn_ExportarFav.Name = "btn_ExportarFav"
        Me.btn_ExportarFav.Size = New System.Drawing.Size(120, 44)
        Me.btn_ExportarFav.TabIndex = 65
        Me.btn_ExportarFav.Text = "Exportar"
        Me.btn_ExportarFav.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_ExportarFav.UseVisualStyleBackColor = True
        '
        'cbArea
        '
        Me.cbArea.FormattingEnabled = True
        Me.cbArea.Items.AddRange(New Object() {"--INGRESE AREA--", "ALTA", "ANAMNESIS", "EXAMEN FISICO", "MEDICAMENTOS"})
        Me.cbArea.Location = New System.Drawing.Point(392, 27)
        Me.cbArea.Name = "cbArea"
        Me.cbArea.Size = New System.Drawing.Size(184, 24)
        Me.cbArea.TabIndex = 64
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(342, 30)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 16)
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
        Me.tbDescrion.Size = New System.Drawing.Size(582, 101)
        Me.tbDescrion.TabIndex = 62
        '
        'tbTitulo
        '
        Me.tbTitulo.CausesValidation = False
        Me.tbTitulo.Location = New System.Drawing.Point(101, 26)
        Me.tbTitulo.Name = "tbTitulo"
        Me.tbTitulo.Size = New System.Drawing.Size(226, 23)
        Me.tbTitulo.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(10, 59)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(89, 16)
        Me.Label2.TabIndex = 60
        Me.Label2.Text = "Descripción:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(51, 16)
        Me.Label1.TabIndex = 59
        Me.Label1.Text = "Titulo:"
        '
        'btn_grEgreso
        '
        Me.btn_grEgreso.Image = CType(resources.GetObject("btn_grEgreso.Image"), System.Drawing.Image)
        Me.btn_grEgreso.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_grEgreso.Location = New System.Drawing.Point(440, 163)
        Me.btn_grEgreso.Name = "btn_grEgreso"
        Me.btn_grEgreso.Size = New System.Drawing.Size(120, 44)
        Me.btn_grEgreso.TabIndex = 58
        Me.btn_grEgreso.Text = "Grabar"
        Me.btn_grEgreso.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_grEgreso.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lb_descripcion)
        Me.GroupBox2.Controls.Add(Me.lb_codigo)
        Me.GroupBox2.Controls.Add(Me.dgvCie10)
        Me.GroupBox2.Controls.Add(Me.bt_buscarCIE)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 455)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(717, 280)
        Me.GroupBox2.TabIndex = 101
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Favoritos Cie 10"
        '
        'bt_buscarCIE
        '
        Me.bt_buscarCIE.BackgroundImage = Global.Unidad_de_Emergencia.My.Resources.Resources.search1
        Me.bt_buscarCIE.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.bt_buscarCIE.Location = New System.Drawing.Point(13, 22)
        Me.bt_buscarCIE.Name = "bt_buscarCIE"
        Me.bt_buscarCIE.Size = New System.Drawing.Size(19, 19)
        Me.bt_buscarCIE.TabIndex = 70
        Me.bt_buscarCIE.UseVisualStyleBackColor = True
        '
        'dgvCie10
        '
        Me.dgvCie10.AllowUserToAddRows = False
        Me.dgvCie10.AllowUserToDeleteRows = False
        Me.dgvCie10.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvCie10.ColumnHeadersVisible = False
        Me.dgvCie10.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.codigo, Me.descripcion})
        Me.dgvCie10.Location = New System.Drawing.Point(13, 47)
        Me.dgvCie10.Name = "dgvCie10"
        Me.dgvCie10.ReadOnly = True
        Me.dgvCie10.RowHeadersVisible = False
        Me.dgvCie10.Size = New System.Drawing.Size(698, 97)
        Me.dgvCie10.TabIndex = 73
        '
        'codigo
        '
        Me.codigo.HeaderText = "Codigo"
        Me.codigo.Name = "codigo"
        Me.codigo.ReadOnly = True
        Me.codigo.Width = 50
        '
        'descripcion
        '
        Me.descripcion.HeaderText = "Descripcion"
        Me.descripcion.Name = "descripcion"
        Me.descripcion.ReadOnly = True
        Me.descripcion.Width = 395
        '
        'lb_descripcion
        '
        Me.lb_descripcion.AutoSize = True
        Me.lb_descripcion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lb_descripcion.Location = New System.Drawing.Point(80, 23)
        Me.lb_descripcion.Name = "lb_descripcion"
        Me.lb_descripcion.Size = New System.Drawing.Size(71, 16)
        Me.lb_descripcion.TabIndex = 75
        Me.lb_descripcion.Text = "---------"
        '
        'lb_codigo
        '
        Me.lb_codigo.AutoSize = True
        Me.lb_codigo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lb_codigo.Location = New System.Drawing.Point(38, 23)
        Me.lb_codigo.Name = "lb_codigo"
        Me.lb_codigo.Size = New System.Drawing.Size(36, 16)
        Me.lb_codigo.TabIndex = 74
        Me.lb_codigo.Text = "----"
        '
        'FRM_ListaFavorito
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(744, 761)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lbTitulo)
        Me.Controls.Add(Me.dg_Favorito)
        Me.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FRM_ListaFavorito"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "LISTA FAVORITO"
        CType(Me.dg_Favorito, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.dgvCie10, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dg_Favorito As DataGridView
    Friend WithEvents lbTitulo As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btn_grEgreso As Button
    Friend WithEvents tbTitulo As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents tbDescrion As TextBox
    Friend WithEvents cbArea As ComboBox
    Friend WithEvents btn_ExportarFav As Button
    Friend WithEvents btn_Salir As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents lblmaxCaracteres As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents bt_buscarCIE As Button
    Friend WithEvents dgvCie10 As DataGridView
    Friend WithEvents codigo As DataGridViewTextBoxColumn
    Friend WithEvents descripcion As DataGridViewTextBoxColumn
    Friend WithEvents lb_descripcion As Label
    Friend WithEvents lb_codigo As Label
End Class
