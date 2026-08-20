<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_LlamadoPacientes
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_LlamadoPacientes))
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.TAB_BoxText = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.calendario_llamadobox = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.rbtAtendidos = New System.Windows.Forms.RadioButton()
        Me.rbtHospitalizado = New System.Windows.Forms.RadioButton()
        Me.rbtEsperando = New System.Windows.Forms.RadioButton()
        Me.rbtSinDefinicion = New System.Windows.Forms.RadioButton()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnSalir = New System.Windows.Forms.Button()
        Me.btnExcel = New System.Windows.Forms.Button()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.GR_Pacientes = New System.Windows.Forms.DataGridView()
        Me.gr_llambox_dau = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_llambox_pac = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_llambox_edad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_llambox_tipoaten = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_llambox_motcon = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_llambox_motcod = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_llambox_detcon = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_llambox_fecha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_llambox_hora = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_llambox_categ = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_llambox_pacnum = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_llambox_box = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_llambox_espera = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_time_horas = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_camilla = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.GR_Pacientes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel2, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel3, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Panel2, 0, 1)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 3
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.72638!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 88.27361!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 67.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(1234, 811)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 2
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 29.31596!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70.68404!))
        Me.TableLayoutPanel2.Controls.Add(Me.Panel1, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.GroupBox1, 1, 0)
        Me.TableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(3, 3)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 1
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(1228, 81)
        Me.TableLayoutPanel2.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(353, 75)
        Me.Panel1.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.TAB_BoxText)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.calendario_llamadobox)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(353, 75)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Búsqueda"
        '
        'TAB_BoxText
        '
        Me.TAB_BoxText.BackColor = System.Drawing.Color.LightSteelBlue
        Me.TAB_BoxText.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_BoxText.FormattingEnabled = True
        Me.TAB_BoxText.Location = New System.Drawing.Point(108, 32)
        Me.TAB_BoxText.Name = "TAB_BoxText"
        Me.TAB_BoxText.Size = New System.Drawing.Size(145, 21)
        Me.TAB_BoxText.TabIndex = 6
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(108, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(85, 13)
        Me.Label2.TabIndex = 15
        Me.Label2.Text = "Box de Atención"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(10, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 13)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Fecha"
        '
        'calendario_llamadobox
        '
        Me.calendario_llamadobox.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.calendario_llamadobox.Location = New System.Drawing.Point(10, 32)
        Me.calendario_llamadobox.Name = "calendario_llamadobox"
        Me.calendario_llamadobox.Size = New System.Drawing.Size(85, 20)
        Me.calendario_llamadobox.TabIndex = 14
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rbtAtendidos)
        Me.GroupBox1.Controls.Add(Me.rbtHospitalizado)
        Me.GroupBox1.Controls.Add(Me.rbtEsperando)
        Me.GroupBox1.Controls.Add(Me.rbtSinDefinicion)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(362, 3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(863, 75)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Tipo de Búsqueda"
        '
        'rbtAtendidos
        '
        Me.rbtAtendidos.AutoSize = True
        Me.rbtAtendidos.Location = New System.Drawing.Point(134, 30)
        Me.rbtAtendidos.Name = "rbtAtendidos"
        Me.rbtAtendidos.Size = New System.Drawing.Size(122, 17)
        Me.rbtAtendidos.TabIndex = 7
        Me.rbtAtendidos.TabStop = True
        Me.rbtAtendidos.Text = "Pacientes Atendidos"
        Me.rbtAtendidos.UseVisualStyleBackColor = True
        '
        'rbtHospitalizado
        '
        Me.rbtHospitalizado.AutoSize = True
        Me.rbtHospitalizado.Location = New System.Drawing.Point(457, 30)
        Me.rbtHospitalizado.Name = "rbtHospitalizado"
        Me.rbtHospitalizado.Size = New System.Drawing.Size(231, 17)
        Me.rbtHospitalizado.TabIndex = 6
        Me.rbtHospitalizado.TabStop = True
        Me.rbtHospitalizado.Text = "Pacientes con indicacion de hospitalización"
        Me.rbtHospitalizado.UseVisualStyleBackColor = True
        '
        'rbtEsperando
        '
        Me.rbtEsperando.AutoSize = True
        Me.rbtEsperando.Location = New System.Drawing.Point(6, 30)
        Me.rbtEsperando.Name = "rbtEsperando"
        Me.rbtEsperando.Size = New System.Drawing.Size(121, 17)
        Me.rbtEsperando.TabIndex = 5
        Me.rbtEsperando.TabStop = True
        Me.rbtEsperando.Text = "Esperando Atención"
        Me.rbtEsperando.UseVisualStyleBackColor = True
        '
        'rbtSinDefinicion
        '
        Me.rbtSinDefinicion.AutoSize = True
        Me.rbtSinDefinicion.Location = New System.Drawing.Point(262, 30)
        Me.rbtSinDefinicion.Name = "rbtSinDefinicion"
        Me.rbtSinDefinicion.Size = New System.Drawing.Size(195, 17)
        Me.rbtSinDefinicion.TabIndex = 4
        Me.rbtSinDefinicion.TabStop = True
        Me.rbtSinDefinicion.Text = "Pacientes en atención sin definición"
        Me.rbtSinDefinicion.UseVisualStyleBackColor = True
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.ColumnCount = 6
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel3.Controls.Add(Me.btnSalir, 5, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.btnLimpiar, 4, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.btnExcel, 3, 0)
        Me.TableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(3, 746)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 1
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(1228, 62)
        Me.TableLayoutPanel3.TabIndex = 1
        '
        'btnSalir
        '
        Me.btnSalir.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnSalir.Image = CType(resources.GetObject("btnSalir.Image"), System.Drawing.Image)
        Me.btnSalir.Location = New System.Drawing.Point(1023, 3)
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(202, 56)
        Me.btnSalir.TabIndex = 0
        Me.btnSalir.Text = "Salir"
        Me.btnSalir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnSalir.UseVisualStyleBackColor = True
        '
        'btnExcel
        '
        Me.btnExcel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnExcel.Image = CType(resources.GetObject("btnExcel.Image"), System.Drawing.Image)
        Me.btnExcel.Location = New System.Drawing.Point(615, 3)
        Me.btnExcel.Name = "btnExcel"
        Me.btnExcel.Size = New System.Drawing.Size(198, 56)
        Me.btnExcel.TabIndex = 1
        Me.btnExcel.Text = "Exportar"
        Me.btnExcel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnExcel.UseVisualStyleBackColor = True
        Me.btnExcel.Visible = False
        '
        'btnLimpiar
        '
        Me.btnLimpiar.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnLimpiar.Image = CType(resources.GetObject("btnLimpiar.Image"), System.Drawing.Image)
        Me.btnLimpiar.Location = New System.Drawing.Point(819, 3)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(198, 56)
        Me.btnLimpiar.TabIndex = 2
        Me.btnLimpiar.Text = "Limpiar"
        Me.btnLimpiar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnLimpiar.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.GR_Pacientes)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(3, 90)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1228, 650)
        Me.Panel2.TabIndex = 2
        '
        'GR_Pacientes
        '
        Me.GR_Pacientes.AllowUserToAddRows = False
        Me.GR_Pacientes.AllowUserToDeleteRows = False
        Me.GR_Pacientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.GR_Pacientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.GR_Pacientes.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.gr_llambox_dau, Me.gr_llambox_pac, Me.gr_llambox_edad, Me.gr_llambox_tipoaten, Me.gr_llambox_motcon, Me.gr_llambox_motcod, Me.gr_llambox_detcon, Me.gr_llambox_fecha, Me.gr_llambox_hora, Me.gr_llambox_categ, Me.gr_llambox_pacnum, Me.gr_llambox_box, Me.gr_llambox_espera, Me.gr_time_horas, Me.gr_camilla})
        Me.GR_Pacientes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GR_Pacientes.Location = New System.Drawing.Point(0, 0)
        Me.GR_Pacientes.Name = "GR_Pacientes"
        Me.GR_Pacientes.ReadOnly = True
        Me.GR_Pacientes.RowHeadersVisible = False
        Me.GR_Pacientes.Size = New System.Drawing.Size(1228, 650)
        Me.GR_Pacientes.TabIndex = 5
        '
        'gr_llambox_dau
        '
        Me.gr_llambox_dau.FillWeight = 82.08123!
        Me.gr_llambox_dau.HeaderText = "DAU"
        Me.gr_llambox_dau.Name = "gr_llambox_dau"
        Me.gr_llambox_dau.ReadOnly = True
        '
        'gr_llambox_pac
        '
        Me.gr_llambox_pac.FillWeight = 279.1878!
        Me.gr_llambox_pac.HeaderText = "PACIENTE"
        Me.gr_llambox_pac.Name = "gr_llambox_pac"
        Me.gr_llambox_pac.ReadOnly = True
        '
        'gr_llambox_edad
        '
        Me.gr_llambox_edad.FillWeight = 82.08123!
        Me.gr_llambox_edad.HeaderText = "EDAD"
        Me.gr_llambox_edad.Name = "gr_llambox_edad"
        Me.gr_llambox_edad.ReadOnly = True
        '
        'gr_llambox_tipoaten
        '
        Me.gr_llambox_tipoaten.FillWeight = 82.08123!
        Me.gr_llambox_tipoaten.HeaderText = "TIPO ATEN."
        Me.gr_llambox_tipoaten.Name = "gr_llambox_tipoaten"
        Me.gr_llambox_tipoaten.ReadOnly = True
        '
        'gr_llambox_motcon
        '
        Me.gr_llambox_motcon.FillWeight = 82.08123!
        Me.gr_llambox_motcon.HeaderText = "MOT. CON."
        Me.gr_llambox_motcon.Name = "gr_llambox_motcon"
        Me.gr_llambox_motcon.ReadOnly = True
        '
        'gr_llambox_motcod
        '
        Me.gr_llambox_motcod.HeaderText = "MOT. COD."
        Me.gr_llambox_motcod.Name = "gr_llambox_motcod"
        Me.gr_llambox_motcod.ReadOnly = True
        Me.gr_llambox_motcod.Visible = False
        '
        'gr_llambox_detcon
        '
        Me.gr_llambox_detcon.FillWeight = 82.08123!
        Me.gr_llambox_detcon.HeaderText = "DET. CON."
        Me.gr_llambox_detcon.Name = "gr_llambox_detcon"
        Me.gr_llambox_detcon.ReadOnly = True
        '
        'gr_llambox_fecha
        '
        Me.gr_llambox_fecha.FillWeight = 82.08123!
        Me.gr_llambox_fecha.HeaderText = "FECHA"
        Me.gr_llambox_fecha.Name = "gr_llambox_fecha"
        Me.gr_llambox_fecha.ReadOnly = True
        '
        'gr_llambox_hora
        '
        Me.gr_llambox_hora.FillWeight = 82.08123!
        Me.gr_llambox_hora.HeaderText = "HORA"
        Me.gr_llambox_hora.Name = "gr_llambox_hora"
        Me.gr_llambox_hora.ReadOnly = True
        '
        'gr_llambox_categ
        '
        Me.gr_llambox_categ.FillWeight = 82.08123!
        Me.gr_llambox_categ.HeaderText = "CATEG."
        Me.gr_llambox_categ.Name = "gr_llambox_categ"
        Me.gr_llambox_categ.ReadOnly = True
        '
        'gr_llambox_pacnum
        '
        Me.gr_llambox_pacnum.HeaderText = "PAC_PAC_Numero"
        Me.gr_llambox_pacnum.Name = "gr_llambox_pacnum"
        Me.gr_llambox_pacnum.ReadOnly = True
        Me.gr_llambox_pacnum.Visible = False
        '
        'gr_llambox_box
        '
        Me.gr_llambox_box.HeaderText = "BOX"
        Me.gr_llambox_box.Name = "gr_llambox_box"
        Me.gr_llambox_box.ReadOnly = True
        Me.gr_llambox_box.Visible = False
        '
        'gr_llambox_espera
        '
        Me.gr_llambox_espera.FillWeight = 82.08123!
        Me.gr_llambox_espera.HeaderText = "TIEMPO ESPERA (MIN)"
        Me.gr_llambox_espera.Name = "gr_llambox_espera"
        Me.gr_llambox_espera.ReadOnly = True
        '
        'gr_time_horas
        '
        Me.gr_time_horas.FillWeight = 82.08123!
        Me.gr_time_horas.HeaderText = "TIEMPO ESPERA (HR)"
        Me.gr_time_horas.Name = "gr_time_horas"
        Me.gr_time_horas.ReadOnly = True
        '
        'gr_camilla
        '
        Me.gr_camilla.HeaderText = "CAMILLA"
        Me.gr_camilla.Name = "gr_camilla"
        Me.gr_camilla.ReadOnly = True
        Me.gr_camilla.Visible = False
        '
        'FRM_LlamadoPacientes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1234, 811)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_LlamadoPacientes"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Visualizador"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.GR_Pacientes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents btnSalir As Button
    Friend WithEvents btnExcel As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents calendario_llamadobox As DateTimePicker
    Friend WithEvents TAB_BoxText As ComboBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rbtAtendidos As RadioButton
    Friend WithEvents rbtHospitalizado As RadioButton
    Friend WithEvents rbtEsperando As RadioButton
    Friend WithEvents rbtSinDefinicion As RadioButton
    Friend WithEvents Panel2 As Panel
    Friend WithEvents GR_Pacientes As DataGridView
    Friend WithEvents btnLimpiar As Button
    Friend WithEvents gr_llambox_dau As DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_pac As DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_edad As DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_tipoaten As DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_motcon As DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_motcod As DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_detcon As DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_fecha As DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_hora As DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_categ As DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_pacnum As DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_box As DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_espera As DataGridViewTextBoxColumn
    Friend WithEvents gr_time_horas As DataGridViewTextBoxColumn
    Friend WithEvents gr_camilla As DataGridViewTextBoxColumn
End Class
