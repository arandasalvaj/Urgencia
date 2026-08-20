<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_BuscaFoliosPorPaciente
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_BuscaFoliosPorPaciente))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PAC_PAC_ApellMater = New System.Windows.Forms.TextBox()
        Me.PAC_PAC_ApellPater = New System.Windows.Forms.TextBox()
        Me.PAC_PAC_Nombre = New System.Windows.Forms.TextBox()
        Me.PAC_CAR_NumerFicha = New System.Windows.Forms.TextBox()
        Me.PAC_PAC_Rut = New System.Windows.Forms.TextBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GridNomina = New System.Windows.Forms.DataGridView()
        Me.buscadau_f = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.buscadau_dau = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.buscadau_vigencia = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.buscardau_fecha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.buscardau_tipoatencion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.buscardau_valor = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Cmd_Paciente = New System.Windows.Forms.Button()
        Me.Cmd_Limpiar = New System.Windows.Forms.Button()
        Me.Cmd_Aceptar = New System.Windows.Forms.Button()
        Me.Cmd_Cerrar = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.GridNomina, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.Window
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.PAC_PAC_ApellMater)
        Me.GroupBox1.Controls.Add(Me.PAC_PAC_ApellPater)
        Me.GroupBox1.Controls.Add(Me.PAC_PAC_Nombre)
        Me.GroupBox1.Controls.Add(Me.PAC_CAR_NumerFicha)
        Me.GroupBox1.Controls.Add(Me.PAC_PAC_Rut)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 9)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(518, 59)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Datos del Paciente"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(408, 16)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(86, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Apellido Materno"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(299, 16)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(84, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Apellido Paterno"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(187, 16)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 13)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Nombre"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(95, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(33, 13)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Ficha"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(24, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Rut"
        '
        'PAC_PAC_ApellMater
        '
        Me.PAC_PAC_ApellMater.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_PAC_ApellMater.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PAC_PAC_ApellMater.Location = New System.Drawing.Point(408, 32)
        Me.PAC_PAC_ApellMater.Name = "PAC_PAC_ApellMater"
        Me.PAC_PAC_ApellMater.Size = New System.Drawing.Size(100, 20)
        Me.PAC_PAC_ApellMater.TabIndex = 4
        '
        'PAC_PAC_ApellPater
        '
        Me.PAC_PAC_ApellPater.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_PAC_ApellPater.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PAC_PAC_ApellPater.Location = New System.Drawing.Point(302, 32)
        Me.PAC_PAC_ApellPater.Name = "PAC_PAC_ApellPater"
        Me.PAC_PAC_ApellPater.Size = New System.Drawing.Size(100, 20)
        Me.PAC_PAC_ApellPater.TabIndex = 3
        '
        'PAC_PAC_Nombre
        '
        Me.PAC_PAC_Nombre.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_PAC_Nombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PAC_PAC_Nombre.Location = New System.Drawing.Point(193, 32)
        Me.PAC_PAC_Nombre.Name = "PAC_PAC_Nombre"
        Me.PAC_PAC_Nombre.Size = New System.Drawing.Size(100, 20)
        Me.PAC_PAC_Nombre.TabIndex = 2
        '
        'PAC_CAR_NumerFicha
        '
        Me.PAC_CAR_NumerFicha.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_CAR_NumerFicha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PAC_CAR_NumerFicha.Location = New System.Drawing.Point(98, 32)
        Me.PAC_CAR_NumerFicha.Name = "PAC_CAR_NumerFicha"
        Me.PAC_CAR_NumerFicha.Size = New System.Drawing.Size(70, 20)
        Me.PAC_CAR_NumerFicha.TabIndex = 1
        '
        'PAC_PAC_Rut
        '
        Me.PAC_PAC_Rut.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PAC_PAC_Rut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PAC_PAC_Rut.Location = New System.Drawing.Point(9, 32)
        Me.PAC_PAC_Rut.Name = "PAC_PAC_Rut"
        Me.PAC_PAC_Rut.Size = New System.Drawing.Size(75, 20)
        Me.PAC_PAC_Rut.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.SystemColors.Window
        Me.GroupBox2.Controls.Add(Me.GridNomina)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 74)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(518, 215)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Folios Asociados"
        '
        'GridNomina
        '
        Me.GridNomina.AllowUserToAddRows = False
        Me.GridNomina.AllowUserToDeleteRows = False
        Me.GridNomina.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.GridNomina.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.buscadau_f, Me.buscadau_dau, Me.buscadau_vigencia, Me.buscardau_fecha, Me.buscardau_tipoatencion, Me.buscardau_valor})
        Me.GridNomina.Location = New System.Drawing.Point(9, 19)
        Me.GridNomina.Name = "GridNomina"
        Me.GridNomina.ReadOnly = True
        Me.GridNomina.RowHeadersVisible = False
        Me.GridNomina.Size = New System.Drawing.Size(499, 190)
        Me.GridNomina.TabIndex = 0
        '
        'buscadau_f
        '
        Me.buscadau_f.HeaderText = "F"
        Me.buscadau_f.Name = "buscadau_f"
        Me.buscadau_f.ReadOnly = True
        Me.buscadau_f.Width = 15
        '
        'buscadau_dau
        '
        Me.buscadau_dau.HeaderText = "DAU"
        Me.buscadau_dau.Name = "buscadau_dau"
        Me.buscadau_dau.ReadOnly = True
        Me.buscadau_dau.Width = 80
        '
        'buscadau_vigencia
        '
        Me.buscadau_vigencia.HeaderText = "V: Vigente N: Nulo"
        Me.buscadau_vigencia.Name = "buscadau_vigencia"
        Me.buscadau_vigencia.ReadOnly = True
        Me.buscadau_vigencia.Width = 80
        '
        'buscardau_fecha
        '
        Me.buscardau_fecha.HeaderText = "Fecha Digitación"
        Me.buscardau_fecha.Name = "buscardau_fecha"
        Me.buscardau_fecha.ReadOnly = True
        Me.buscardau_fecha.Width = 80
        '
        'buscardau_tipoatencion
        '
        Me.buscardau_tipoatencion.HeaderText = "Tipo Atención"
        Me.buscardau_tipoatencion.Name = "buscardau_tipoatencion"
        Me.buscardau_tipoatencion.ReadOnly = True
        Me.buscardau_tipoatencion.Width = 80
        '
        'buscardau_valor
        '
        Me.buscardau_valor.HeaderText = "Valor Total"
        Me.buscardau_valor.Name = "buscardau_valor"
        Me.buscardau_valor.ReadOnly = True
        Me.buscardau_valor.Width = 80
        '
        'Cmd_Paciente
        '
        Me.Cmd_Paciente.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.PatientData
        Me.Cmd_Paciente.Location = New System.Drawing.Point(199, 295)
        Me.Cmd_Paciente.Name = "Cmd_Paciente"
        Me.Cmd_Paciente.Size = New System.Drawing.Size(75, 57)
        Me.Cmd_Paciente.TabIndex = 5
        Me.Cmd_Paciente.Text = "Paciente"
        Me.Cmd_Paciente.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Paciente.UseVisualStyleBackColor = True
        '
        'Cmd_Limpiar
        '
        Me.Cmd_Limpiar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.new1
        Me.Cmd_Limpiar.Location = New System.Drawing.Point(280, 295)
        Me.Cmd_Limpiar.Name = "Cmd_Limpiar"
        Me.Cmd_Limpiar.Size = New System.Drawing.Size(75, 57)
        Me.Cmd_Limpiar.TabIndex = 4
        Me.Cmd_Limpiar.Text = "Limpiar"
        Me.Cmd_Limpiar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Limpiar.UseVisualStyleBackColor = True
        '
        'Cmd_Aceptar
        '
        Me.Cmd_Aceptar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.aceptar1
        Me.Cmd_Aceptar.Location = New System.Drawing.Point(361, 295)
        Me.Cmd_Aceptar.Name = "Cmd_Aceptar"
        Me.Cmd_Aceptar.Size = New System.Drawing.Size(75, 57)
        Me.Cmd_Aceptar.TabIndex = 3
        Me.Cmd_Aceptar.Text = "Aceptar"
        Me.Cmd_Aceptar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Aceptar.UseVisualStyleBackColor = True
        '
        'Cmd_Cerrar
        '
        Me.Cmd_Cerrar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Delete
        Me.Cmd_Cerrar.Location = New System.Drawing.Point(442, 295)
        Me.Cmd_Cerrar.Name = "Cmd_Cerrar"
        Me.Cmd_Cerrar.Size = New System.Drawing.Size(75, 57)
        Me.Cmd_Cerrar.TabIndex = 2
        Me.Cmd_Cerrar.Text = "Salir"
        Me.Cmd_Cerrar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Cerrar.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.GroupBox1)
        Me.GroupBox3.Controls.Add(Me.Cmd_Paciente)
        Me.GroupBox3.Controls.Add(Me.GroupBox2)
        Me.GroupBox3.Controls.Add(Me.Cmd_Limpiar)
        Me.GroupBox3.Controls.Add(Me.Cmd_Cerrar)
        Me.GroupBox3.Controls.Add(Me.Cmd_Aceptar)
        Me.GroupBox3.Location = New System.Drawing.Point(1, 3)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(532, 358)
        Me.GroupBox3.TabIndex = 6
        Me.GroupBox3.TabStop = False
        '
        'FRM_BuscaFoliosPorPaciente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(540, 369)
        Me.Controls.Add(Me.GroupBox3)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_BuscaFoliosPorPaciente"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Busca Folios por Paciente"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.GridNomina, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents PAC_PAC_ApellMater As System.Windows.Forms.TextBox
    Friend WithEvents PAC_PAC_ApellPater As System.Windows.Forms.TextBox
    Friend WithEvents PAC_PAC_Nombre As System.Windows.Forms.TextBox
    Friend WithEvents PAC_CAR_NumerFicha As System.Windows.Forms.TextBox
    Friend WithEvents PAC_PAC_Rut As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Cmd_Cerrar As System.Windows.Forms.Button
    Friend WithEvents Cmd_Aceptar As System.Windows.Forms.Button
    Friend WithEvents Cmd_Limpiar As System.Windows.Forms.Button
    Friend WithEvents Cmd_Paciente As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents GridNomina As System.Windows.Forms.DataGridView
    Friend WithEvents buscadau_f As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents buscadau_dau As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents buscadau_vigencia As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents buscardau_fecha As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents buscardau_tipoatencion As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents buscardau_valor As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
