<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_UrgConsulta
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_UrgConsulta))
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.Cmd_Limpiar = New System.Windows.Forms.ToolStripButton()
        Me.Cmd_Buscar = New System.Windows.Forms.ToolStripButton()
        Me.Cmd_Siguiente = New System.Windows.Forms.ToolStripButton()
        Me.Cmd_Salir = New System.Windows.Forms.ToolStripButton()
        Me.grupo_periodo = New System.Windows.Forms.GroupBox()
        Me.Hasta = New System.Windows.Forms.DateTimePicker()
        Me.Desde = New System.Windows.Forms.DateTimePicker()
        Me.TAB_EstadCanceGlosa = New System.Windows.Forms.ComboBox()
        Me.TAB_TipoUrgenciaGlosa = New System.Windows.Forms.ComboBox()
        Me.TAB_MotConGlosa = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.DAUs = New System.Windows.Forms.DataGridView()
        Me.gr_dau_paciente = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_dau_dau = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_dau_fecha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_dau_hora = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.BT_ImprimirExcel = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Lbl_Total = New System.Windows.Forms.TextBox()
        Me.ToolStrip1.SuspendLayout()
        Me.grupo_periodo.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DAUs, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.Cmd_Limpiar, Me.Cmd_Buscar, Me.Cmd_Siguiente, Me.Cmd_Salir})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(481, 25)
        Me.ToolStrip1.TabIndex = 0
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'Cmd_Limpiar
        '
        Me.Cmd_Limpiar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.Cmd_Limpiar.Image = CType(resources.GetObject("Cmd_Limpiar.Image"), System.Drawing.Image)
        Me.Cmd_Limpiar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.Cmd_Limpiar.Name = "Cmd_Limpiar"
        Me.Cmd_Limpiar.Size = New System.Drawing.Size(23, 22)
        Me.Cmd_Limpiar.Text = "&Limpiar"
        '
        'Cmd_Buscar
        '
        Me.Cmd_Buscar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.Cmd_Buscar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.search1
        Me.Cmd_Buscar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.Cmd_Buscar.Name = "Cmd_Buscar"
        Me.Cmd_Buscar.Size = New System.Drawing.Size(23, 22)
        Me.Cmd_Buscar.Text = "&Buscar"
        '
        'Cmd_Siguiente
        '
        Me.Cmd_Siguiente.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.Cmd_Siguiente.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.rightarrow
        Me.Cmd_Siguiente.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.Cmd_Siguiente.Name = "Cmd_Siguiente"
        Me.Cmd_Siguiente.Size = New System.Drawing.Size(23, 22)
        Me.Cmd_Siguiente.Text = "&Siguiente"
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.door_out
        Me.Cmd_Salir.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(23, 22)
        Me.Cmd_Salir.Text = "&Salir"
        '
        'grupo_periodo
        '
        Me.grupo_periodo.Controls.Add(Me.Hasta)
        Me.grupo_periodo.Controls.Add(Me.Desde)
        Me.grupo_periodo.Controls.Add(Me.TAB_EstadCanceGlosa)
        Me.grupo_periodo.Controls.Add(Me.TAB_TipoUrgenciaGlosa)
        Me.grupo_periodo.Controls.Add(Me.TAB_MotConGlosa)
        Me.grupo_periodo.Controls.Add(Me.Label5)
        Me.grupo_periodo.Controls.Add(Me.Label4)
        Me.grupo_periodo.Controls.Add(Me.Label3)
        Me.grupo_periodo.Controls.Add(Me.Label2)
        Me.grupo_periodo.Controls.Add(Me.Label1)
        Me.grupo_periodo.Location = New System.Drawing.Point(12, 28)
        Me.grupo_periodo.Name = "grupo_periodo"
        Me.grupo_periodo.Size = New System.Drawing.Size(449, 133)
        Me.grupo_periodo.TabIndex = 1
        Me.grupo_periodo.TabStop = False
        Me.grupo_periodo.Text = "Periodo"
        '
        'Hasta
        '
        Me.Hasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.Hasta.Location = New System.Drawing.Point(200, 32)
        Me.Hasta.Name = "Hasta"
        Me.Hasta.Size = New System.Drawing.Size(85, 20)
        Me.Hasta.TabIndex = 17
        '
        'Desde
        '
        Me.Desde.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.Desde.Location = New System.Drawing.Point(87, 32)
        Me.Desde.Name = "Desde"
        Me.Desde.Size = New System.Drawing.Size(85, 20)
        Me.Desde.TabIndex = 16
        '
        'TAB_EstadCanceGlosa
        '
        Me.TAB_EstadCanceGlosa.BackColor = System.Drawing.Color.Cyan
        Me.TAB_EstadCanceGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_EstadCanceGlosa.FormattingEnabled = True
        Me.TAB_EstadCanceGlosa.Location = New System.Drawing.Point(304, 81)
        Me.TAB_EstadCanceGlosa.Name = "TAB_EstadCanceGlosa"
        Me.TAB_EstadCanceGlosa.Size = New System.Drawing.Size(121, 21)
        Me.TAB_EstadCanceGlosa.TabIndex = 9
        '
        'TAB_TipoUrgenciaGlosa
        '
        Me.TAB_TipoUrgenciaGlosa.BackColor = System.Drawing.Color.Cyan
        Me.TAB_TipoUrgenciaGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_TipoUrgenciaGlosa.FormattingEnabled = True
        Me.TAB_TipoUrgenciaGlosa.Location = New System.Drawing.Point(164, 81)
        Me.TAB_TipoUrgenciaGlosa.Name = "TAB_TipoUrgenciaGlosa"
        Me.TAB_TipoUrgenciaGlosa.Size = New System.Drawing.Size(121, 21)
        Me.TAB_TipoUrgenciaGlosa.TabIndex = 8
        '
        'TAB_MotConGlosa
        '
        Me.TAB_MotConGlosa.BackColor = System.Drawing.Color.Cyan
        Me.TAB_MotConGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_MotConGlosa.FormattingEnabled = True
        Me.TAB_MotConGlosa.Location = New System.Drawing.Point(26, 81)
        Me.TAB_MotConGlosa.Name = "TAB_MotConGlosa"
        Me.TAB_MotConGlosa.Size = New System.Drawing.Size(121, 21)
        Me.TAB_MotConGlosa.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(301, 65)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(117, 13)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Estado de Cancelación"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(161, 65)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(73, 13)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Tipo Atención"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(23, 65)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(98, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Motivo de Consulta"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(200, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(35, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Hasta"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(84, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(38, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Desde"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.DAUs)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 167)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(449, 278)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Comprobante de Ingresos (DAUs)"
        '
        'DAUs
        '
        Me.DAUs.AllowUserToAddRows = False
        Me.DAUs.AllowUserToDeleteRows = False
        Me.DAUs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DAUs.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.gr_dau_paciente, Me.gr_dau_dau, Me.gr_dau_fecha, Me.gr_dau_hora})
        Me.DAUs.Location = New System.Drawing.Point(6, 19)
        Me.DAUs.Name = "DAUs"
        Me.DAUs.ReadOnly = True
        Me.DAUs.RowHeadersVisible = False
        Me.DAUs.Size = New System.Drawing.Size(437, 253)
        Me.DAUs.TabIndex = 0
        '
        'gr_dau_paciente
        '
        Me.gr_dau_paciente.HeaderText = "Paciente"
        Me.gr_dau_paciente.Name = "gr_dau_paciente"
        Me.gr_dau_paciente.ReadOnly = True
        Me.gr_dau_paciente.Width = 200
        '
        'gr_dau_dau
        '
        Me.gr_dau_dau.HeaderText = "DAU"
        Me.gr_dau_dau.Name = "gr_dau_dau"
        Me.gr_dau_dau.ReadOnly = True
        '
        'gr_dau_fecha
        '
        Me.gr_dau_fecha.HeaderText = "Fecha Digitación"
        Me.gr_dau_fecha.Name = "gr_dau_fecha"
        Me.gr_dau_fecha.ReadOnly = True
        Me.gr_dau_fecha.Width = 150
        '
        'gr_dau_hora
        '
        Me.gr_dau_hora.HeaderText = "Hora Digit."
        Me.gr_dau_hora.Name = "gr_dau_hora"
        Me.gr_dau_hora.ReadOnly = True
        Me.gr_dau_hora.Width = 120
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(19, 471)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(140, 13)
        Me.Label6.TabIndex = 3
        Me.Label6.Text = "Para enviar lista completa a:"
        '
        'BT_ImprimirExcel
        '
        Me.BT_ImprimirExcel.Enabled = False
        Me.BT_ImprimirExcel.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.excel
        Me.BT_ImprimirExcel.Location = New System.Drawing.Point(161, 451)
        Me.BT_ImprimirExcel.Name = "BT_ImprimirExcel"
        Me.BT_ImprimirExcel.Size = New System.Drawing.Size(103, 52)
        Me.BT_ImprimirExcel.TabIndex = 4
        Me.BT_ImprimirExcel.Text = "Excel"
        Me.BT_ImprimirExcel.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage
        Me.BT_ImprimirExcel.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(305, 471)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(81, 13)
        Me.Label7.TabIndex = 5
        Me.Label7.Text = "Total Registros:"
        '
        'Lbl_Total
        '
        Me.Lbl_Total.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Lbl_Total.Location = New System.Drawing.Point(392, 468)
        Me.Lbl_Total.Name = "Lbl_Total"
        Me.Lbl_Total.Size = New System.Drawing.Size(69, 20)
        Me.Lbl_Total.TabIndex = 6
        '
        'FRM_UrgConsulta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(481, 515)
        Me.Controls.Add(Me.Lbl_Total)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.BT_ImprimirExcel)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.grupo_periodo)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_UrgConsulta"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Consulta de Folios por Periodo y Tipo de Atención"
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.grupo_periodo.ResumeLayout(False)
        Me.grupo_periodo.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.DAUs, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents Cmd_Limpiar As System.Windows.Forms.ToolStripButton
    Friend WithEvents Cmd_Buscar As System.Windows.Forms.ToolStripButton
    Friend WithEvents Cmd_Siguiente As System.Windows.Forms.ToolStripButton
    Friend WithEvents Cmd_Salir As System.Windows.Forms.ToolStripButton
    Friend WithEvents grupo_periodo As System.Windows.Forms.GroupBox
    Friend WithEvents TAB_EstadCanceGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents TAB_TipoUrgenciaGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents TAB_MotConGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents DAUs As System.Windows.Forms.DataGridView
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents BT_ImprimirExcel As System.Windows.Forms.Button
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Lbl_Total As System.Windows.Forms.TextBox
    Friend WithEvents Desde As System.Windows.Forms.DateTimePicker
    Friend WithEvents Hasta As System.Windows.Forms.DateTimePicker
    Friend WithEvents gr_dau_paciente As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_dau_dau As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_dau_fecha As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_dau_hora As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
