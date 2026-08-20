<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_PacientesSinRut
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_PacientesSinRut))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lbl_fecha = New System.Windows.Forms.Label()
        Me.grilla_sinrut = New System.Windows.Forms.DataGridView()
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.gr_dau = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_paciente = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_edad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_tipoaten = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_motcon = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_motcod = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_detcon = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_fecha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_hora = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gr_categ = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lbl_box = New System.Windows.Forms.Label()
        CType(Me.grilla_sinrut, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(40, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Fecha:"
        '
        'lbl_fecha
        '
        Me.lbl_fecha.AutoSize = True
        Me.lbl_fecha.Location = New System.Drawing.Point(58, 9)
        Me.lbl_fecha.Name = "lbl_fecha"
        Me.lbl_fecha.Size = New System.Drawing.Size(39, 13)
        Me.lbl_fecha.TabIndex = 1
        Me.lbl_fecha.Text = "Label2"
        '
        'grilla_sinrut
        '
        Me.grilla_sinrut.AllowUserToAddRows = False
        Me.grilla_sinrut.AllowUserToDeleteRows = False
        Me.grilla_sinrut.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grilla_sinrut.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.gr_dau, Me.gr_paciente, Me.gr_edad, Me.gr_tipoaten, Me.gr_motcon, Me.gr_motcod, Me.gr_detcon, Me.gr_fecha, Me.gr_hora, Me.gr_categ})
        Me.grilla_sinrut.Location = New System.Drawing.Point(6, 19)
        Me.grilla_sinrut.Name = "grilla_sinrut"
        Me.grilla_sinrut.ReadOnly = True
        Me.grilla_sinrut.RowHeadersVisible = False
        Me.grilla_sinrut.Size = New System.Drawing.Size(764, 277)
        Me.grilla_sinrut.TabIndex = 2
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.Location = New System.Drawing.Point(721, 333)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(75, 38)
        Me.Cmd_Salir.TabIndex = 10
        Me.Cmd_Salir.Text = "Cerrar"
        Me.Cmd_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Cmd_Salir.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.grilla_sinrut)
        Me.GroupBox1.Location = New System.Drawing.Point(15, 25)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(779, 302)
        Me.GroupBox1.TabIndex = 11
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "DAU"
        '
        'gr_dau
        '
        Me.gr_dau.HeaderText = "DAU"
        Me.gr_dau.Name = "gr_dau"
        Me.gr_dau.ReadOnly = True
        Me.gr_dau.Width = 70
        '
        'gr_paciente
        '
        Me.gr_paciente.HeaderText = "PACIENTE"
        Me.gr_paciente.Name = "gr_paciente"
        Me.gr_paciente.ReadOnly = True
        Me.gr_paciente.Width = 210
        '
        'gr_edad
        '
        Me.gr_edad.HeaderText = "EDAD"
        Me.gr_edad.Name = "gr_edad"
        Me.gr_edad.ReadOnly = True
        Me.gr_edad.Width = 40
        '
        'gr_tipoaten
        '
        Me.gr_tipoaten.HeaderText = "TIPO"
        Me.gr_tipoaten.Name = "gr_tipoaten"
        Me.gr_tipoaten.ReadOnly = True
        Me.gr_tipoaten.Width = 80
        '
        'gr_motcon
        '
        Me.gr_motcon.HeaderText = "MOT.CON."
        Me.gr_motcon.Name = "gr_motcon"
        Me.gr_motcon.ReadOnly = True
        '
        'gr_motcod
        '
        Me.gr_motcod.HeaderText = "MOT.COD."
        Me.gr_motcod.Name = "gr_motcod"
        Me.gr_motcod.ReadOnly = True
        Me.gr_motcod.Visible = False
        '
        'gr_detcon
        '
        Me.gr_detcon.HeaderText = "DET.CON."
        Me.gr_detcon.Name = "gr_detcon"
        Me.gr_detcon.ReadOnly = True
        '
        'gr_fecha
        '
        Me.gr_fecha.HeaderText = "FECHA"
        Me.gr_fecha.Name = "gr_fecha"
        Me.gr_fecha.ReadOnly = True
        Me.gr_fecha.Width = 70
        '
        'gr_hora
        '
        Me.gr_hora.HeaderText = "HORA"
        Me.gr_hora.Name = "gr_hora"
        Me.gr_hora.ReadOnly = True
        Me.gr_hora.Width = 40
        '
        'gr_categ
        '
        Me.gr_categ.HeaderText = "CATEG."
        Me.gr_categ.Name = "gr_categ"
        Me.gr_categ.ReadOnly = True
        Me.gr_categ.Width = 50
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(162, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(28, 13)
        Me.Label2.TabIndex = 12
        Me.Label2.Text = "Box:"
        '
        'lbl_box
        '
        Me.lbl_box.AutoSize = True
        Me.lbl_box.Location = New System.Drawing.Point(196, 9)
        Me.lbl_box.Name = "lbl_box"
        Me.lbl_box.Size = New System.Drawing.Size(39, 13)
        Me.lbl_box.TabIndex = 13
        Me.lbl_box.Text = "Label3"
        '
        'FRM_PacientesSinRut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(808, 378)
        Me.Controls.Add(Me.lbl_box)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Cmd_Salir)
        Me.Controls.Add(Me.lbl_fecha)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_PacientesSinRut"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pacientes Sin Rut"
        CType(Me.grilla_sinrut, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lbl_fecha As System.Windows.Forms.Label
    Friend WithEvents grilla_sinrut As System.Windows.Forms.DataGridView
    Friend WithEvents Cmd_Salir As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents gr_dau As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_paciente As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_edad As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_tipoaten As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_motcon As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_motcod As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_detcon As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_fecha As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_hora As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents gr_categ As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lbl_box As System.Windows.Forms.Label
End Class
