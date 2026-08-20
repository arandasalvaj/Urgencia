<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_PacientesEsperaAtencion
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_PacientesEsperaAtencion))
        Me.GR_PacientesEspera = New System.Windows.Forms.DataGridView()
        Me.esp_dau = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.esp_paciente = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.esp_edad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.esp_motcons = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.esp_motcod = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.esp_detcons = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.esp_categ = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.esp_tiempo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GR_PacientesAtencion = New System.Windows.Forms.DataGridView()
        Me.ate_dau = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ate_paciente = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ate_edad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ate_motcons = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ate_motcod = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ate_detcons = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ate_categ = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ate_tiempo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btn_boxAdulto = New System.Windows.Forms.Button()
        Me.btn_boxPediatria = New System.Windows.Forms.Button()
        Me.btn_boxMaternal = New System.Windows.Forms.Button()
        Me.btn_boxEspecial = New System.Windows.Forms.Button()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.name_hospital = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        CType(Me.GR_PacientesEspera, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GR_PacientesAtencion, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GR_PacientesEspera
        '
        Me.GR_PacientesEspera.AllowUserToAddRows = False
        Me.GR_PacientesEspera.AllowUserToDeleteRows = False
        Me.GR_PacientesEspera.BackgroundColor = System.Drawing.SystemColors.Menu
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.GR_PacientesEspera.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.GR_PacientesEspera.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.GR_PacientesEspera.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.esp_dau, Me.esp_paciente, Me.esp_edad, Me.esp_motcons, Me.esp_motcod, Me.esp_detcons, Me.esp_categ, Me.esp_tiempo})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.GR_PacientesEspera.DefaultCellStyle = DataGridViewCellStyle2
        Me.GR_PacientesEspera.Location = New System.Drawing.Point(12, 119)
        Me.GR_PacientesEspera.Name = "GR_PacientesEspera"
        Me.GR_PacientesEspera.ReadOnly = True
        Me.GR_PacientesEspera.RowHeadersVisible = False
        Me.GR_PacientesEspera.Size = New System.Drawing.Size(996, 389)
        Me.GR_PacientesEspera.TabIndex = 3
        '
        'esp_dau
        '
        Me.esp_dau.HeaderText = "DAU"
        Me.esp_dau.Name = "esp_dau"
        Me.esp_dau.ReadOnly = True
        Me.esp_dau.Visible = False
        '
        'esp_paciente
        '
        Me.esp_paciente.HeaderText = "PACIENTE"
        Me.esp_paciente.Name = "esp_paciente"
        Me.esp_paciente.ReadOnly = True
        Me.esp_paciente.Width = 300
        '
        'esp_edad
        '
        Me.esp_edad.HeaderText = "EDAD"
        Me.esp_edad.Name = "esp_edad"
        Me.esp_edad.ReadOnly = True
        Me.esp_edad.Width = 80
        '
        'esp_motcons
        '
        Me.esp_motcons.HeaderText = "MOTIVO CONSULTA"
        Me.esp_motcons.Name = "esp_motcons"
        Me.esp_motcons.ReadOnly = True
        Me.esp_motcons.Visible = False
        Me.esp_motcons.Width = 200
        '
        'esp_motcod
        '
        Me.esp_motcod.HeaderText = "MOT COD"
        Me.esp_motcod.Name = "esp_motcod"
        Me.esp_motcod.ReadOnly = True
        Me.esp_motcod.Visible = False
        '
        'esp_detcons
        '
        Me.esp_detcons.HeaderText = "DETALLE CONSULTA"
        Me.esp_detcons.Name = "esp_detcons"
        Me.esp_detcons.ReadOnly = True
        Me.esp_detcons.Visible = False
        Me.esp_detcons.Width = 200
        '
        'esp_categ
        '
        Me.esp_categ.HeaderText = "CATEGORIZACIÓN"
        Me.esp_categ.Name = "esp_categ"
        Me.esp_categ.ReadOnly = True
        Me.esp_categ.Width = 120
        '
        'esp_tiempo
        '
        Me.esp_tiempo.HeaderText = "TIEMPO ESPERA (MIN)"
        Me.esp_tiempo.Name = "esp_tiempo"
        Me.esp_tiempo.ReadOnly = True
        Me.esp_tiempo.Width = 150
        '
        'GR_PacientesAtencion
        '
        Me.GR_PacientesAtencion.AllowUserToAddRows = False
        Me.GR_PacientesAtencion.AllowUserToDeleteRows = False
        Me.GR_PacientesAtencion.BackgroundColor = System.Drawing.SystemColors.Menu
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.GR_PacientesAtencion.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.GR_PacientesAtencion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.GR_PacientesAtencion.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ate_dau, Me.ate_paciente, Me.ate_edad, Me.ate_motcons, Me.ate_motcod, Me.ate_detcons, Me.ate_categ, Me.ate_tiempo})
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.GR_PacientesAtencion.DefaultCellStyle = DataGridViewCellStyle4
        Me.GR_PacientesAtencion.Location = New System.Drawing.Point(12, 542)
        Me.GR_PacientesAtencion.Name = "GR_PacientesAtencion"
        Me.GR_PacientesAtencion.ReadOnly = True
        Me.GR_PacientesAtencion.RowHeadersVisible = False
        Me.GR_PacientesAtencion.Size = New System.Drawing.Size(996, 188)
        Me.GR_PacientesAtencion.TabIndex = 4
        '
        'ate_dau
        '
        Me.ate_dau.HeaderText = "DAU"
        Me.ate_dau.Name = "ate_dau"
        Me.ate_dau.ReadOnly = True
        Me.ate_dau.Visible = False
        '
        'ate_paciente
        '
        Me.ate_paciente.HeaderText = "PACIENTE"
        Me.ate_paciente.Name = "ate_paciente"
        Me.ate_paciente.ReadOnly = True
        Me.ate_paciente.Width = 300
        '
        'ate_edad
        '
        Me.ate_edad.HeaderText = "EDAD"
        Me.ate_edad.Name = "ate_edad"
        Me.ate_edad.ReadOnly = True
        Me.ate_edad.Width = 80
        '
        'ate_motcons
        '
        Me.ate_motcons.HeaderText = "MOTIVO CONSULTA"
        Me.ate_motcons.Name = "ate_motcons"
        Me.ate_motcons.ReadOnly = True
        Me.ate_motcons.Visible = False
        Me.ate_motcons.Width = 200
        '
        'ate_motcod
        '
        Me.ate_motcod.HeaderText = "MOT COD"
        Me.ate_motcod.Name = "ate_motcod"
        Me.ate_motcod.ReadOnly = True
        Me.ate_motcod.Visible = False
        '
        'ate_detcons
        '
        Me.ate_detcons.HeaderText = "DETALLE CONSULTA"
        Me.ate_detcons.Name = "ate_detcons"
        Me.ate_detcons.ReadOnly = True
        Me.ate_detcons.Visible = False
        Me.ate_detcons.Width = 200
        '
        'ate_categ
        '
        Me.ate_categ.HeaderText = "CATEGORIZACIÓN"
        Me.ate_categ.Name = "ate_categ"
        Me.ate_categ.ReadOnly = True
        Me.ate_categ.Width = 120
        '
        'ate_tiempo
        '
        Me.ate_tiempo.HeaderText = "TIEMPO ATENCIÓN (MIN)"
        Me.ate_tiempo.Name = "ate_tiempo"
        Me.ate_tiempo.ReadOnly = True
        Me.ate_tiempo.Width = 170
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(47, 96)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(175, 20)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Pacientes en Espera"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(43, 516)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(189, 20)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Pacientes en Atención"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(92, 12)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(168, 18)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "Unidad de Emergencia"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btn_boxAdulto)
        Me.GroupBox1.Controls.Add(Me.btn_boxPediatria)
        Me.GroupBox1.Controls.Add(Me.btn_boxMaternal)
        Me.GroupBox1.Controls.Add(Me.btn_boxEspecial)
        Me.GroupBox1.Location = New System.Drawing.Point(559, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(449, 59)
        Me.GroupBox1.TabIndex = 11
        Me.GroupBox1.TabStop = False
        '
        'btn_boxAdulto
        '
        Me.btn_boxAdulto.BackColor = System.Drawing.Color.LightYellow
        Me.btn_boxAdulto.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.adulto
        Me.btn_boxAdulto.Location = New System.Drawing.Point(6, 10)
        Me.btn_boxAdulto.Name = "btn_boxAdulto"
        Me.btn_boxAdulto.Size = New System.Drawing.Size(104, 42)
        Me.btn_boxAdulto.TabIndex = 0
        Me.btn_boxAdulto.Text = "Box Adulto"
        Me.btn_boxAdulto.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage
        Me.btn_boxAdulto.UseVisualStyleBackColor = False
        '
        'btn_boxPediatria
        '
        Me.btn_boxPediatria.BackColor = System.Drawing.Color.LightYellow
        Me.btn_boxPediatria.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.pediatria
        Me.btn_boxPediatria.Location = New System.Drawing.Point(116, 10)
        Me.btn_boxPediatria.Name = "btn_boxPediatria"
        Me.btn_boxPediatria.Size = New System.Drawing.Size(104, 42)
        Me.btn_boxPediatria.TabIndex = 1
        Me.btn_boxPediatria.Text = "Box Pediatría"
        Me.btn_boxPediatria.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage
        Me.btn_boxPediatria.UseVisualStyleBackColor = False
        '
        'btn_boxMaternal
        '
        Me.btn_boxMaternal.BackColor = System.Drawing.Color.LightYellow
        Me.btn_boxMaternal.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.maternal
        Me.btn_boxMaternal.Location = New System.Drawing.Point(226, 10)
        Me.btn_boxMaternal.Name = "btn_boxMaternal"
        Me.btn_boxMaternal.Size = New System.Drawing.Size(104, 42)
        Me.btn_boxMaternal.TabIndex = 2
        Me.btn_boxMaternal.Text = "Box Maternal"
        Me.btn_boxMaternal.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage
        Me.btn_boxMaternal.UseVisualStyleBackColor = False
        '
        'btn_boxEspecial
        '
        Me.btn_boxEspecial.BackColor = System.Drawing.Color.LightYellow
        Me.btn_boxEspecial.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.especial
        Me.btn_boxEspecial.Location = New System.Drawing.Point(336, 10)
        Me.btn_boxEspecial.Name = "btn_boxEspecial"
        Me.btn_boxEspecial.Size = New System.Drawing.Size(104, 42)
        Me.btn_boxEspecial.TabIndex = 5
        Me.btn_boxEspecial.Text = "Box Especial"
        Me.btn_boxEspecial.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage
        Me.btn_boxEspecial.UseVisualStyleBackColor = False
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = Global.Unidad_de_Emergencia.My.Resources.Resources.arrow
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Location = New System.Drawing.Point(12, 94)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(29, 22)
        Me.PictureBox2.TabIndex = 12
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.Unidad_de_Emergencia.My.Resources.Resources.logo_minsal
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(22, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(64, 59)
        Me.PictureBox1.TabIndex = 8
        Me.PictureBox1.TabStop = False
        '
        'PictureBox3
        '
        Me.PictureBox3.BackgroundImage = Global.Unidad_de_Emergencia.My.Resources.Resources.arrow
        Me.PictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox3.Location = New System.Drawing.Point(12, 514)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(29, 22)
        Me.PictureBox3.TabIndex = 13
        Me.PictureBox3.TabStop = False
        '
        'Timer1
        '
        Me.Timer1.Interval = 40000
        '
        'name_hospital
        '
        Me.name_hospital.AutoSize = True
        Me.name_hospital.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.name_hospital.Location = New System.Drawing.Point(92, 34)
        Me.name_hospital.Name = "name_hospital"
        Me.name_hospital.Size = New System.Drawing.Size(35, 18)
        Me.name_hospital.TabIndex = 14
        Me.name_hospital.Text = "ddd"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(92, 53)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(204, 18)
        Me.Label3.TabIndex = 15
        Me.Label3.Text = "Hospital Dr. Carlos Cisterna"
        '
        'FRM_PacientesEsperaAtencion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(1020, 742)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.name_hospital)
        Me.Controls.Add(Me.PictureBox3)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GR_PacientesAtencion)
        Me.Controls.Add(Me.GR_PacientesEspera)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_PacientesEsperaAtencion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pacientes en Espera - Atención"
        CType(Me.GR_PacientesEspera, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GR_PacientesAtencion, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btn_boxAdulto As System.Windows.Forms.Button
    Friend WithEvents btn_boxPediatria As System.Windows.Forms.Button
    Friend WithEvents btn_boxMaternal As System.Windows.Forms.Button
    Friend WithEvents GR_PacientesEspera As System.Windows.Forms.DataGridView
    Friend WithEvents GR_PacientesAtencion As System.Windows.Forms.DataGridView
    Friend WithEvents btn_boxEspecial As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox3 As System.Windows.Forms.PictureBox
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents name_hospital As System.Windows.Forms.Label
    Friend WithEvents esp_dau As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents esp_paciente As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents esp_edad As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents esp_motcons As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents esp_motcod As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents esp_detcons As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents esp_categ As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents esp_tiempo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ate_dau As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ate_paciente As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ate_edad As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ate_motcons As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ate_motcod As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ate_detcons As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ate_categ As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ate_tiempo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Label3 As System.Windows.Forms.Label
End Class
