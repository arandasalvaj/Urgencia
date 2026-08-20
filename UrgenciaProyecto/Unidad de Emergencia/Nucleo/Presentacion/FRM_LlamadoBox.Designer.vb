<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_LlamadoBox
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_LlamadoBox))
        Me.GR_Pacientes = New System.Windows.Forms.DataGridView()
        Me.TAB_BoxText = New System.Windows.Forms.ComboBox()
        Me.BT_SacarVentLlamado = New System.Windows.Forms.Button()
        Me.BT_AnularDAU = New System.Windows.Forms.Button()
        Me.BT_ImprimirDau = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.calendario_llamadobox = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.rbtAtendidos = New System.Windows.Forms.RadioButton()
        Me.rbtHospitalizado = New System.Windows.Forms.RadioButton()
        Me.rbtEsperando = New System.Windows.Forms.RadioButton()
        Me.rbtSinDefinicion = New System.Windows.Forms.RadioButton()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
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
        Me.BT_Salir = New System.Windows.Forms.Button()
        CType(Me.GR_Pacientes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GR_Pacientes
        '
        Me.GR_Pacientes.AllowUserToAddRows = False
        Me.GR_Pacientes.AllowUserToDeleteRows = False
        Me.GR_Pacientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.GR_Pacientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.GR_Pacientes.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.gr_llambox_dau, Me.gr_llambox_pac, Me.gr_llambox_edad, Me.gr_llambox_tipoaten, Me.gr_llambox_motcon, Me.gr_llambox_motcod, Me.gr_llambox_detcon, Me.gr_llambox_fecha, Me.gr_llambox_hora, Me.gr_llambox_categ, Me.gr_llambox_pacnum, Me.gr_llambox_box, Me.gr_llambox_espera, Me.gr_time_horas, Me.gr_camilla})
        Me.GR_Pacientes.Location = New System.Drawing.Point(3, 77)
        Me.GR_Pacientes.Name = "GR_Pacientes"
        Me.GR_Pacientes.ReadOnly = True
        Me.GR_Pacientes.RowHeadersVisible = False
        Me.GR_Pacientes.Size = New System.Drawing.Size(1072, 390)
        Me.GR_Pacientes.TabIndex = 4
        '
        'TAB_BoxText
        '
        Me.TAB_BoxText.BackColor = System.Drawing.Color.LightSteelBlue
        Me.TAB_BoxText.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_BoxText.FormattingEnabled = True
        Me.TAB_BoxText.Location = New System.Drawing.Point(111, 32)
        Me.TAB_BoxText.Name = "TAB_BoxText"
        Me.TAB_BoxText.Size = New System.Drawing.Size(145, 21)
        Me.TAB_BoxText.TabIndex = 6
        '
        'BT_SacarVentLlamado
        '
        Me.BT_SacarVentLlamado.Location = New System.Drawing.Point(3, 3)
        Me.BT_SacarVentLlamado.Name = "BT_SacarVentLlamado"
        Me.BT_SacarVentLlamado.Size = New System.Drawing.Size(127, 23)
        Me.BT_SacarVentLlamado.TabIndex = 9
        Me.BT_SacarVentLlamado.Text = "Sacar de Llamado Box"
        Me.BT_SacarVentLlamado.UseVisualStyleBackColor = True
        Me.BT_SacarVentLlamado.Visible = False
        '
        'BT_AnularDAU
        '
        Me.BT_AnularDAU.Location = New System.Drawing.Point(150, 3)
        Me.BT_AnularDAU.Name = "BT_AnularDAU"
        Me.BT_AnularDAU.Size = New System.Drawing.Size(108, 23)
        Me.BT_AnularDAU.TabIndex = 10
        Me.BT_AnularDAU.Text = "Anular DAU"
        Me.BT_AnularDAU.UseVisualStyleBackColor = True
        Me.BT_AnularDAU.Visible = False
        '
        'BT_ImprimirDau
        '
        Me.BT_ImprimirDau.Location = New System.Drawing.Point(288, 3)
        Me.BT_ImprimirDau.Name = "BT_ImprimirDau"
        Me.BT_ImprimirDau.Size = New System.Drawing.Size(108, 23)
        Me.BT_ImprimirDau.TabIndex = 11
        Me.BT_ImprimirDau.Text = "Imprimir DAU"
        Me.BT_ImprimirDau.UseVisualStyleBackColor = True
        Me.BT_ImprimirDau.Visible = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.calendario_llamadobox)
        Me.GroupBox1.Controls.Add(Me.TAB_BoxText)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(275, 62)
        Me.GroupBox1.TabIndex = 13
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Busqueda"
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
        Me.Label1.Location = New System.Drawing.Point(6, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 13)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Fecha"
        '
        'calendario_llamadobox
        '
        Me.calendario_llamadobox.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.calendario_llamadobox.Location = New System.Drawing.Point(6, 32)
        Me.calendario_llamadobox.Name = "calendario_llamadobox"
        Me.calendario_llamadobox.Size = New System.Drawing.Size(85, 20)
        Me.calendario_llamadobox.TabIndex = 14
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.rbtAtendidos)
        Me.GroupBox2.Controls.Add(Me.rbtHospitalizado)
        Me.GroupBox2.Controls.Add(Me.rbtEsperando)
        Me.GroupBox2.Controls.Add(Me.rbtSinDefinicion)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.Location = New System.Drawing.Point(284, 3)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(785, 62)
        Me.GroupBox2.TabIndex = 14
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Tipo de Búsqueda"
        '
        'rbtAtendidos
        '
        Me.rbtAtendidos.AutoSize = True
        Me.rbtAtendidos.Location = New System.Drawing.Point(144, 32)
        Me.rbtAtendidos.Name = "rbtAtendidos"
        Me.rbtAtendidos.Size = New System.Drawing.Size(122, 17)
        Me.rbtAtendidos.TabIndex = 3
        Me.rbtAtendidos.TabStop = True
        Me.rbtAtendidos.Text = "Pacientes Atendidos"
        Me.rbtAtendidos.UseVisualStyleBackColor = True
        '
        'rbtHospitalizado
        '
        Me.rbtHospitalizado.AutoSize = True
        Me.rbtHospitalizado.Location = New System.Drawing.Point(430, 32)
        Me.rbtHospitalizado.Name = "rbtHospitalizado"
        Me.rbtHospitalizado.Size = New System.Drawing.Size(231, 17)
        Me.rbtHospitalizado.TabIndex = 2
        Me.rbtHospitalizado.TabStop = True
        Me.rbtHospitalizado.Text = "Pacientes con indicacion de hospitalización"
        Me.rbtHospitalizado.UseVisualStyleBackColor = True
        '
        'rbtEsperando
        '
        Me.rbtEsperando.AutoSize = True
        Me.rbtEsperando.Location = New System.Drawing.Point(16, 32)
        Me.rbtEsperando.Name = "rbtEsperando"
        Me.rbtEsperando.Size = New System.Drawing.Size(121, 17)
        Me.rbtEsperando.TabIndex = 1
        Me.rbtEsperando.TabStop = True
        Me.rbtEsperando.Text = "Esperando Atención"
        Me.rbtEsperando.UseVisualStyleBackColor = True
        '
        'rbtSinDefinicion
        '
        Me.rbtSinDefinicion.AutoSize = True
        Me.rbtSinDefinicion.Location = New System.Drawing.Point(272, 32)
        Me.rbtSinDefinicion.Name = "rbtSinDefinicion"
        Me.rbtSinDefinicion.Size = New System.Drawing.Size(150, 17)
        Me.rbtSinDefinicion.TabIndex = 0
        Me.rbtSinDefinicion.TabStop = True
        Me.rbtSinDefinicion.Text = "Pacientes sin ser definidos"
        Me.rbtSinDefinicion.UseVisualStyleBackColor = True
        '
        'Timer1
        '
        Me.Timer1.Interval = 120000
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel2, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel3, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.GR_Pacientes, 0, 1)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 3
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15.74468!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 84.25532!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(1078, 523)
        Me.TableLayoutPanel1.TabIndex = 15
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 2
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.30597!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 73.69403!))
        Me.TableLayoutPanel2.Controls.Add(Me.GroupBox2, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.GroupBox1, 0, 0)
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(3, 3)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 1
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(1072, 68)
        Me.TableLayoutPanel2.TabIndex = 0
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.ColumnCount = 4
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13.79843!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.92999!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58.08848!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15.18309!))
        Me.TableLayoutPanel3.Controls.Add(Me.BT_Salir, 3, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.BT_ImprimirDau, 2, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.BT_SacarVentLlamado, 0, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.BT_AnularDAU, 1, 0)
        Me.TableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(3, 473)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 1
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(1072, 47)
        Me.TableLayoutPanel3.TabIndex = 5
        '
        'gr_llambox_dau
        '
        Me.gr_llambox_dau.HeaderText = "DAU"
        Me.gr_llambox_dau.Name = "gr_llambox_dau"
        Me.gr_llambox_dau.ReadOnly = True
        '
        'gr_llambox_pac
        '
        Me.gr_llambox_pac.HeaderText = "PACIENTE"
        Me.gr_llambox_pac.Name = "gr_llambox_pac"
        Me.gr_llambox_pac.ReadOnly = True
        '
        'gr_llambox_edad
        '
        Me.gr_llambox_edad.HeaderText = "EDAD"
        Me.gr_llambox_edad.Name = "gr_llambox_edad"
        Me.gr_llambox_edad.ReadOnly = True
        '
        'gr_llambox_tipoaten
        '
        Me.gr_llambox_tipoaten.HeaderText = "TIPO ATEN."
        Me.gr_llambox_tipoaten.Name = "gr_llambox_tipoaten"
        Me.gr_llambox_tipoaten.ReadOnly = True
        '
        'gr_llambox_motcon
        '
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
        Me.gr_llambox_detcon.HeaderText = "DET. CON."
        Me.gr_llambox_detcon.Name = "gr_llambox_detcon"
        Me.gr_llambox_detcon.ReadOnly = True
        '
        'gr_llambox_fecha
        '
        Me.gr_llambox_fecha.HeaderText = "FECHA"
        Me.gr_llambox_fecha.Name = "gr_llambox_fecha"
        Me.gr_llambox_fecha.ReadOnly = True
        '
        'gr_llambox_hora
        '
        Me.gr_llambox_hora.HeaderText = "HORA"
        Me.gr_llambox_hora.Name = "gr_llambox_hora"
        Me.gr_llambox_hora.ReadOnly = True
        '
        'gr_llambox_categ
        '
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
        Me.gr_llambox_espera.HeaderText = "TIEMPO ESPERA (MIN)"
        Me.gr_llambox_espera.Name = "gr_llambox_espera"
        Me.gr_llambox_espera.ReadOnly = True
        '
        'gr_time_horas
        '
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
        'BT_Salir
        '
        Me.BT_Salir.Dock = System.Windows.Forms.DockStyle.Fill
        Me.BT_Salir.Image = CType(resources.GetObject("BT_Salir.Image"), System.Drawing.Image)
        Me.BT_Salir.Location = New System.Drawing.Point(910, 3)
        Me.BT_Salir.Name = "BT_Salir"
        Me.BT_Salir.Size = New System.Drawing.Size(159, 41)
        Me.BT_Salir.TabIndex = 12
        Me.BT_Salir.Text = "Salir"
        Me.BT_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.BT_Salir.UseVisualStyleBackColor = True
        '
        'FRM_LlamadoBox
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(1078, 523)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_LlamadoBox"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Visualizador"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.GR_Pacientes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GR_Pacientes As System.Windows.Forms.DataGridView
    Friend WithEvents TAB_BoxText As System.Windows.Forms.ComboBox
    Friend WithEvents BT_SacarVentLlamado As System.Windows.Forms.Button
    Friend WithEvents BT_AnularDAU As System.Windows.Forms.Button
    Friend WithEvents BT_ImprimirDau As System.Windows.Forms.Button
    Friend WithEvents BT_Salir As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents calendario_llamadobox As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents rbtEsperando As RadioButton
    Friend WithEvents rbtSinDefinicion As RadioButton
    Friend WithEvents rbtHospitalizado As RadioButton
    Friend WithEvents rbtAtendidos As RadioButton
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
