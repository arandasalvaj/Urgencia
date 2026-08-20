<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_ListarDausRechazados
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_ListarDausRechazados))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnBuscar = New System.Windows.Forms.Button()
        Me.dtpFin = New System.Windows.Forms.DateTimePicker()
        Me.dtpInicio = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvDatos = New System.Windows.Forms.DataGridView()
        Me.Cmd_Limpiar = New System.Windows.Forms.Button()
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.dgID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgDau = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgNombrePac = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgRut = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgFechaAdm = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgFechaEgreso = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgFechaArchivo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgVer = New System.Windows.Forms.DataGridViewImageColumn()
        Me.dgNombreArchivo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgArchivo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnBuscar)
        Me.GroupBox1.Controls.Add(Me.dtpFin)
        Me.GroupBox1.Controls.Add(Me.dtpInicio)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(10, 10)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(462, 56)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Criterio de Búsqueda"
        '
        'btnBuscar
        '
        Me.btnBuscar.Location = New System.Drawing.Point(377, 23)
        Me.btnBuscar.Name = "btnBuscar"
        Me.btnBuscar.Size = New System.Drawing.Size(75, 23)
        Me.btnBuscar.TabIndex = 5
        Me.btnBuscar.Text = "Buscar"
        Me.btnBuscar.UseVisualStyleBackColor = True
        '
        'dtpFin
        '
        Me.dtpFin.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFin.Location = New System.Drawing.Point(260, 24)
        Me.dtpFin.Name = "dtpFin"
        Me.dtpFin.Size = New System.Drawing.Size(95, 20)
        Me.dtpFin.TabIndex = 4
        '
        'dtpInicio
        '
        Me.dtpInicio.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpInicio.Location = New System.Drawing.Point(81, 24)
        Me.dtpInicio.Name = "dtpInicio"
        Me.dtpInicio.Size = New System.Drawing.Size(95, 20)
        Me.dtpInicio.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(200, 27)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(54, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Fecha Fin"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(10, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(65, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Fecha Inicio"
        '
        'dgvDatos
        '
        Me.dgvDatos.AllowUserToAddRows = False
        Me.dgvDatos.AllowUserToDeleteRows = False
        Me.dgvDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDatos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgID, Me.dgDau, Me.dgNombrePac, Me.dgRut, Me.dgFechaAdm, Me.dgFechaEgreso, Me.dgFechaArchivo, Me.dgVer, Me.dgNombreArchivo, Me.dgArchivo})
        Me.dgvDatos.Location = New System.Drawing.Point(10, 72)
        Me.dgvDatos.Name = "dgvDatos"
        Me.dgvDatos.ReadOnly = True
        Me.dgvDatos.RowHeadersVisible = False
        Me.dgvDatos.Size = New System.Drawing.Size(815, 380)
        Me.dgvDatos.TabIndex = 2
        '
        'Cmd_Limpiar
        '
        Me.Cmd_Limpiar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.new1
        Me.Cmd_Limpiar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Cmd_Limpiar.Location = New System.Drawing.Point(601, 458)
        Me.Cmd_Limpiar.Name = "Cmd_Limpiar"
        Me.Cmd_Limpiar.Size = New System.Drawing.Size(110, 40)
        Me.Cmd_Limpiar.TabIndex = 95
        Me.Cmd_Limpiar.Text = "Limpiar"
        Me.Cmd_Limpiar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Cmd_Limpiar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Cmd_Limpiar.UseVisualStyleBackColor = True
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Cmd_Salir.Location = New System.Drawing.Point(717, 458)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(110, 40)
        Me.Cmd_Salir.TabIndex = 94
        Me.Cmd_Salir.Text = "Cerrar"
        Me.Cmd_Salir.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Cmd_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Cmd_Salir.UseVisualStyleBackColor = True
        '
        'dgID
        '
        Me.dgID.HeaderText = "ID"
        Me.dgID.Name = "dgID"
        Me.dgID.ReadOnly = True
        Me.dgID.Visible = False
        '
        'dgDau
        '
        Me.dgDau.HeaderText = "N° DAU"
        Me.dgDau.Name = "dgDau"
        Me.dgDau.ReadOnly = True
        '
        'dgNombrePac
        '
        Me.dgNombrePac.HeaderText = "NOMBRE PACIENTE"
        Me.dgNombrePac.Name = "dgNombrePac"
        Me.dgNombrePac.ReadOnly = True
        Me.dgNombrePac.Width = 250
        '
        'dgRut
        '
        Me.dgRut.HeaderText = "RUT"
        Me.dgRut.Name = "dgRut"
        Me.dgRut.ReadOnly = True
        '
        'dgFechaAdm
        '
        Me.dgFechaAdm.HeaderText = "FECHA ADMISION"
        Me.dgFechaAdm.Name = "dgFechaAdm"
        Me.dgFechaAdm.ReadOnly = True
        '
        'dgFechaEgreso
        '
        Me.dgFechaEgreso.HeaderText = "FECHA EGRESO"
        Me.dgFechaEgreso.Name = "dgFechaEgreso"
        Me.dgFechaEgreso.ReadOnly = True
        '
        'dgFechaArchivo
        '
        Me.dgFechaArchivo.HeaderText = "FECHA ARCHIVADO"
        Me.dgFechaArchivo.Name = "dgFechaArchivo"
        Me.dgFechaArchivo.ReadOnly = True
        '
        'dgVer
        '
        Me.dgVer.HeaderText = "VER"
        Me.dgVer.Image = CType(resources.GetObject("dgVer.Image"), System.Drawing.Image)
        Me.dgVer.Name = "dgVer"
        Me.dgVer.ReadOnly = True
        Me.dgVer.Width = 50
        '
        'dgNombreArchivo
        '
        Me.dgNombreArchivo.HeaderText = "NombreArchivo"
        Me.dgNombreArchivo.Name = "dgNombreArchivo"
        Me.dgNombreArchivo.ReadOnly = True
        Me.dgNombreArchivo.Visible = False
        '
        'dgArchivo
        '
        Me.dgArchivo.HeaderText = "CodigoArchivo"
        Me.dgArchivo.Name = "dgArchivo"
        Me.dgArchivo.ReadOnly = True
        Me.dgArchivo.Visible = False
        '
        'FRM_ListarDausRechazados
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(838, 510)
        Me.Controls.Add(Me.Cmd_Limpiar)
        Me.Controls.Add(Me.Cmd_Salir)
        Me.Controls.Add(Me.dgvDatos)
        Me.Controls.Add(Me.GroupBox1)
        Me.MaximizeBox = False
        Me.Name = "FRM_ListarDausRechazados"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Listar Daus Rechazados"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvDatos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dtpFin As DateTimePicker
    Friend WithEvents dtpInicio As DateTimePicker
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvDatos As DataGridView
    Friend WithEvents Cmd_Limpiar As Button
    Friend WithEvents Cmd_Salir As Button
    Friend WithEvents btnBuscar As Button
    Friend WithEvents dgID As DataGridViewTextBoxColumn
    Friend WithEvents dgDau As DataGridViewTextBoxColumn
    Friend WithEvents dgNombrePac As DataGridViewTextBoxColumn
    Friend WithEvents dgRut As DataGridViewTextBoxColumn
    Friend WithEvents dgFechaAdm As DataGridViewTextBoxColumn
    Friend WithEvents dgFechaEgreso As DataGridViewTextBoxColumn
    Friend WithEvents dgFechaArchivo As DataGridViewTextBoxColumn
    Friend WithEvents dgVer As DataGridViewImageColumn
    Friend WithEvents dgNombreArchivo As DataGridViewTextBoxColumn
    Friend WithEvents dgArchivo As DataGridViewTextBoxColumn
End Class
