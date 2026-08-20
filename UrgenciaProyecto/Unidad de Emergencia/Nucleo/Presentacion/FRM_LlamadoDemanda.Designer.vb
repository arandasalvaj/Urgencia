<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_LlamadoDemanda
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_LlamadoDemanda))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TXT_FechaBusqueda = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.BT_Buscar = New System.Windows.Forms.Button()
        Me.BT_OrdenarDiag = New System.Windows.Forms.Button()
        Me.GR_Pacientes = New System.Windows.Forms.DataGridView()
        Me.gr_llambox_sel = New System.Windows.Forms.DataGridViewTextBoxColumn()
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
        Me.gr_llambox_espera = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BT_SacarVentLlamado = New System.Windows.Forms.Button()
        Me.BT_ImprimirDau = New System.Windows.Forms.Button()
        Me.BT_Salir = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.GR_Pacientes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.TXT_FechaBusqueda)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(107, 61)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Fecha Busqueda"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 13)
        Me.Label1.TabIndex = 16
        Me.Label1.Text = "Fecha"
        '
        'TXT_FechaBusqueda
        '
        Me.TXT_FechaBusqueda.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.TXT_FechaBusqueda.Location = New System.Drawing.Point(6, 32)
        Me.TXT_FechaBusqueda.Name = "TXT_FechaBusqueda"
        Me.TXT_FechaBusqueda.Size = New System.Drawing.Size(85, 20)
        Me.TXT_FechaBusqueda.TabIndex = 15
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.BT_Buscar)
        Me.GroupBox2.Controls.Add(Me.BT_OrdenarDiag)
        Me.GroupBox2.Location = New System.Drawing.Point(138, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(382, 75)
        Me.GroupBox2.TabIndex = 15
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Orden de la Búsqueda"
        '
        'BT_Buscar
        '
        Me.BT_Buscar.Location = New System.Drawing.Point(16, 30)
        Me.BT_Buscar.Name = "BT_Buscar"
        Me.BT_Buscar.Size = New System.Drawing.Size(161, 23)
        Me.BT_Buscar.TabIndex = 7
        Me.BT_Buscar.Text = "Ordenado por Fecha"
        Me.BT_Buscar.UseVisualStyleBackColor = True
        '
        'BT_OrdenarDiag
        '
        Me.BT_OrdenarDiag.Location = New System.Drawing.Point(200, 31)
        Me.BT_OrdenarDiag.Name = "BT_OrdenarDiag"
        Me.BT_OrdenarDiag.Size = New System.Drawing.Size(161, 23)
        Me.BT_OrdenarDiag.TabIndex = 8
        Me.BT_OrdenarDiag.Text = "Ordenado por Diagnóstico"
        Me.BT_OrdenarDiag.UseVisualStyleBackColor = True
        '
        'GR_Pacientes
        '
        Me.GR_Pacientes.AllowUserToAddRows = False
        Me.GR_Pacientes.AllowUserToDeleteRows = False
        Me.GR_Pacientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.GR_Pacientes.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.gr_llambox_sel, Me.gr_llambox_dau, Me.gr_llambox_pac, Me.gr_llambox_edad, Me.gr_llambox_tipoaten, Me.gr_llambox_motcon, Me.gr_llambox_motcod, Me.gr_llambox_detcon, Me.gr_llambox_fecha, Me.gr_llambox_hora, Me.gr_llambox_categ, Me.gr_llambox_pacnum, Me.gr_llambox_espera})
        Me.GR_Pacientes.Location = New System.Drawing.Point(12, 93)
        Me.GR_Pacientes.Name = "GR_Pacientes"
        Me.GR_Pacientes.ReadOnly = True
        Me.GR_Pacientes.RowHeadersVisible = False
        Me.GR_Pacientes.Size = New System.Drawing.Size(898, 471)
        Me.GR_Pacientes.TabIndex = 16
        '
        'gr_llambox_sel
        '
        Me.gr_llambox_sel.HeaderText = "S"
        Me.gr_llambox_sel.Name = "gr_llambox_sel"
        Me.gr_llambox_sel.ReadOnly = True
        Me.gr_llambox_sel.Width = 20
        '
        'gr_llambox_dau
        '
        Me.gr_llambox_dau.HeaderText = "DAU"
        Me.gr_llambox_dau.Name = "gr_llambox_dau"
        Me.gr_llambox_dau.ReadOnly = True
        Me.gr_llambox_dau.Width = 70
        '
        'gr_llambox_pac
        '
        Me.gr_llambox_pac.HeaderText = "PACIENTE"
        Me.gr_llambox_pac.Name = "gr_llambox_pac"
        Me.gr_llambox_pac.ReadOnly = True
        Me.gr_llambox_pac.Width = 230
        '
        'gr_llambox_edad
        '
        Me.gr_llambox_edad.HeaderText = "EDAD"
        Me.gr_llambox_edad.Name = "gr_llambox_edad"
        Me.gr_llambox_edad.ReadOnly = True
        Me.gr_llambox_edad.Width = 40
        '
        'gr_llambox_tipoaten
        '
        Me.gr_llambox_tipoaten.HeaderText = "TIPO ATEN."
        Me.gr_llambox_tipoaten.Name = "gr_llambox_tipoaten"
        Me.gr_llambox_tipoaten.ReadOnly = True
        Me.gr_llambox_tipoaten.Width = 90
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
        Me.gr_llambox_fecha.Width = 70
        '
        'gr_llambox_hora
        '
        Me.gr_llambox_hora.HeaderText = "HORA"
        Me.gr_llambox_hora.Name = "gr_llambox_hora"
        Me.gr_llambox_hora.ReadOnly = True
        Me.gr_llambox_hora.Width = 40
        '
        'gr_llambox_categ
        '
        Me.gr_llambox_categ.HeaderText = "CATEG."
        Me.gr_llambox_categ.Name = "gr_llambox_categ"
        Me.gr_llambox_categ.ReadOnly = True
        Me.gr_llambox_categ.Width = 50
        '
        'gr_llambox_pacnum
        '
        Me.gr_llambox_pacnum.HeaderText = "PAC_PAC_Numero"
        Me.gr_llambox_pacnum.Name = "gr_llambox_pacnum"
        Me.gr_llambox_pacnum.ReadOnly = True
        Me.gr_llambox_pacnum.Visible = False
        '
        'gr_llambox_espera
        '
        Me.gr_llambox_espera.HeaderText = "TIEMPO ESPERA (MIN)"
        Me.gr_llambox_espera.Name = "gr_llambox_espera"
        Me.gr_llambox_espera.ReadOnly = True
        Me.gr_llambox_espera.Width = 80
        '
        'BT_SacarVentLlamado
        '
        Me.BT_SacarVentLlamado.Location = New System.Drawing.Point(21, 580)
        Me.BT_SacarVentLlamado.Name = "BT_SacarVentLlamado"
        Me.BT_SacarVentLlamado.Size = New System.Drawing.Size(146, 23)
        Me.BT_SacarVentLlamado.TabIndex = 17
        Me.BT_SacarVentLlamado.Text = "Sacar de Ventana Llamado"
        Me.BT_SacarVentLlamado.UseVisualStyleBackColor = True
        '
        'BT_ImprimirDau
        '
        Me.BT_ImprimirDau.Location = New System.Drawing.Point(22, 580)
        Me.BT_ImprimirDau.Name = "BT_ImprimirDau"
        Me.BT_ImprimirDau.Size = New System.Drawing.Size(108, 23)
        Me.BT_ImprimirDau.TabIndex = 18
        Me.BT_ImprimirDau.Text = "Imprimir DAU"
        Me.BT_ImprimirDau.UseVisualStyleBackColor = True
        '
        'BT_Salir
        '
        Me.BT_Salir.Location = New System.Drawing.Point(835, 580)
        Me.BT_Salir.Name = "BT_Salir"
        Me.BT_Salir.Size = New System.Drawing.Size(75, 23)
        Me.BT_Salir.TabIndex = 19
        Me.BT_Salir.Text = "Salir"
        Me.BT_Salir.UseVisualStyleBackColor = True
        '
        'FRM_LlamadoDemanda
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(922, 615)
        Me.Controls.Add(Me.BT_Salir)
        Me.Controls.Add(Me.BT_ImprimirDau)
        Me.Controls.Add(Me.BT_SacarVentLlamado)
        Me.Controls.Add(Me.GR_Pacientes)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_LlamadoDemanda"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Llamado por Demanda"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.GR_Pacientes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TXT_FechaBusqueda As System.Windows.Forms.DateTimePicker
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents BT_Buscar As System.Windows.Forms.Button
    Friend WithEvents BT_OrdenarDiag As System.Windows.Forms.Button
    Friend WithEvents GR_Pacientes As System.Windows.Forms.DataGridView
    Friend WithEvents BT_SacarVentLlamado As System.Windows.Forms.Button
    Friend WithEvents BT_ImprimirDau As System.Windows.Forms.Button
    Friend WithEvents BT_Salir As System.Windows.Forms.Button
    Friend WithEvents gr_llambox_sel As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_dau As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_pac As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_edad As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_tipoaten As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_motcon As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_motcod As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_detcon As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_fecha As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_hora As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_categ As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_pacnum As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_llambox_espera As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
